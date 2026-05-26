using System.Collections.Generic;

namespace PC_Setting
{
	public class clPasswordPolicy
	{
		#region class member

		#endregion

		#region class properties
		public int MinPasswordLength { get; set; }

		public int MaxPasswordAge { get; set; }

		public int MinPasswordAge { get; set; }

		public bool PasswordComplexityEnabled { get; set; }

		public int PasswordHistoryCount { get; set; }

		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion
	}
	public class CompareResult
	{
		public bool IsChanged { get; set; }
		public List<string> ChangedItems { get; set; }
		public CompareResult()
		{
			ChangedItems = new List<string>();
		}
	}
}