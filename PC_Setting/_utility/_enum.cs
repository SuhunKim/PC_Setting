namespace PC_Setting
{
	/// <summary>
	/// 
	/// </summary>
	public enum eMainMenu
	{
		Basic = 0,

		//PCInfo = 10,        //PC Info
		Information = 11, 

		//Policy = 20,					//계정 정책
		Policy_Password = 21,		
		Policy_EventAudit = 22,
		Policy_PrivilegeRight = 23,
		Policy_UserAccount = 24,

		//Local = 30,						//로컬 정책
		//Local_EventAudit = 31,

		//Computer = 40,				//컴퓨터 관리 
		Computer_EventLogPolicy = 31,
		Computer_NetworkSecurity = 32,
		Computer_NetBIOS= 33,

		Setting = 99,				//환경 설정 

	}
	/// <summary>
	/// 
	/// </summary>
	public enum eEventAudit
	{
		AuditObjectAccess,           //개체_엑세스_감사,
		AuditAccountManage,          //계정_관리_감사,
		AuditAccountLogon,           //계정_로그온_이벤트_감사,
		AuditPrivilegeUse,           //권한_사용_감사,
		AuditDSAccess,               //디렉터리_서비스_엑세스_감사,
		AuditLogonEvents,           //로그온_이벤트_감사,
		AuditSystemEvents,            //시스템_이벤트_감사,
		AuditPolicyChange,           //정책_변경_감사,
		AuditProcessTracking,        //프로세스_추적_감사,
	}
	public enum ePrivilegeRight
	{
		SeSecurityPrivilege,        // 감사 및 보안 로그 관리
		SeNetworkLogonRight,				// 네트워크에서 이 컴퓨터 액세스
		SeInteractiveLogonRight,		    // 로컬 로그온 허용							    
		SeShutdownPrivilege,            // 시스템 종료 
		SeRemoteShutdownPrivilege,      // 원격 강제 종료
		SeTakeOwnershipPrivilege,				// 파일 또는 다른 개체의 소유권 가져오기
		SeAuditPrivilege								// 보안 감사 생성
	}
	public enum eLocalAccountPolicy
	{
		AdministratorRename, // Administrator 계정명 변경 여부
		GuestAccountDisable  // Guest 계정 비활성화 여부
	}
	public enum eEventLogPolicy
	{
		SecurityLogRetention // 보안 로그 보관 정책
	}
	public enum eNetworkPolicy
	{
		DefaultShareFolder, // 공유 폴더
		NullSession,        // Null Session 차단
		NetbiosTcpip        // NetBIOS 사용 안 함
	}
}

     