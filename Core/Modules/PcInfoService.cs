using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using Microsoft.Win32;

namespace PC_Setting_AI
{
	public class UpdateInfo
	{
		public bool IsSuccess;
		public bool IsUpToDate;
		public int UpdateCount;
		public string Message;
	}

	public class PcInfo
	{
		public string OSVersion = "";
		public string ComputerName = Environment.MachineName;
		public string UserName = Environment.UserName;
		public List<string> MacAddresses = new List<string>();

		public bool FDeskInstalled;
		public string FDeskVersion = "";
		public List<string> EpsPrograms = new List<string>();
		public List<string> V3Programs = new List<string>();
		public bool EpsInstalled { get { return EpsPrograms.Count > 0; } }
		public bool V3Installed { get { return V3Programs.Count > 0; } }

		public DateTime LastSearchSuccess = DateTime.MinValue;
		public bool? IncludeMicrosoftProducts;
		public UpdateInfo Update;

		// 하드웨어 요약 (추가 기능)
		public string Cpu = "";
		public string Memory = "";
		public string Disks = "";
		public string IpAddresses = "";
		public string Boot = "";
		public string DomainOrWorkgroup = "";
	}

	public static class PcInfoService
	{
		private static readonly string[] UninstallPaths =
		{
			@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
			@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
		};

		/// <summary>설치 프로그램 목록(DisplayName, DisplayVersion). 64/32비트 뷰를 모두 본다.</summary>
		private static List<KeyValuePair<string, string>> InstalledPrograms()
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			foreach (string path in UninstallPaths)
			{
				using (RegistryKey key = Registry.LocalMachine.OpenSubKey(path))
				{
					if (key == null) continue;
					foreach (string sub in key.GetSubKeyNames())
						using (RegistryKey sk = key.OpenSubKey(sub))
						{
							string name = sk != null ? sk.GetValue("DisplayName") as string : null;
							if (string.IsNullOrEmpty(name)) continue;
							string ver = sk.GetValue("DisplayVersion") as string ?? "Unknown";
							list.Add(new KeyValuePair<string, string>(name, ver));
						}
				}
			}
			return list;
		}

		public static PcInfo Get()
		{
			PcInfo info = new PcInfo();
			try { info.OSVersion = GetWindowsVersion(); } catch { info.OSVersion = "Unknown"; }
			info.MacAddresses = GetMacAddress();

			try
			{
				List<KeyValuePair<string, string>> progs = InstalledPrograms();
				// 판정은 DisplayName.Contains(키워드) — 원본과 동일(대소문자 구분)
				List<string> fdesk = progs.Where(p => p.Key.Contains("fDesk")).Select(p => p.Key).Distinct().ToList();
				info.FDeskInstalled = fdesk.Count > 0;
				if (info.FDeskInstalled) info.FDeskVersion = progs.First(p => p.Key.Contains("fDesk")).Value;
				info.EpsPrograms = progs.Where(p => p.Key.Contains("EPS")).Select(p => p.Key).Distinct().ToList();
				info.V3Programs = progs.Where(p => p.Key.Contains("V3")).Select(p => p.Key).Distinct().ToList();
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Programs: " + ex.Message); }

			LoadWindowsUpdateSettings(info);
			LoadHardware(info);
			return info;
		}

		private static string GetWindowsVersion()
		{
			using (RegistryKey key = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64)
				.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
			{
				if (key == null) return "Unknown";
				string product = key.GetValue("ProductName") as string;
				string buildStr = key.GetValue("CurrentBuildNumber") as string;
				string display = key.GetValue("DisplayVersion") as string;
				int build;
				int.TryParse(buildStr, out build);
				// Windows 11 도 ProductName 이 "Windows 10 ..." 으로 남는 경우가 있다
				if (!string.IsNullOrEmpty(product) && product.Contains("Windows 10") && build >= 22000)
					product = product.Replace("Windows 10", "Windows 11");
				return string.Format("{0} {1}", product, display).Trim();
			}
		}

		private static List<string> GetMacAddress()
		{
			List<string> macs = new List<string>();
			try
			{
				// 물리 어댑터만 조회해 Hyper-V/VirtualBox/Wi-Fi Direct 등 가상 어댑터를 제외한다
				using (ManagementObjectSearcher s = new ManagementObjectSearcher(
					"SELECT MACAddress FROM Win32_NetworkAdapter WHERE PhysicalAdapter = True AND MACAddress IS NOT NULL"))
					foreach (ManagementObject a in s.Get())
					{
						string mac = Convert.ToString(a["MACAddress"]).Replace(':', '-').ToUpperInvariant();
						if (!string.IsNullOrEmpty(mac) && !macs.Contains(mac)) macs.Add(mac);
					}
				return macs;
			}
			catch { macs.Clear(); }

			try
			{
				foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
					string mac = nic.GetPhysicalAddress().ToString();
					if (mac.Length == 12) macs.Add(string.Join("-", Enumerable.Range(0, 6).Select(i => mac.Substring(i * 2, 2))));
				}
			}
			catch { }
			return macs;
		}

		private static string FormatBytes(double bytes)
		{
			string[] u = { "B", "KB", "MB", "GB", "TB" };
			int i = 0;
			while (bytes >= 1024 && i < u.Length - 1) { bytes /= 1024; i++; }
			return string.Format("{0:0.#} {1}", bytes, u[i]);
		}

