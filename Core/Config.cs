using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.Linq;

namespace PC_Setting_AI
{
	public class MenuConfig
	{
		public string MenuId { get; set; }
		public bool UseScore { get; set; }
		public bool Enable { get; set; }
		public bool AllowRefresh { get; set; }
		public bool AllowEdit { get; set; }

		/// <summary>하위 세부 옵션 (암호 정책/감사 정책의 항목별 점검 사용 여부)</summary>
		public Dictionary<string, bool> Options { get; set; } = new Dictionary<string, bool>();

		public bool IsOptionOn(string key, bool defaultValue)
		{
			bool v;
			return Options != null && Options.TryGetValue(key, out v) ? v : defaultValue;
		}
	}

	/// <summary>
	/// Config.xml (원본 PC_Setting 과 같은 형식) 로드/저장.
	/// 파일이 없으면 내장된 기본 Config.xml 로 만든다.
	/// </summary>
	public class ConfigManager
	{
		private static ConfigManager _instance;
		public static ConfigManager Instance { get { return _instance ?? (_instance = new ConfigManager()); } }

		private readonly object m_lock = new object();
		public Dictionary<string, MenuConfig> Menus { get; private set; }

		/// <summary>장치 관리자/PC 정보 캡처 저장 폴더(원본 값). 비어 있으면 바탕화면</summary>
		public string CaptureDir { get; set; }

		/// <summary>마지막 로드에서 문제가 있었다면 사용자에게 보여줄 안내(없으면 null)</summary>
		public string LoadWarning { get; private set; }

		private ConfigManager()
		{
			Menus = new Dictionary<string, MenuConfig>();
			CaptureDir = "";
			LoadConfig();
		}

		public void LoadConfig()
		{
			lock (m_lock)
			{
				Menus.Clear();
				CaptureDir = "";
				LoadWarning = null;
				XDocument doc = null;
				bool exists = File.Exists(AppPaths.ConfigPath);

				if (exists)
				{
					try { doc = XDocument.Load(AppPaths.ConfigPath); }
					catch (Exception ex)
					{
						// 손으로 고친 설정에 오타가 있을 수 있다: 기본값으로 덮어쓰지 않고 원본을 .bak 로 보존한다.
						string bak = AppPaths.ConfigPath + ".bak";
						try { File.Copy(AppPaths.ConfigPath, bak, true); } catch { bak = null; }
						LoadWarning = "Config.xml 을 읽지 못해 기본 설정으로 실행합니다. (" + ex.Message + ")" +
							(bak != null ? "\n원본은 '" + Path.GetFileName(bak) + "' 로 보관했습니다." : "");
						System.Diagnostics.Debug.WriteLine("Config 로드 실패: " + ex.Message);
					}
				}

				if (doc == null)
				{
					doc = LoadEmbeddedDefault();
					Parse(doc);
					// 파일이 아예 없을 때만 기본 파일을 만든다 (손상된 파일은 사용자가 설정을 저장할 때까지 그대로 둔다)
					if (!exists) { try { SaveConfig(); } catch { } }
					return;
				}
				Parse(doc);
			}
		}

		private static XDocument LoadEmbeddedDefault()
		{
			using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("default/Config.xml"))
			{
				return XDocument.Load(s);
			}
		}

		private void Parse(XDocument doc)
		{
			CaptureDir = (string)doc.Root?.Element("Capture")?.Attribute("Dir") ?? "";
			foreach (XElement e in doc.Descendants("Menu"))
			{
				MenuConfig cfg = new MenuConfig
				{
					MenuId = (string)e.Attribute("ID") ?? "",
					UseScore = ParseBool((string)e.Attribute("Score"), true),
					Enable = ParseBool((string)e.Attribute("Enable"), true),
					AllowRefresh = ParseBool((string)e.Attribute("Refresh"), true),
					AllowEdit = ParseBool((string)e.Attribute("Edit"), true)
				};
				foreach (XElement opt in e.Elements("Option"))
				{
					string key = (string)opt.Attribute("Key");
					if (!string.IsNullOrEmpty(key)) cfg.Options[key] = ParseBool((string)opt.Attribute("Value"), true);
				}
				if (cfg.MenuId.Length > 0) Menus[cfg.MenuId] = cfg;
			}
		}

		private static bool ParseBool(string s, bool def)
		{
			bool b;
			return bool.TryParse(s, out b) ? b : def;
		}

		public MenuConfig GetConfig(string menuId)
		{
			lock (m_lock)
			{
				MenuConfig c;
				if (menuId != null && Menus.TryGetValue(menuId, out c)) return c;
			}
			return new MenuConfig { MenuId = menuId, UseScore = true, Enable = true, AllowRefresh = true, AllowEdit = true };
		}

		public void SaveConfig()
		{
			lock (m_lock)
			{
				XDocument doc = new XDocument(new XElement("PCSettingConfig"));
				foreach (MenuConfig cfg in Menus.Values)
				{
					XElement node = new XElement("Menu",
						new XAttribute("ID", cfg.MenuId),
						new XAttribute("Score", cfg.UseScore.ToString().ToLowerInvariant()),
						new XAttribute("Enable", cfg.Enable.ToString().ToLowerInvariant()),
						new XAttribute("Refresh", cfg.AllowRefresh.ToString().ToLowerInvariant()),
						new XAttribute("Edit", cfg.AllowEdit.ToString().ToLowerInvariant()));
					foreach (KeyValuePair<string, bool> opt in cfg.Options)
						node.Add(new XElement("Option", new XAttribute("Key", opt.Key), new XAttribute("Value", opt.Value.ToString().ToLowerInvariant())));
					doc.Root.Add(node);
				}
				if (!string.IsNullOrWhiteSpace(CaptureDir))
					doc.Root.Add(new XElement("Capture", new XAttribute("Dir", CaptureDir)));
				doc.Save(AppPaths.ConfigPath);
			}
		}

		/// <summary>캡처 저장 폴더의 실제 경로 (비어 있으면 바탕화면)</summary>
		public string GetCaptureDirectory()
		{
			return ResolveDirectory(CaptureDir);
		}

		public static string ResolveDirectory(string dir)
		{
			string baseDir = AppPaths.BaseDir;
			if (string.IsNullOrWhiteSpace(dir))
			{
				string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
				return string.IsNullOrEmpty(desktop) ? Path.Combine(baseDir, "captures") : desktop;
			}
			dir = dir.Trim();
			return Path.GetFullPath(Path.IsPathRooted(dir) ? dir : Path.Combine(baseDir, dir));
		}
	}

	/// <summary>화면 환경(테마 등) — Config.xml 형식을 건드리지 않도록 별도 JSON 에 저장</summary>
	public class UserPrefs
	{
		public string Theme = "dark";

		private static string PathFile { get { return Path.Combine(AppPaths.DataDir, "prefs.json"); } }

		public static UserPrefs Load()
		{
			try { if (File.Exists(PathFile)) return Json.Deserialize<UserPrefs>(File.ReadAllText(PathFile)); } catch { }
			return new UserPrefs();
		}

		public void Save()
		{
			try { File.WriteAllText(PathFile, Json.Serialize(this)); } catch { }
		}
	}
}
