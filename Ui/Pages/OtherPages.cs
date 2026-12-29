using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace PC_Setting_AI
{
	#region NetBIOS
	public class NetBiosPage : PageBase
	{
		public override string MenuId { get { return "NetBIOS"; } }
		public override string Title { get { return "NetBIOS 설정"; } }
		public override string Subtitle { get { return "컴퓨터 관리"; } }
		public override bool CanApply { get { return true; } }

		private List<NetbiosAdapter> m_adapters = new List<NetbiosAdapter>();
		private int m_selected;
		private uint m_pending;
		private StackPanel m_detailHost;
		private StackPanel m_listHost;

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get { if (CanEdit) yield return new HeaderAction { Text = "모두 사용 안 함", Icon = "", Click = DisableAll }; }
		}

		public override async Task LoadAsync()
		{
			ShowLoading(4);
			m_adapters = await Task.Run(() => NetbiosService.GetAdapters());
			if (m_selected >= m_adapters.Count) m_selected = 0;
			Render();
		}

		private void Render()
		{
			Body.Children.Clear();
			bool allSecure = m_adapters.Count > 0 && m_adapters.All(a => a.Option == 2);

			// 요약
			Grid sum = new Grid();
			sum.Children.Add(Ui.Text("전체 상태", 13, true));
			Border st = allSecure ? Ui.Badge("PASS", "pass") : Ui.Badge("FAIL", "fail");
			st.HorizontalAlignment = HorizontalAlignment.Right;
			sum.Children.Add(st);
			Body.Children.Add(Ui.Card(sum, 16));

			Grid cols = new Grid { Margin = new Thickness(0, 16, 0, 0) };
			cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(360) });
			cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
			cols.ColumnDefinitions.Add(new ColumnDefinition());

			m_listHost = new StackPanel();
			Border listCard = Ui.Card(m_listHost, 8);
			Grid.SetColumn(listCard, 0);
			cols.Children.Add(listCard);

			m_detailHost = new StackPanel();
			Border detailCard = Ui.Card(m_detailHost, 24);
			Grid.SetColumn(detailCard, 2);
			detailCard.VerticalAlignment = VerticalAlignment.Top;
			cols.Children.Add(detailCard);
			Body.Children.Add(cols);

			RenderList();
			RenderDetail();
		}

		private void RenderList()
		{
			m_listHost.Children.Clear();
			if (m_adapters.Count == 0) { m_listHost.Children.Add(Ui.Empty("어댑터가 없습니다", "네트워크 연결 이름이 있는 어댑터를 찾지 못했습니다.")); return; }
			for (int i = 0; i < m_adapters.Count; i++)
			{
				int idx = i;
				NetbiosAdapter a = m_adapters[i];
				Grid g = new Grid();
				g.ColumnDefinitions.Add(new ColumnDefinition());
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
				StackPanel t = new StackPanel();
				t.Children.Add(Ui.Text(a.Name, 13.5, true));
				TextBlock sub = Ui.Text(a.OptionText, 12, false, "TextSec"); sub.Margin = new Thickness(0, 2, 0, 0);
				t.Children.Add(sub);
				g.Children.Add(t);
				Border b = Ui.StatusBadge(a.Option == 2); Grid.SetColumn(b, 1); g.Children.Add(b);

				Border item = new Border { CornerRadius = new CornerRadius(6), Padding = new Thickness(14, 11, 14, 11), Child = g, Cursor = System.Windows.Input.Cursors.Hand, Margin = new Thickness(0, 1, 0, 1) };
				item.SetResourceReference(Border.BackgroundProperty, i == m_selected ? "BgSelected" : "BgCard");
				if (i != m_selected)
				{
					item.MouseEnter += (s, e) => item.SetResourceReference(Border.BackgroundProperty, "BgHover");
					item.MouseLeave += (s, e) => item.SetResourceReference(Border.BackgroundProperty, "BgCard");
				}
				item.MouseLeftButtonUp += (s, e) => { m_selected = idx; RenderList(); RenderDetail(); };
				m_listHost.Children.Add(item);
			}
		}

		private void RenderDetail()
		{
			m_detailHost.Children.Clear();
			if (m_adapters.Count == 0) { m_detailHost.Children.Add(Ui.Text("선택할 어댑터가 없습니다.", 13, false, "TextSec")); return; }
			NetbiosAdapter a = m_adapters[m_selected];
			m_pending = a.Option > 2 ? 0 : a.Option;

			m_detailHost.Children.Add(Ui.Text("선택된 어댑터", 12, false, "TextSec"));
			TextBlock name = Ui.Text(a.Name, 19, true); name.Margin = new Thickness(0, 4, 0, 0);
			m_detailHost.Children.Add(name);
			TextBlock cur = Ui.Text("현재 설정: " + a.OptionText, 12.5, false, "TextSec"); cur.Margin = new Thickness(0, 4, 0, 18);
			m_detailHost.Children.Add(cur);

			m_detailHost.Children.Add(Ui.Text("NetBIOS over TCP/IP", 12, true, "TextSec"));
			StackPanel seg = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
			foreach (var o in new[] { new { V = 0u, T = "기본값 (DHCP)" }, new { V = 1u, T = "사용" }, new { V = 2u, T = "사용 안 함" } })
			{
				uint v = o.V;
				RadioButton rb = new RadioButton { Content = o.T, GroupName = "nbopt", IsChecked = m_pending == v, Margin = new Thickness(0, 0, 6, 0) };
				rb.SetResourceReference(FrameworkElement.StyleProperty, "SegmentButton");
				rb.Checked += (s, e) => m_pending = v;
				seg.Children.Add(rb);
			}
			m_detailHost.Children.Add(seg);

			TextBlock tip = Ui.Text("권장: 사용 안 함. 변경 후 상단의 [적용]을 누르세요.", 12, false, "TextSec", true);
			tip.Margin = new Thickness(0, 16, 0, 0);
			m_detailHost.Children.Add(tip);
		}

		public override async Task ApplyAsync()
		{
			if (m_adapters.Count == 0) { Host.Toast("적용할 어댑터를 먼저 선택해 주세요.", "warn"); return; }
			NetbiosAdapter a = m_adapters[m_selected];
			if (a.Option == m_pending) { Host.Toast("변경된 항목이 없습니다.", "info"); return; }
			if (!IsAdmin) { DialogWindow.Info(Host, "관리자 권한 필요", "설정 적용에 실패했습니다. 프로그램을 관리자 권한으로 실행했는지 확인해 주세요."); return; }

			uint opt = m_pending;
			FixResult r = await Task.Run(() => Fixes.ApplyNetbios(a, opt));
			Host.Toast(r.Ok ? "[" + a.Name + "]\n설정이 성공적으로 적용되었습니다." : r.Message, r.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}

		private async void DisableAll()
		{
			if (!IsAdmin) { Host.Toast("관리자 권한이 필요합니다.", "warn"); return; }
			if (!DialogWindow.Confirm(Host, "모든 어댑터 사용 안 함", "모든 어댑터의 NetBIOS over TCP/IP 를 '사용 안 함'으로 설정합니다.", "적용")) return;
			Host.SetBusy(true);
			FixResult r = await Task.Run(() => Fixes.Apply("netbios.disable", null, MenuId));
			Host.SetBusy(false);
			Host.Toast(r.Message, r.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}
	}
	#endregion

	#region 이력 / 되돌리기
	public class HistoryPage : PageBase
	{
		public override string MenuId { get { return "History"; } }
		public override string Title { get { return "이력 / 되돌리기"; } }
		public override string Subtitle { get { return "기록"; } }

		private string m_tab = "scan";

		public override async Task LoadAsync()
		{
			ShowLoading(4);
			List<HistoryEntry> hist = null; List<JournalEntry> journal = null;
			await Task.Run(() => { hist = History.Load(); journal = Journal.Load(); });
			Render(hist, journal);
		}

		private void Render(List<HistoryEntry> hist, List<JournalEntry> journal)
		{
			Body.Children.Clear();

			StackPanel tabs = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 16) };
			foreach (var t in new[] { new[] { "scan", "점검 이력 (" + hist.Count + ")" }, new[] { "change", "변경 이력 (" + journal.Count + ")" } })
			{
				string key = t[0];
				RadioButton rb = new RadioButton { Content = t[1], GroupName = "histtab", IsChecked = m_tab == key, Margin = new Thickness(0, 0, 6, 0) };
				rb.SetResourceReference(FrameworkElement.StyleProperty, "SegmentButton");
				rb.Checked += (s, e) => { if (m_tab != key) { m_tab = key; Render(hist, journal); } };
				tabs.Children.Add(rb);
			}
			Body.Children.Add(tabs);

			if (m_tab == "scan") RenderScans(hist); else RenderJournal(journal);
		}

		private void RenderScans(List<HistoryEntry> hist)
		{
			if (hist.Count == 0)
			{
				Body.Children.Add(Ui.Card(Ui.Empty("아직 점검 이력이 없어요", "대시보드를 열면 점검 결과가 자동으로 기록됩니다."), 0));
				return;
			}

			StackPanel chart = new StackPanel();
			Grid head = new Grid();
			head.Children.Add(Ui.Text("보안 점수 추이", 14, true));
			TextBlock latest = Ui.Text("최근 " + hist[hist.Count - 1].Percent + "%", 13, true, "Accent"); latest.HorizontalAlignment = HorizontalAlignment.Right;
			head.Children.Add(latest);
			chart.Children.Add(head);
			Sparkline sp = new Sparkline { Height = 190, ShowAxis = true, Margin = new Thickness(0, 12, 0, 0) };
			sp.SetPoints(hist.Select(h => (double)h.Percent));
			chart.Children.Add(sp);
			Body.Children.Add(Ui.Card(chart, 22));

			Body.Children.Add(Ui.SectionTitle("점검 기록"));
			StackPanel list = new StackPanel();
			for (int i = hist.Count - 1; i >= 0; i--)
			{
				HistoryEntry h = hist[i];
				HistoryEntry prev = i > 0 ? hist[i - 1] : null;
				if (list.Children.Count > 0) list.Children.Add(Ui.Divider());

				Grid g = new Grid();
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
				g.ColumnDefinitions.Add(new ColumnDefinition());
				g.Children.Add(Ui.Text(h.Time, 13, false, "TextPri"));
				Border pb = Ui.Badge(h.Percent + "%", h.Percent >= 100 ? "pass" : (h.Percent >= 70 ? "warn" : "fail")); Grid.SetColumn(pb, 1); g.Children.Add(pb);
				TextBlock cnt = Ui.Text("정상 " + h.Secure + " / " + h.Total, 12.5, false, "TextSec"); Grid.SetColumn(cnt, 2); g.Children.Add(cnt);

				if (prev != null)
				{
					List<string> better = new List<string>(), worse = new List<string>();
					foreach (var kv in h.Items)
					{
						bool was;
						if (!prev.Items.TryGetValue(kv.Key, out was)) continue;
						string nm = h.Names.ContainsKey(kv.Key) ? h.Names[kv.Key] : kv.Key;
						if (kv.Value && !was) better.Add(nm); else if (!kv.Value && was) worse.Add(nm);
					}
					StackPanel d = new StackPanel { Orientation = Orientation.Horizontal };
					if (better.Count > 0) { Border b = Ui.Badge("개선 " + better.Count, "pass"); b.ToolTip = string.Join("\n", better); d.Children.Add(b); }
					if (worse.Count > 0) { Border b = Ui.Badge("악화 " + worse.Count, "fail"); b.Margin = new Thickness(8, 0, 0, 0); b.ToolTip = string.Join("\n", worse); d.Children.Add(b); }
					Grid.SetColumn(d, 3); g.Children.Add(d);
				}
				list.Children.Add(Ui.HoverRow(g, new Thickness(20, 11, 20, 11)));
			}
			Border card = Ui.Card(list, 0);
			Body.Children.Add(card);

			Button clear = Ui.Btn("점검 이력 지우기", "Ghost", () =>
			{
				if (!DialogWindow.Confirm(Host, "점검 이력 지우기", "저장된 점검 이력을 모두 삭제합니다. (변경 이력은 유지됩니다)", "삭제", true)) return;
				History.Clear();
				var _ = Host.ReloadCurrentAsync();
			});
			clear.HorizontalAlignment = HorizontalAlignment.Left; clear.Margin = new Thickness(0, 14, 0, 0);
			Body.Children.Add(clear);
		}

		private void RenderJournal(List<JournalEntry> journal)
		{
			if (journal.Count == 0)
			{
				Body.Children.Add(Ui.Card(Ui.Empty("변경 이력이 없어요", "이 프로그램으로 설정을 바꾸면 여기에 기록되고, 이전 값으로 되돌릴 수 있습니다."), 0));
				return;
			}

			StackPanel list = new StackPanel();
			foreach (JournalEntry e in journal)
			{
				if (list.Children.Count > 0) list.Children.Add(Ui.Divider());
				Grid g = new Grid();
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
				g.ColumnDefinitions.Add(new ColumnDefinition());
				g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });

				g.Children.Add(Ui.Text(e.Time, 12.5, false, "TextSec"));
				StackPanel t = new StackPanel { Margin = new Thickness(0, 0, 14, 0) };
				t.Children.Add(Ui.Text(e.Title, 13.5, true, e.Undone ? "TextSec" : "TextPri"));
				TextBlock d = Ui.Text(e.Detail, 12, false, "TextSec", true); d.Margin = new Thickness(0, 3, 0, 0);
				t.Children.Add(d);
				if (e.Undone && !string.IsNullOrEmpty(e.UndoNote)) { TextBlock n = Ui.Text(e.UndoNote, 11.5, false, "Warning", true); n.Margin = new Thickness(0, 3, 0, 0); t.Children.Add(n); }
				Grid.SetColumn(t, 1); g.Children.Add(t);

				UIElement action;
				if (e.Undone) action = Ui.Badge("되돌림", "na");
				else if (Fixes.CanUndo(e))
				{
					string id = e.Id; string title = e.Title;
					Button u = Ui.Btn("되돌리기", "Mini", () => Undo(id, title));
					u.HorizontalAlignment = HorizontalAlignment.Right;
					action = u;
				}
				else action = Ui.Badge("-", "na");
				Grid.SetColumn(action, 2);
				if (action is FrameworkElement) ((FrameworkElement)action).HorizontalAlignment = HorizontalAlignment.Right;
				g.Children.Add(action);
				list.Children.Add(Ui.HoverRow(g, new Thickness(20, 13, 20, 13)));
			}
			Body.Children.Add(Ui.Card(list, 0));
		}

		private async void Undo(string id, string title)
		{
			if (!DialogWindow.Confirm(Host, "되돌리기", "'" + title + "' 변경을 이전 값으로 되돌립니다.", "되돌리기")) return;
			Host.SetBusy(true);
			FixResult r = await Task.Run(() => Fixes.Undo(id));
			Host.SetBusy(false);
			Host.Toast(r.Message, r.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}
	}
	#endregion

	#region 환경 설정
	public class SettingsPage : PageBase
	{
		public override string MenuId { get { return "Setting"; } }
		public override string Title { get { return "환경 설정"; } }
		public override string Subtitle { get { return "시스템 설정 · 권한 및 동작 제어"; } }
		public override bool CanApply { get { return true; } }

		private static readonly Dictionary<string, string> Names = new Dictionary<string, string>
		{
			{ "Dashboard", "메인 대시보드" }, { "Information", "PC 정보" }, { "PasswordPolicy", "암호 정책" }, { "UserAccount", "로컬 계정" },
			{ "EventAudit", "감사 정책" }, { "PrivilegeRight", "사용자 권한 할당" }, { "EventLogPolicy", "이벤트 로그 정책" },
			{ "NetworkSecurity", "네트워크 보안" }, { "NetBIOS", "NetBIOS 설정" }, { "Setting", "환경 설정" },
			{ "MinLen", "최소 암호 길이" }, { "Complexity", "암호 복잡성" }, { "MaxAge", "최대 암호 사용 기간" }, { "MinAge", "최소 암호 사용 기간" }, { "History", "최근 암호 기억" },
			{ "AuditObjectAccess", "개체 액세스" }, { "AuditAccountManage", "계정 관리" }, { "AuditAccountLogon", "계정 로그온" }, { "AuditPrivilegeUse", "권한 사용" },
			{ "AuditDSAccess", "DS 액세스" }, { "AuditLogonEvents", "로그온/로그오프" }, { "AuditSystemEvents", "시스템" }, { "AuditPolicyChange", "정책 변경" }, { "AuditProcessTracking", "세부 추적" },
		};

		private class MenuRow { public string Id; public CheckBox Score, Enable, Refresh, Edit; public Dictionary<string, CheckBox> Options = new Dictionary<string, CheckBox>(); }
		private readonly List<MenuRow> m_rows = new List<MenuRow>();
		private TextBox m_capture;

		public override Task LoadAsync()
		{
			Body.Children.Clear();
			m_rows.Clear();
			ConfigManager.Instance.LoadConfig();

			// ── 화면 ──
			StackPanel appear = new StackPanel();
			appear.Children.Add(Ui.Text("테마", 13, true));
			StackPanel seg = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0) };
			foreach (var th in new[] { new { Dark = true, T = "다크" }, new { Dark = false, T = "라이트" } })
			{
				bool dark = th.Dark;
				RadioButton rb = new RadioButton { Content = th.T, GroupName = "theme", IsChecked = ThemeManager.IsDark == dark, Margin = new Thickness(0, 0, 6, 0) };
				rb.SetResourceReference(FrameworkElement.StyleProperty, "SegmentButton");
				rb.Checked += (s, e) =>
				{
					if (ThemeManager.IsDark == dark) return;
					ThemeManager.Apply(dark);
					UserPrefs p = UserPrefs.Load(); p.Theme = dark ? "dark" : "light"; p.Save();
				};
				seg.Children.Add(rb);
			}
			appear.Children.Add(seg);
			Body.Children.Add(Ui.Card(appear, 20));

			// ── 캡처 저장 경로 ──
			StackPanel cap = new StackPanel();
			cap.Children.Add(Ui.Text("캡처 저장 폴더", 13, true));
			TextBlock ch = Ui.Text("장치 관리자 캡처 / PC 정보 캡처 / 정품 인증 화면 / 리포트가 저장될 폴더입니다. 비워 두면 바탕화면, 상대 경로는 실행 파일 기준입니다.", 12, false, "TextSec", true);
			ch.Margin = new Thickness(0, 4, 0, 10);
			cap.Children.Add(ch);
			Grid row = new Grid();
			row.ColumnDefinitions.Add(new ColumnDefinition());
			row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			m_capture = new TextBox { Text = ConfigManager.Instance.CaptureDir };
			m_capture.SetResourceReference(FrameworkElement.StyleProperty, "InputBox");
			row.Children.Add(Ui.WithHint(m_capture, "비워 두면 바탕화면에 저장됩니다"));
			Button browse = Ui.Btn("폴더 선택", "Ghost", Browse, "");
			browse.Margin = new Thickness(8, 0, 0, 0);
			Grid.SetColumn(browse, 1);
			row.Children.Add(browse);
			cap.Children.Add(row);
			Border capCard = Ui.Card(cap, 20);
			capCard.Margin = new Thickness(0, 14, 0, 0);
			Body.Children.Add(capCard);

			// ── 메뉴별 설정 ──
			Body.Children.Add(Ui.SectionTitle("메뉴별 점검 / 동작"));
			StackPanel root = new StackPanel();
			Grid head = RowGrid();
			string[] heads = { "메뉴", "점수 반영", "활성", "새로고침", "편집(적용)" };
			for (int i = 0; i < heads.Length; i++) { TextBlock t = Ui.Text(heads[i], 11.5, true, "TextSec"); Grid.SetColumn(t, i); head.Children.Add(t); }
			head.Margin = new Thickness(20, 12, 20, 10);
			root.Children.Add(head);

			foreach (MenuConfig cfg in ConfigManager.Instance.Menus.Values)
			{
				root.Children.Add(Ui.Divider());
				MenuRow mr = new MenuRow { Id = cfg.MenuId };
				Grid g = RowGrid();
				TextBlock name = Ui.Text(Names.ContainsKey(cfg.MenuId) ? Names[cfg.MenuId] : cfg.MenuId, 13.5, true);
				name.Margin = new Thickness(21, 0, 0, 0);   // 아코디언 화살표 자리만큼 띄워 메뉴 이름을 맞춘다
				g.Children.Add(name);
				mr.Score = Sw(cfg.UseScore); mr.Enable = Sw(cfg.Enable); mr.Refresh = Sw(cfg.AllowRefresh); mr.Edit = Sw(cfg.AllowEdit);
				CheckBox[] cbs = { mr.Score, mr.Enable, mr.Refresh, mr.Edit };
				for (int i = 0; i < cbs.Length; i++) { Grid.SetColumn(cbs[i], i + 1); g.Children.Add(cbs[i]); }
				Border main = Ui.HoverRow(g, new Thickness(20, 12, 20, 12));
				root.Children.Add(main);
				m_rows.Add(mr);
				if (cfg.Options.Count == 0) continue;

				// 하위 점검 항목이 있는 메뉴: 카드 안에서 접고 펼치는 영역으로 구분
				StackPanel subRows = new StackPanel();
				Border subBox = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Margin = new Thickness(12, 0, 12, 12), Padding = new Thickness(0, 4, 0, 4), Child = subRows };
				subBox.SetResourceReference(Border.BackgroundProperty, "BgPanel");
				subBox.SetResourceReference(Border.BorderBrushProperty, "BorderBrush1");
				root.Children.Add(subBox);
				g.Children.RemoveAt(0);
				g.Children.Add(AccordionHeader(cfg.MenuId, cfg.Options.Count, main, subBox));

				foreach (KeyValuePair<string, bool> opt in cfg.Options)
				{
					Grid og = RowGrid();
					TextBlock n = Ui.Text(Names.ContainsKey(opt.Key) ? Names[opt.Key] : opt.Key, 12.5, false, "TextSec");
					n.Margin = new Thickness(21, 0, 0, 0);
					og.Children.Add(n);
					CheckBox ob = Sw(opt.Value);
					Grid.SetColumn(ob, 2);
					og.Children.Add(ob);
					TextBlock hint = Ui.Text("점검", 11.5, false, "TextDis"); Grid.SetColumn(hint, 1); hint.HorizontalAlignment = HorizontalAlignment.Left;
					og.Children.Add(hint);
					// 좌우 7 = 바깥 행(20)에서 영역 여백(12)과 테두리(1)를 뺀 값: 스위치 열이 맞는다
					subRows.Children.Add(Ui.HoverRow(og, new Thickness(7, 7, 7, 7)));
					mr.Options[opt.Key] = ob;
				}
			}
			Body.Children.Add(Ui.Card(root, 0));

			TextBlock foot = Ui.Text("설정 파일: " + AppPaths.ConfigPath + "\n이력 / 변경 기록: " + AppPaths.DataDir, 11.5, false, "TextDis", true);
			foot.Margin = new Thickness(4, 14, 0, 0);
			Body.Children.Add(foot);
			return Task.FromResult(0);
		}

		/// <summary>펼쳐 둔 메뉴 ID (적용 후 화면을 다시 그려도 유지)</summary>
		private readonly HashSet<string> m_expanded = new HashSet<string>();

		/// <summary>메뉴 이름 자리의 접기/펼치기 버튼. 행의 빈 곳을 눌러도 같이 동작한다.</summary>
		private ToggleButton AccordionHeader(string menuId, int count, Border row, UIElement body)
		{
			TextBlock arrow = Ui.Text("", 10, false, "TextSec");
			arrow.FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
			arrow.VerticalAlignment = VerticalAlignment.Center;
			arrow.Width = 21;
			TextBlock num = Ui.Text(count + "개 항목", 11.5, false, "TextDis");
			num.Margin = new Thickness(8, 0, 0, 0);
			num.VerticalAlignment = VerticalAlignment.Center;

			StackPanel content = new StackPanel { Orientation = Orientation.Horizontal };
			content.Children.Add(arrow);
			content.Children.Add(Ui.Text(Names.ContainsKey(menuId) ? Names[menuId] : menuId, 13.5, true));
			content.Children.Add(num);

			ToggleButton head = new ToggleButton { Content = content, HorizontalAlignment = HorizontalAlignment.Left };
			head.SetResourceReference(FrameworkElement.StyleProperty, "AccordionHeader");

			Action<bool> show = open =>
			{
				arrow.Text = open ? "\uE70D" : "\uE76C";
				body.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
				if (open) m_expanded.Add(menuId); else m_expanded.Remove(menuId);
			};
			head.IsChecked = m_expanded.Contains(menuId);
			show(head.IsChecked == true);
			head.Checked += (s, e) => show(true);
			head.Unchecked += (s, e) => show(false);
			row.Cursor = System.Windows.Input.Cursors.Hand;
			row.MouseLeftButtonUp += (s, e) => head.IsChecked = head.IsChecked != true;
			return head;
		}

		private static CheckBox Sw(bool on)
		{
			CheckBox c = new CheckBox { IsChecked = on, HorizontalAlignment = HorizontalAlignment.Left };
			c.SetResourceReference(FrameworkElement.StyleProperty, "ToggleSwitch");
			return c;
		}

		private static Grid RowGrid()
		{
			Grid g = new Grid();
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 200 });
			for (int i = 0; i < 4; i++) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
			return g;
		}

		private void Browse()
		{
			using (System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog())
			{
				dlg.Description = "캡처 이미지를 저장할 폴더를 선택하세요.";
				try { dlg.SelectedPath = ConfigManager.ResolveDirectory(m_capture.Text.Trim()); } catch { }
				if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) m_capture.Text = dlg.SelectedPath;
			}
		}

		public override Task ApplyAsync()
		{
			try
			{
				string dir = m_capture.Text.Trim();
				if (dir.Length > 0)
				{
					try { System.IO.Directory.CreateDirectory(ConfigManager.ResolveDirectory(dir)); }
					catch (Exception ex) { DialogWindow.Info(Host, "저장 경로 오류", "캡처 저장 경로를 사용할 수 없습니다.\n" + ex.Message); return Task.FromResult(0); }
				}
				ConfigManager cm = ConfigManager.Instance;
				cm.CaptureDir = dir;

				foreach (MenuRow r in m_rows)
				{
					MenuConfig c;
					if (!cm.Menus.TryGetValue(r.Id, out c)) continue;
					c.UseScore = r.Score.IsChecked == true;
					c.Enable = r.Enable.IsChecked == true;
					c.AllowRefresh = r.Refresh.IsChecked == true;
					c.AllowEdit = r.Edit.IsChecked == true;
					foreach (KeyValuePair<string, CheckBox> o in r.Options) c.Options[o.Key] = o.Value.IsChecked == true;
				}
				// 환경 설정 자체를 끄면 되돌릴 방법이 없으므로 항상 켠 상태를 유지한다
				MenuConfig self;
				if (cm.Menus.TryGetValue("Setting", out self)) { self.Enable = true; self.AllowEdit = true; }

				cm.SaveConfig();
				Host.RebuildNav();
				Host.Toast("설정이 저장되었습니다.\n메뉴 변경은 즉시 반영됩니다.", "success");
			}
			catch (Exception ex) { Host.Toast("설정 저장 중 오류: " + ex.Message, "error"); }
			return Task.FromResult(0);
		}
	}
	#endregion
}
