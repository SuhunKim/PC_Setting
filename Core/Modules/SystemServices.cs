using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace PC_Setting_AI
{
	/// <summary>로컬 계정 보안 (Administrator 이름 / Guest 사용 여부)</summary>
	public static class LocalAccountService
	{
		public const string Menu = "UserAccount";
		public const string Cat = "로컬 계정 보안";

		/// <summary>Guest 계정이 비활성 상태인지 (계정을 못 찾으면 null)</summary>
		public static bool? GuestDisabled()
		{
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Disabled FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%-501'"))
					foreach (ManagementObject u in s.Get()) return (bool)(u["Disabled"] ?? false);
			}
			catch { }
			return null;
		}

		public static string AdminName()
		{
			return NameBySidSuffix("-500");
		}
		public static string GuestName()
		{
			return NameBySidSuffix("-501");
		}

		private static string NameBySidSuffix(string suffix)
		{
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%" + suffix + "'"))
					foreach (ManagementObject u in s.Get()) return Convert.ToString(u["Name"]);
			}
			catch { }
			return null;
		}

		public static List<Check> GetChecks()
		{
			List<Check> list = new List<Check>();
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%-500'"))
					foreach (ManagementObject u in s.Get())
					{
						string name = Convert.ToString(u["Name"] ?? "");
						string up = name.ToUpperInvariant();
						bool secure = !up.Contains("ADMIN") && !up.Contains("ADM") && !up.Contains("ROOT");
						list.Add(new Check
						{
							Id = "acct.adminrename", Menu = Menu, Category = Cat, Name = "Administrator 계정 이름",
							Current = name, Standard = "ADM, ADMIN, root 미포함 (권장: APS)", Secure = secure, FixId = "admin.rename"
						});
					}

				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%-501'"))
					foreach (ManagementObject u in s.Get())
					{
						bool disabled = (bool)(u["Disabled"] ?? false);
						list.Add(new Check
						{
							Id = "acct.guest", Menu = Menu, Category = Cat, Name = "Guest 계정 상태",
							Current = disabled ? "사용 안 함" : "사용 중", Standard = "계정 사용 안 함", Secure = disabled, FixId = "guest.disable"
						});
					}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("LocalAccount: " + ex.Message); }
			return list;
		}
	}

	public class EventLogInfo
	{
		public string LogName = "Security";
		public string LogPath = "-";
		public string MaxSize = "-";
		public string ModeText = "";
		public bool Secure;
		public bool Loaded;
		public string Mode = "";
	}

	/// <summary>이벤트 로그 정책 (보안 로그 보관 방식)</summary>
	public static class EventLogService
	{
		public const string Menu = "EventLogPolicy";
		public const string Cat = "이벤트 로그 정책";
		public const string Standard = "로그 보관. 이벤트를 덮어쓰지 않음(A)";

		public static EventLogInfo Get()
		{
			EventLogInfo info = new EventLogInfo();
			try
			{
				using (EventLogConfiguration cfg = new EventLogConfiguration("Security"))
				{
					info.LogPath = Environment.ExpandEnvironmentVariables(cfg.LogFilePath);
					info.MaxSize = string.Format("{0:F2} MB", cfg.MaximumSizeInBytes / 1024.0 / 1024.0);
					info.Mode = cfg.LogMode.ToString();
					info.Secure = cfg.LogMode == EventLogMode.AutoBackup;
					switch (cfg.LogMode)
					{
						case EventLogMode.AutoBackup: info.ModeText = "로그 보관. 이벤트를 덮어쓰지 않음(A)"; break;
						case EventLogMode.Circular: info.ModeText = "필요한 경우 이벤트 덮어쓰기"; break;
						case EventLogMode.Retain: info.ModeText = "이벤트를 덮어쓰지 않음(수동으로 지우기)"; break;
						default: info.ModeText = "알 수 없는 설정"; break;
					}
					info.Loaded = true;
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("EventLog: " + ex.Message); }
			return info;
		}

		public static List<Check> GetChecks(EventLogInfo i)
		{
			List<Check> l = new List<Check>();
			if (i != null && i.Loaded)
				l.Add(new Check
				{
					Id = "evtlog.retention", Menu = Menu, Category = Cat, Name = "보안 로그 최대 크기 도달 시",
					Current = i.ModeText, Standard = Standard, Secure = i.Secure, FixId = "eventlog.retain"
				});
			return l;
		}
	}

	/// <summary>네트워크 보안 (관리 공유 / Null Session / NetBIOS over TCP/IP)</summary>
	public static class NetworkSecurityService
	{
		public const string Menu = "NetworkSecurity";
		public const string Cat = "네트워크 보안";
		private const string LsaPath = @"SYSTEM\CurrentControlSet\Control\LSA";

		public static List<string> AdminShares()
		{
			List<string> shares = new List<string>();
			try
			{
				// Type 2147483648 = 관리용 디스크 공유(ADMIN$, C$, D$ ...). IPC$ 와 사용자 공유는 제외된다.
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name FROM Win32_Share WHERE Type = 2147483648"))
					foreach (ManagementObject o in s.Get()) shares.Add(Convert.ToString(o["Name"]));
			}
			catch { }
			shares.Sort(StringComparer.OrdinalIgnoreCase);
			return shares;
		}

		public static int RestrictAnonymous()
		{
			using (RegistryKey key = Registry.LocalMachine.OpenSubKey(LsaPath))
			{
				object v = key != null ? key.GetValue("RestrictAnonymous", 0) : 0;
				return v is int ? (int)v : 0;
			}
		}

		public static List<Check> GetChecks()
		{
			List<Check> list = new List<Check>();
			try
			{
				List<string> shares = AdminShares();
				list.Add(new Check
				{
					Id = "net.shares", Menu = Menu, Category = Cat, Name = "디폴트 공유 폴더",
					Current = shares.Count > 0 ? string.Join(", ", shares) + " 공유 감지" : "관리 공유 없음 (IPC$ 제외)",
					Standard = "ADMIN$, C$, D$ 등 미 존재 (IPC$ 허용)", Secure = shares.Count == 0, FixId = "share.disable"
				});

				int ra = RestrictAnonymous();
				list.Add(new Check
				{
					Id = "net.nullsession", Menu = Menu, Category = Cat, Name = "Null Session 차단",
					Current = "설정값: " + ra, Standard = "RestrictAnonymous = 1", Secure = ra > 0, FixId = "nullsession.enable"
				});

				bool nbSecure = true;
				string nbText = "모든 어댑터 사용 안 함";
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True"))
					foreach (ManagementObject a in s.Get())
					{
						uint v = (uint)(a["TcpipNetbiosOptions"] ?? 0u);
						if (v != 2) { nbSecure = false; nbText = "활성화된 어댑터 존재"; break; }
					}
				list.Add(new Check
				{
					Id = "net.netbios", Menu = Menu, Category = Cat, Name = "NetBIOS over TCP/IP",
					Current = nbText, Standard = "모든 이더넷 사용 안 함", Secure = nbSecure, FixId = "netbios.disable"
				});
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("NetworkSecurity: " + ex.Message); }
			return list;
		}
	}

	public class NetbiosAdapter
	{
		public uint Index;
		public string Name;
		public uint Option;       // 0 기본값(DHCP), 1 사용, 2 사용 안 함
		public string SettingGuid;
		public string OptionText { get { return Option == 1 ? "사용" : (Option == 2 ? "사용 안 함" : "기본값(DHCP)"); } }
		public override string ToString() { return Name; }
	}

	/// <summary>어댑터별 NetBIOS over TCP/IP 설정 (레지스트리 NetBT\Parameters\Interfaces)</summary>
	public static class NetbiosService
	{
		public const string Menu = "NetBIOS";
		public const string Cat = "NetBIOS 설정";

		// SettingID({GUID}) 형식만 허용 (레지스트리 하위 키 이름으로 쓰이므로)
		private static readonly Regex GuidPattern =
			new Regex(@"^\{[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}$");

		public static List<NetbiosAdapter> GetAdapters()
		{
			List<NetbiosAdapter> list = new List<NetbiosAdapter>();
			try
			{
				using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter WHERE NetConnectionID IS NOT NULL"))
				{
					foreach (ManagementObject adapter in s.Get())
					{
						uint index = (uint)adapter["Index"];
						string name = Convert.ToString(adapter["NetConnectionID"]);
						string guid = "";
						uint opt = 0;

						using (ManagementObjectSearcher cs = new ManagementObjectSearcher(
							"SELECT TcpipNetbiosOptions, SettingID FROM Win32_NetworkAdapterConfiguration WHERE Index = " + index))
							foreach (ManagementObject c in cs.Get())
							{
								guid = Convert.ToString(c["SettingID"]);
								opt = (uint)(c["TcpipNetbiosOptions"] ?? 0u);
							}

						// WMI 값보다 레지스트리에 실제 저장된 값이 정확하다
						if (!string.IsNullOrEmpty(guid))
						{
							using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces\Tcpip_" + guid))
							{
								object rv = key != null ? key.GetValue("NetbiosOptions") : null;
								if (rv != null) opt = Convert.ToUInt32(rv);
							}
						}
						list.Add(new NetbiosAdapter { Index = index, Name = name, Option = opt, SettingGuid = guid });
					}
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Netbios.GetAdapters: " + ex.Message); }
			return list;
		}

		public static FixResult Apply(string settingId, uint option)
		{
			if (string.IsNullOrEmpty(settingId) || !GuidPattern.IsMatch(settingId)) return FixResult.Fail("어댑터 식별자가 올바르지 않습니다.");
			if (option > 2) return FixResult.Fail("잘못된 값입니다.");
			try
			{
				using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\NetBT\Parameters\Interfaces\Tcpip_" + settingId, true))
				{
					if (key == null) return FixResult.Fail("NetBT 설정 키를 찾을 수 없습니다. (관리자 권한 또는 어댑터 상태 확인)");
					key.SetValue("NetbiosOptions", option, RegistryValueKind.DWord);
					return FixResult.Success("적용되었습니다.");
				}
			}
			catch (Exception ex) { return FixResult.Fail(ex.Message); }
		}

		public static List<Check> GetChecks(List<NetbiosAdapter> adapters)
		{
			List<Check> list = new List<Check>();
			foreach (NetbiosAdapter a in adapters)
				list.Add(new Check
				{
					Id = "nb." + (string.IsNullOrEmpty(a.SettingGuid) ? a.Index.ToString() : a.SettingGuid),
					Menu = Menu, Category = Cat, Name = a.Name ?? a.Index.ToString(),
					Current = a.OptionText, Standard = "사용 안 함", Secure = a.Option == 2, FixId = "netbios.adapter:" + a.SettingGuid
				});
			return list;
		}
	}
}
