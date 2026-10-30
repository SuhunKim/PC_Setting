using Microsoft.Win32;   
using System;
using System.Collections.Generic;
using System.Management;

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
				// 관리 공유(ADMIN$, C$, D$ 등 모든 드라이브 공유)를 전부 찾는다.
				// Type 2147483648 = 관리용 디스크 공유. IPC$(2147483651)와 사용자가 만든 공유는 제외된다.
				List<string> adminShares = new List<string>();

				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Share WHERE Type = 2147483648"))
				{
					foreach (ManagementObject share in searcher.Get())
						adminShares.Add(Convert.ToString(share["Name"]));
				}

				adminShares.Sort(StringComparer.OrdinalIgnoreCase);

				model.PolicyMap[eNetworkPolicy.DefaultShareFolder] = new NetworkPolicyItem
				{
					DisplayName = "디폴트 공유 폴더",
					CurrentValue = adminShares.Count > 0 ? string.Join(", ", adminShares) + " 공유 감지" : "관리 공유 없음 (IPC$ 제외)",
					StandardValue = "ADMIN$, C$, D$ 등 미 존재 (IPC$ 허용)",
					IsSecure = (adminShares.Count == 0)
				};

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