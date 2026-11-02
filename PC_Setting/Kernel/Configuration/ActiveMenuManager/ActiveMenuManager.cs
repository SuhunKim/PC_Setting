using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace PC_Setting
{
	public class MenuConfig
	{
		public string MenuId { get; set; }
		public bool UseScore { get; set; }
		public bool Enable { get; set; }
		public bool AllowRefresh { get; set; }
		public bool AllowEdit { get; set; }
		
		/// <summary>
		/// 하위 세부 옵션 (암호 정책 등 사용)
		/// </summary>
		public Dictionary<string, bool> Options { get; set; } = new Dictionary<string, bool>();

		/// <summary>
		/// 하위 옵션의 사용 여부. 키가 없으면 defaultValue를 반환한다.
		/// </summary>
		public bool IsOptionOn(string key, bool defaultValue)
		{
			bool value;
			return Options != null && Options.TryGetValue(key, out value) ? value : defaultValue;
		}
	}
	public class ActiveMenuManager
	{
		private static ActiveMenuManager _instance;
		public static ActiveMenuManager Instance => _instance ?? (_instance = new ActiveMenuManager());

		private readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config.xml");
		public Dictionary<string, MenuConfig> Menus { get; private set; }

		/// <summary>
		/// 장치 관리자 캡처 이미지 저장 폴더 (Config.xml의 Capture/@Dir 원본 값).
		/// 비어 있으면 바탕화면, 상대 경로면 실행 파일 기준.
		/// </summary>
		public string CaptureDir { get; set; } = "";

		private ActiveMenuManager()
		{
			Menus = new Dictionary<string, MenuConfig>();
			LoadConfig();
		}

		public void LoadConfig()
		{
			Menus.Clear();
			CaptureDir = "";
			if (!File.Exists(ConfigPath))
			{
				CreateDefaultConfig(); // 파일이 없으면 기본값 생성
				return;
			}

			try
			{
				XDocument doc = XDocument.Load(ConfigPath);
				CaptureDir = doc.Root?.Element("Capture")?.Attribute("Dir")?.Value ?? "";
				foreach (var element in doc.Descendants("Menu"))
				{
					var cfg = new MenuConfig
					{
						MenuId = element.Attribute("ID")?.Value ?? "",
						UseScore = bool.Parse(element.Attribute("Score")?.Value ?? "True"),
						Enable = bool.Parse(element.Attribute("Enable")?.Value ?? "True"),
						AllowRefresh = bool.Parse(element.Attribute("Refresh")?.Value ?? "True"),
						AllowEdit = bool.Parse(element.Attribute("Edit")?.Value ?? "True")
					};
					// 하위 Option 노드 파싱
					foreach (var opt in element.Elements("Option"))
					{
						string key = opt.Attribute("Key")?.Value;
						if (!string.IsNullOrEmpty(key))
							cfg.Options[key] = bool.Parse(opt.Attribute("Value")?.Value ?? "True");
					}
					Menus[cfg.MenuId] = cfg;

				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Config 로드 실패: {ex.Message}");
			}
		}

		public MenuConfig GetConfig(string menuId)
		{
			if (Menus.ContainsKey(menuId)) return Menus[menuId];
			return new MenuConfig { MenuId = menuId, UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true }; // 기본값
		}

		/// <summary>
		/// 캡처 저장 폴더의 실제 경로 (설정값이 비어 있으면 바탕화면)
		/// </summary>
		public string GetCaptureDirectory()
		{
			return ResolveDirectory(CaptureDir);
		}

		/// <summary>
		/// 빈 값은 바탕화면, 상대 경로는 실행 파일 기준으로 풀어 전체 경로를 반환한다.
		/// </summary>
		public static string ResolveDirectory(string dir)
		{
			string baseDir = AppDomain.CurrentDomain.BaseDirectory;
			if (string.IsNullOrWhiteSpace(dir))
			{
				// OneDrive 등으로 옮겨진 바탕화면도 실제 경로로 얻는다. 얻지 못하는 환경이면 실행 파일 옆 captures.
				string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
				return string.IsNullOrEmpty(desktop) ? Path.Combine(baseDir, "captures") : desktop;
			}
			dir = dir.Trim();
			return Path.GetFullPath(Path.IsPathRooted(dir) ? dir : Path.Combine(baseDir, dir));
		}

		public void SaveConfig()
		{
			XDocument doc = new XDocument(new XElement("PCSettingConfig"));
			foreach (var cfg in Menus.Values)
			{
				var menuNode = new XElement("Menu",
					new XAttribute("ID", cfg.MenuId),
					new XAttribute("Score", cfg.UseScore),
					new XAttribute("Enable", cfg.Enable),
					new XAttribute("Refresh", cfg.AllowRefresh),
					new XAttribute("Edit", cfg.AllowEdit));

				// 세부 옵션 XML 노드 추가
				foreach (var opt in cfg.Options)
				{
					menuNode.Add(new XElement("Option", new XAttribute("Key", opt.Key), new XAttribute("Value", opt.Value)));
				}
				doc.Root.Add(menuNode);
			}
			if (!string.IsNullOrWhiteSpace(CaptureDir))
				doc.Root.Add(new XElement("Capture", new XAttribute("Dir", CaptureDir)));
			doc.Save(ConfigPath);
		}

		//private void CreateDefaultConfig()
		//{
		//	// 초기 기본 세팅 (나중에 '설정' 화면에서 이 값을 바꿀 수 있습니다)
		//	Menus["Dashboard"] = new MenuConfig { MenuId = "Dashboard", UseScore = false, Enable = true, AllowRefresh = true, AllowEdit = false };
		//	Menus["Privilege"] = new MenuConfig { MenuId = "Privilege", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true };
		//	Menus["LocalAccount"] = new MenuConfig { MenuId = "LocalAccount", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = false }; // 예시: Edit 막음
		//	Menus["EventLog"] = new MenuConfig { MenuId = "EventLog", UseScore = true, Enable = false, AllowRefresh = false, AllowEdit = false }; // 예시: 메뉴 아예 비활성화

		//	SaveConfig();
		//}
		private void CreateDefaultConfig()
		{
			Menus.Clear();

			// 1. 대시보드
			Menus.Add("Dashboard", new MenuConfig { MenuId = "Dashboard", UseScore = false, Enable = true, AllowRefresh = true, AllowEdit = false });

			Menus.Add("Information", new MenuConfig { MenuId = "Information", UseScore = false, Enable = true, AllowRefresh = true, AllowEdit = false });

			var pwdCfg = new MenuConfig { MenuId = "PasswordPolicy", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true };
			pwdCfg.Options.Add("MinLen", true);
			pwdCfg.Options.Add("Complexity", true);
			pwdCfg.Options.Add("MaxAge", false);
			pwdCfg.Options.Add("MinAge", false);
			pwdCfg.Options.Add("History", false);
			Menus.Add("PasswordPolicy", pwdCfg);

			// 4. 계정 정책 > 로컬 계정
			Menus.Add("UserAccount", new MenuConfig { MenuId = "UserAccount", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });


			//// 5. 로컬 정책 > 감사 정책
			//Menus.Add("EventAudit", new MenuConfig { MenuId = "EventAudit", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });
			// 5. 로컬 정책 > 감사 정책
			var auditCfg = new MenuConfig { MenuId = "EventAudit", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true };
			// 감사 정책 9개 항목의 검사 활성화 기본값. 배포용 Config.xml과 동일하게 유지한다
			// (Config.xml 없이 exe만 배포해도 같은 기준으로 점검되도록).
			string[] auditKeys = { "AuditObjectAccess", "AuditAccountManage", "AuditAccountLogon", "AuditPrivilegeUse", "AuditDSAccess", "AuditLogonEvents", "AuditSystemEvents", "AuditPolicyChange", "AuditProcessTracking" };
			var auditDefaultOn = new HashSet<string> { "AuditAccountManage", "AuditAccountLogon", "AuditLogonEvents", "AuditSystemEvents", "AuditPolicyChange" };
			foreach (string key in auditKeys)
			{
				auditCfg.Options.Add(key, auditDefaultOn.Contains(key));
			}
			Menus.Add("EventAudit", auditCfg);




			// 6. 로컬 정책 > 사용자 권한 할당
			Menus.Add("PrivilegeRight", new MenuConfig { MenuId = "PrivilegeRight", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });

			// 7. 컴퓨터 관리 > 이벤트 로그 정책
			Menus.Add("EventLogPolicy", new MenuConfig { MenuId = "EventLogPolicy", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });

			// 8. 컴퓨터 관리 > 네트워크 보안
			Menus.Add("NetworkSecurity", new MenuConfig { MenuId = "NetworkSecurity", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });

			// 9. 컴퓨터 관리 > NetBIOS 설정
			Menus.Add("NetBIOS", new MenuConfig { MenuId = "NetBIOS", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true });

			// 10. 환경 설정
			Menus.Add("Setting", new MenuConfig { MenuId = "Setting", UseScore = false, Enable = true, AllowRefresh = false, AllowEdit = true });

			SaveConfig();
		}
	}

}
