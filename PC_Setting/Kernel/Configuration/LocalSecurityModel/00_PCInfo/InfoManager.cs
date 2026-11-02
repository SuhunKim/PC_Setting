using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;

namespace PC_Setting
{
	public class InfoManager
	{
		#region class member
		/// <summary>
		/// 
		/// </summary>
		private clPCInfo m_pcinfo;

		/// <summary>
		/// 
		/// </summary>
		public delegate void InfoEventHandler();
		/// <summary>
		/// 
		/// </summary>
		public event InfoEventHandler InfoDataChanged;
		#endregion

		#region class properties
		/// <summary>
		/// Only Get PC Info Property
		/// </summary>
		public clPCInfo PCInfo
		{
			get { return m_pcinfo; }
		}
		public string LastUpdateToString
		{
			get
			{
				return ConvertUpdateInfoToText(m_pcinfo.Updateinfo);
			}
		}

		/// <summary>
		/// Windows Update 카드의 고급 옵션 표시 문구
		/// </summary>
		public string UpdateAdvancedOptionToString
		{
			get
			{
				string state = m_pcinfo.IncludeMicrosoftProducts.HasValue
						? (m_pcinfo.IncludeMicrosoftProducts.Value ? "포함" : "미포함")
						: "확인 불가";

				return "고급옵션" + Environment.NewLine +
							 "- Microsoft 제품에 대한 업데이트 " + state;
			}
		}

		#endregion

		#region class initialize
		/// <summary>
		///
		/// </summary>
		public InfoManager()
		{
			m_pcinfo = new clPCInfo();
		}
		/// <summary>
		/// 
		/// </summary>
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

				this.InfoDataChanged += OnInfodataChanged;

				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}


		#endregion

