using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PC_Setting_AI
{
	#region 암호 정책
	public class PasswordPage : PageBase
	{
		public override string MenuId { get { return "PasswordPolicy"; } }
		public override string Title { get { return "암호 정책"; } }
		public override string Subtitle { get { return "계정 정책"; } }
		public override bool NeedsAdmin { get { return true; } }
		public override bool CanApply { get { return true; } }

		private class Row
		{
			public string Key, Label, Hint, Standard;
			public NumberBox Num;
			public CheckBox Toggle;
			public Border Badge;
			public bool Enabled;
		}
		private readonly List<Row> m_rows = new List<Row>();
		private PasswordPolicy m_current;

		public override async Task LoadAsync()
		{
			ShowLoading(5);
			PasswordPolicy p = IsAdmin ? await Task.Run(() => PasswordPolicyService.Get()) : null;
			m_current = p;
			Render(p);
		}

		private void Render(PasswordPolicy p)
		{
			Body.Children.Clear();
			m_rows.Clear();
			MenuConfig cfg = ConfigManager.Instance.GetConfig(MenuId);
			bool ready = p != null && p.Loaded;

			StackPanel root = new StackPanel();
			root.Children.Add(MakeRow("MinLen", "최소 암호 길이", "암호에 필요한 최소 문자 수", "8자 이상", cfg.IsOptionOn("MinLen", true), ready, p, () => p.MinLength, v => { }, 0, 128, "자", ready && p.MinLengthSecure));
			root.Children.Add(Ui.Divider());
			root.Children.Add(MakeRow("Complexity", "암호는 복잡성을 만족해야 함", "영문 대/소문자, 숫자, 특수문자 중 3종류 이상 사용", "사용", cfg.IsOptionOn("Complexity", true), ready, p, null, null, 0, 1, null, ready && p.Complexity));
			root.Children.Add(Ui.Divider());
			root.Children.Add(MakeRow("MaxAge", "최대 암호 사용 기간", "0 = 만료 없음", "1~90일", cfg.IsOptionOn("MaxAge", false), ready, p, () => p.MaxAge, v => { }, 0, 999, "일", ready && p.MaxAgeSecure));
			root.Children.Add(Ui.Divider());
			root.Children.Add(MakeRow("MinAge", "최소 암호 사용 기간", "암호를 변경하기 전에 사용해야 하는 최소 일수", "1일 이상", cfg.IsOptionOn("MinAge", false), ready, p, () => p.MinAge, v => { }, 0, 998, "일", ready && p.MinAgeSecure));
			root.Children.Add(Ui.Divider());
			root.Children.Add(MakeRow("History", "최근 암호 기억", "재사용을 막을 이전 암호의 개수", "1개 이상", cfg.IsOptionOn("History", false), ready, p, () => p.History, v => { }, 0, 24, "개", ready && p.HistorySecure));
			Body.Children.Add(Ui.Card(root, 0));

			TextBlock hint = Ui.Text(IsAdmin
				? "점검 대상(켜진 항목)만 값을 바꿀 수 있고, 꺼진 항목은 N/A 로 표시되며 시스템에서 변경되지 않습니다. 점검 대상은 [환경 설정]에서 바꿀 수 있습니다."
				: "관리자 권한이 없어 현재 값을 조회할 수 없습니다.", 12, false, "TextSec", true);
			hint.Margin = new Thickness(4, 12, 0, 0);
			Body.Children.Add(hint);
		}

		private UIElement MakeRow(string key, string label, string hint, string standard, bool enabled, bool ready, PasswordPolicy p,
			Func<int> getter, Action<int> unused, int min, int max, string unit, bool secure)
		{
			Row r = new Row { Key = key, Label = label, Hint = hint, Standard = standard, Enabled = enabled && ready };
			Grid g = new Grid { Margin = new Thickness(0) };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });

			StackPanel name = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
			name.Children.Add(Ui.Text(label, 13.5, true));
			TextBlock h = Ui.Text(hint, 12, false, "TextSec", true); h.Margin = new Thickness(0, 3, 0, 0);
			name.Children.Add(h);
			g.Children.Add(name);

			FrameworkElement input;
			if (key == "Complexity")
			{
				CheckBox cb = new CheckBox { Content = null, IsChecked = ready && p.Complexity, IsEnabled = r.Enabled, HorizontalAlignment = HorizontalAlignment.Left };
				cb.SetResourceReference(FrameworkElement.StyleProperty, "ToggleSwitch");
				r.Toggle = cb;
				input = cb;
			}
			else
			{
				NumberBox nb = new NumberBox(min, max) { IsEnabled = r.Enabled, HorizontalAlignment = HorizontalAlignment.Left };
				if (ready) nb.Value = getter();
				r.Num = nb;
				StackPanel inp = new StackPanel { Orientation = Orientation.Horizontal };
				inp.Children.Add(nb);
				if (unit != null) { TextBlock u = Ui.Text(unit, 12.5, false, "TextSec"); u.Margin = new Thickness(8, 0, 0, 0); inp.Children.Add(u); }
				input = inp;
			}
			Grid.SetColumn(input, 1); input.VerticalAlignment = VerticalAlignment.Center;
			g.Children.Add(input);

			TextBlock std = Ui.Text(standard, 12.5, false, "TextSec"); Grid.SetColumn(std, 2);
			g.Children.Add(std);

			Border badge = !r.Enabled ? Ui.Badge("N/A", "na") : Ui.StatusBadge(secure);
			Grid.SetColumn(badge, 3);
			g.Children.Add(badge);
			r.Badge = badge;
			m_rows.Add(r);
			return Ui.HoverRow(g, new Thickness(20, 16, 20, 16));
		}

		public override async Task ApplyAsync()
		{
			if (!IsAdmin) { DialogWindow.Info(Host, "관리자 권한 필요", "관리자 권한으로 실행해야 암호 정책을 적용할 수 있습니다."); return; }
			if (m_current == null || !m_current.Loaded) { Host.Toast("현재 값을 조회하지 못해 적용할 수 없습니다. 새로고침 후 다시 시도해 주세요.", "warn"); return; }

			Func<string, Row> find = k => m_rows.First(r => r.Key == k);
			PasswordPolicy after = m_current.Clone();
			Row minLen = find("MinLen"), cx = find("Complexity"), maxAge = find("MaxAge"), minAge = find("MinAge"), hist = find("History");

			// 비었거나 숫자가 아니거나 범위를 벗어난 입력은 임의의 값으로 바꿔 적용하지 않고 거부한다
			foreach (Row row in m_rows.Where(x => x.Enabled && x.Num != null))
				if (!row.Num.IsValid)
				{
					Host.Toast("'" + row.Label + "' 값이 올바르지 않습니다. " + row.Num.RangeText + " 사이의 숫자를 입력해 주세요.", "warn");
					row.Num.Box.Focus();
					return;
				}

			if (minLen.Enabled) after.MinLength = minLen.Num.Value;
			if (cx.Enabled) after.Complexity = cx.Toggle.IsChecked == true;
			if (maxAge.Enabled) after.MaxAge = maxAge.Num.Value;
			if (minAge.Enabled) after.MinAge = minAge.Num.Value;
			if (hist.Enabled) after.History = hist.Num.Value;

			PasswordPolicy before = m_current;
			string invalid = Fixes.ValidatePassword(after, minLen.Enabled, maxAge.Enabled, minAge.Enabled);
			if (invalid != null) { Host.Toast(invalid, "warn"); return; }

			List<string> changes = Fixes.PasswordChanges(before, after, minLen.Enabled, cx.Enabled, maxAge.Enabled, minAge.Enabled, hist.Enabled);
			if (changes.Count == 0) { Host.Toast("변경된 항목이 없습니다.", "info"); return; }

			bool weaker = (minLen.Enabled && after.MinLength < before.MinLength) || (cx.Enabled && before.Complexity && !after.Complexity)
				|| (maxAge.Enabled && (after.MaxAge == 0 || (before.MaxAge > 0 && after.MaxAge > before.MaxAge)))
				|| (minAge.Enabled && after.MinAge < before.MinAge) || (hist.Enabled && after.History < before.History);
			if (!DialogWindow.Confirm(Host, "암호 정책 변경",
				"다음 항목을 변경합니다.\n\n• " + string.Join("\n• ", changes) +
				(weaker ? "\n\n※ 일부 항목이 이전보다 보안 수준을 낮추는 방향입니다." : "") +
				"\n\n모든 변경은 [이력 / 되돌리기]에 기록됩니다.", "적용", weaker)) return;

			FixResult r = await Task.Run(() => Fixes.ApplyPassword(before, after, minLen.Enabled, cx.Enabled, maxAge.Enabled, minAge.Enabled, hist.Enabled));
			Host.Toast(r.Ok ? "수정된 암호 정책이 성공적으로 적용되었습니다." : r.Message, r.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}
	}
	#endregion

	#region 감사 정책
	public class AuditPage : PageBase
	{
		public override string MenuId { get { return "EventAudit"; } }
		public override string Title { get { return "감사 정책"; } }
		public override string Subtitle { get { return "로컬 정책"; } }
		public override bool NeedsAdmin { get { return true; } }
		public override bool CanApply { get { return true; } }

		private class Row { public AuditDef Def; public CheckBox Managed, Success, Failure; }
		private readonly List<Row> m_rows = new List<Row>();
		private AuditState m_state;

		public override async Task LoadAsync()
		{
			ShowLoading(6);
			AuditState st = IsAdmin ? await Task.Run(() => EventAuditService.Get()) : null;
			m_state = st;
			Render(st);
		}

		private static CheckBox Switch(bool on, bool enabled)
		{
			CheckBox c = new CheckBox { IsChecked = on, IsEnabled = enabled, HorizontalAlignment = HorizontalAlignment.Left };
			c.SetResourceReference(FrameworkElement.StyleProperty, "ToggleSwitch");
			return c;
		}

		private void Render(AuditState st)
		{
			Body.Children.Clear();
			m_rows.Clear();
			MenuConfig cfg = ConfigManager.Instance.GetConfig(MenuId);
			bool ready = st != null && st.Loaded;

			StackPanel root = new StackPanel();
			Grid head = RowGrid();
			string[] heads = { "감사 항목", "점검 대상", "성공", "실패", "권장 기준", "상태" };
			for (int i = 0; i < heads.Length; i++) { TextBlock t = Ui.Text(heads[i], 11.5, true, "TextSec"); Grid.SetColumn(t, i); head.Children.Add(t); }
			head.Margin = new Thickness(20, 12, 20, 10);
			root.Children.Add(head);

			foreach (AuditDef d in EventAuditService.Defs)
			{
				root.Children.Add(Ui.Divider());
				bool defaultOn = d.Key == "AuditAccountManage" || d.Key == "AuditAccountLogon" || d.Key == "AuditLogonEvents" || d.Key == "AuditSystemEvents" || d.Key == "AuditPolicyChange";
				bool managed = cfg.IsOptionOn(d.Key, defaultOn);
				int f = ready ? st.Get(d.Key) : 0;

				Row row = new Row { Def = d };
				Grid g = RowGrid();
				StackPanel name = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
				name.Children.Add(Ui.Text(d.Label, 13.5, true));
				if (d.ReadGuid == null) { TextBlock n = Ui.Text("현재 값을 조회할 수 없어 점검에서 제외됩니다", 11.5, false, "TextSec"); n.Margin = new Thickness(0, 2, 0, 0); name.Children.Add(n); }
				g.Children.Add(name);

				row.Managed = Switch(managed, ready); Grid.SetColumn(row.Managed, 1);
				row.Success = Switch((f & 1) != 0, ready && managed); Grid.SetColumn(row.Success, 2);
				row.Failure = Switch((f & 2) != 0, ready && managed); Grid.SetColumn(row.Failure, 3);
				CheckBox m = row.Managed, s = row.Success, fl = row.Failure;
				m.Checked += (a, b) => { s.IsEnabled = true; fl.IsEnabled = true; };
				m.Unchecked += (a, b) => { s.IsEnabled = false; fl.IsEnabled = false; };
				g.Children.Add(row.Managed); g.Children.Add(row.Success); g.Children.Add(row.Failure);

				TextBlock std = Ui.Text(d.Standard, 12.5, false, "TextSec"); Grid.SetColumn(std, 4); g.Children.Add(std);
				Border badge = (!ready || d.Required == 0 || !managed) ? Ui.Badge(d.Required == 0 ? "-" : "N/A", "na") : Ui.StatusBadge((f & d.Required) == d.Required);
				Grid.SetColumn(badge, 5); g.Children.Add(badge);

				m_rows.Add(row);
				root.Children.Add(Ui.HoverRow(g, new Thickness(20, 13, 20, 13)));
			}
			Body.Children.Add(Ui.Card(root, 0));

			TextBlock hint = Ui.Text(IsAdmin
				? "'점검 대상'을 끄면 해당 항목은 점수 집계와 시스템 적용에서 제외됩니다. 적용 시 변경된 항목만 auditpol 로 설정하고, 변경 이력에 기록됩니다."
				: "관리자 권한이 없어 현재 감사 정책을 조회할 수 없습니다.", 12, false, "TextSec", true);
			hint.Margin = new Thickness(4, 12, 0, 0);
			Body.Children.Add(hint);
		}

		private static Grid RowGrid()
		{
			Grid g = new Grid();
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 180 });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(110) });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });
			return g;
		}

		public override async Task ApplyAsync()
		{
			if (!IsAdmin) { DialogWindow.Info(Host, "관리자 권한 필요", "관리자 권한으로 실행해야 감사 정책을 적용할 수 있습니다."); return; }
			if (m_state == null || !m_state.Loaded) { Host.Toast("현재 값을 조회하지 못해 적용할 수 없습니다.", "warn"); return; }

			if (IsSecurityPolicyEditorRunning())
			{
				DialogWindow.Info(Host, "적용 불가", "로컬 보안 정책 창을 닫은 후 다시 시도해 주세요.");
				return;
			}

			MenuConfig cfg = ConfigManager.Instance.GetConfig(MenuId);
			Dictionary<string, int> changes = new Dictionary<string, int>();
			foreach (Row r in m_rows)
			{
				bool managed = r.Managed.IsChecked == true;
				cfg.Options[r.Def.Key] = managed;               // 점검 대상 여부는 Config.xml 에 저장
				if (!managed) continue;
				int flags = (r.Success.IsChecked == true ? 1 : 0) | (r.Failure.IsChecked == true ? 2 : 0);
				changes[r.Def.Key] = flags;
			}
			ConfigManager.Instance.SaveConfig();

			AuditState before = m_state;
			FixResult res = await Task.Run(() => Fixes.ApplyAudit(before, changes));
			Host.Toast(res.Ok ? (res.Message == "변경된 항목이 없습니다." ? "감사 정책 설정(Config)이 저장되었습니다.\n(시스템 정책은 변경된 항목이 없습니다.)" : "시스템 감사 정책 및 설정이 모두 적용되었습니다.") : res.Message, res.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}

		private static bool IsSecurityPolicyEditorRunning()
		{
			foreach (System.Diagnostics.Process p in System.Diagnostics.Process.GetProcessesByName("mmc"))
			{
				try
				{
					string t = p.MainWindowTitle.ToLowerInvariant();
					if (t.Contains("로컬 보안 정책") || t.Contains("local security policy")) return true;
				}
				catch { }
			}
			return false;
		}
	}
	#endregion

	#region 사용자 권한 할당
	public class PrivilegesPage : PageBase
	{
		public override string MenuId { get { return "PrivilegeRight"; } }
		public override string Title { get { return "사용자 권한 할당"; } }
		public override string Subtitle { get { return "로컬 정책"; } }
		public override bool NeedsAdmin { get { return true; } }

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get { yield return new HeaderAction { Text = "로컬 보안 정책 열기", Icon = "", Click = OpenEditor }; }
		}

		public override async Task LoadAsync()
		{
			ShowLoading(6);
			List<PrivilegeItem> items = IsAdmin ? await Task.Run(() => PrivilegeRightsService.Get()) : new List<PrivilegeItem>();
			Body.Children.Clear();
			List<Check> checks = PrivilegeRightsService.GetChecks(items);
			if (!IsAdmin) Body.Children.Add(Ui.Card(Ui.Empty("조회할 수 없습니다", "관리자 권한으로 다시 실행하면 사용자 권한 할당 현황을 볼 수 있습니다."), 0));
			else
			{
				Body.Children.Add(Ui.CheckTable(checks, null, false, false));
				TextBlock hint = Ui.Text("권한 변경은 계정 잠금 위험이 있어 자동 조치하지 않습니다. 권장 기준을 벗어난 계정은 항목 아래에 표시됩니다. [로컬 보안 정책 열기]에서 직접 수정한 뒤 새로고침하세요.", 12, false, "TextSec", true);
				hint.Margin = new Thickness(4, 12, 0, 0);
				Body.Children.Add(hint);
			}
		}

		private void OpenEditor()
		{
			if (!DialogWindow.Confirm(Host, "설정 변경 안내",
				"설정을 변경하기 위해 로컬 보안 정책 창을 여시겠습니까?\n\n[보안 설정] → [로컬 정책] → [사용자 권한 할당] 메뉴에서 수정하세요.\n수정 후 다시 [새로고침] 버튼을 눌러주세요.", "열기")) return;
			string err = Proc.Open("mmc.exe", "secpol.msc");
			if (err != null) Host.Toast("편집기를 열 수 없습니다: " + err, "error");
		}
	}
	#endregion

	#region 로컬 계정
	public class AccountsPage : PageBase
	{
		public override string MenuId { get { return "UserAccount"; } }
		public override string Title { get { return "로컬 계정 보안"; } }
		public override string Subtitle { get { return "계정 정책"; } }

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get { yield return new HeaderAction { Text = "로컬 사용자 및 그룹", Icon = "", Click = () => { string e = Proc.Open("mmc.exe", "lusrmgr.msc"); if (e != null) Host.Toast("열 수 없습니다: " + e, "error"); } }; }
		}

		public override async Task LoadAsync()
		{
			ShowLoading(3);
			List<Check> checks = await Task.Run(() => LocalAccountService.GetChecks());
			Body.Children.Clear();
			Body.Children.Add(Ui.CheckTable(checks, RunFix, false, CanEdit));
			TextBlock hint = Ui.Text("[조치] 는 관리자 권한이 필요하며 변경 이력에서 되돌릴 수 있습니다. Administrator 계정 이름은 권장값(APS)이 기본 입력됩니다.", 12, false, "TextSec", true);
			hint.Margin = new Thickness(4, 12, 0, 0);
			Body.Children.Add(hint);
		}
	}
	#endregion

	#region 이벤트 로그
	public class EventLogPage : PageBase
	{
		public override string MenuId { get { return "EventLogPolicy"; } }
		public override string Title { get { return "이벤트 로그 정책"; } }
		public override string Subtitle { get { return "컴퓨터 관리"; } }

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get { yield return new HeaderAction { Text = "이벤트 뷰어", Icon = "", Click = () => { string e = Proc.Open("eventvwr.msc"); if (e != null) Host.Toast("열 수 없습니다: " + e, "error"); } }; }
		}

		public override async Task LoadAsync()
		{
			ShowLoading(4);
			EventLogInfo info = await Task.Run(() => EventLogService.Get());
			Body.Children.Clear();

			StackPanel sp = new StackPanel();
			sp.Children.Add(Ui.KeyValue("로그 이름", info.LogName));
			sp.Children.Add(Ui.KeyValue("로그 파일 경로", info.LogPath));
			sp.Children.Add(Ui.KeyValue("최대 로그 크기", info.MaxSize));
			Body.Children.Add(Ui.Card(sp, 20));

			Body.Children.Add(Ui.SectionTitle("보관 정책 점검"));
			Body.Children.Add(Ui.CheckTable(EventLogService.GetChecks(info), RunFix, false, CanEdit));
		}
	}
	#endregion

	#region 네트워크 보안
	public class NetworkPage : PageBase
	{
		public override string MenuId { get { return "NetworkSecurity"; } }
		public override string Title { get { return "네트워크 보안"; } }
		public override string Subtitle { get { return "컴퓨터 관리"; } }

		public override IEnumerable<HeaderAction> ExtraActions
		{
			get
			{
				yield return new HeaderAction { Text = "공유 폴더", Icon = "", Click = () => { string e = Proc.Open("mmc.exe", "fsmgmt.msc"); if (e != null) Host.Toast("열 수 없습니다: " + e, "error"); } };
				yield return new HeaderAction { Text = "레지스트리", Icon = "", Click = OpenRegedit };
			}
		}

		private void OpenRegedit()
		{
			if (!DialogWindow.Confirm(Host, "보안 설정 변경", "관련 설정 도구인 레지스트리 편집기(regedit)를 실행하시겠습니까?", "실행")) return;
			string e = Proc.Open("regedit.exe");
			if (e != null) Host.Toast("실행 오류: " + e, "error");
		}

		public override async Task LoadAsync()
		{
			ShowLoading(4);
			List<Check> checks = await Task.Run(() => NetworkSecurityService.GetChecks());
			Body.Children.Clear();
			Body.Children.Add(Ui.CheckTable(checks, RunFix, false, CanEdit));
			TextBlock hint = Ui.Text("NetBIOS over TCP/IP 는 어댑터별로 [NetBIOS 설정] 메뉴에서 세밀하게 바꿀 수 있습니다.", 12, false, "TextSec", true);
			hint.Margin = new Thickness(4, 12, 0, 0);
			Body.Children.Add(hint);
		}
	}
	#endregion
}
