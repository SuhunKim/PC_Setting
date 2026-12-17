using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using Microsoft.Win32;

namespace PC_Setting_AI
{
	/// <summary>변경 이력 한 건. UndoKind/UndoData 로 되돌릴 수 있다.</summary>
	public class JournalEntry
	{
		public string Id;
		public string Time;
		public string Title;
		public string Detail;
		public string UndoKind;
		public Dictionary<string, string> UndoData = new Dictionary<string, string>();
		public bool Undone;
		public string UndoNote;      // 되돌린 뒤 안내(재부팅 필요 등)
	}

	public static class Journal
	{
		private static readonly object Lock = new object();
		private static string FilePath { get { return Path.Combine(AppPaths.DataDir, "journal.json"); } }

		public static List<JournalEntry> Load()
		{
			lock (Lock)
			{
				try { if (File.Exists(FilePath)) return Json.Deserialize<List<JournalEntry>>(File.ReadAllText(FilePath)) ?? new List<JournalEntry>(); }
				catch
				{
					// 손상된 이력은 새 기록으로 덮어쓰이기 전에 보관해 둔다
					try { File.Copy(FilePath, FilePath + ".corrupt", true); } catch { }
				}
				return new List<JournalEntry>();
			}
		}

		private static void Save(List<JournalEntry> list)
		{
			try
			{
				// 쓰는 도중 꺼져도 기존 이력이 깨지지 않도록 임시 파일에 쓴 뒤 교체한다
				string tmp = FilePath + ".tmp";
				File.WriteAllText(tmp, Json.Serialize(list));
				if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null); else File.Move(tmp, FilePath);
			}
			catch { }
		}

		public static JournalEntry Add(string title, string detail, string undoKind, Dictionary<string, string> undoData)
		{
			lock (Lock)
			{
				List<JournalEntry> list = Load();
				JournalEntry e = new JournalEntry
				{
					Id = Guid.NewGuid().ToString("N"),
					Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
					Title = title,
					Detail = detail,
					UndoKind = undoKind,
					UndoData = undoData ?? new Dictionary<string, string>()
				};
				list.Insert(0, e);
				if (list.Count > 300) list.RemoveRange(300, list.Count - 300);
				Save(list);
				return e;
			}
		}

