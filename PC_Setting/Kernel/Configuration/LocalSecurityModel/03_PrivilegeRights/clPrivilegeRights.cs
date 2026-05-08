using System.Collections.Generic;

namespace PC_Setting
{
 public	class clPrivilegeRights
	{

		#region class member
		public Dictionary<ePrivilegeRight, PrivilegeItem> RightsMap { get; set; } = new Dictionary<ePrivilegeRight, PrivilegeItem>();
		#endregion

		#region class properties


		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion


	}
	public class PrivilegeItem
	{
		public string DisplayName { get; set; }     // 화면 표시 이름 (한글)
		public string AssignedUsers { get; set; }   // 할당된 SID/사용자 명단
		public bool IsSecure { get; set; }          // 사진 속 기준 만족 여부
	}
}
