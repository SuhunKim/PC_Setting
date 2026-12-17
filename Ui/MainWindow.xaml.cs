using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace PC_Setting_AI
{
	public partial class MainWindow : Window
	{
		private class NavItem
		{
			public string Id, Title, Icon;
			public Func<PageBase> Factory;
			public PageBase Page;
			public RadioButton Button;
		}

		private readonly List<NavItem> m_items = new List<NavItem>();
		private NavItem m_current;
		private bool m_busy;
		private int m_navToken;
		private readonly List<Button> m_headerButtons = new List<Button>();
		private Button m_applyButton;

		public MainWindow()
		{
			InitializeComponent();
			VersionText.Text = "v" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(3);

			BuildNavModel();
			RebuildNav();
			RefreshAdminChip();
			UpdateThemeGlyph();

			StateChanged += (s, e) =>
			{
				bool max = WindowState == WindowState.Maximized;
				RootBorder.Margin = max ? new Thickness(7) : new Thickness(0);
				MaxGlyph.Text = max ? "" : "";
			};
			PreviewKeyDown += OnKeys;

			Loaded += async (s, e) =>
			{
				if (StartupOptions.Left.HasValue && StartupOptions.Top.HasValue)
				{
					Rect r = new Rect(StartupOptions.Left.Value, StartupOptions.Top.Value, Width, Height);
					if (SystemParameters.WorkArea.IntersectsWith(r)) { Left = r.Left; Top = r.Top; }
				}
				if (StartupOptions.ShotDir != null) { await RunScreenshotsAsync(StartupOptions.ShotDir); return; }
				string start = StartupOptions.MenuId;
				NavItem it = m_items.FirstOrDefault(i => i.Id == start && i.Button.IsEnabled)
					?? m_items.FirstOrDefault(i => i.Button.IsEnabled);   // 대시보드가 꺼져 있으면 사용 가능한 첫 메뉴로 시작
				if (ConfigManager.Instance.LoadWarning != null) Toast(ConfigManager.Instance.LoadWarning, "warn");
				if (it != null) await NavigateAsync(it.Id);
			};
		}

		#region 사이드바
		private void BuildNavModel()
		{
			m_items.Add(new NavItem { Id = "Dashboard", Title = "대시보드", Icon = "", Factory = () => new DashboardPage() });
			m_items.Add(new NavItem { Id = "Information", Title = "PC 정보", Icon = "", Factory = () => new InfoPage() });
			m_items.Add(new NavItem { Id = "PasswordPolicy", Title = "암호 정책", Icon = "", Factory = () => new PasswordPage() });
			m_items.Add(new NavItem { Id = "UserAccount", Title = "로컬 계정", Icon = "", Factory = () => new AccountsPage() });
			m_items.Add(new NavItem { Id = "EventAudit", Title = "감사 정책", Icon = "", Factory = () => new AuditPage() });
			m_items.Add(new NavItem { Id = "PrivilegeRight", Title = "사용자 권한 할당", Icon = "", Factory = () => new PrivilegesPage() });
			m_items.Add(new NavItem { Id = "EventLogPolicy", Title = "이벤트 로그", Icon = "", Factory = () => new EventLogPage() });
			m_items.Add(new NavItem { Id = "NetworkSecurity", Title = "네트워크 보안", Icon = "", Factory = () => new NetworkPage() });
			m_items.Add(new NavItem { Id = "NetBIOS", Title = "NetBIOS 설정", Icon = "", Factory = () => new NetBiosPage() });
			m_items.Add(new NavItem { Id = "History", Title = "이력 / 되돌리기", Icon = "", Factory = () => new HistoryPage() });
			m_items.Add(new NavItem { Id = "Setting", Title = "환경 설정", Icon = "", Factory = () => new SettingsPage() });
		}

		private static readonly string[][] Groups =
		{
			new[] { "종합 점검", "Dashboard", "Information" },
			new[] { "계정 정책", "PasswordPolicy", "UserAccount" },
			new[] { "로컬 정책", "EventAudit", "PrivilegeRight" },
			new[] { "컴퓨터 관리", "EventLogPolicy", "NetworkSecurity", "NetBIOS" },
			new[] { "기록", "History" },
			new[] { "시스템", "Setting" },
		};

		/// <summary>Config.xml 의 Enable 값에 따라 메뉴를 다시 그린다 (환경 설정 저장 직후에도 호출)</summary>
		public void RebuildNav()
		{
			NavPanel.Children.Clear();
			foreach (string[] g in Groups)
			{
				TextBlock head = Ui.Text(g[0], 11, true, "TextSec");
				head.Margin = new Thickness(22, NavPanel.Children.Count == 0 ? 6 : 16, 0, 5);
				NavPanel.Children.Add(head);

				foreach (string id in g.Skip(1))
				{
					NavItem it = m_items.First(i => i.Id == id);
					MenuConfig cfg = ConfigManager.Instance.GetConfig(id);

					StackPanel content = new StackPanel { Orientation = Orientation.Horizontal };
					TextBlock ic = new TextBlock { Text = it.Icon, FontFamily = Ui.IconFont, FontSize = 15, Width = 22, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Left };
					ic.SetResourceReference(TextBlock.ForegroundProperty, cfg.Enable ? "TextSec" : "TextDis");
					content.Children.Add(ic);
					content.Children.Add(new TextBlock { Text = it.Title, VerticalAlignment = VerticalAlignment.Center });

					RadioButton rb = new RadioButton { Content = content, GroupName = "nav", IsEnabled = cfg.Enable, Tag = id, Padding = new Thickness(26, 0, 0, 0) };
					rb.SetResourceReference(FrameworkElement.StyleProperty, "NavButton");
					rb.Checked += async (s, e) => { if (m_current == null || m_current.Id != (string)rb.Tag) await NavigateAsync((string)rb.Tag); };
					if (!cfg.Enable) rb.ToolTip = "환경 설정에서 비활성화된 메뉴입니다.";
					it.Button = rb;
					if (m_current != null && m_current.Id == id) rb.IsChecked = true;
					NavPanel.Children.Add(rb);
				}
			}
		}
		#endregion

		#region 이동 / 머리말
		public async Task NavigateAsync(string id)
		{
			NavItem it = m_items.FirstOrDefault(i => i.Id == id);
			if (it == null || !it.Button.IsEnabled) return;

			int token = ++m_navToken;
			m_current = it;
			if (it.Button.IsChecked != true) it.Button.IsChecked = true;

			if (it.Page == null) { it.Page = it.Factory(); it.Page.Host = this; }
			PageBase page = it.Page;
			page.ResetScroll();

			PageTitle.Text = page.Title;
			PageSubtitle.Text = page.Subtitle;
			BuildHeaderActions(page);
			UpdateBanner(page);

			PageHost.Content = page;
			page.Opacity = 0;
			TranslateTransform tt = new TranslateTransform(0, 10);
			page.RenderTransform = tt;
			page.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220)));
			tt.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(10, 0, TimeSpan.FromMilliseconds(220)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });

			await LoadCurrentAsync(token);
		}

		private async Task LoadCurrentAsync(int token)
		{
			PageBase page = m_current.Page;
			SetBusy(true);
			try { await page.LoadAsync(); }
			catch (Exception ex) { Toast("화면을 불러오지 못했습니다: " + ex.Message, "error"); }
			finally { if (token == m_navToken) SetBusy(false); }
		}

		public Task ReloadCurrentAsync()
		{
			if (m_current == null) return Task.FromResult(0);
			UpdateBanner(m_current.Page);
			return LoadCurrentAsync(m_navToken);
		}

		private void BuildHeaderActions(PageBase page)
		{
			HeaderActions.Children.Clear();
			m_headerButtons.Clear();
			m_applyButton = null;
			MenuConfig cfg = ConfigManager.Instance.GetConfig(page.MenuId);

			foreach (HeaderAction a in page.ExtraActions)
			{
				HeaderAction act = a;
				Button b = Ui.Btn(a.Text, a.Style, () => act.Click(), a.Icon);
				b.Margin = new Thickness(10, 0, 0, 0);
				HeaderActions.Children.Add(b);
				m_headerButtons.Add(b);
			}
			if (cfg.AllowRefresh)
			{
				Button r = Ui.Btn("새로고침", "Ghost", async () => await ReloadCurrentAsync(), "");
				r.Margin = new Thickness(10, 0, 0, 0);
				r.ToolTip = "F5";
				HeaderActions.Children.Add(r);
				m_headerButtons.Add(r);
			}
			if (page.CanApply && cfg.AllowEdit)
			{
				Button a = Ui.Btn("적용", "Primary", async () => await ApplyCurrentAsync(), "");
				a.Margin = new Thickness(10, 0, 0, 0);
				a.ToolTip = "Ctrl+S";
				HeaderActions.Children.Add(a);
				m_headerButtons.Add(a);
				m_applyButton = a;
			}
		}

		private async Task ApplyCurrentAsync()
		{
			if (m_current == null || m_busy) return;
			SetBusy(true);
			try { await m_current.Page.ApplyAsync(); }
			catch (Exception ex) { Toast("적용 중 오류: " + ex.Message, "error"); }
			finally { SetBusy(false); }
		}

		public void SetBusy(bool busy)
		{
			m_busy = busy;
			Mouse.OverrideCursor = busy ? Cursors.AppStarting : null;
			foreach (Button b in m_headerButtons) b.IsEnabled = !busy;
		}

		private void UpdateBanner(PageBase page)
		{
			bool show = page.NeedsAdmin && !AdminHelper.IsAdministrator;
			AdminBanner.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
			if (show)
				BannerText.Text = page.MenuId == "Dashboard"
					? "관리자 권한이 없어 일부 항목(암호 정책 / 감사 정책 / 사용자 권한 할당)은 조회할 수 없어 점수 집계에서 제외됩니다."
					: "관리자 권한이 필요합니다. 관리자 권한으로 다시 실행해 주세요. (조회 불가)";
		}

		private void RefreshAdminChip()
		{
			bool admin = AdminHelper.IsAdministrator;
			AdminText.Text = admin ? "관리자 권한" : "일반 권한";
			AdminIcon.Text = admin ? "" : "";
			AdminChip.SetResourceReference(Border.BackgroundProperty, admin ? "SuccessBg" : "WarningBg");
			AdminIcon.SetResourceReference(TextBlock.ForegroundProperty, admin ? "Success" : "Warning");
			AdminText.SetResourceReference(TextBlock.ForegroundProperty, admin ? "Success" : "Warning");
		}
		#endregion

		#region 토스트
		public void Toast(string message, string kind = "info")
		{
			string accent = kind == "success" ? "Success" : kind == "error" ? "Danger" : kind == "warn" ? "Warning" : "Accent";
			string glyph = kind == "success" ? "" : kind == "error" ? "" : kind == "warn" ? "" : "";

			Grid g = new Grid();
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			g.ColumnDefinitions.Add(new ColumnDefinition());
			TextBlock ic = Ui.Icon(glyph, 16, accent); ic.Margin = new Thickness(0, 1, 12, 0); ic.VerticalAlignment = VerticalAlignment.Top;
			g.Children.Add(ic);
			TextBlock t = Ui.Text(message, 13, false, "TextPri", true);
			Grid.SetColumn(t, 1);
			g.Children.Add(t);

			Border b = new Border { CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1, 1, 1, 1), Padding = new Thickness(16, 13, 18, 13), MaxWidth = 420, MinWidth = 280, Margin = new Thickness(0, 8, 0, 0), Child = g, Opacity = 0 };
			b.SetResourceReference(Border.BackgroundProperty, "BgCard");
			b.SetResourceReference(Border.BorderBrushProperty, accent);
			b.Effect = new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 16, ShadowDepth = 3, Opacity = 0.35, Color = Colors.Black };
			TranslateTransform tt = new TranslateTransform(30, 0);
			b.RenderTransform = tt;
			ToastHost.Children.Add(b);

			b.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
			tt.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(30, 0, TimeSpan.FromMilliseconds(220)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });

			System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(kind == "error" ? 7000 : 4000) };
			timer.Tick += (s, e) =>
			{
				timer.Stop();
				DoubleAnimation fade = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(250));
				fade.Completed += (s2, e2) => ToastHost.Children.Remove(b);
				b.BeginAnimation(OpacityProperty, fade);
			};
			timer.Start();
			b.MouseLeftButtonUp += (s, e) => { timer.Stop(); ToastHost.Children.Remove(b); };
		}
		#endregion

		#region 이벤트
		private void OnMinimize(object sender, RoutedEventArgs e) { WindowState = WindowState.Minimized; }
		private void OnMaximize(object sender, RoutedEventArgs e) { WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized; }
		private void OnClose(object sender, RoutedEventArgs e) { Close(); }

		private void OnToggleTheme(object sender, RoutedEventArgs e)
		{
			ThemeManager.Apply(!ThemeManager.IsDark);
			UpdateThemeGlyph();
			UserPrefs p = UserPrefs.Load();
			p.Theme = ThemeManager.IsDark ? "dark" : "light";
			p.Save();
			if (m_current != null) m_current.Page.InvalidateVisual();
		}

		private void UpdateThemeGlyph() { ThemeGlyph.Text = ThemeManager.IsDark ? "" : ""; }

		private void OnRestartAdmin(object sender, RoutedEventArgs e) { RestartAsAdmin(); }

		public void RestartAsAdmin()
		{
			string args = StartupOptions.BuildArguments(m_current != null ? m_current.Id : "Dashboard", Left, Top);
			string error;
			if (AdminHelper.RestartAsAdministrator(args, out error))
			{
				Application.Current.Shutdown();
				return;
			}
			if (error != null) DialogWindow.Info(this, "다시 실행 실패", "관리자 권한으로 다시 실행하지 못했습니다.\n" + error);
		}

		private async void OnKeys(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.F5 && !m_busy)
			{
				e.Handled = true;
				if (m_current != null && !ConfigManager.Instance.GetConfig(m_current.Id).AllowRefresh) return;   // Config.xml 의 Refresh=false
				await ReloadCurrentAsync();
			}
			else if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control && m_applyButton != null && m_applyButton.IsEnabled)
			{ e.Handled = true; await ApplyCurrentAsync(); }
		}
		#endregion

		#region 화면 캡처 (UI 검증용: --shot <폴더>)
		private async Task RunScreenshotsAsync(string dir)
		{
			try
			{
				Directory.CreateDirectory(dir);
				Width = 1360; Height = 900;
				Left = 20; Top = 20;
				await Task.Delay(500);

				foreach (NavItem it in m_items)
				{
					if (!it.Button.IsEnabled) continue;
					await NavigateAsync(it.Id);
					await Task.Delay(1400);
					Save(Path.Combine(dir, it.Id + ".png"));
				}

				// 토스트 / 대화상자 모양 확인
				await NavigateAsync("PasswordPolicy");
				Toast("수정된 암호 정책이 성공적으로 적용되었습니다.", "success");
				Toast("관리자 권한이 필요합니다. 관리자 권한으로 다시 실행해 주세요.", "error");
				await Task.Delay(700);
				Save(Path.Combine(dir, "Toast.png"));

				System.Windows.Threading.DispatcherTimer shot = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) };
				shot.Tick += (s, e) =>
				{
					shot.Stop();
					DialogWindow dw = Application.Current.Windows.OfType<DialogWindow>().FirstOrDefault();
					if (dw != null)
					{
						FrameworkElement c = (FrameworkElement)dw.Content;
						RenderTargetBitmap rtb = new RenderTargetBitmap((int)c.ActualWidth, (int)c.ActualHeight, 96, 96, PixelFormats.Pbgra32);
						rtb.Render(c);
						PngBitmapEncoder enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(rtb));
						using (FileStream fs = File.Create(Path.Combine(dir, "Dialog.png"))) enc.Save(fs);
						dw.Close();
					}
				};
				shot.Start();
				DialogWindow.Confirm(this, "관리 공유 해제", "현재 감지된 관리 공유(ADMIN$, C$ 등)를 즉시 해제합니다.\n\n※ 원격 관리 도구가 사용 중이면 동작하지 않을 수 있습니다.", "관리 공유 해제", true);

				// 라이트 테마로 대시보드 한 장
				ThemeManager.Apply(false);
				await NavigateAsync("Dashboard");
				await Task.Delay(1400);
				Save(Path.Combine(dir, "Dashboard_light.png"));
				ThemeManager.Apply(true);
			}
			catch (Exception ex) { File.WriteAllText(Path.Combine(dir, "error.txt"), ex.ToString()); }
			Application.Current.Shutdown();
		}

		private void Save(string file)
		{
			FrameworkElement root = (FrameworkElement)Content;
			RenderTargetBitmap rtb = new RenderTargetBitmap((int)root.ActualWidth, (int)root.ActualHeight, 96, 96, PixelFormats.Pbgra32);
			rtb.Render(root);
			PngBitmapEncoder enc = new PngBitmapEncoder();
			enc.Frames.Add(BitmapFrame.Create(rtb));
			using (FileStream fs = File.Create(file)) enc.Save(fs);
		}
		#endregion
	}
}