		#region class private
		/// <summary>
		/// 
		/// </summary>
		private List<string> FindInstalledPrograms(string fileName)
		{
			List<string> found = new List<string>();

			// 64비트 프로세스는 기본 뷰에서 32비트 프로그램이 보이지 않으므로 WOW6432Node 경로도 함께 확인한다
			string[] registryPaths = {
				@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
				@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
			};

			foreach (var path in registryPaths)
			{
				using (var key = Registry.LocalMachine.OpenSubKey(path))
				{
					if (key == null) continue;

					foreach (var sub in key.GetSubKeyNames())
					{
						using (var subkey = key.OpenSubKey(sub))
						{
							var displayName = subkey?.GetValue("DisplayName") as string;

							if (!string.IsNullOrEmpty(displayName) && displayName.Contains(fileName)
									&& !found.Contains(displayName))
								found.Add(displayName);
						}
					}
				}
			}

			return found;
		}
		/// <summary>
		/// 
		/// </summary>
		private string GetVersion(string fileName)
		{
			string[] registryPaths = {
				@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
				@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
		};

			foreach (var path in registryPaths)
			{
				using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(path))
				{
					if (key == null) continue;

					foreach (var sub in key.GetSubKeyNames())
					{
						using (var subkey = key.OpenSubKey(sub))
						{
							var displayName = subkey.GetValue("DisplayName") as string;

							if (!string.IsNullOrEmpty(displayName) && displayName.Contains(fileName))
							{
								// DisplayVersion 값을 읽어서 반환합니다.
								return subkey.GetValue("DisplayVersion") as string ?? "Unknown";
							}
						}
					}
				}
			}
			return null; // 설치되지 않음
		}
		/// <summary>
		/// 
		/// </summary>
		private string GetWindowsVersion()
		{
			try
			{
				RegistryKey key = RegistryKey.OpenBaseKey(
							 RegistryHive.LocalMachine,
							 RegistryView.Registry64)
							 .OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");

				if (key == null)
					return "Unknown";

				string product = key.GetValue("ProductName") as string;
				string buildStr = key.GetValue("CurrentBuildNumber") as string;
				string display = key.GetValue("DisplayVersion") as string;

				int build = 0;
				int.TryParse(buildStr, out build);

				if (!string.IsNullOrEmpty(product) && product.Contains("Windows 10") && build >= 22000)
				{
					product = product.Replace("Windows 10", "Windows 11");
				}

				return string.Format("{0} {1}", product, display);
			}
			catch (Exception)
			{

				throw;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private List<string> GetMacAddress()
		{
			try
			{
				List<string> macList = new List<string>();

				// 물리 어댑터(PhysicalAdapter=True)만 조회해 Hyper-V/VirtualBox/Wi-Fi Direct/WAN Miniport 등 가상 어댑터를 제외한다
				try
				{
					using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
							"SELECT MACAddress FROM Win32_NetworkAdapter WHERE PhysicalAdapter = True AND MACAddress IS NOT NULL"))
					{
						foreach (ManagementObject adapter in searcher.Get())
						{
							string wmiMac = Convert.ToString(adapter["MACAddress"]).Replace(':', '-').ToUpperInvariant();
							if (!string.IsNullOrEmpty(wmiMac) && !macList.Contains(wmiMac))
								macList.Add(wmiMac);
						}
					}

					return macList;
				}
				catch (Exception)
				{
					// WMI 조회에 실패하면 아래 NetworkInterface 방식(가상 어댑터 포함)으로 대체한다
					macList.Clear();
				}

				foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
				{
					// 이더넷이나 무선랜이면서, MAC 주소가 비어있지 않은 경우만
					if (nic.NetworkInterfaceType != NetworkInterfaceType.Loopback
							/*&&	nic.OperationalStatus == OperationalStatus.Up*/)
					{
						string mac = nic.GetPhysicalAddress().ToString();
						if (!string.IsNullOrEmpty(mac))
						{
							// 00-00-00-00-00-00 형식으로 변환
							string formattedMac = string.Join("-", System.Linq.Enumerable.Range(0, 6)
									.Select(i => mac.Substring(i * 2, 2)));
							macList.Add(formattedMac);
						}
					}
				}

				return macList;
			}
			catch (Exception)
			{
				return null;
			}
		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public clPCInfo GetPCInfo()
		{
			m_pcinfo.OSVersion = GetWindowsVersion();
			m_pcinfo.MacAddress = GetMacAddress();

			// 판정은 DisplayName.Contains(키워드) 그대로 두고, 일치한 프로그램 이름을 함께 보관해 화면에 표시한다
			m_pcinfo.IsFDeskInstalled = FindInstalledPrograms("fDesk").Count > 0;

			m_pcinfo.EPSPrograms = FindInstalledPrograms("EPS");
			m_pcinfo.IsEPSInstalled = m_pcinfo.EPSPrograms.Count > 0;

			m_pcinfo.V3Programs = FindInstalledPrograms("V3");
			m_pcinfo.IsV3Installed = m_pcinfo.V3Programs.Count > 0;

			if (m_pcinfo.IsFDeskInstalled)
			{
				m_pcinfo.FDeskVersion = GetVersion("fDesk");
			}

			LoadWindowsUpdateSettings();

			return m_pcinfo;
		}
		/// <summary>
		/// 
		/// </summary>
		public clWindowsUpdateInfo GetLastUpdate()
		{
			try
			{
				WindowsUpdateChecker checker = new WindowsUpdateChecker();
				m_pcinfo.Updateinfo = checker.CheckUpdates();

				// 검색이 끝나면 OS의 마지막 검색 성공 시각이 갱신되므로 다시 읽는다
				LoadWindowsUpdateSettings();

				return m_pcinfo.Updateinfo;
			}
			catch (Exception)
			{

				throw;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private string ConvertUpdateInfoToText(clWindowsUpdateInfo info)
		{
			string statusText;

			if (info == null)
			{
				statusText = "업데이트 확인 필요";
			}
			else if (!info.IsSuccess)
			{
				statusText = "확인 실패";
			}
			else if (info.IsUpToDate)
			{
				statusText = "현재 최신 상태입니다";
			}
			else
			{
				statusText = info.UpdateCount + "개의 업데이트 필요";
			}

			// 이 PC(Windows Update)가 실제로 마지막 검색에 성공한 시각을 표시한다
			string timeText = FormatLastCheckTime(m_pcinfo.LastSearchSuccessTime);

			return statusText + Environment.NewLine +
						 "마지막으로 확인한 날짜 : " + timeText;
		}

		/// <summary>
		/// Windows Update의 마지막 검색 성공 시각과 고급 옵션
		/// "Windows 업데이트 시 다른 Microsoft 제품 업데이트 받기" 상태를 조회한다.
		/// </summary>
		private void LoadWindowsUpdateSettings()
		{
			m_pcinfo.LastSearchSuccessTime = DateTime.MinValue;
			m_pcinfo.IncludeMicrosoftProducts = null;

			try
			{
				Type autoUpdateType = Type.GetTypeFromProgID("Microsoft.Update.AutoUpdate");
				if (autoUpdateType != null)
				{
					dynamic autoUpdate = Activator.CreateInstance(autoUpdateType);
					object lastSearch = autoUpdate.Results.LastSearchSuccessDate;

					// 검색 이력이 없으면 값이 비어 있거나 DateTime이 아닌 값(VT_EMPTY)으로 온다
					// WUA가 돌려주는 시각은 Kind가 Unspecified인 UTC 값이다 (이벤트 로그와 9시간 차이로 확인)
					if (lastSearch is DateTime)
						m_pcinfo.LastSearchSuccessTime = DateTime.SpecifyKind((DateTime)lastSearch, DateTimeKind.Utc).ToLocalTime();
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("LastSearchSuccessDate Error : " + ex.Message);
			}

			try
			{
				// Microsoft Update 서비스가 자동 업데이트(AU)에 등록되어 있으면 "Microsoft 제품 업데이트 포함"이 켜진 상태다
				const string MicrosoftUpdateServiceId = "7971f918-a847-4430-9279-4a52d1efe18d";

				Type serviceManagerType = Type.GetTypeFromProgID("Microsoft.Update.ServiceManager");
				if (serviceManagerType != null)
				{
					dynamic serviceManager = Activator.CreateInstance(serviceManagerType);
					bool included = false;

					foreach (dynamic service in serviceManager.Services)
					{
						if (string.Equals((string)service.ServiceID, MicrosoftUpdateServiceId, StringComparison.OrdinalIgnoreCase))
						{
							included = (bool)service.IsRegisteredWithAU;
							break;
						}
					}

					m_pcinfo.IncludeMicrosoftProducts = included;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("MicrosoftUpdateService Error : " + ex.Message);
			}
		}
		private string FormatLastCheckTime(DateTime dt)
		{
			if (dt == DateTime.MinValue)
				return "확인 안 됨";

			if (dt.Date == DateTime.Now.Date)
				return "오늘, " + dt.ToString("tt h:mm");

			return dt.ToString("yyyy-MM-dd HH:mm");
		}
		//private DateTime LoadLastCheckTime()
		//{
		//	var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"SOFTWARE\MyApp");

		//	if (key == null)
		//		return DateTime.MinValue;

		//	object val = key.GetValue("LastUpdateCheckTime");

		//	if (val == null)
		//		return DateTime.MinValue;

		//	DateTime dt;
		//	if (DateTime.TryParse(val.ToString(), out dt))
		//		return dt;

		//	return DateTime.MinValue;
		//}

		#endregion

		#region class event
		/// <summary>
		/// 
		/// </summary>
		private void OnInfodataChanged()
		{
			GetLastUpdate();
		}
		#endregion
	}
}

