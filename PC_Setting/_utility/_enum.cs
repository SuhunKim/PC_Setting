namespace PC_Setting
{
	/// <summary>
	/// 
	/// </summary>
	public enum eMainMenu
	{
		Basic = 0,

		PCInfo = 10,
		Information = 11,

		Policy = 20,
		Policy_Password = 21,
		Policy_EventAudit = 22,

		Local = 30,
		Local_EventAudit = 31,
		Local_PrivilegeRight = 32,

		ComputerMgr = 40,

		Setting = 90,

	}
	/// <summary>
	/// 
	/// </summary>
	public enum eEventAudit
	{
		AuditObjectAccess,					 //개체_엑세스_감사,
		AuditAccountManage,					 //계정_관리_감사,
		AuditAccountLogon,					 //계정_로그온_이벤트_감사,
		AuditPrivilegeUse,					 //권한_사용_감사,
		AuditDSAccess,							 //디렉터리_서비스_엑세스_감사,
		AuditSystemEvents,					 //로그온_이벤트_감사,
		AuditLogonEvents,						 //시스템_이벤트_감사,
		AuditPolicyChange,					 //정책_변경_감사,
		AuditProcessTracking,        //프로세스_추적_감사,
	}

	/// <summary>
	/// 
	/// </summary>
	//public enum EventAuditKR
	//{
	//	개체_엑세스_감사,
	//	계정_관리_감사,
	//	계정_로그온_이벤트_감사,
	//	권한_사용_감사,
	//	디렉터리_서비스_엑세스_감사,
	//	로그온_이벤트_감사,
	//	시스템_이벤트_감사,
	//	정책_변경_감사,
	//	프로세스_추적_감사,
	//}

}