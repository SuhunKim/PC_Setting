using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC_Setting
{
	public class clLocalAccount
	{
		#region class member

		#endregion

		#region class properties
		/// <summary>
		/// 
		/// </summary>
		public Dictionary<eLocalAccountPolicy, AccountPolicyItem> PolicyMap { get; set; }
		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public clLocalAccount()
		{
			PolicyMap = new Dictionary<eLocalAccountPolicy, AccountPolicyItem>();
		}
		#endregion

		#region class private

		#endregion

		#region class public

		#endregion


	}

	public class AccountPolicyItem
	{
		public string DisplayName { get; set; }
		public string CurrentValue { get; set; }
		public string StandardValue { get; set; }
		public bool IsSecure { get; set; }
	}
}
