using System;
using System.IO;
using System.Linq;
using System.Text;

namespace PC_Setting_AI
{
	/// <summary>
	/// 내부 테스트용(--selftest &lt;파일&gt;): 시스템을 변경하지 않고 모든 조회 로직을 실행해 결과를 텍스트로 남긴다.
	/// 원본 프로그램과 값을 비교하거나 CI/수동 점검에서 "조회가 전부 동작하는지" 확인하는 용도.
	/// </summary>
	public static class SelfTest
	{
		public static void Run(string outFile)
		{
			StringBuilder sb = new StringBuilder();
			Action<string> w = s => sb.AppendLine(s);
			int fail = 0;
			Action<string, Action> step = (name, a) =>
			{
				try { w("## " + name); a(); }
				catch (Exception ex) { fail++; w("  !! 예외: " + ex.GetType().Name + ": " + ex.Message); }
			};

			w("PC_Setting_AI selftest " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
			w("관리자 권한: " + AdminHelper.IsAdministrator + " / UAC: " + AdminHelper.IsUacEnabled);

			step("Config", () =>
			{
				foreach (MenuConfig c in ConfigManager.Instance.Menus.Values)
					w(string.Format("  {0,-16} score={1} enable={2} refresh={3} edit={4} options={5}", c.MenuId, c.UseScore, c.Enable, c.AllowRefresh, c.AllowEdit,
						string.Join(",", c.Options.Select(o => o.Key + "=" + o.Value))));
			});

			step("PC 정보", () =>
			{
				PcInfo i = PcInfoService.Get();
				w("  OS: " + i.OSVersion);
				w("  컴퓨터: " + i.ComputerName + " / " + i.DomainOrWorkgroup);
				w("  MAC: " + string.Join(", ", i.MacAddresses));
				w("  fDesk: " + i.FDeskInstalled + " " + i.FDeskVersion);
				w("  EPS: " + string.Join(" | ", i.EpsPrograms));
				w("  V3: " + string.Join(" | ", i.V3Programs));
				w("  Windows Update 마지막 검색: " + PcInfoService.FormatLastCheck(i.LastSearchSuccess) + " / MS제품 포함: " + i.IncludeMicrosoftProducts);
				w("  CPU: " + i.Cpu); w("  RAM: " + i.Memory); w("  디스크: " + i.Disks.Replace("\r\n", " ; ")); w("  IP: " + i.IpAddresses.Replace("\r\n", " ; ")); w("  부팅: " + i.Boot);
			});

			step("암호 정책", () =>
			{
				PasswordPolicy p = PasswordPolicyService.Get();
				w(string.Format("  loaded={0} minLen={1} complexity={2} maxAge={3} minAge={4} history={5}", p.Loaded, p.MinLength, p.Complexity, p.MaxAge, p.MinAge, p.History));
				foreach (Check c in PasswordPolicyService.GetChecks(p)) w("  " + Line(c));
			});

			step("로컬 계정", () => { foreach (Check c in LocalAccountService.GetChecks()) w("  " + Line(c)); });

			step("감사 정책", () =>
			{
				AuditState a = EventAuditService.Get();
				w("  loaded=" + a.Loaded + " " + string.Join(", ", a.Flags.Select(f => f.Key + "=" + f.Value)));
				foreach (Check c in EventAuditService.GetChecks(a)) w("  " + Line(c));
			});

			step("사용자 권한 할당", () =>
			{
				var items = PrivilegeRightsService.Get();
				w("  count=" + items.Count);
				foreach (Check c in PrivilegeRightsService.GetChecks(items)) w("  " + Line(c).Replace("\r\n", ", ").Replace("\n", ", "));
			});

			step("이벤트 로그", () =>
			{
				EventLogInfo i = EventLogService.Get();
				w("  path=" + i.LogPath + " max=" + i.MaxSize + " mode=" + i.Mode);
				foreach (Check c in EventLogService.GetChecks(i)) w("  " + Line(c));
			});

			step("네트워크 보안", () => { foreach (Check c in NetworkSecurityService.GetChecks()) w("  " + Line(c)); });

			step("NetBIOS", () =>
			{
				var ad = NetbiosService.GetAdapters();
				w("  adapters=" + ad.Count);
				foreach (NetbiosAdapter a in ad) w("  " + a.Name + " opt=" + a.Option + " guid=" + a.SettingGuid);
			});

			step("종합 점검(Scanner)", () =>
			{
				ScanResult r = Scanner.Run();
				w(string.Format("  total={0} secure={1} weak={2} percent={3}% skipped=[{4}]", r.Total, r.Secure, r.Weak, r.Percent, string.Join(",", r.SkippedNoAdmin)));
				foreach (Check c in r.Checks) w("  " + c.StatusText + "  " + c.Category + " / " + c.Name);
				ScanDiff d = History.Diff(History.Load().LastOrDefault(), r);
				w("  이전 대비 변화: 개선 " + d.Improved.Count + ", 악화 " + d.Worsened.Count);

				string html = Report.ToHtml(r, PcInfoService.Get());
				string csv = Report.ToCsv(r);
				string json = Report.ToJson(r, PcInfoService.Get());
				w("  리포트 생성: html=" + html.Length + "B csv=" + csv.Length + "B json=" + json.Length + "B");
				string dir = Path.GetDirectoryName(outFile);
				if (!string.IsNullOrEmpty(dir))
				{
					File.WriteAllText(Path.Combine(dir, "sample_report.html"), html, new UTF8Encoding(true));
					File.WriteAllText(Path.Combine(dir, "sample_report.csv"), csv, new UTF8Encoding(true));
				}
			});

			step("변경 이력 파일", () => w("  entries=" + Journal.Load().Count + " / history=" + History.Load().Count));

			w("");
			w(fail == 0 ? "RESULT: OK" : "RESULT: FAIL (" + fail + ")");
			File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(true));
		}

