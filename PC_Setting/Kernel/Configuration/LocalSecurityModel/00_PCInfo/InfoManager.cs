using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;

namespace PC_Setting
{
	public class InfoManager
	{
		#region class member
		//private string m_sOSversionInfo;
		//private string m_sLastUpdate;
		//private string m_sMacAddress;
		//private bool m_bIsFDeskInstalled;
		//private bool m_bIsEPSInstalled;
		//private bool m_bIsV3Installed;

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
		//public string OSVersion
		//{
		//	get
		//	{
		//		return m_sOSversionInfo;
		//	}
		//	set
		//	{
		//		m_sOSversionInfo = value;
		//	}
		//}
		//public string LastUpdate
		//{
		//	get
		//	{
		//		return m_sLastUpdate;
		//	}
		//	set
		//	{
		//		m_sLastUpdate = value;
		//	}
		//}
		//public string MacAddress
		//{
		//	get
		//	{
		//		return m_sMacAddress;
		//	}
		//	set
		//	{
		//		m_sMacAddress = value;
		//	}
		//}

		//public bool IsFDeskInstalled
		//{
		//	get
		//	{
		//		return m_bIsFDeskInstalled;
		//	}
		//	set
		//	{
		//		m_bIsFDeskInstalled = value;
		//	}
		//}
		//public bool IsEPSInstalled
		//{
		//	get
		//	{
		//		return m_bIsEPSInstalled;
		//	}
		//	set
		//	{
		//		m_bIsEPSInstalled = value;
		//	}
		//}
		//public bool IsV3Installed
		//{
		//	get
		//	{
		//		return m_bIsV3Installed;
		//	}
		//	set
		//	{
		//		m_bIsV3Installed = value;
		//	}
		//}
		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public InfoManager()
		{

		}
		/// <summary>
		/// 
		/// </summary>
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

				//string os = Environment.OSVersion.ToString();
				//if (os is null)
				//{
				//	bSuccess = false;
				//}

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
		private bool isInstalled(string fileName)
		{
			var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");

			foreach (var sub in key.GetSubKeyNames())
			{
				var subkey = key.OpenSubKey(sub);
				var displayName = subkey.GetValue("DisplayName") as string;

				if (!string.IsNullOrEmpty(displayName) && displayName.Contains(fileName))
					return true;
			}

			return false;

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

				foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
				{
					// 이더넷이나 무선랜이면서, MAC 주소가 비어있지 않은 경우만
					if (nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
							nic.OperationalStatus == OperationalStatus.Up)
					{
						string mac = nic.GetPhysicalAddress().ToString();
						if (!string.IsNullOrEmpty(mac))
						{
							// 읽기 편하게 00-00-00-00-00-00 형식으로 변환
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
		/// <summary>
		/// 
		/// </summary>
		private WindowsUpdateInfo GetLastUpdateWindow()
		{
			WindowsUpdateChecker checker = new WindowsUpdateChecker();
			return checker.CheckUpdates();
		}

		#endregion

		#region class public
		public clPCInfo GetPCInfo()
		{
			clPCInfo pcinfo = new clPCInfo();


			string sVersion = GetWindowsVersion();

			List<string> listMac = new List<string>();
			listMac = GetMacAddress();
			 

			//Windows Update는 로딩시 제외
			//Update 갱신 버튼 클릭시에만 작동하도록 변경해야함
			//WindowsUpdateInfo info = GetLastUpdateWindow();
			
			//string sLastUpdate = ConvertUpdateInfoToText(info);







			bool bFdeskInstall = isInstalled("fDesk");
			bool bEPSInstall = isInstalled("EPS");
			bool bV3Install = isInstalled("V3");





			pcinfo.OSVersion = sVersion;
			pcinfo.MacAddress = listMac;
			//pcinfo.LastUpdate = sLastUpdate;

			pcinfo.IsFDeskInstalled = bFdeskInstall;
			pcinfo.IsEPSInstalled = bEPSInstall;
			pcinfo.IsV3Installed = bV3Install;

			return pcinfo;
		}
		/// <summary>
		/// 
		/// </summary>
		private string ConvertUpdateInfoToText(WindowsUpdateInfo info)
		{
			string statusText;

			if (!info.IsSuccess)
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

			string timeText = FormatLastCheckTime(DateTime.Now);

			return statusText + Environment.NewLine +
						 "마지막으로 확인한 날짜 : " + timeText;
		}
		private string FormatLastCheckTime(DateTime dt)
		{
			if (dt == DateTime.MinValue)
				return "확인 안 됨";

			if (dt.Date == DateTime.Now.Date)
				return "오늘, " + dt.ToString("tt h:mm");

			return dt.ToString("yyyy-MM-dd HH:mm");
		}

		private DateTime LoadLastCheckTime()
		{
			var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"SOFTWARE\MyApp");

			if (key == null)
				return DateTime.MinValue;

			object val = key.GetValue("LastUpdateCheckTime");

			if (val == null)
				return DateTime.MinValue;

			DateTime dt;
			if (DateTime.TryParse(val.ToString(), out dt))
				return dt;

			return DateTime.MinValue;
		}

		#endregion

		#region class event
		/// <summary>
		/// 
		/// </summary>
		private void OnInfodataChanged()
		{
		}
		#endregion
	}
}

