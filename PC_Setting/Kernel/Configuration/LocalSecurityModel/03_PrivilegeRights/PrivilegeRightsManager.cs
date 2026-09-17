using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;

namespace PC_Setting
{
	public class PrivilegeRightsManager
	{
		#region class constants
		// PrivilegeManager.cs 내 상수 정의
		private const string DEF_ADMIN_SID = "S-1-5-32-544";           // Administrators
		private const string DEF_AUTH_USERS_SID = "S-1-5-11";          // Authenticated Users
		private const string DEF_EVERYONE_SID = "S-1-1-0";             // Everyone
		private const string DEF_BACKUP_OPERATORS_SID = "S-1-5-32-551"; // Backup Operators
		private const string DEF_SERVER_OPERATORS_SID = "S-1-5-32-549"; // Server Operators
		private const string DEF_LOCAL_SERVICE_SID = "S-1-5-19";       // Local Service
		private const string DEF_NETWORK_SERVICE_SID = "S-1-5-20";      // Network Service

		#endregion

		#region class member

		#endregion

		#region class property

		#endregion

		#region class initialize
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;



				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}
		#endregion

		#region class private
		private void RunSecEditExport(string path)
		{
			ProcessStartInfo psi = new ProcessStartInfo("secedit.exe", string.Format("/export /areas USER_RIGHTS /cfg \"{0}\"", path)); // $"/export /areas USER_RIGHTS /cfg \"{path}\"");
			psi.CreateNoWindow = true;
			psi.UseShellExecute = false;
			Process.Start(psi).WaitForExit();
		}

		private PrivilegeItem ParseAndCheck(string content, string privCode, string displayName, Func<string, bool> checkLogic)
		{
			string line = content.Split('\n').FirstOrDefault(l => l.StartsWith(privCode));
			string rawUsers = line?.Split('=')[1].Trim() ?? string.Empty;

			return new PrivilegeItem
			{
				DisplayName = displayName,
				// 화면에는 SID(*S-1-5...) 대신 변환된 예쁜 이름을 보여줍니다.
				AssignedUsers = ConvertSidsToNames(rawUsers),
				// 로직 검사는 원본 SID 문자열을 사용합니다.
				IsSecure = string.IsNullOrEmpty(rawUsers) ? false : checkLogic(rawUsers)
			};
		}

		
		private bool CheckOnlyAllowed(string rawUsers, params string[] allowedSids)
		{
			//특정 SID 존재하는지 확인
			if (string.IsNullOrEmpty(rawUsers)) return false;

			var currentSids = rawUsers.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
										.Select(s => s.Trim().TrimStart('*')) // '*' 기호 제거
										.ToList();

			// 현재 할당된 SID가 허용된 SID 목록에 모두 포함되는지 확인
			return currentSids.All(sid => allowedSids.Contains(sid));
		}

		private string ConvertSidsToNames(string rawUsers)
		{
			if (string.IsNullOrEmpty(rawUsers)) return "설정 없음";

			var sidArray = rawUsers.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			var names = sidArray.Select(s => GetAccountName(s.Trim())).ToArray();

			//return string.Join(", ", names);
			return string.Join(Environment.NewLine, names);
		}

		public string GetAccountName(string sid)
		{
			try
			{
				if (sid.StartsWith("*")) sid = sid.Substring(1);
				SecurityIdentifier si = new SecurityIdentifier(sid);
				NTAccount nt = (NTAccount)si.Translate(typeof(NTAccount));

				// "BUILTIN\Administrators" 에서 "Administrators"만 깔끔하게 추출
				string name = nt.ToString();
				return name.Contains("\\") ? name.Split('\\')[1] : name;
			}
			catch { return sid; }
		}
		#endregion