		/// <summary>
		/// 쓰기 경로 테스트: 시스템 값을 바꾸지 않도록 "현재 값과 같은 값"을 적용하고 되돌리기까지 확인한다.
		/// (감사 정책 적용은 범주 전체를 덮어쓰므로 실행하지 않고, auditpol 이 범주 GUID 를 받아들이는지만 읽기로 확인)
		/// </summary>
		public static void RunWrite(string outFile)
		{
			StringBuilder sb = new StringBuilder();
			int fail = 0;
			Action<string, bool> ok = (name, pass) => { sb.AppendLine((pass ? "  PASS " : "  FAIL ") + name); if (!pass) fail++; };
			sb.AppendLine("PC_Setting_AI write-path selftest " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " admin=" + AdminHelper.IsAdministrator);

			try
			{
				// 암호 정책: 현재 값을 그대로 secedit 로 적용
				PasswordPolicy before = PasswordPolicyService.Get();
				FixResult r = PasswordPolicyService.Apply(before, true, true, true, true, true);
				sb.AppendLine("## 암호 정책 apply(동일 값): " + r.Ok + " " + r.Message);
				PasswordPolicy after = PasswordPolicyService.Get();
				ok("암호 정책 적용 성공", r.Ok);
				ok("암호 정책 값 불변 (" + after.MinLength + "/" + after.Complexity + "/" + after.MaxAge + "/" + after.MinAge + "/" + after.History + ")",
					after.MinLength == before.MinLength && after.Complexity == before.Complexity && after.MaxAge == before.MaxAge && after.MinAge == before.MinAge && after.History == before.History);

				// Null Session: 적용 + 되돌리기
				int ra = NetworkSecurityService.RestrictAnonymous();
				FixResult f1 = Fixes.Apply("nullsession.enable");
				ok("NullSession 조치 " + f1.Message, f1.Ok && NetworkSecurityService.RestrictAnonymous() == 1);
				JournalEntry e1 = Journal.Load().FirstOrDefault(x => x.Title == "Null Session 차단" && !x.Undone);
				ok("NullSession 변경 이력 기록", e1 != null);
				if (e1 != null)
				{
					FixResult u1 = Fixes.Undo(e1.Id);
					ok("NullSession 되돌리기 " + u1.Message, u1.Ok && NetworkSecurityService.RestrictAnonymous() == ra);
				}

				// 이벤트 로그: 적용 + 되돌리기 (현재 AutoBackup 이면 동일 값)
				EventLogInfo el = EventLogService.Get();
				FixResult f2 = Fixes.Apply("eventlog.retain");
				ok("이벤트 로그 조치 " + f2.Message, f2.Ok && EventLogService.Get().Secure);
				JournalEntry e2 = Journal.Load().FirstOrDefault(x => x.Title == "보안 로그 보관 방식 변경" && !x.Undone);
				ok("이벤트 로그 변경 이력 기록", e2 != null);
				if (e2 != null)
				{
					FixResult u2 = Fixes.Undo(e2.Id);
					ok("이벤트 로그 되돌리기 " + u2.Message + " (mode=" + EventLogService.Get().Mode + ")", u2.Ok && EventLogService.Get().Mode == el.Mode);
				}

				// NetBIOS: 이미 '사용 안 함'인 어댑터에 같은 값 적용
				NetbiosAdapter nb = NetbiosService.GetAdapters().FirstOrDefault(a => a.Option == 2 && !string.IsNullOrEmpty(a.SettingGuid));
				if (nb != null)
				{
					FixResult n = NetbiosService.Apply(nb.SettingGuid, 2);
					ok("NetBIOS 적용(동일 값) " + nb.Name, n.Ok && NetbiosService.GetAdapters().First(a => a.SettingGuid == nb.SettingGuid).Option == 2);
				}
				ok("잘못된 GUID 거부", !NetbiosService.Apply("..\\evil", 2).Ok && !NetbiosService.Apply("{not-a-guid}", 2).Ok);

				// 감사 정책: auditpol 이 범주 GUID 를 인식하는지(읽기)
				foreach (AuditDef d in EventAuditService.Defs)
				{
					Proc.Result p = Proc.Run("auditpol.exe", "/get /category:\"" + d.CategoryGuid + "\"");
					ok("auditpol 범주 GUID 인식: " + d.Label, p.Ok);
				}

				// 입력 검증
				ok("계정 이름 검증(빈 값)", !Fixes.Apply("admin.rename", "").Ok);
				ok("계정 이름 검증(특수문자)", !Fixes.Apply("admin.rename", "a/b").Ok);

				// Config 저장/로드 왕복
				string cfgPath = AppPaths.ConfigPath;
				byte[] bak = System.IO.File.ReadAllBytes(cfgPath);
				try
				{
					ConfigManager.Instance.SaveConfig();
					ConfigManager.Instance.LoadConfig();
					ok("Config 저장/로드 왕복 (메뉴 " + ConfigManager.Instance.Menus.Count + "개)", ConfigManager.Instance.Menus.Count == 10 && ConfigManager.Instance.GetConfig("PasswordPolicy").Options.Count == 5);
				}
				finally { System.IO.File.WriteAllBytes(cfgPath, bak); ConfigManager.Instance.LoadConfig(); }
			}
			catch (Exception ex) { fail++; sb.AppendLine("  !! 예외 " + ex); }

			sb.AppendLine(fail == 0 ? "RESULT: OK" : "RESULT: FAIL (" + fail + ")");
			File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(true));
		}

