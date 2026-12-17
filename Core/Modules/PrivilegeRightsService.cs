using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;

namespace PC_Setting_AI
{
	public class PrivilegeDef
	{
		public string Code;         // SeSecurityPrivilege ...
		public string Name;         // 화면 이름
		public string Standard;     // 권장 기준 설명
		public string[] Allowed;    // "이 SID 만 허용" (null 이면 사용 안 함)
		public string[] Required;   // 반드시 포함해야 하는 SID
		public string[] Forbidden;  // 포함되면 안 되는 SID
	}

	public class PrivilegeItem
	{
		public PrivilegeDef Def;
		public string Users;          // 변환된 계정 이름(줄바꿈 구분)
		public List<string> Extra = new List<string>();   // 권장 기준을 벗어나는 계정 이름
		public bool Secure;
	}

	/// <summary>사용자 권한 할당 (secedit /export /areas USER_RIGHTS) — 조회/판정 전용</summary>
	public static class PrivilegeRightsService
	{
		public const string Menu = "PrivilegeRight";
		public const string Cat = "사용자 권한 할당";

		private const string ADMIN = "S-1-5-32-544";
		private const string AUTH_USERS = "S-1-5-11";
		private const string EVERYONE = "S-1-1-0";
		private const string BACKUP_OPS = "S-1-5-32-551";
		private const string SERVER_OPS = "S-1-5-32-549";
		private const string LOCAL_SERVICE = "S-1-5-19";
		private const string NETWORK_SERVICE = "S-1-5-20";

		public static readonly PrivilegeDef[] Defs = new PrivilegeDef[]
		{
			new PrivilegeDef { Code = "SeSecurityPrivilege", Name = "감사 및 보안 로그 관리", Standard = "• Administrators 그룹만 존재", Allowed = new[] { ADMIN } },
			new PrivilegeDef { Code = "SeNetworkLogonRight", Name = "네트워크에서 이 컴퓨터 액세스", Standard = "• Admin, Auth Users, AD 및 IIS 계정만 존재 (Everyone 삭제)", Required = new[] { AUTH_USERS }, Forbidden = new[] { EVERYONE } },
			new PrivilegeDef { Code = "SeInteractiveLogonRight", Name = "로컬 로그온 허용", Standard = "• Admin, Backup/Server Ops 그룹만 존재", Allowed = new[] { ADMIN, BACKUP_OPS, SERVER_OPS } },
			new PrivilegeDef { Code = "SeShutdownPrivilege", Name = "시스템 종료", Standard = "• Administrators 그룹만 존재 (AD는 Domain Admin 허용)", Allowed = new[] { ADMIN } },
			new PrivilegeDef { Code = "SeRemoteShutdownPrivilege", Name = "원격 시스템에서 강제 종료", Standard = "• Administrators 그룹만 존재 (AD는 Domain Admin 허용)", Allowed = new[] { ADMIN } },
			new PrivilegeDef { Code = "SeTakeOwnershipPrivilege", Name = "파일 또는 다른 개체의 소유권 가져오기", Standard = "• Administrators 그룹만 존재", Allowed = new[] { ADMIN } },
			new PrivilegeDef { Code = "SeAuditPrivilege", Name = "보안 감사 생성", Standard = "• Local/Network Service, IIS 7.5 App Pool ID 허용", Allowed = new[] { LOCAL_SERVICE, NETWORK_SERVICE } },
		};

		/// <summary>조회 실패(관리자 아님 등)면 빈 목록</summary>
		public static List<PrivilegeItem> Get()
		{
			List<PrivilegeItem> list = new List<PrivilegeItem>();
			string tmp = AppPaths.TempInf();
			try
			{
				Proc.Run("secedit.exe", "/export /areas USER_RIGHTS /cfg \"" + tmp + "\"");
				if (!File.Exists(tmp)) return list;

				string content = File.ReadAllText(tmp, Encoding.Unicode);
				string[] lines = content.Split('\n');

				foreach (PrivilegeDef def in Defs)
				{
					string line = lines.FirstOrDefault(l => l.StartsWith(def.Code));
					string raw = "";
					if (line != null)
					{
						int eq = line.IndexOf('=');
						if (eq >= 0) raw = line.Substring(eq + 1).Trim();
					}

					List<string> sids = raw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
						.Select(s => s.Trim().TrimStart('*')).ToList();

					PrivilegeItem item = new PrivilegeItem { Def = def };
					item.Users = sids.Count == 0 ? "설정 없음" : string.Join(Environment.NewLine, sids.Select(AccountName));

					bool secure;
					if (sids.Count == 0) secure = false;
					else
					{
						secure = true;
						if (def.Allowed != null)
							foreach (string s in sids)
								if (!def.Allowed.Contains(s)) { secure = false; item.Extra.Add(AccountName(s)); }
						if (def.Required != null && def.Required.Any(r => !sids.Contains(r))) secure = false;
						if (def.Forbidden != null)
							foreach (string s in sids)
								if (def.Forbidden.Contains(s)) { secure = false; item.Extra.Add(AccountName(s)); }
					}
					item.Secure = secure;
					list.Add(item);
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("PrivilegeRights.Get: " + ex.Message); }
			finally { AppPaths.DeleteQuietly(tmp); }
			return list;
		}

		public static string AccountName(string sid)
		{
			try
			{
				if (sid.StartsWith("*")) sid = sid.Substring(1);
				SecurityIdentifier si = new SecurityIdentifier(sid);
				string name = ((NTAccount)si.Translate(typeof(NTAccount))).ToString();
				return name.Contains("\\") ? name.Split('\\')[1] : name;
			}
			catch { return sid; }
		}

		public static List<Check> GetChecks(List<PrivilegeItem> items)
		{
			List<Check> list = new List<Check>();
			foreach (PrivilegeItem it in items)
				list.Add(new Check
				{
					Id = "priv." + it.Def.Code,
					Menu = Menu,
					Category = Cat,
					Name = it.Def.Name,
					Current = it.Users,
					Standard = it.Def.Standard,
					Secure = it.Secure,
					Note = it.Extra.Count > 0 ? "권장 기준을 벗어난 계정: " + string.Join(", ", it.Extra) : null
				});
			return list;
		}
	}
}
