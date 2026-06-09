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
	}
	public class ActiveMenuManager
	{
		private static ActiveMenuManager _instance;
		public static ActiveMenuManager Instance => _instance ?? (_instance = new ActiveMenuManager());

		private readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config.xml");
		public Dictionary<string, MenuConfig> Menus { get; private set; }

		private ActiveMenuManager()
		{
			Menus = new Dictionary<string, MenuConfig>();
			LoadConfig();
		}

		public void LoadConfig()
		{
			Menus.Clear();
			if (!File.Exists(ConfigPath))
			{
				CreateDefaultConfig(); // 파일이 없으면 기본값 생성
			}

			try
			{
				XDocument doc = XDocument.Load(ConfigPath);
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

		public void SaveConfig()
		{
			XDocument doc = new XDocument(new XElement("PCSettingConfig"));
			foreach (var cfg in Menus.Values)
			{
				doc.Root.Add(new XElement("Menu",
						new XAttribute("ID", cfg.MenuId),
						new XAttribute("Score", cfg.UseScore),
						new XAttribute("Enable", cfg.Enable),
						new XAttribute("Refresh", cfg.AllowRefresh),
						new XAttribute("Edit", cfg.AllowEdit)));
			}
			doc.Save(ConfigPath);
		}

		private void CreateDefaultConfig()
		{
			// 초기 기본 세팅 (나중에 '설정' 화면에서 이 값을 바꿀 수 있습니다)
			Menus["Dashboard"] = new MenuConfig { MenuId = "Dashboard", UseScore = false, Enable = true, AllowRefresh = true, AllowEdit = false };
			Menus["Privilege"] = new MenuConfig { MenuId = "Privilege", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true };
			Menus["LocalAccount"] = new MenuConfig { MenuId = "LocalAccount", UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = false }; // 예시: Edit 막음
			Menus["EventLog"] = new MenuConfig { MenuId = "EventLog", UseScore = true, Enable = false, AllowRefresh = false, AllowEdit = false }; // 예시: 메뉴 아예 비활성화

			SaveConfig();
		}
	}

}
