

using System.Collections.Generic;

namespace PC_Setting
{
	public class clNetworkSecurity
	{
		public Dictionary<eNetworkPolicy, NetworkPolicyItem> PolicyMap { get; set; } = new Dictionary<eNetworkPolicy, NetworkPolicyItem>();
	}

	public class NetworkPolicyItem
	{
		public string DisplayName { get; set; }
		public string CurrentValue { get; set; }
		public string StandardValue { get; set; }
		public bool IsSecure { get; set; }
	}
}