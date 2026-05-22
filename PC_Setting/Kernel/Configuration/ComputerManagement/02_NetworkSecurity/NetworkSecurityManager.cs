using System;
using System.Management; // WMI 사용
using Microsoft.Win32;   // Registry 사용

namespace PC_Setting
{
	public class NetworkSecurityManager
	{
		#region class member

		#endregion

		#region class properties

		#endregion

		#region class initialize
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;


				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}
		#endregion

		#region class private

		#endregion

		#region class public
		public clNetworkSecurity GetCurrentStatus()
		{
			clNetworkSecurity model = new clNetworkSecurity();

			try
			{
				// 1. 디폴트 공유 폴더 검사
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Share WHERE Name='C$' OR Name='D$' OR Name='ADMIN$'"))
				{
					var shares = searcher.Get();
					model.PolicyMap[eNetworkPolicy.DefaultShareFolder] = new NetworkPolicyItem
					{
						DisplayName = "디폴트 공유 폴더",
						CurrentValue = shares.Count > 0 ? "C$, D$ 등 공유 감지" : "제거됨 (안전)",
						StandardValue = "기본 공유 제거 (IPC$ 제외)",
						IsSecure = (shares.Count == 0)
					};
				}

				// 2. Null Session 차단 검사 (Registry)
				string regPath = @"SYSTEM\CurrentControlSet\Control\LSA";
				using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath))
				{
					int restrictVal = key != null ? (int)key.GetValue("RestrictAnonymous", 0) : 0;
					model.PolicyMap[eNetworkPolicy.NullSession] = new NetworkPolicyItem
					{
						DisplayName = "Null Session 차단",
						CurrentValue = $"설정값: {restrictVal}",
						StandardValue = "RestrictAnonymous = 1",
						IsSecure = (restrictVal > 0)
					};
				}

				// 3. NetBIOS over TCP/IP 검사
				bool isNetbiosSecure = true;
				string netbiosStatusText = "모든 어댑터 사용 안 함";

				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True"))
				{
					foreach (ManagementObject adapter in searcher.Get())
					{
						uint netbiosVal = (uint)(adapter["TcpipNetbiosOptions"] ?? 0u);
						if (netbiosVal != 2) // 2가 '사용 안 함'
						{
							isNetbiosSecure = false;
							netbiosStatusText = "활성화된 어댑터 존재";
							break;
						}
					}
				}

				model.PolicyMap[eNetworkPolicy.NetbiosTcpip] = new NetworkPolicyItem
				{
					DisplayName = "NetBIOS over TCP/IP",
					CurrentValue = netbiosStatusText,
					StandardValue = "모든 이더넷 사용 안 함",
					IsSecure = isNetbiosSecure
				};
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"NetworkSecurityManager 오류: {ex.Message}");
			}

			return model;
		}



		#endregion
	}
}