		public static void MarkUndone(string id, string note)
		{
			lock (Lock)
			{
				List<JournalEntry> list = Load();
				JournalEntry e = list.FirstOrDefault(x => x.Id == id);
				if (e != null) { e.Undone = true; e.UndoNote = note; Save(list); }
			}
		}
	}

	public class FixInfo
	{
		public string Label;            // 버튼 문구
		public string Confirm;          // 확인창 설명
		public bool Danger;             // 영향이 큰 조치(확인창 강조)
		public string PromptLabel;      // 값 입력이 필요하면 입력창 제목
		public string PromptDefault;
	}

	/// <summary>
	/// 자동 조치 / 직접 적용 / 되돌리기. 모든 변경은 변경 이력(Journal)에 남기고,
	/// 가능한 항목은 이전 값으로 되돌릴 수 있다.
	/// </summary>
	public static class Fixes
	{
		private const string LsaPath = @"SYSTEM\CurrentControlSet\Control\LSA";
		private const string LanmanPath = @"SYSTEM\CurrentControlSet\Services\LanmanServer\Parameters";

		public static FixInfo Describe(string fixId)
		{
			if (fixId == null) return null;
			if (fixId.StartsWith("audit.set:"))
			{
				AuditDef d = EventAuditService.Find(fixId.Substring(10));
				return new FixInfo { Label = "권장 기준 적용", Confirm = "감사 정책 '" + (d != null ? d.Label : "") + "' 을(를) 권장 기준(" + (d != null ? d.Standard : "") + ")으로 설정합니다." };
			}
			if (fixId.StartsWith("netbios.adapter:"))
				return new FixInfo { Label = "사용 안 함", Confirm = "이 어댑터의 NetBIOS over TCP/IP 를 '사용 안 함'으로 설정합니다." };

			switch (fixId)
			{
				case "guest.disable": return new FixInfo { Label = "사용 안 함으로 변경", Confirm = "Guest 계정을 '사용 안 함'으로 변경합니다." };
				case "nullsession.enable": return new FixInfo { Label = "Null Session 차단", Confirm = "레지스트리 RestrictAnonymous 값을 1 로 설정해 익명 접속을 제한합니다." };
				case "eventlog.retain": return new FixInfo { Label = "로그 보관으로 변경", Confirm = "보안 로그가 가득 차도 덮어쓰지 않고 자동으로 보관(아카이브)하도록 변경합니다." };
				case "netbios.disable": return new FixInfo { Label = "모든 어댑터 사용 안 함", Confirm = "모든 네트워크 어댑터의 NetBIOS over TCP/IP 를 '사용 안 함'으로 설정합니다." };
				case "share.disable":
					return new FixInfo
					{
						Label = "관리 공유 해제", Danger = true,
						Confirm = "현재 감지된 관리 공유(ADMIN$, C$ 등)를 즉시 해제하고, 재부팅 후에도 자동 생성되지 않도록 설정합니다.\n\n" +
							"※ 원격 관리 도구나 백업/배포 프로그램이 관리 공유를 사용 중이면 동작하지 않을 수 있습니다.\n" +
							"※ 되돌리면 재부팅(또는 Server 서비스 재시작) 후 다시 생성됩니다."
					};
				case "admin.rename":
					return new FixInfo
					{
						Label = "이름 변경", Danger = true, PromptLabel = "Administrator 계정의 새 이름", PromptDefault = "APS",
						Confirm = "기본 Administrator 계정(SID -500)의 이름을 변경합니다.\n이 계정으로 로그인하거나 자동 로그온을 설정한 경우 영향이 있을 수 있습니다."
					};
			}
			return null;
		}

		public static bool CanFix(Check c)
		{
			return c != null && c.FixId != null && c.Secure == false && Describe(c.FixId) != null;
		}

		#region 자동 조치
		/// <summary>조치 ID 가 기본으로 속한 메뉴 (Config.xml 의 Edit 확인용)</summary>
		public static string MenuOf(string fixId)
		{
			if (fixId == null) return null;
			if (fixId.StartsWith("audit.set:")) return "EventAudit";
			if (fixId.StartsWith("netbios.adapter:")) return "NetBIOS";
			switch (fixId)
			{
				case "guest.disable": case "admin.rename": return "UserAccount";
				case "nullsession.enable": case "share.disable": case "netbios.disable": return "NetworkSecurity";
				case "eventlog.retain": return "EventLogPolicy";
			}
			return null;
		}

		/// <summary>menuId: 조치를 요청한 화면의 메뉴 (없으면 조치 ID 의 기본 메뉴). 그 메뉴의 Edit 이 꺼져 있으면 실행하지 않는다.</summary>
		public static FixResult Apply(string fixId, string input = null, string menuId = null)
		{
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다. '관리자로 다시 실행'을 사용해 주세요.");
			if (string.IsNullOrEmpty(fixId)) return FixResult.Fail("알 수 없는 조치입니다.");
			string menu = menuId ?? MenuOf(fixId);
			if (menu != null && !ConfigManager.Instance.GetConfig(menu).AllowEdit)
				return FixResult.Fail("환경 설정(Config.xml)에서 이 메뉴의 변경(Edit)이 허용되지 않아 조치할 수 없습니다.");
			try
			{
				if (fixId.StartsWith("audit.set:")) return FixAudit(fixId.Substring(10));
				if (fixId.StartsWith("netbios.adapter:"))
				{
					string guid = fixId.Substring(16);
					if (string.IsNullOrEmpty(guid)) return FixResult.Fail("어댑터 식별자(GUID)를 알 수 없어 조치할 수 없습니다.");
					return FixNetbios(guid);
				}

				switch (fixId)
				{
					case "guest.disable": return FixGuest();
					case "nullsession.enable": return FixNullSession();
					case "eventlog.retain": return FixEventLog();
					case "netbios.disable": return FixNetbios(null);
					case "share.disable": return FixShares();
					case "admin.rename": return FixRename(input);
				}
				return FixResult.Fail("알 수 없는 조치: " + fixId);
			}
			catch (Exception ex) { return FixResult.Fail(ex.Message); }
		}

		private static FixResult FixGuest()
		{
			string name = LocalAccountService.GuestName();
			if (string.IsNullOrEmpty(name)) return FixResult.Fail("Guest 계정을 찾을 수 없습니다.");
			bool? state = LocalAccountService.GuestDisabled();
			if (state == null) return FixResult.Fail("Guest 계정의 현재 상태를 확인하지 못해 변경하지 않았습니다. 잠시 후 다시 시도해 주세요.");
			bool wasDisabled = state == true;
			Proc.Result r = Proc.Run("net.exe", "user \"" + name + "\" /active:no");
			if (!r.Ok) return FixResult.Fail("Guest 계정 변경 실패: " + r.Message);
			// 이미 비활성이었다면 되돌릴 때도 비활성을 유지한다(보안상 임의로 켜지 않는다)
			Journal.Add("Guest 계정 사용 안 함", "'" + name + "' 계정 비활성화", "guest", D("name", name, "active", wasDisabled ? "no" : "yes"));
			return FixResult.Success("Guest 계정을 사용 안 함으로 변경했습니다.");
		}

		private static string ReadDword(string path, string name)
		{
			using (RegistryKey k = Registry.LocalMachine.OpenSubKey(path))
			{
				object v = k != null ? k.GetValue(name) : null;
				return v == null ? "" : Convert.ToString(v);
			}
		}

		private static FixResult FixNullSession()
		{
			string before = ReadDword(LsaPath, "RestrictAnonymous");
			using (RegistryKey k = Registry.LocalMachine.CreateSubKey(LsaPath))
				k.SetValue("RestrictAnonymous", 1, RegistryValueKind.DWord);
			Journal.Add("Null Session 차단", "RestrictAnonymous " + (before == "" ? "(없음)" : before) + " → 1", "regdword",
				D("path", LsaPath, "name", "RestrictAnonymous", "value", before));
			return FixResult.Success("Null Session 을 차단했습니다. (RestrictAnonymous = 1)");
		}

		private static FixResult FixEventLog()
		{
			EventLogInfo cur = EventLogService.Get();
			if (cur == null || !cur.Loaded) return FixResult.Fail("보안 로그의 현재 설정을 읽지 못해 변경하지 않았습니다.");
			string ret = cur.Mode == "Circular" ? "false" : "true";
			string auto = cur.Mode == "AutoBackup" ? "true" : "false";
			Proc.Result r = Proc.Run("wevtutil.exe", "sl Security /retention:true /autobackup:true");
			if (!r.Ok) return FixResult.Fail("이벤트 로그 설정 실패: " + r.Message);
			Journal.Add("보안 로그 보관 방식 변경", cur.ModeText + " → 로그 보관(덮어쓰지 않음)", "eventlog", D("retention", ret, "autobackup", auto));
			return FixResult.Success("보안 로그를 '로그 보관'으로 변경했습니다.");
		}

		private static FixResult FixNetbios(string onlyGuid)
		{
			List<NetbiosAdapter> targets = NetbiosService.GetAdapters()
				.Where(a => a.Option != 2 && !string.IsNullOrEmpty(a.SettingGuid) && (onlyGuid == null || a.SettingGuid == onlyGuid)).ToList();
			if (targets.Count == 0) return FixResult.Success("변경할 어댑터가 없습니다.");

			Dictionary<string, string> undo = new Dictionary<string, string>();
			List<string> names = new List<string>();
			string error = null;
			foreach (NetbiosAdapter a in targets)
			{
				FixResult r = NetbiosService.Apply(a.SettingGuid, 2);
				if (r.Ok) { undo[a.SettingGuid] = a.Option.ToString(); names.Add(a.Name); }
				else error = a.Name + ": " + r.Message;
			}
			if (undo.Count > 0) Journal.Add("NetBIOS 사용 안 함", string.Join(", ", names), "netbios", undo);
			if (error != null && undo.Count == 0) return FixResult.Fail(error);
			return FixResult.Success(undo.Count + "개 어댑터를 '사용 안 함'으로 변경했습니다." + (error != null ? "\n일부 실패: " + error : ""));
		}

		private static FixResult FixShares()
		{
			List<string> shares = NetworkSecurityService.AdminShares();
			string valueName = IsWorkstation() ? "AutoShareWks" : "AutoShareServer";
			string before = ReadDword(LanmanPath, valueName);

			List<string> failed = new List<string>();
			foreach (string s in shares)
			{
				Proc.Result r = Proc.Run("net.exe", "share \"" + s + "\" /delete /y");
				if (!r.Ok) failed.Add(s);
			}
			using (RegistryKey k = Registry.LocalMachine.CreateSubKey(LanmanPath))
				k.SetValue(valueName, 0, RegistryValueKind.DWord);

			Journal.Add("관리 공유 해제", string.Join(", ", shares) + " 해제, " + valueName + " = 0", "regdword",
				D("path", LanmanPath, "name", valueName, "value", before, "note", "관리 공유는 재부팅(또는 Server 서비스 재시작) 후 다시 생성됩니다."));
			if (failed.Count > 0) return FixResult.Fail("일부 공유를 해제하지 못했습니다: " + string.Join(", ", failed) + " (재부팅 후 적용됩니다)");
			return FixResult.Success("관리 공유를 해제하고 자동 생성을 끄도록 설정했습니다.");
		}

		private static bool IsWorkstation()
		{
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT ProductType FROM Win32_OperatingSystem"))
					foreach (ManagementObject o in s.Get()) return Convert.ToInt32(o["ProductType"]) == 1;
			}
			catch { }
			return true;
		}

		private static FixResult FixRename(string newName)
		{
			newName = (newName ?? "").Trim();
			if (newName.Length == 0 || newName.Length > 20 || newName.IndexOfAny("\"/\\[]:|<>+=;,?*@".ToCharArray()) >= 0)
				return FixResult.Fail("계정 이름이 올바르지 않습니다. (1~20자, 특수문자 \" / \\ [ ] : | < > + = ; , ? * @ 불가)");
			string old = LocalAccountService.AdminName();
			if (string.IsNullOrEmpty(old)) return FixResult.Fail("Administrator 계정을 찾을 수 없습니다.");
			string err = RenameAccount(old, newName);
			if (err != null) return FixResult.Fail("이름 변경 실패: " + err);
			Journal.Add("Administrator 계정 이름 변경", old + " → " + newName, "rename", D("from", newName, "to", old));
			return FixResult.Success("Administrator 계정 이름을 '" + newName + "' 으로 변경했습니다.");
		}

		private static string RenameAccount(string from, string to)
		{
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher(
					"SELECT * FROM Win32_UserAccount WHERE LocalAccount = True AND Name = '" + from.Replace("'", "''") + "'"))
					foreach (ManagementObject u in s.Get())
					{
						object rc = u.InvokeMethod("Rename", new object[] { to });
						if (Convert.ToInt32(rc) == 0) return null;
						return "WMI 오류 코드 " + rc;
					}
				return "계정을 찾을 수 없습니다.";
			}
			catch (Exception ex)
			{
				Proc.Result r = Proc.Run("powershell.exe", "-NoProfile -Command \"Rename-LocalUser -Name '" + from.Replace("'", "''") + "' -NewName '" + to.Replace("'", "''") + "'\"");
				return r.Ok ? null : (r.Message.Length > 0 ? r.Message : ex.Message);
			}
		}

		private static FixResult FixAudit(string key)
		{
			AuditDef d = EventAuditService.Find(key);
			if (d == null) return FixResult.Fail("알 수 없는 항목");
			AuditState st = EventAuditService.Get();
			if (st == null || !st.Loaded) return FixResult.Fail("감사 정책의 현재 값을 읽지 못해 변경하지 않았습니다.");
			int before = st.Get(key);
			int after = before | d.Required;
			FixResult r = EventAuditService.Apply(key, after);
			if (r.Ok) Journal.Add("감사 정책 변경: " + d.Label, EventAuditService.FlagsText(before) + " → " + EventAuditService.FlagsText(after), "audit", D(key, before.ToString()));
			return r;
		}
		#endregion

		#region 화면에서 직접 적용 (이력 기록)
		/// <summary>변경 전/후를 비교한 요약 목록 (확인창과 변경 이력에 공통으로 사용)</summary>
		public static List<string> PasswordChanges(PasswordPolicy before, PasswordPolicy after, bool minLen, bool complexity, bool maxAge, bool minAge, bool history)
		{
			List<string> changes = new List<string>();
			if (minLen && before.MinLength != after.MinLength) changes.Add("최소 길이 " + before.MinLength + " → " + after.MinLength);
			if (complexity && before.Complexity != after.Complexity) changes.Add("복잡성 " + (before.Complexity ? "사용" : "안 함") + " → " + (after.Complexity ? "사용" : "안 함"));
			if (maxAge && before.MaxAge != after.MaxAge) changes.Add("최대 사용 기간 " + AgeText(before.MaxAge) + " → " + AgeText(after.MaxAge));
			if (minAge && before.MinAge != after.MinAge) changes.Add("최소 사용 기간 " + before.MinAge + " → " + after.MinAge);
			if (history && before.History != after.History) changes.Add("최근 암호 기억 " + before.History + " → " + after.History);
			return changes;
		}

		private static string AgeText(int days) { return days == 0 ? "만료 없음" : days + "일"; }

		/// <summary>입력값이 서로 모순되지 않는지 검사 (문제가 없으면 null)</summary>
		public static string ValidatePassword(PasswordPolicy after, bool minLen, bool maxAge, bool minAge)
		{
			if (minLen && (after.MinLength < 0 || after.MinLength > 128)) return "최소 암호 길이는 0~128 사이여야 합니다.";
			if (maxAge && minAge && after.MaxAge > 0 && after.MinAge >= after.MaxAge) return "최소 암호 사용 기간은 최대 암호 사용 기간보다 짧아야 합니다.";
			return null;
		}

		/// <summary>
		/// 바뀐 항목만 시스템에 적용하고, 적용 뒤 다시 읽어 실제로 반영됐는지 확인한다.
		/// (도메인/GPO 가 값을 덮어쓰거나 거부한 경우 '성공'으로 기록하지 않는다)
		/// </summary>
		public static FixResult ApplyPassword(PasswordPolicy before, PasswordPolicy after, bool minLen, bool complexity, bool maxAge, bool minAge, bool history)
		{
			if (!ConfigManager.Instance.GetConfig(PasswordPolicyService.Menu).AllowEdit)
				return FixResult.Fail("환경 설정(Config.xml)에서 이 메뉴의 변경(Edit)이 허용되지 않아 적용할 수 없습니다.");
			string invalid = ValidatePassword(after, minLen, maxAge, minAge);
			if (invalid != null) return FixResult.Fail(invalid);

			// 실제로 값이 바뀐 항목만 내려보낸다 (그 사이 GPO 등이 바꾼 다른 항목을 이전 값으로 되돌리지 않기 위해)
			minLen = minLen && before.MinLength != after.MinLength;
			complexity = complexity && before.Complexity != after.Complexity;
			maxAge = maxAge && before.MaxAge != after.MaxAge;
			minAge = minAge && before.MinAge != after.MinAge;
			history = history && before.History != after.History;
			List<string> changes = PasswordChanges(before, after, minLen, complexity, maxAge, minAge, history);
			if (changes.Count == 0) return FixResult.Success("변경된 항목이 없습니다.");

			FixResult r = PasswordPolicyService.Apply(after, minLen, complexity, maxAge, minAge, history);
			if (!r.Ok) return r;

			// 적용 결과 다시 읽어 확인
			PasswordPolicy now = PasswordPolicyService.Get();
			List<string> mismatch = new List<string>();
			if (now.Loaded)
			{
				if (minLen && now.MinLength != after.MinLength) mismatch.Add("최소 길이(현재 " + now.MinLength + ")");
				if (complexity && now.Complexity != after.Complexity) mismatch.Add("복잡성(현재 " + (now.Complexity ? "사용" : "안 함") + ")");
				if (maxAge && now.MaxAge != after.MaxAge) mismatch.Add("최대 사용 기간(현재 " + AgeText(now.MaxAge) + ")");
				if (minAge && now.MinAge != after.MinAge) mismatch.Add("최소 사용 기간(현재 " + now.MinAge + ")");
				if (history && now.History != after.History) mismatch.Add("최근 암호 기억(현재 " + now.History + ")");
			}

			// 일부라도 바뀌었을 수 있으므로 이력은 남긴다 (되돌리기는 바꾸려던 항목을 이전 값으로 복원)
			Journal.Add("암호 정책 변경", string.Join(", ", changes) + (mismatch.Count > 0 ? "  [일부 미반영]" : ""), "password",
				D("minLen", minLen ? before.MinLength.ToString() : "", "complexity", complexity ? (before.Complexity ? "1" : "0") : "",
				  "maxAge", maxAge ? before.MaxAge.ToString() : "", "minAge", minAge ? before.MinAge.ToString() : "", "history", history ? before.History.ToString() : ""));
			if (mismatch.Count > 0)
				return FixResult.Fail("적용 명령은 성공했지만 다음 항목이 실제로 반영되지 않았습니다: " + string.Join(", ", mismatch) +
					"\n(도메인/그룹 정책(GPO)이 값을 관리하거나, Windows 가 허용하지 않는 값일 수 있습니다.)");
			return FixResult.Success("암호 정책을 적용했습니다.");
		}

		/// <summary>changes: 키 → 새 플래그. before: 변경 전 상태</summary>
		public static FixResult ApplyAudit(AuditState before, Dictionary<string, int> changes)
		{
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다.");
			if (!ConfigManager.Instance.GetConfig(EventAuditService.Menu).AllowEdit) return FixResult.Fail("환경 설정(Config.xml)에서 이 메뉴의 변경(Edit)이 허용되지 않아 적용할 수 없습니다.");
			if (before == null || !before.Loaded) return FixResult.Fail("감사 정책의 현재 값을 읽지 못해 적용할 수 없습니다.");
			Dictionary<string, string> undo = new Dictionary<string, string>();
			List<string> desc = new List<string>();
			string error = null;
			foreach (KeyValuePair<string, int> kv in changes)
			{
				int old = before.Get(kv.Key);
				if (old == kv.Value) continue;
				FixResult r = EventAuditService.Apply(kv.Key, kv.Value);
				AuditDef d = EventAuditService.Find(kv.Key);
				if (r.Ok) { undo[kv.Key] = old.ToString(); desc.Add(d.Label + ": " + EventAuditService.FlagsText(old) + " → " + EventAuditService.FlagsText(kv.Value)); }
				else error = r.Message;
			}
			if (undo.Count > 0) Journal.Add("감사 정책 변경", string.Join(", ", desc), "audit", undo);
			if (error != null) return FixResult.Fail(error);
			return FixResult.Success(undo.Count == 0 ? "변경된 항목이 없습니다." : undo.Count + "개 항목을 적용했습니다.");
		}

		public static FixResult ApplyNetbios(NetbiosAdapter a, uint option)
		{
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다.");
			if (!ConfigManager.Instance.GetConfig(NetbiosService.Menu).AllowEdit) return FixResult.Fail("환경 설정(Config.xml)에서 이 메뉴의 변경(Edit)이 허용되지 않아 적용할 수 없습니다.");
			if (a.Option == option) return FixResult.Success("변경된 항목이 없습니다.");
			FixResult r = NetbiosService.Apply(a.SettingGuid, option);
			if (r.Ok)
				Journal.Add("NetBIOS 설정 변경", a.Name + ": " + a.OptionText + " → " + (option == 1 ? "사용" : option == 2 ? "사용 안 함" : "기본값(DHCP)"),
					"netbios", D(a.SettingGuid, a.Option.ToString()));
			return r;
		}
		#endregion

		#region 되돌리기
		public static bool CanUndo(JournalEntry e)
		{
			return e != null && !e.Undone && !string.IsNullOrEmpty(e.UndoKind);
		}

		public static FixResult Undo(string entryId)
		{
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다.");
			JournalEntry e = Journal.Load().FirstOrDefault(x => x.Id == entryId);
			if (!CanUndo(e)) return FixResult.Fail("되돌릴 수 없는 항목입니다.");
			string bad = ValidateUndo(e);
			if (bad != null) return FixResult.Fail("이력 데이터가 올바르지 않아 되돌리지 않았습니다. (" + bad + ")");
			try
			{
				Dictionary<string, string> d = e.UndoData;
				string note = null;
				switch (e.UndoKind)
				{
					case "guest":
					{
						Proc.Result r = Proc.Run("net.exe", "user \"" + d["name"] + "\" /active:" + d["active"]);
						if (!r.Ok) return FixResult.Fail(r.Message);
						break;
					}
					case "regdword":
					{
						using (RegistryKey k = Registry.LocalMachine.CreateSubKey(d["path"]))
						{
							if (string.IsNullOrEmpty(d["value"])) k.DeleteValue(d["name"], false);
							else k.SetValue(d["name"], int.Parse(d["value"]), RegistryValueKind.DWord);
						}
						string n;
						if (d.TryGetValue("note", out n)) note = n;
						break;
					}
					case "eventlog":
					{
						Proc.Result r = Proc.Run("wevtutil.exe", "sl Security /retention:" + d["retention"] + " /autobackup:" + d["autobackup"]);
						if (!r.Ok) return FixResult.Fail(r.Message);
						break;
					}
					case "netbios":
					{
						foreach (KeyValuePair<string, string> kv in d)
						{
							FixResult r = NetbiosService.Apply(kv.Key, uint.Parse(kv.Value));
							if (!r.Ok) return r;
						}
						break;
					}
					case "audit":
					{
						foreach (KeyValuePair<string, string> kv in d)
						{
							FixResult r = EventAuditService.Apply(kv.Key, int.Parse(kv.Value));
							if (!r.Ok) return r;
						}
						break;
					}
					case "password":
					{
						PasswordPolicy p = new PasswordPolicy();
						bool minLen = d["minLen"] != "", complexity = d["complexity"] != "", maxAge = d["maxAge"] != "", minAge = d["minAge"] != "", history = d["history"] != "";
						if (minLen) p.MinLength = int.Parse(d["minLen"]);
						if (complexity) p.Complexity = d["complexity"] == "1";
						if (maxAge) p.MaxAge = int.Parse(d["maxAge"]);
						if (minAge) p.MinAge = int.Parse(d["minAge"]);
						if (history) p.History = int.Parse(d["history"]);
						FixResult r = PasswordPolicyService.Apply(p, minLen, complexity, maxAge, minAge, history);
						if (!r.Ok) return r;
						break;
					}
					case "rename":
					{
						string err = RenameAccount(d["from"], d["to"]);
						if (err != null) return FixResult.Fail(err);
						break;
					}
					default:
						return FixResult.Fail("지원하지 않는 되돌리기 형식입니다.");
				}
				Journal.MarkUndone(e.Id, note);
				return FixResult.Success("'" + e.Title + "' 을(를) 되돌렸습니다." + (note != null ? "\n" + note : ""));
			}
			catch (Exception ex) { return FixResult.Fail(ex.Message); }
		}
		#endregion

		private static bool ValidAccountName(string n)
		{
			return !string.IsNullOrWhiteSpace(n) && n.Trim().Length <= 20 && n.IndexOfAny("\"/\\[]:|<>+=;,?*@".ToCharArray()) < 0;
		}

		/// <summary>
		/// 이력 파일은 사용자 권한으로 쓸 수 있는 위치에 있으므로, 관리자 권한으로 되돌리기를 실행하기 전에
		/// 이 프로그램이 기록하는 형식(허용된 레지스트리 값/키 범위 등)과 일치하는지 검증한다. 문제가 없으면 null.
		/// </summary>
		internal static string ValidateUndo(JournalEntry e)
		{
			Dictionary<string, string> d = e.UndoData ?? new Dictionary<string, string>();
			Func<string, string> get = k => { string v; return d.TryGetValue(k, out v) ? v : null; };
			int n;
			switch (e.UndoKind)
			{
				case "guest":
				{
					string name = get("name"), act = get("active");
					if (name == null || act == null || (act != "yes" && act != "no")) return "guest 형식";
					string cur = LocalAccountService.GuestName();
					if (string.IsNullOrEmpty(cur) || !string.Equals(cur, name, StringComparison.OrdinalIgnoreCase)) return "Guest 계정 이름 불일치";
					return null;
				}
				case "regdword":
				{
					string path = get("path"), name = get("name"), val = get("value");
					bool allowed = (path == LsaPath && name == "RestrictAnonymous") ||
						(path == LanmanPath && (name == "AutoShareWks" || name == "AutoShareServer"));
					if (!allowed) return "허용되지 않은 레지스트리 항목";
					if (!string.IsNullOrEmpty(val) && (!int.TryParse(val, out n) || n < 0 || n > 2)) return "레지스트리 값 범위";
					return null;
				}
				case "eventlog":
				{
					string r = get("retention"), a = get("autobackup");
					if ((r != "true" && r != "false") || (a != "true" && a != "false")) return "eventlog 값";
					return null;
				}
				case "netbios":
				{
					if (d.Count == 0) return "항목 없음";
					foreach (KeyValuePair<string, string> kv in d)
					{
						if (!System.Text.RegularExpressions.Regex.IsMatch(kv.Key, @"^\{[0-9A-Fa-f\-]{36}\}$")) return "어댑터 GUID 형식";
						if (!int.TryParse(kv.Value, out n) || n < 0 || n > 2) return "NetBIOS 값 범위";
					}
					return null;
				}
				case "audit":
				{
					if (d.Count == 0) return "항목 없음";
					foreach (KeyValuePair<string, string> kv in d)
					{
						if (EventAuditService.Find(kv.Key) == null) return "알 수 없는 감사 항목";
						if (!int.TryParse(kv.Value, out n) || n < 0 || n > 3) return "감사 값 범위";
					}
					return null;
				}
				case "password":
				{
					foreach (string k in new[] { "minLen", "complexity", "maxAge", "minAge", "history" })
					{
						string v = get(k);
						if (v == null) return "password 형식";
						if (v != "" && (!int.TryParse(v, out n) || n < 0 || n > 999)) return "암호 정책 값 범위";
					}
					return null;
				}
				case "rename":
				{
					string from = get("from"), to = get("to");
					if (!ValidAccountName(from) || !ValidAccountName(to)) return "계정 이름 형식";
					string cur = LocalAccountService.AdminName();
					if (string.IsNullOrEmpty(cur) || !string.Equals(cur, from, StringComparison.OrdinalIgnoreCase)) return "현재 Administrator 계정 이름과 다름";
					return null;
				}
			}
			return "지원하지 않는 되돌리기 형식";
		}

		private static Dictionary<string, string> D(params string[] kv)
		{
			Dictionary<string, string> d = new Dictionary<string, string>();
			for (int i = 0; i + 1 < kv.Length; i += 2) d[kv[i]] = kv[i + 1];
			return d;
		}
	}
}
