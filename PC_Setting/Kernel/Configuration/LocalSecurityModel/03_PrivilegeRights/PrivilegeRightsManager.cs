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
    #region class Constant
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

        //this.InfoDataChanged += OnInfodataChanged;

        return bSuccess;
      }
      catch (Exception)
      {

        return false;
      }
    }
    #endregion

    #region class private

    #endregion

    #region class public
    public clPrivilegeRights GetCurrentRights()
    {
      clPrivilegeRights model = new clPrivilegeRights();
      string tempPath = Path.Combine(Path.GetTempPath(), "priv_dump.inf");

      try
      {
        // 1. 보안 정책 내보내기
        RunSecEditExport(tempPath);

        if (File.Exists(tempPath))
        {
          // secedit 출력 파일은 보통 Unicode(UTF-16)입니다.
          string content = File.ReadAllText(tempPath, Encoding.Unicode);

          // 2. 각 항목별 검사 로직 (사진의 조건 반영)
          model.RightsMap[ePrivilegeRight.SeSecurityPrivilege] = ParseAndCheck(content, "SeSecurityPrivilege", users =>
              users.Contains(DEF_ADMIN_SID) && users.Split(',').Length == 1); // Administrators 그룹만 존재해야 함

          model.RightsMap[ePrivilegeRight.SeNetworkLogonRight] = ParseAndCheck(content, "SeNetworkLogonRight", users =>
              users.Contains(DEF_ADMIN_SID) && users.Contains(DEF_AUTH_USERS_SID)); // Everyone은 없고 인증된 사용자 등 포함

          // ... 나머지 항목도 사진 조건에 맞춰 추가 ...

          File.Delete(tempPath);
        }
      }
      catch (Exception ex) { /* 로그 기록 */ }

      return model;
    }

    private void RunSecEditExport(string path)
    {
      ProcessStartInfo psi = new ProcessStartInfo("secedit.exe", $"/export /areas USER_RIGHTS /cfg \"{path}\"");
      psi.CreateNoWindow = true;
      psi.UseShellExecute = false;
      Process.Start(psi).WaitForExit();
    }

    private PrivilegeItem ParseAndCheck(string content, string privCode, Func<string, bool> checkLogic)
    {
      // 파일 내용 중 "SeSecurityPrivilege = *S-1-..." 형태를 찾음
      string line = content.Split('\n').FirstOrDefault(l => l.StartsWith(privCode));
      string users = line?.Split('=')[1].Trim() ?? "설정 없음";

      return new PrivilegeItem
      {
        AssignedUsers = users,
        IsSecure = checkLogic(users)
      };
    }
    public string GetAccountName(string sid)
    {
      try
      {
        if (sid.StartsWith("*")) sid = sid.Substring(1); // secedit의 * 제거
        SecurityIdentifier si = new SecurityIdentifier(sid);
        NTAccount nt = (NTAccount)si.Translate(typeof(NTAccount));
        return nt.ToString(); // "Builtin\Administrators" 반환
      }
      catch { return sid; } // 변환 실패 시 그냥 SID 반환
    }
    #endregion
  }
}