		#region class public
		public clPrivilegeRights GetCurrentRights()
		{
			clPrivilegeRights model = new clPrivilegeRights();
			string tempPath = Path.Combine(Path.GetTempPath(), "PCSetting_" + Path.GetRandomFileName() + ".inf");

			try
			{
				// 1. 보안 정책 내보내기
				RunSecEditExport(tempPath);

				if (File.Exists(tempPath))
				{
					string content = File.ReadAllText(tempPath, Encoding.Unicode);

					// 2. 각 항목별 검사 로직 적용

					// ① 감사 및 보안 로그 관리 (Admin만)
					model.RightsMap[ePrivilegeRight.SeSecurityPrivilege] = ParseAndCheck(content, "SeSecurityPrivilege", "감사 및 보안 로그 관리", users =>
						CheckOnlyAllowed(users, DEF_ADMIN_SID));

					// ② 네트워크에서 이 컴퓨터 액세스 (Everyone 없음, Admin/AuthUsers 포함)
					model.RightsMap[ePrivilegeRight.SeNetworkLogonRight] = ParseAndCheck(content, "SeNetworkLogonRight", "네트워크에서 이 컴퓨터 액세스", users =>
						!users.Contains(DEF_EVERYONE_SID) && users.Contains(DEF_AUTH_USERS_SID));

					// ③ 로컬 로그온 허용 (Admin, Backup, Server Ops만)
					model.RightsMap[ePrivilegeRight.SeInteractiveLogonRight] = ParseAndCheck(content, "SeInteractiveLogonRight", "로컬 로그온 허용", users =>
						CheckOnlyAllowed(users, DEF_ADMIN_SID, DEF_BACKUP_OPERATORS_SID, DEF_SERVER_OPERATORS_SID));

					// ④ 시스템 종료 (Admin만)
					model.RightsMap[ePrivilegeRight.SeShutdownPrivilege] = ParseAndCheck(content, "SeShutdownPrivilege", "시스템 종료", users =>
						CheckOnlyAllowed(users, DEF_ADMIN_SID));

					// ⑤ 원격 강제 종료 (Admin만)
					model.RightsMap[ePrivilegeRight.SeRemoteShutdownPrivilege] = ParseAndCheck(content, "SeRemoteShutdownPrivilege", "원격 시스템에서 강제 종료", users =>
						CheckOnlyAllowed(users, DEF_ADMIN_SID));

					// ⑥ 소유권 가져오기 (Admin만)
					model.RightsMap[ePrivilegeRight.SeTakeOwnershipPrivilege] = ParseAndCheck(content, "SeTakeOwnershipPrivilege", "파일 또는 다른 개체의 소유권 가져오기", users =>
						CheckOnlyAllowed(users, DEF_ADMIN_SID));

					// ⑦ 보안 감사 생성 (Local Service, Network Service만)
					model.RightsMap[ePrivilegeRight.SeAuditPrivilege] = ParseAndCheck(content, "SeAuditPrivilege", "보안 감사 생성", users =>
						CheckOnlyAllowed(users, DEF_LOCAL_SERVICE_SID, DEF_NETWORK_SERVICE_SID));
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
			finally
			{
				if (File.Exists(tempPath))
				{
					try { File.Delete(tempPath); } catch { }
				}
			}

			return model;
		}
		public string GetStandardDescription(ePrivilegeRight type)
		{
			switch (type)
			{
				case ePrivilegeRight.SeSecurityPrivilege:
					return "• Administrators 그룹만 존재";
				case ePrivilegeRight.SeNetworkLogonRight:
					return "• Admin, Auth Users, AD 및 IIS 계정만 존재 (Everyone 삭제)";
				case ePrivilegeRight.SeInteractiveLogonRight:
					return "• Admin, Backup/Server Ops 그룹만 존재";
				case ePrivilegeRight.SeShutdownPrivilege:
				case ePrivilegeRight.SeRemoteShutdownPrivilege:
					return "• Administrators 그룹만 존재 (AD는 Domain Admin 허용)";
				case ePrivilegeRight.SeTakeOwnershipPrivilege:
					return "• Administrators 그룹만 존재";
				case ePrivilegeRight.SeAuditPrivilege:
					return "• Local/Network Service, IIS 7.5 App Pool ID 허용";
				default:
					return "기본값 권장";
			}
		}
		#endregion
	}
}
