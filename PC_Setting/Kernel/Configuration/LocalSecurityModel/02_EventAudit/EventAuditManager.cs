using System.Collections.Generic;

namespace PC_Setting
{
	public class EventAuditManager
	{
		//감사 정책			[Event Audit]
		//0 = 없음 / 1 = 성공 / 2 = 실패 / 3 = 성공 + 실패

		//계정 관리 감사						성공/실패 AuditAccountManage = 3
		//계정 로그온 이벤트 감사   성공/실패 AuditAccountLogon = 3
		//로그온 이벤트 감사				성공/실패 AuditLogonEvents = 3
		//정책 변경 감사						성공      AuditPolicyChange = 1
		//시스템 이벤트 감사				성공      AuditSystemEvents = 1

		//계정 관리 감사 성공/실패 AuditAccountManage = 3
		//계정 로그온 이벤트 감사   성공/실패 AuditAccountLogon = 3
		//로그온 이벤트 감사 성공/실패 AuditLogonEvents = 3
		//정책 변경 감사 성공         AuditPolicyChange = 1
		//시스템 이벤트 감사 성공      AuditSystemEvents = 1


		#region class member
		private Dictionary<string, int> m_hashEventAudit;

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
