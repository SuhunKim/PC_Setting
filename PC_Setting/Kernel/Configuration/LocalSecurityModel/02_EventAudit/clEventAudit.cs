using System.Collections.Generic;

namespace PC_Setting
{
	public class clEventAudit
	{
		#region class member

		#endregion

		#region class properties
		public Dictionary<eEventAudit, int> AuditItems = new Dictionary<eEventAudit, int>();
		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion

	}
	public class AuditRow
	{
		#region class properties
		public eEventAudit Key { get; set; }
		public System.Windows.Forms.CheckBox EnableCheckBox { get; set; }
		public System.Windows.Forms.CheckBox SuccessCheckBox { get; set; }
		public System.Windows.Forms.CheckBox FailureCheckBox { get; set; }
		#endregion
	}
}