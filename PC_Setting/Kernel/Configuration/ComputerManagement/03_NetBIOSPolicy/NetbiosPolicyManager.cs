
using System;
using System.Collections.Generic;
using System.Management; // 프로젝트 참조 추가 필수

namespace PC_Setting
{
	public class NetbiosPolicyManager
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

		// 1. IP가 활성화된 모든 어댑터 목록 읽어오기
		public List<clNetbiosPolicy> GetAdapters()
		{
			List<clNetbiosPolicy> adapterList = new List<clNetbiosPolicy>();

			try
			{
				// NetConnectionID가 있는 어댑터만 찾습니다. (이 조건이 가상/시스템 어댑터를 걸러줍니다)
				string query = "SELECT * FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL";
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
				{
					foreach (ManagementObject adapter in searcher.Get())
					{
						uint index = (uint)adapter["Index"];
						string friendlyName = adapter["NetConnectionID"].ToString();

						uint netbiosOption = 0;

						// 찾은 어댑터의 Index를 가지고 NetBIOS 설정값을 조회합니다.
						string configQuery = $"SELECT TcpipNetbiosOptions FROM Win32_NetworkAdapterConfiguration WHERE Index = {index}";
						using (ManagementObjectSearcher configSearcher = new ManagementObjectSearcher(configQuery))
						{
							foreach (ManagementObject config in configSearcher.Get())
							{
								// 값이 없으면 0(기본값) 처리
								netbiosOption = (uint)(config["TcpipNetbiosOptions"] ?? 0u);
							}
						}

						adapterList.Add(new clNetbiosPolicy
						{
							Index = index,
							Description = friendlyName, // "이더넷", "Wi-Fi" 등이 들어갑니다.
							NetbiosOptions = netbiosOption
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
		public bool ApplyNetbiosSetting(uint adapterIndex, uint optionValue)
		{
			try
			{
				// 특정 Index를 가진 어댑터를 찾습니다.
				string query = $"SELECT * FROM Win32_NetworkAdapterConfiguration WHERE Index = {adapterIndex}";
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
				{
					foreach (ManagementObject obj in searcher.Get())
					{
						// SetTcpipNetbios 메서드를 호출하기 위한 파라미터 세팅
						ManagementBaseObject inParams = obj.GetMethodParameters("SetTcpipNetbios");
						inParams["TcpipNetbiosOptions"] = optionValue;

						// 실제 적용 실행 (관리자 권한 필요)
						ManagementBaseObject outParams = obj.InvokeMethod("SetTcpipNetbios", inParams, null);

						// 반환값 0은 성공, 1은 재부팅 후 성공을 의미합니다.
						uint retVal = (uint)(outParams["ReturnValue"]);
						return (retVal == 0 || retVal == 1);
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