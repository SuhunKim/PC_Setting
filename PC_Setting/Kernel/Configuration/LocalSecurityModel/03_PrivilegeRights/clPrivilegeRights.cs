namespace PC_Setting
{
	class PrivilegeRights
	{
		//사용자 권한 할당		[Privilege Rights]

		//감사 및 보안 로그 관리											SeSecurityPrivilege           Administrators 그룹만 존재
		//네트워크에서 이 컴퓨터 액세스								SeNetworkLogonRight         Administrators, Authenticated Users 그룹, AD 및 IIS 계정만 존재 
																																			//※ Everyone 삭제 시, Cluster Node 에서는 반드시 Authenticated Users가 포함되어 있어야 함
		//로컬 로그온 허용														SeInteractiveLogonRight Administrators, Backup Operators, Server Operators 그룹만 존재

		//시스템 종료																	SeShutdownPrivilege Administrators 그룹만 존재	※ AD 환경은 Domain Admin 권한 존재 허용

		//원격 시스템에서 강제 종료										SeRemoteShutdownPrivilege     Administrators 그룹만 존재 ※ AD 환경은 Domain Admin 권한 존재 허용

		//파일 또는 다른 개체의 소유권 가져오기				SeTakeOwnershipPrivilege  Administrators 그룹만 존재※ AD 환경은 Domain Admin 권한 존재 허용

		//보안 감사 생성															SeAuditPrivilege LOCAL SERIVCE, NETWORK SERVICE 그룹만 존재(windows 2000은 해당 없음) IIS 7.5 환경에서, Application Pool Identities 허용


		#region class member

		#endregion

		#region class property

		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion
	}
}
