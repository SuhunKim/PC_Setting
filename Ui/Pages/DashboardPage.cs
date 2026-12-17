using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PC_Setting_AI
{
	public class DashboardPage : PageBase
	{
		public override string MenuId { get { return "Dashboard"; } }
		public override string Title { get { return "보안 설정 대시보드"; } }
		public override string Subtitle { get { return "종합 점검 · OVERALL SECURITY RATIO & STATUS"; } }
		public override bool NeedsAdmin { get { return true; } }

		private ScanResult m_scan;
		private string m_filter = "all";
		private string m_search = "";
		private StackPanel m_listHost;

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get
			{
				yield return new HeaderAction { Text = "일괄 조치", Icon = "", Click = BulkFix };
				yield return new HeaderAction { Text = "리포트", Icon = "", Click = ExportReport };
			}
		}

		public override async Task LoadAsync()
		{
			ShowLoading(4);
			ScanResult scan = null;
			HistoryEntry prev = null;
			List<HistoryEntry> hist = null;
			await Task.Run(() =>
			{
				scan = Scanner.Run();
				prev = History.Load().LastOrDefault();
				History.Record(scan);
				hist = History.Load();
			});
			m_scan = scan;
			ScanDiff diff = History.Diff(prev, scan);
			Render(scan, diff, hist);
		}

		private void Render(ScanResult scan, ScanDiff diff, List<HistoryEntry> hist)
		{
			Body.Children.Clear();

			// ── 점수 + 추이 ──
			Grid top = new Grid();
			top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });
			top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
			top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

			Gauge gauge = new Gauge { Width = 176, Height = 176, Caption = "보안 점수" };
			int pct = scan.Percent;
			gauge.SetResourceReference(Gauge.ArcBrushProperty, pct >= 100 ? "Success" : (pct >= 70 ? "Warning" : "Danger"));

			StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(26, 0, 0, 0) };
			info.Children.Add(Ui.Text(scan.Total == 0 ? "점검할 항목이 없습니다" : "총 " + scan.Total + "개 점검 항목", 17, true));
			StackPanel badges = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 12, 0, 0) };
			badges.Children.Add(Ui.Badge("정상 " + scan.Secure + "개", "pass"));
			Border weak = Ui.Badge("취약 " + scan.Weak + "개", scan.Weak > 0 ? "fail" : "na"); weak.Margin = new Thickness(8, 0, 0, 0);
			badges.Children.Add(weak);
			info.Children.Add(badges);
			TextBlock time = Ui.Text("점검 시각  " + scan.Time.ToString("yyyy-MM-dd HH:mm:ss"), 12, false, "TextSec"); time.Margin = new Thickness(0, 14, 0, 0);
			info.Children.Add(time);
			if (scan.SkippedNoAdmin.Count > 0)
			{
				TextBlock sk = Ui.Text("※ 관리자 권한이 필요해 집계에서 제외: " + string.Join(", ", scan.SkippedNoAdmin), 12, false, "Warning", true);
				sk.Margin = new Thickness(0, 8, 0, 0);
				info.Children.Add(sk);
			}

			StackPanel left = new StackPanel { Orientation = Orientation.Horizontal };
			left.Children.Add(gauge);
			left.Children.Add(info);
			Border scoreCard = Ui.Card(left, 24);
			Grid.SetColumn(scoreCard, 0);
			top.Children.Add(scoreCard);

			// 추이 카드
			StackPanel tr = new StackPanel();
			Grid trHead = new Grid();
			trHead.Children.Add(Ui.Text("점수 추이", 14, true));
			TextBlock cnt = Ui.Text("최근 " + Math.Min(hist.Count, 30) + "회", 12, false, "TextSec"); cnt.HorizontalAlignment = HorizontalAlignment.Right;
			trHead.Children.Add(cnt);
			tr.Children.Add(trHead);
			Sparkline sp = new Sparkline { Height = 84, Margin = new Thickness(0, 10, 0, 6) };
			sp.SetPoints(hist.Skip(Math.Max(0, hist.Count - 30)).Select(h => (double)h.Percent));
			tr.Children.Add(sp);
			if (diff.Any)
			{
				StackPanel chips = new StackPanel { Orientation = Orientation.Horizontal };
				if (diff.Improved.Count > 0) { Border b = Ui.Badge("개선 " + diff.Improved.Count, "pass"); b.ToolTip = string.Join("\n", diff.Improved); chips.Children.Add(b); }
				if (diff.Worsened.Count > 0) { Border b = Ui.Badge("악화 " + diff.Worsened.Count, "fail"); b.Margin = new Thickness(8, 0, 0, 0); b.ToolTip = string.Join("\n", diff.Worsened); chips.Children.Add(b); }
				if (diff.Added.Count > 0) { Border b = Ui.Badge("신규 " + diff.Added.Count, "info"); b.Margin = new Thickness(8, 0, 0, 0); b.ToolTip = string.Join("\n", diff.Added); chips.Children.Add(b); }
				tr.Children.Add(chips);
				TextBlock cap = Ui.Text("지난 점검 대비 변화 (마우스를 올리면 항목 표시)", 11.5, false, "TextSec"); cap.Margin = new Thickness(0, 6, 0, 0);
				tr.Children.Add(cap);
			}
			else tr.Children.Add(Ui.Text(hist.Count <= 1 ? "점검 기록이 쌓이면 추이를 볼 수 있습니다." : "지난 점검과 달라진 항목이 없습니다.", 12, false, "TextSec"));
			Border trCard = Ui.Card(tr, 22);
			Grid.SetColumn(trCard, 2);
			top.Children.Add(trCard);
			Body.Children.Add(top);

			gauge.AnimateTo(pct);

			// ── 분류별 현황 ──
			if (scan.Total > 0)
			{
				Body.Children.Add(Ui.SectionTitle("분류별 현황"));
				System.Windows.Controls.Primitives.UniformGrid wrap = new System.Windows.Controls.Primitives.UniformGrid { Columns = 4 };
				foreach (var g in scan.Checks.GroupBy(c => c.Menu))
				{
					List<Check> items = g.ToList();
					int ok = items.Count(c => c.Secure == true);
					Grid card = new Grid();
					card.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
					card.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
					card.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

					Grid head = new Grid();
					head.Children.Add(Ui.Text(items[0].Category, 13, true));
					TextBlock frac = Ui.Text(ok + " / " + items.Count, 12, true, ok == items.Count ? "Success" : "Danger"); frac.HorizontalAlignment = HorizontalAlignment.Right;
					head.Children.Add(frac);
					card.Children.Add(head);

					Grid bar = new Grid { Height = 6, Margin = new Thickness(0, 12, 0, 0) };
					Border track = new Border { CornerRadius = new CornerRadius(3) }; track.SetResourceReference(Border.BackgroundProperty, "SwitchOff");
					bar.Children.Add(track);
					Grid fill = new Grid();
					fill.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(ok, 0.0001), GridUnitType.Star) });
					fill.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(items.Count - ok, 0.0001), GridUnitType.Star) });
					Border f = new Border { CornerRadius = new CornerRadius(3) };
					f.SetResourceReference(Border.BackgroundProperty, ok == items.Count ? "Success" : (ok * 100 / items.Count >= 70 ? "Warning" : "Danger"));
					fill.Children.Add(f);
					bar.Children.Add(fill);
					Grid.SetRow(bar, 1);
					card.Children.Add(bar);

					TextBlock more = Ui.Text(items.Count - ok == 0 ? "모든 항목 정상" : (items.Count - ok) + "개 항목 취약", 11.5, false, "TextSec");
					more.Margin = new Thickness(0, 8, 0, 0);
					Grid.SetRow(more, 2);
					card.Children.Add(more);

					Border c = Ui.Card(card, 16);
					c.Margin = new Thickness(0, 0, 14, 14); c.Cursor = System.Windows.Input.Cursors.Hand;
					string menu = g.Key;
					c.MouseEnter += (s, e) => c.SetResourceReference(Border.BorderBrushProperty, "Accent");
					c.MouseLeave += (s, e) => c.SetResourceReference(Border.BorderBrushProperty, "BorderBrush1");
					c.MouseLeftButtonUp += async (s, e) => await Host.NavigateAsync(menu);
					wrap.Children.Add(c);
				}
				Body.Children.Add(wrap);
			}

			// ── 점검 항목 ──
			Grid titleRow = new Grid { Margin = new Thickness(2, 10, 0, 10) };
			titleRow.Children.Add(Ui.Text("점검 항목", 14, true));
			StackPanel tools = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };

			StackPanel seg = new StackPanel { Orientation = Orientation.Horizontal };
			foreach (var f in new[] { new[] { "all", "전체" }, new[] { "fail", "취약" }, new[] { "pass", "정상" } })
			{
				string key = f[0];
				RadioButton rb = new RadioButton { Content = f[1], GroupName = "dashfilter", IsChecked = m_filter == key, Margin = new Thickness(0, 0, 4, 0) };
				rb.SetResourceReference(FrameworkElement.StyleProperty, "SegmentButton");
				rb.Checked += (s, e) => { m_filter = key; RenderList(); };
				seg.Children.Add(rb);
			}
			tools.Children.Add(seg);
			TextBox search = new TextBox { Text = m_search };
			search.SetResourceReference(FrameworkElement.StyleProperty, "InputBox");
			search.TextChanged += (s, e) => { m_search = search.Text; RenderList(); };
			Grid searchBox = Ui.WithHint(search, "항목 검색");
			searchBox.Width = 190; searchBox.Margin = new Thickness(10, 0, 0, 0);
			tools.Children.Add(searchBox);
			titleRow.Children.Add(tools);
			Body.Children.Add(titleRow);

			m_listHost = new StackPanel();
			Body.Children.Add(m_listHost);
			RenderList();
		}

		private void RenderList()
		{
			if (m_listHost == null || m_scan == null) return;
			IEnumerable<Check> q = m_scan.Checks;
			if (m_filter == "fail") q = q.Where(c => c.Secure != true);
			else if (m_filter == "pass") q = q.Where(c => c.Secure == true);
			if (!string.IsNullOrWhiteSpace(m_search))
				q = q.Where(c => (c.Name + c.Category + c.Current).IndexOf(m_search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);

			m_listHost.Children.Clear();
			// 항목이 속한 메뉴의 Config.xml Edit 값에 따라 [조치] 버튼을 항목마다 숨긴다
			m_listHost.Children.Add(Ui.CheckTable(q.ToList(), RunFix, true, true, c => ConfigManager.Instance.GetConfig(c.Menu).AllowEdit));
		}

		// ── 일괄 조치 ──
		private async void BulkFix()
		{
			if (m_scan == null) return;
			if (!IsAdmin) { Host.Toast("관리자 권한이 필요합니다. 상단 배너의 '관리자로 다시 실행'을 사용해 주세요.", "warn"); return; }

			List<Check> targets = m_scan.Checks.Where(c =>
			{
				FixInfo fi = Fixes.Describe(c.FixId);
				return Fixes.CanFix(c) && fi != null && !fi.Danger && fi.PromptLabel == null && ConfigManager.Instance.GetConfig(c.Menu).AllowEdit;
			}).ToList();

			if (targets.Count == 0) { Host.Toast("자동으로 조치할 수 있는 취약 항목이 없습니다.", "info"); return; }

			// netbios.adapter 항목이 여러 개면 한 번에 처리
			string list = string.Join("\n", targets.Select(t => "• " + t.Category + " > " + t.Name));
			if (!DialogWindow.Confirm(Host, "취약 항목 일괄 조치",
				targets.Count + "개 항목을 권장 기준에 맞게 변경합니다.\n\n" + list + "\n\n모든 변경은 [이력 / 되돌리기]에 기록되며 되돌릴 수 있습니다.\n(관리 공유 해제, 계정 이름 변경처럼 영향이 큰 조치는 포함되지 않습니다.)", "조치 실행")) return;

			Host.SetBusy(true);
			int ok = 0; List<string> failed = new List<string>();
			await Task.Run(() =>
			{
				foreach (Check c in targets)
				{
					FixResult r = Fixes.Apply(c.FixId, null, c.Menu);
					if (r.Ok) ok++; else failed.Add(c.Name + ": " + r.Message);
				}
			});
			Host.SetBusy(false);
			Host.Toast(ok + "개 항목을 조치했습니다." + (failed.Count > 0 ? "\n실패 " + failed.Count + "건: " + failed[0] : ""), failed.Count == 0 ? "success" : "warn");
			await Host.ReloadCurrentAsync();
		}

		// ── 리포트 ──
		private async void ExportReport()
		{
			if (m_scan == null) return;
			PcInfo pc = null;
			Host.SetBusy(true);
			try { await Task.Run(() => { pc = PcInfoService.Get(); }); }
			catch (Exception ex) { Host.Toast("PC 정보를 읽지 못해 리포트를 만들 수 없습니다: " + ex.Message, "error"); return; }
			finally { Host.SetBusy(false); }

			Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog
			{
				Title = "점검 리포트 저장",
				Filter = "HTML 리포트 (*.html)|*.html|CSV (*.csv)|*.csv|JSON (*.json)|*.json",
				FileName = "PC보안점검_" + pc.ComputerName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm"),
				InitialDirectory = ConfigManager.Instance.GetCaptureDirectory()
			};
			if (dlg.ShowDialog(Host) != true) return;

			try
			{
				string content;
				string ext = Path.GetExtension(dlg.FileName).ToLowerInvariant();
				if (ext == ".csv") content = Report.ToCsv(m_scan);
				else if (ext == ".json") content = Report.ToJson(m_scan, pc);
				else content = Report.ToHtml(m_scan, pc);
				File.WriteAllText(dlg.FileName, content, new UTF8Encoding(true));
				Host.Toast("리포트를 저장했습니다.\n" + dlg.FileName, "success");
				if (ext == ".html") Proc.Open(dlg.FileName);
				else Process.Start("explorer.exe", "/select,\"" + dlg.FileName + "\"");
			}
			catch (Exception ex) { Host.Toast("리포트 저장 실패: " + ex.Message, "error"); }
		}
	}
}
