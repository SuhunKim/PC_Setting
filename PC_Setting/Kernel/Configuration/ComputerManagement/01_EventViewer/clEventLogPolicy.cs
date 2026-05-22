using System.Collections.Generic;

namespace PC_Setting
{
	public class clEventLogPolicy
	{
		#region class member

		#endregion

		#region class properties
		public Dictionary<eEventLogPolicy, EventLogPolicyItem> PolicyMap { get; set; } = new Dictionary<eEventLogPolicy, EventLogPolicyItem>();
		// 윈도우 창에서 가져올 상세 정보들
		public string LogName { get; set; } = "Security";
		public string LogPath { get; set; } = "-";
		public string MaxSize { get; set; } = "-";
		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion
	}

	public class EventLogPolicyItem
	{
		//public string DisplayName { get; set; }
		public string CurrentValue { get; set; }
		public string StandardValue { get; set; }
		public bool IsSecure { get; set; }
	}
}