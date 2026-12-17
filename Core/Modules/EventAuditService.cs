using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PC_Setting_AI
{
	/// <summary>감사 정책 한 항목(범주). Flags: 1=성공, 2=실패</summary>
	public class AuditDef
	{
		public string Key;          // Config.xml Option Key (예: AuditAccountManage)
		public string Label;        // 화면 이름
		public string CategoryGuid; // auditpol /set /category 용 (범주 GUID)
		public string ReadGuid;     // 조회용 대표 서브카테고리 GUID (없으면 조회 불가)
		public int Required;        // 권장 기준(필수 플래그). 0 = 권장 기준 없음
		public string Standard;
	}

	public class AuditState
	{
		public Dictionary<string, int> Flags = new Dictionary<string, int>();  // Key → 1(성공)|2(실패)
		public bool Loaded;
		public int Get(string key) { int v; return Flags.TryGetValue(key, out v) ? v : 0; }
	}

	/// <summary>
	/// 감사 정책. 조회는 OS 언어와 무관하게 서브카테고리 GUID 로 AuditQuerySystemPolicy 를 호출하고,
	/// 적용은 auditpol 을 사용한다.
	/// </summary>
	public static class EventAuditService
	{
		public const string Menu = "EventAudit";
		public const string Cat = "감사 정책";

		public static readonly AuditDef[] Defs = new AuditDef[]
		{
			new AuditDef { Key = "AuditObjectAccess",    Label = "개체 액세스",     CategoryGuid = "{6997984A-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9227-69AE-11D9-BED3-505054503030}", Required = 3, Standard = "성공/실패" },
			new AuditDef { Key = "AuditAccountManage",   Label = "계정 관리",       CategoryGuid = "{6997984E-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9235-69AE-11D9-BED3-505054503030}", Required = 3, Standard = "성공/실패" },
			new AuditDef { Key = "AuditAccountLogon",    Label = "계정 로그온",     CategoryGuid = "{69979850-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9241-69AE-11D9-BED3-505054503030}", Required = 3, Standard = "성공/실패" },
			new AuditDef { Key = "AuditPrivilegeUse",    Label = "권한 사용",       CategoryGuid = "{6997984B-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9228-69AE-11D9-BED3-505054503030}", Required = 3, Standard = "성공/실패" },
			new AuditDef { Key = "AuditDSAccess",        Label = "DS 액세스",       CategoryGuid = "{6997984F-797A-11D9-BED3-505054503030}", ReadGuid = null, Required = 0, Standard = "(조회 불가)" },
			new AuditDef { Key = "AuditLogonEvents",     Label = "로그온/로그오프", CategoryGuid = "{69979849-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE921C-69AE-11D9-BED3-505054503030}", Required = 3, Standard = "성공/실패" },
			new AuditDef { Key = "AuditSystemEvents",    Label = "시스템 이벤트",   CategoryGuid = "{69979848-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9214-69AE-11D9-BED3-505054503030}", Required = 1, Standard = "성공" },
			new AuditDef { Key = "AuditPolicyChange",    Label = "정책 변경",       CategoryGuid = "{6997984D-797A-11D9-BED3-505054503030}", ReadGuid = "{0CCE9234-69AE-11D9-BED3-505054503030}", Required = 1, Standard = "성공" },
			new AuditDef { Key = "AuditProcessTracking", Label = "세부 추적",       CategoryGuid = "{6997984C-797A-11D9-BED3-505054503030}", ReadGuid = null, Required = 0, Standard = "(조회 불가)" },
		};

		#region native
		[StructLayout(LayoutKind.Sequential)]
		private struct AUDIT_POLICY_INFORMATION
		{
			public Guid AuditSubCategoryGuid;
			public uint AuditingInformation;
			public Guid AuditCategoryGuid;
		}

		private const uint POLICY_AUDIT_EVENT_SUCCESS = 0x1;
		private const uint POLICY_AUDIT_EVENT_FAILURE = 0x2;

		[DllImport("advapi32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.U1)]
		private static extern bool AuditQuerySystemPolicy(Guid[] pSubCategoryGuids, uint dwPolicyCount, out IntPtr ppAuditPolicy);

		[DllImport("advapi32.dll")]
		private static extern void AuditFree(IntPtr buffer);
		#endregion

		public static AuditDef Find(string key)
		{
			foreach (AuditDef d in Defs) if (d.Key == key) return d;
			return null;
		}

		public static AuditState Get()
		{
			AuditState st = new AuditState();
			foreach (AuditDef d in Defs) st.Flags[d.Key] = 0;

			try
			{
				Dictionary<Guid, string> map = new Dictionary<Guid, string>();
				foreach (AuditDef d in Defs)
					if (!string.IsNullOrEmpty(d.ReadGuid)) map[new Guid(d.ReadGuid)] = d.Key;

				Guid[] guids = new Guid[map.Count];
				map.Keys.CopyTo(guids, 0);

				IntPtr buffer;
				if (!AuditQuerySystemPolicy(guids, (uint)guids.Length, out buffer))
				{
					Debug.WriteLine("AuditQuerySystemPolicy error: " + Marshal.GetLastWin32Error());
					return st;
				}

				try
				{
					int size = Marshal.SizeOf(typeof(AUDIT_POLICY_INFORMATION));
					for (int i = 0; i < guids.Length; i++)
					{
						AUDIT_POLICY_INFORMATION info = (AUDIT_POLICY_INFORMATION)Marshal.PtrToStructure(
							new IntPtr(buffer.ToInt64() + (long)i * size), typeof(AUDIT_POLICY_INFORMATION));
						string key;
						if (!map.TryGetValue(info.AuditSubCategoryGuid, out key)) continue;
						int v = 0;
						if ((info.AuditingInformation & POLICY_AUDIT_EVENT_SUCCESS) != 0) v |= 1;
						if ((info.AuditingInformation & POLICY_AUDIT_EVENT_FAILURE) != 0) v |= 2;
						st.Flags[key] = v;
					}
					st.Loaded = true;
				}
				finally { AuditFree(buffer); }
			}
			catch (Exception ex) { Debug.WriteLine("EventAudit.Get: " + ex.Message); }
			return st;
		}

		public static string FlagsText(int f)
		{
			if (f == 3) return "성공/실패";
			if (f == 1) return "성공";
			if (f == 2) return "실패";
			return "감사 안 함";
		}

		/// <summary>범주 단위로 감사 정책을 설정한다 (auditpol /set /category)</summary>
		public static FixResult Apply(string key, int flags)
		{
			AuditDef d = Find(key);
			if (d == null) return FixResult.Fail("알 수 없는 항목: " + key);
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다.");

			string args = "/set /category:\"" + d.CategoryGuid + "\" /success:" + ((flags & 1) != 0 ? "enable" : "disable")
				+ " /failure:" + ((flags & 2) != 0 ? "enable" : "disable");
			Proc.Result r = Proc.Run("auditpol.exe", args);
			if (!r.Ok) return FixResult.Fail(d.Label + " 적용 실패: " + (r.Message.Length > 0 ? r.Message : "종료 코드 " + r.ExitCode));
			return FixResult.Success(d.Label + " 적용");
		}

		/// <summary>점검 대상 항목(Config.xml Option 이 켜진 것) 중 권장 기준이 있는 것만 판정한다</summary>
		public static List<Check> GetChecks(AuditState st)
		{
			MenuConfig cfg = ConfigManager.Instance.GetConfig(Menu);
			List<Check> list = new List<Check>();
			if (st == null || !st.Loaded) return list;

			foreach (AuditDef d in Defs)
			{
				if (d.Required == 0) continue;
				bool defaultOn = d.Key == "AuditAccountManage" || d.Key == "AuditAccountLogon" || d.Key == "AuditLogonEvents"
					|| d.Key == "AuditSystemEvents" || d.Key == "AuditPolicyChange";
				if (!cfg.IsOptionOn(d.Key, defaultOn)) continue;

				int f = st.Get(d.Key);
				list.Add(new Check
				{
					Id = "audit." + d.Key,
					Menu = Menu,
					Category = Cat,
					Name = d.Label,
					Current = FlagsText(f),
					Standard = d.Standard,
					Secure = (f & d.Required) == d.Required,
					FixId = "audit.set:" + d.Key
				});
			}
			return list;
		}
	}
}