		private static void LoadHardware(PcInfo info)
		{
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor"))
					info.Cpu = string.Join(" / ", s.Get().Cast<ManagementObject>().Select(o => (Convert.ToString(o["Name"]) ?? "").Trim()).Distinct());
			}
			catch { }
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT TotalPhysicalMemory, Domain, PartOfDomain FROM Win32_ComputerSystem"))
					foreach (ManagementObject o in s.Get())
					{
						info.Memory = FormatBytes(Convert.ToDouble(o["TotalPhysicalMemory"]));
						bool pod = (bool)(o["PartOfDomain"] ?? false);
						info.DomainOrWorkgroup = (pod ? "도메인: " : "작업 그룹: ") + Convert.ToString(o["Domain"]);
					}
			}
			catch { }
			try
			{
				List<string> disks = new List<string>();
				foreach (System.IO.DriveInfo d in System.IO.DriveInfo.GetDrives())
					if (d.DriveType == System.IO.DriveType.Fixed && d.IsReady)
						disks.Add(string.Format("{0} {1} 중 {2} 사용 가능", d.Name.TrimEnd('\\'), FormatBytes(d.TotalSize), FormatBytes(d.AvailableFreeSpace)));
				info.Disks = string.Join(Environment.NewLine, disks);
			}
			catch { }
			try
			{
				List<string> ips = new List<string>();
				foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
				{
					if (nic.OperationalStatus != OperationalStatus.Up || nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
					foreach (UnicastIPAddressInformation ua in nic.GetIPProperties().UnicastAddresses)
						if (ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
							ips.Add(ua.Address + " (" + nic.Name + ")");
				}
				info.IpAddresses = string.Join(Environment.NewLine, ips);
			}
			catch { }
			try
			{
				TimeSpan up = TimeSpan.FromMilliseconds(Environment.TickCount & int.MaxValue);
				info.Boot = string.Format("{0}일 {1}시간 가동", (int)up.TotalDays, up.Hours);
			}
			catch { }
		}

		/// <summary>Windows Update 의 마지막 검색 성공 시각과 "다른 Microsoft 제품 업데이트 받기" 상태</summary>
		public static void LoadWindowsUpdateSettings(PcInfo info)
		{
			info.LastSearchSuccess = DateTime.MinValue;
			info.IncludeMicrosoftProducts = null;

			try
			{
				Type t = Type.GetTypeFromProgID("Microsoft.Update.AutoUpdate");
				if (t != null)
				{
					dynamic au = Activator.CreateInstance(t);
					object last = au.Results.LastSearchSuccessDate;
					// WUA 가 돌려주는 시각은 Kind 가 Unspecified 인 UTC 값
					if (last is DateTime)
						info.LastSearchSuccess = DateTime.SpecifyKind((DateTime)last, DateTimeKind.Utc).ToLocalTime();
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("LastSearchSuccessDate: " + ex.Message); }

			try
			{
				const string MicrosoftUpdateServiceId = "7971f918-a847-4430-9279-4a52d1efe18d";
				Type t = Type.GetTypeFromProgID("Microsoft.Update.ServiceManager");
				if (t != null)
				{
					dynamic sm = Activator.CreateInstance(t);
					bool included = false;
					foreach (dynamic svc in sm.Services)
						if (string.Equals((string)svc.ServiceID, MicrosoftUpdateServiceId, StringComparison.OrdinalIgnoreCase))
						{
							included = (bool)svc.IsRegisteredWithAU;
							break;
						}
					info.IncludeMicrosoftProducts = included;
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("MicrosoftUpdateService: " + ex.Message); }
		}

		/// <summary>Windows Update 검색 (시간이 걸리므로 백그라운드에서 호출)</summary>
		public static UpdateInfo CheckUpdates()
		{
			UpdateInfo r = new UpdateInfo();
			try
			{
				Type t = Type.GetTypeFromProgID("Microsoft.Update.Session");
				if (t == null) { r.Message = "Windows Update API 접근 실패"; return r; }
				dynamic session = Activator.CreateInstance(t);
				dynamic searcher = session.CreateUpdateSearcher();
				dynamic result = searcher.Search("IsInstalled=0");
				int count = result.Updates.Count;
				r.UpdateCount = count;
				r.IsUpToDate = count == 0;
				r.IsSuccess = true;
			}
			catch (Exception ex)
			{
				r.Message = ex.Message;
				r.UpdateCount = -1;
			}
			return r;
		}

		public static string FormatLastCheck(DateTime dt)
		{
			if (dt == DateTime.MinValue) return "확인 안 됨";
			if (dt.Date == DateTime.Now.Date) return "오늘, " + dt.ToString("tt h:mm");
			return dt.ToString("yyyy-MM-dd HH:mm");
		}

		public static string UpdateStatusText(UpdateInfo u)
		{
			if (u == null) return "업데이트 확인 필요";
			if (!u.IsSuccess) return "확인 실패" + (string.IsNullOrEmpty(u.Message) ? "" : " (" + u.Message + ")");
			if (u.IsUpToDate) return "현재 최신 상태입니다";
			return u.UpdateCount + "개의 업데이트 필요";
		}
	}
}