		/// <summary>
		/// 안전장치 점검(--selftest-guard): 시스템 설정을 바꾸지 않고, 잘못된 입력/설정을 올바르게 거부하는지 확인한다.
		/// (Config.xml 을 잠깐 손상시켰다가 원래 내용으로 복원한다)
		/// </summary>
		public static void RunGuard(string outFile)
		{
			StringBuilder sb = new StringBuilder();
			int fail = 0;
			Action<string, bool> ok = (name, pass) => { sb.AppendLine((pass ? "  PASS " : "  FAIL ") + name); if (!pass) fail++; };
			sb.AppendLine("PC_Setting_AI guard selftest " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " admin=" + AdminHelper.IsAdministrator);

			string cfgPath = AppPaths.ConfigPath;
			byte[] cfgBak = File.Exists(cfgPath) ? File.ReadAllBytes(cfgPath) : null;
			try
			{
				// 1) Edit=false 인 메뉴의 조치는 실행되지 않는다 (관리자라도)
				MenuConfig ua = ConfigManager.Instance.GetConfig("UserAccount");
				bool editBefore = ua.AllowEdit;
				ua.AllowEdit = false;
				FixResult blocked = Fixes.Apply("guest.disable");
				FixResult blocked2 = Fixes.Apply("guest.disable", null, "UserAccount");
				ua.AllowEdit = editBefore;
				ok("Edit=false 메뉴의 조치 차단 (" + blocked.Message + ")", !blocked.Ok && blocked.Message.Contains("Edit") && !blocked2.Ok);
				ok("조치 ID → 메뉴 매핑", Fixes.MenuOf("audit.set:X") == "EventAudit" && Fixes.MenuOf("netbios.adapter:{a}") == "NetBIOS" && Fixes.MenuOf("share.disable") == "NetworkSecurity");

				// 2) 어댑터 GUID 가 비면 '전체 어댑터'로 해석하지 않고 거부한다
				FixResult emptyGuid = Fixes.Apply("netbios.adapter:");
				ok("빈 어댑터 GUID 거부 (" + emptyGuid.Message + ")", !emptyGuid.Ok);
				ok("빈 FixId 거부", !Fixes.Apply("").Ok && !Fixes.Apply(null).Ok);

				// 3) 되돌리기 이력 검증: 변조된 이력은 거부, 정상 이력은 통과
				Func<string, System.Collections.Generic.Dictionary<string, string>, JournalEntry> je = (kind, d) => new JournalEntry { Id = "x", UndoKind = kind, UndoData = d };
				Func<string[], System.Collections.Generic.Dictionary<string, string>> D = kv =>
				{
					var m = new System.Collections.Generic.Dictionary<string, string>();
					for (int i = 0; i + 1 < kv.Length; i += 2) m[kv[i]] = kv[i + 1];
					return m;
				};
				ok("이력 검증: 허용되지 않은 레지스트리 경로 거부", Fixes.ValidateUndo(je("regdword", D(new[] { "path", @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", "name", "x", "value", "1" }))) != null);
				ok("이력 검증: 허용된 레지스트리 항목 통과", Fixes.ValidateUndo(je("regdword", D(new[] { "path", @"SYSTEM\CurrentControlSet\Control\LSA", "name", "RestrictAnonymous", "value", "0" }))) == null);
				ok("이력 검증: 레지스트리 값 범위 거부", Fixes.ValidateUndo(je("regdword", D(new[] { "path", @"SYSTEM\CurrentControlSet\Control\LSA", "name", "RestrictAnonymous", "value", "999" }))) != null);
				ok("이력 검증: 잘못된 GUID 거부", Fixes.ValidateUndo(je("netbios", D(new[] { "..\\evil", "2" }))) != null);
				ok("이력 검증: 알 수 없는 감사 항목 거부", Fixes.ValidateUndo(je("audit", D(new[] { "Nope", "3" }))) != null);
				ok("이력 검증: 이벤트 로그 값 거부", Fixes.ValidateUndo(je("eventlog", D(new[] { "retention", "true; calc", "autobackup", "true" }))) != null);
				ok("이력 검증: Guest 이름 변조 거부", Fixes.ValidateUndo(je("guest", D(new[] { "name", "evil\" /add", "active", "yes" }))) != null);
				ok("이력 검증: 알 수 없는 종류 거부", Fixes.ValidateUndo(je("powershell", D(new string[0]))) != null);
				// 실제 이력 파일의 되돌릴 수 있는 항목은 모두 검증을 통과해야 한다
				foreach (JournalEntry real in Journal.Load().Where(x => Fixes.CanUndo(x)))
				{
					string bad = Fixes.ValidateUndo(real);
					sb.AppendLine("  .. 실제 이력 '" + real.Title + "' 검증: " + (bad ?? "통과"));
				}

				// 4) 암호 정책 입력 검증 / 변경 없음 처리 (시스템 값은 바꾸지 않는다)
				PasswordPolicy p = new PasswordPolicy { MinLength = 8, MaxAge = 90, MinAge = 1, History = 4, Complexity = true, Loaded = true };
				PasswordPolicy q = p.Clone(); q.MinAge = 90;
				ok("암호 정책: 최소 사용 기간 ≥ 최대 사용 기간 거부", Fixes.ValidatePassword(q, false, true, true) != null);
				q = p.Clone(); q.MinLength = 500;
				ok("암호 정책: 최소 길이 범위 밖 거부", Fixes.ValidatePassword(q, true, false, false) != null);
				ok("암호 정책: 정상 값 통과", Fixes.ValidatePassword(p, true, true, true) == null);
				FixResult same = Fixes.ApplyPassword(p, p.Clone(), true, true, true, true, true);
				ok("암호 정책: 같은 값은 적용하지 않음 (" + same.Message + ")", same.Ok && same.Message == "변경된 항목이 없습니다.");
				q = p.Clone(); q.MinLength = 12; q.Complexity = false; q.MaxAge = 0;
				ok("암호 정책: 변경 요약 3건", Fixes.PasswordChanges(p, q, true, true, true, true, true).Count == 3);

				// 5) 손상된 Config.xml 은 기본값으로 덮어쓰지 않고 .bak 로 보존한다
				byte[] corrupt = Encoding.UTF8.GetBytes("<PCSettingConfig><Menu ID=\"X\" ");   // 닫히지 않은 XML
				File.WriteAllBytes(cfgPath, corrupt);
				string bakFile = cfgPath + ".bak";
				if (File.Exists(bakFile)) File.Delete(bakFile);
				ConfigManager.Instance.LoadConfig();
				ok("손상된 Config: 경고 문구 생성", ConfigManager.Instance.LoadWarning != null);
				ok("손상된 Config: 기본 메뉴 10개로 동작", ConfigManager.Instance.Menus.Count == 10);
				ok("손상된 Config: 원본 파일을 덮어쓰지 않음", File.ReadAllBytes(cfgPath).SequenceEqual(corrupt));
				ok("손상된 Config: .bak 보관", File.Exists(bakFile) && File.ReadAllBytes(bakFile).SequenceEqual(corrupt));
				if (File.Exists(bakFile)) File.Delete(bakFile);

				// 6) CSV 수식 주입 방지
				ScanResult sr = new ScanResult();
				sr.Checks.Add(new Check { Category = "c", Name = "=HYPERLINK(\"x\")", Current = "+1", Standard = "-2", Secure = false });
				string csv = Report.ToCsv(sr);
				ok("CSV 수식 주입 방지", csv.Contains("\"'=HYPERLINK") && csv.Contains("\"'+1\"") && csv.Contains("\"'-2\""));
			}
			catch (Exception ex) { fail++; sb.AppendLine("  !! 예외 " + ex); }
			finally
			{
				try { if (cfgBak != null) File.WriteAllBytes(cfgPath, cfgBak); else if (File.Exists(cfgPath)) File.Delete(cfgPath); } catch { }
				ConfigManager.Instance.LoadConfig();
			}

			sb.AppendLine(fail == 0 ? "RESULT: OK" : "RESULT: FAIL (" + fail + ")");
			File.WriteAllText(outFile, sb.ToString(), new UTF8Encoding(true));
		}

		/// <summary>캡처 기능 테스트 (장치 관리자 / Windows 정보 창을 잠깐 띄운다)</summary>
		public static void RunCapture(string outDir)
		{
			StringBuilder sb = new StringBuilder();
			Directory.CreateDirectory(outDir);
			int fail = 0;
			try { string f = DeviceManagerCapture.Capture(outDir); sb.AppendLine("PASS 장치 관리자 캡처 " + f + " " + new FileInfo(f).Length + "B"); }
			catch (Exception ex) { fail++; sb.AppendLine("FAIL 장치 관리자 캡처: " + ex.Message); }
			try { string f = WindowsInfoCapture.Capture(outDir); sb.AppendLine("PASS Windows 정보 캡처 " + f + " " + new FileInfo(f).Length + "B"); }
			catch (Exception ex) { fail++; sb.AppendLine("FAIL Windows 정보 캡처: " + ex.Message); }
			sb.AppendLine(fail == 0 ? "RESULT: OK" : "RESULT: FAIL (" + fail + ")");
			File.WriteAllText(Path.Combine(outDir, "capture_result.txt"), sb.ToString(), new UTF8Encoding(true));
		}

		private static string Line(Check c)
		{
			return c.StatusText + " | " + c.Name + " | 현재: " + c.Current + " | 기준: " + c.Standard + (c.FixId != null ? " | fix=" + c.FixId : "");
		}
	}
}
