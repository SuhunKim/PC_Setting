using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PC_Setting_AI
{
	public class InfoPage : PageBase
	{
		public override string MenuId { get { return "Information"; } }
		public override string Title { get { return "시스템 상세 정보"; } }
		public override string Subtitle { get { return "PC 정보"; } }

		private PcInfo m_info;
		private UpdateInfo m_update;

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get { yield return new HeaderAction { Text = "정보 복사", Icon = "", Click = CopySummary }; }
		}

		public override async Task LoadAsync()
		{
			ShowLoading(5);
			PcInfo info = await Task.Run(() => PcInfoService.Get());
			info.Update = m_update;
			m_info = info;
			Render();
		}

		private Border Titled(string title, string icon, UIElement content)
		{
			StackPanel sp = new StackPanel();
			StackPanel head = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
			head.Children.Add(Ui.Icon(icon, 16, "Accent"));
			TextBlock t = Ui.Text(title, 14, true); t.Margin = new Thickness(10, 0, 0, 0);
			head.Children.Add(t);
			sp.Children.Add(head);
			sp.Children.Add(content);
			return Ui.Card(sp, 20);
		}

		private static UIElement GroupLabel(string text)
		{
			TextBlock t = Ui.Text(text, 11.5, true, "TextSec"); t.Margin = new Thickness(0, 14, 0, 6);
			return t;
		}

		private static WrapPanel ButtonRow(params Button[] buttons)
		{
			WrapPanel w = new WrapPanel();
			foreach (Button b in buttons) { b.Margin = new Thickness(0, 0, 8, 8); w.Children.Add(b); }
			return w;
		}

		private void Render()
		{
			Body.Children.Clear();
			PcInfo i = m_info;

			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			for (int r = 0; r < 3; r++)
			{
				grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
				if (r < 2) grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(16) });
			}

			// ── OS ──
			StackPanel os = new StackPanel();
			TextBlock ver = Ui.Text(i.OSVersion, 17, true, "TextPri", true);
			os.Children.Add(ver);
			TextBlock host = Ui.Text(i.ComputerName + "  ·  " + i.UserName + (string.IsNullOrEmpty(i.DomainOrWorkgroup) ? "" : "  ·  " + i.DomainOrWorkgroup), 12.5, false, "TextSec", true);
			host.Margin = new Thickness(0, 4, 0, 0);
			os.Children.Add(host);
			os.Children.Add(GroupLabel("캡처"));
			os.Children.Add(ButtonRow(
				Ui.Btn("장치 캡처", "Ghost", () => CaptureDevice(), ""),
				Ui.Btn("정보 캡처", "Ghost", () => CaptureInfo(), "")));
			os.Children.Add(GroupLabel("바로가기"));
			os.Children.Add(ButtonRow(
				Ui.Btn("장치 관리자", "Ghost", () => OpenTool("devmgmt.msc"), ""),
				Ui.Btn("Windows 정보", "Ghost", () => OpenTool("ms-settings:about"), ""),
				Ui.Btn("정품 인증 확인", "Ghost", () => CheckActivation(), "")));
			Border osCard = Titled("운영체제 (OS)", "", os);
			Grid.SetColumn(osCard, 0); Grid.SetRow(osCard, 0);
			grid.Children.Add(osCard);

			// ── Windows Update ──
			StackPanel up = new StackPanel();
			string status = m_update != null ? PcInfoService.UpdateStatusText(m_update) : "업데이트 확인 필요";
			bool good = m_update != null && m_update.IsSuccess && m_update.IsUpToDate;
			bool bad = m_update != null && (!m_update.IsSuccess || !m_update.IsUpToDate);
			TextBlock st = Ui.Text(status, 17, true, good ? "Success" : (bad ? "Warning" : "TextPri"), true);
			up.Children.Add(st);
			TextBlock last = Ui.Text("마지막으로 확인한 날짜 : " + PcInfoService.FormatLastCheck(i.LastSearchSuccess), 12.5, false, "TextSec", true);
			last.Margin = new Thickness(0, 6, 0, 0);
			up.Children.Add(last);
			string ms = i.IncludeMicrosoftProducts.HasValue ? (i.IncludeMicrosoftProducts.Value ? "포함" : "미포함") : "확인 불가";
			TextBlock adv = Ui.Text("고급 옵션 · Microsoft 제품에 대한 업데이트 " + ms, 12.5, false, "TextSec", true);
			adv.Margin = new Thickness(0, 4, 0, 14);
			up.Children.Add(adv);
			Button check = Ui.Btn("업데이트 확인", "Primary", null, "");
			check.Click += async (s, e) => await CheckUpdate(check);
			check.HorizontalAlignment = HorizontalAlignment.Left;
			up.Children.Add(check);
			Border upCard = Titled("Windows Update", "", up);
			Grid.SetColumn(upCard, 2); Grid.SetRow(upCard, 0);
			grid.Children.Add(upCard);

			// ── 보안 프로그램 ──
			StackPanel sec = new StackPanel();
			sec.Children.Add(SoftRow("fDesk", i.FDeskInstalled, i.FDeskInstalled ? "v" + i.FDeskVersion.TrimStart('v', 'V') : "", null));
			sec.Children.Add(Ui.Divider());
			sec.Children.Add(SoftRow("EPS", i.EpsInstalled, Summary(i.EpsPrograms), i.EpsPrograms));
			sec.Children.Add(Ui.Divider());
			sec.Children.Add(SoftRow("V3", i.V3Installed, Summary(i.V3Programs), i.V3Programs));
			Border secCard = Titled("보안 프로그램 (SW/CI)", "", sec);
			Grid.SetColumn(secCard, 0); Grid.SetRow(secCard, 2);
			grid.Children.Add(secCard);

			// ── 네트워크 ──
			StackPanel net = new StackPanel();
			net.Children.Add(Ui.Text("MAC Address", 11.5, true, "TextSec"));
			foreach (string mac in i.MacAddresses)
			{
				TextBlock m = Ui.Text(mac, 14, false, "TextPri");
				m.FontFamily = new FontFamily("Consolas");
				m.Margin = new Thickness(0, 6, 0, 0);
				net.Children.Add(m);
			}
			if (i.MacAddresses.Count == 0) net.Children.Add(Ui.Text("물리 어댑터를 찾지 못했습니다.", 13, false, "TextSec"));
			if (!string.IsNullOrEmpty(i.IpAddresses))
			{
				TextBlock ipl = Ui.Text("IP 주소", 11.5, true, "TextSec"); ipl.Margin = new Thickness(0, 14, 0, 0);
				net.Children.Add(ipl);
				foreach (string ip in i.IpAddresses.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries))
				{
					TextBlock t = Ui.Text(ip, 13, false, "TextPri"); t.Margin = new Thickness(0, 5, 0, 0);
					net.Children.Add(t);
				}
			}
			Button copy = Ui.Btn("MAC 복사", "Ghost", () => { try { Clipboard.SetText(string.Join("\r\n", i.MacAddresses)); Host.Toast("MAC 주소를 복사했습니다.", "success"); } catch { } }, "");
			copy.HorizontalAlignment = HorizontalAlignment.Left; copy.Margin = new Thickness(0, 14, 0, 0);
			net.Children.Add(copy);
			Border netCard = Titled("네트워크 (MAC)", "", net);
			Grid.SetColumn(netCard, 2); Grid.SetRow(netCard, 2);
			grid.Children.Add(netCard);

			// ── 하드웨어 ──
			StackPanel hw = new StackPanel();
			hw.Children.Add(Ui.KeyValue("프로세서", i.Cpu));
			hw.Children.Add(Ui.KeyValue("메모리", i.Memory));
			hw.Children.Add(Ui.KeyValue("저장소", i.Disks));
			hw.Children.Add(Ui.KeyValue("가동 시간", i.Boot));
			Border hwCard = Titled("하드웨어 요약", "", hw);
			Grid.SetColumn(hwCard, 0); Grid.SetColumnSpan(hwCard, 3); Grid.SetRow(hwCard, 4);
			grid.Children.Add(hwCard);

			Body.Children.Add(grid);
		}

		private static string Summary(List<string> names)
		{
			if (names == null || names.Count == 0) return "";
			return names.Count == 1 ? names[0] : names[0] + " 외 " + (names.Count - 1) + "개";
		}

		private UIElement SoftRow(string name, bool installed, string detail, List<string> all)
		{
			Grid g = new Grid { Margin = new Thickness(0, 10, 0, 10) };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(84) });
			g.ColumnDefinitions.Add(new ColumnDefinition());
			g.Children.Add(Ui.Text(name, 14, true));
			Border b = Ui.Badge(installed ? "설치됨" : "미설치", installed ? "pass" : "fail");
			Grid.SetColumn(b, 1);
			g.Children.Add(b);
			TextBlock d = Ui.Text(detail, 12.5, false, "TextSec");
			Grid.SetColumn(d, 2);
			if (all != null && all.Count > 1) d.ToolTip = string.Join("\n", all);
			g.Children.Add(d);
			return g;
		}

		#region 동작
		private void OpenTool(string tool)
		{
			string err = Proc.Open(tool);
			if (err != null) Host.Toast("열기 실패: " + err, "error");
		}

		private async Task CheckUpdate(Button b)
		{
			b.IsEnabled = false;
			b.Content = "확인 중...";
			UpdateInfo u = await Task.Run(() => PcInfoService.CheckUpdates());
			m_update = u;
			PcInfo fresh = await Task.Run(() => { PcInfo p = new PcInfo(); PcInfoService.LoadWindowsUpdateSettings(p); return p; });
			m_info.LastSearchSuccess = fresh.LastSearchSuccess;
			m_info.IncludeMicrosoftProducts = fresh.IncludeMicrosoftProducts;
			Render();
			Host.Toast(PcInfoService.UpdateStatusText(u), u.IsSuccess && u.IsUpToDate ? "success" : (u.IsSuccess ? "warn" : "error"));
		}

		private async void CaptureDevice()
		{
			Host.SetBusy(true);
			Host.Toast("장치 관리자를 캡처하는 중입니다. 잠시 기다려 주세요...", "info");
			try
			{
				string dir = ConfigManager.Instance.GetCaptureDirectory();
				string file = await Task.Run(() => DeviceManagerCapture.Capture(dir));
				Host.Toast("장치 관리자 캡처 저장 완료\n" + file, "success");
				Process.Start("explorer.exe", "/select,\"" + file + "\"");
			}
			catch (Exception ex) { Host.Toast("장치 관리자 캡처 실패: " + ex.Message, "error"); }
			finally { Host.SetBusy(false); }
		}

		private async void CaptureInfo()
		{
			Host.SetBusy(true);
			Host.Toast("Windows 정보 화면을 캡처하는 중입니다. 잠시 기다려 주세요...", "info");
			try
			{
				string dir = ConfigManager.Instance.GetCaptureDirectory();
				string file = await Task.Run(() => WindowsInfoCapture.Capture(dir));
				Host.Toast("PC 정보 캡처 저장 완료\n" + file, "success");
				Process.Start("explorer.exe", "/select,\"" + file + "\"");
			}
			catch (Exception ex) { Host.Toast("PC 정보 캡처 실패: " + ex.Message, "error"); }
			finally { Host.SetBusy(false); }
		}

		private async void CheckActivation()
		{
			Host.SetBusy(true);
			try
			{
				string dir = ConfigManager.Instance.GetCaptureDirectory();
				string file = await Task.Run(() => SlmgrCheck.Run(dir));
				if (file == null) Host.Toast("정품 인증 창을 찾지 못했습니다.", "warn");
				else Host.Toast("정품 인증 상태 화면을 클립보드에 복사하고 저장했습니다.\n" + file, "success");
			}
			catch (Exception ex) { Host.Toast("정품 인증 확인 실패: " + ex.Message, "error"); }
			finally { Host.SetBusy(false); }
		}

		private void CopySummary()
		{
			if (m_info == null) return;
			PcInfo i = m_info;
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("컴퓨터 이름 : " + i.ComputerName);
			sb.AppendLine("운영체제     : " + i.OSVersion);
			sb.AppendLine("MAC          : " + string.Join(", ", i.MacAddresses));
			sb.AppendLine("fDesk        : " + (i.FDeskInstalled ? "설치됨 (" + i.FDeskVersion + ")" : "미설치"));
			sb.AppendLine("EPS          : " + (i.EpsInstalled ? string.Join(", ", i.EpsPrograms) : "미설치"));
			sb.AppendLine("V3           : " + (i.V3Installed ? string.Join(", ", i.V3Programs) : "미설치"));
			sb.AppendLine("Windows Update: 마지막 검색 " + PcInfoService.FormatLastCheck(i.LastSearchSuccess));
			sb.AppendLine("프로세서     : " + i.Cpu);
			sb.AppendLine("메모리       : " + i.Memory);
			try { Clipboard.SetText(sb.ToString()); Host.Toast("PC 정보를 클립보드에 복사했습니다.", "success"); }
			catch (Exception ex) { Host.Toast("복사 실패: " + ex.Message, "error"); }
		}
		#endregion
	}
}
