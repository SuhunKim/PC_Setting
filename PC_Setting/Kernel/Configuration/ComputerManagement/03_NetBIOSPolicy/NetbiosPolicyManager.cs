using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Management;
using System.Text.RegularExpressions;

namespace PC_Setting
{
	public class NetbiosPolicyManager
	{
		#region class member

		// WMI SettingID(예: {4D36E972-E325-11CE-BFC1-08002BE10318})와 같은
		// 레지스트리 하위 키용 GUID 형식만 허용한다.
		private static readonly Regex GuidPattern =
			new Regex(@"^\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}$");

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

		// 1. IP가 활성화된 모든 어댑터 목록 읽어오기
		public List<clNetbiosPolicy> GetAdapters()
		{
			List<clNetbiosPolicy> adapterList = new List<clNetbiosPolicy>();

			try
			{
				string query = "SELECT * FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL";
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
				{
					foreach (ManagementObject adapter in searcher.Get())
					{
						uint index = (uint)adapter["Index"];
						string friendlyName = adapter["NetConnectionID"].ToString();
						string settingGUID = "";
						uint netbiosOption = 0;

						// 1. WMI에서 SettingGUID 가져오기
						string configQuery = $"SELECT TcpipNetbiosOptions, SettingID FROM Win32_NetworkAdapterConfiguration WHERE Index = {index}";
						using (ManagementObjectSearcher configSearcher = new ManagementObjectSearcher(configQuery))
						{
							foreach (ManagementObject config in configSearcher.Get())
							{
								settingGUID = config["SettingID"]?.ToString();
								netbiosOption = (uint)(config["TcpipNetbiosOptions"] ?? 0u); // WMI가 알고 있는 기본값
							}
						}

						// 2. [핵심 해결책] 레지스트리에서 실제 저장된 값을 직접 읽어와서 덮어쓰기!
						if (!string.IsNullOrEmpty(settingGUID))
						{
							string regPath = $@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces\Tcpip_{settingGUID}";
							using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath))
							{
								if (key != null)
								{
									object regValue = key.GetValue("NetbiosOptions");
									if (regValue != null)
									{
										// 레지스트리에 값이 존재하면, WMI 값을 무시하고 이 값을 사용합니다.
										netbiosOption = Convert.ToUInt32(regValue);
									}
								}
							}
						}

						adapterList.Add(new clNetbiosPolicy
						{
							Index = index,
							Description = friendlyName,
							NetbiosOptions = netbiosOption,
							SettingGUID = settingGUID
						});
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"어댑터 조회 오류: {ex.Message}");
			}

			return adapterList;
		}

		// 2. 특정 어댑터에 NetBIOS 설정 적용하기
		public bool ApplyNetbiosSetting(string settingID, uint optionValue)
		{
			if (string.IsNullOrEmpty(settingID) || !GuidPattern.IsMatch(settingID)) return false;

			try
			{
				// NetBIOS 설정이 저장되는 정확한 레지스트리 경로입니다.
				string regPath = $@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces\Tcpip_{settingID}";

				// true 파라미터를 주어 쓰기 권한으로 엽니다. (관리자 권한 필수)
				using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath, true))
				{
					if (key != null)
					{
						// NetbiosOptions 값을 강제로 덮어씁니다. (0, 1, 2)
						key.SetValue("NetbiosOptions", optionValue, RegistryValueKind.DWord);
						return true;
					}
				}
				return false;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"NetBIOS 적용 오류: {ex.Message}");
				return false;
			}
		}
		#endregion

	}
}