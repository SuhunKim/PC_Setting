using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace PC_Setting_AI
{
	/// <summary>머리말 오른쪽에 표시되는 추가 동작 버튼</summary>
	public class HeaderAction
	{
		public string Text;
		public string Icon;
		public string Style = "Ghost";
		public Action Click;
	}

	/// <summary>모든 화면의 공통 뼈대. 제목/부제, 새로고침/적용 연결, 로딩(스켈레톤) 처리를 맡는다.</summary>
	public abstract class PageBase : UserControl
	{
		public MainWindow Host;

		/// <summary>Config.xml 의 Menu ID</summary>
		public abstract string MenuId { get; }
		public abstract string Title { get; }
		public abstract string Subtitle { get; }

		/// <summary>관리자 권한이 있어야 조회/적용이 가능한 화면이면 true (배너 표시)</summary>
		public virtual bool NeedsAdmin { get { return false; } }
		/// <summary>머리말에 [적용] 버튼을 보여줄 화면이면 true (Config.xml 의 Edit 이 true 일 때만 실제 표시)</summary>
		public virtual bool CanApply { get { return false; } }
		public virtual IEnumerable<HeaderAction> ExtraActions { get { return new HeaderAction[0]; } }

		/// <summary>본문을 담는 세로 스택 (최대 폭 제한 + 가운데 정렬)</summary>
		protected StackPanel Body = new StackPanel();
		private readonly ScrollViewer m_scroll = new ScrollViewer();

		protected PageBase()
		{
			m_scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			m_scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
			Body.MaxWidth = 1180;
			Body.HorizontalAlignment = HorizontalAlignment.Stretch;
			Body.Margin = new Thickness(28, 4, 28, 32);
			m_scroll.Content = Body;
			Content = m_scroll;
		}

		protected bool IsAdmin { get { return AdminHelper.IsAdministrator; } }
		protected bool CanEdit { get { return ConfigManager.Instance.GetConfig(MenuId).AllowEdit; } }

		protected void ShowLoading(int rows = 5)
		{
			Body.Children.Clear();
			Body.Children.Add(Ui.Skeleton(rows));
		}

		/// <summary>화면에 맞는 데이터를 읽어 다시 그린다 (메뉴 진입/새로고침 때마다 호출)</summary>
		public virtual Task LoadAsync() { return Task.FromResult(0); }

		/// <summary>[적용] 버튼</summary>
		public virtual Task ApplyAsync() { return Task.FromResult(0); }

		/// <summary>다른 화면에서 이 화면으로 이동했을 때 스크롤을 맨 위로</summary>
		public void ResetScroll() { m_scroll.ScrollToTop(); }

		/// <summary>조치 확인창 → 실행 → 결과 알림 → 다시 읽기 (표의 [조치] 버튼 공통 처리)</summary>
		protected async void RunFix(Check c)
		{
			FixInfo fi = Fixes.Describe(c.FixId);
			if (fi == null) return;
			if (!ConfigManager.Instance.GetConfig(c.Menu ?? MenuId).AllowEdit)
			{ Host.Toast("환경 설정에서 이 메뉴의 변경(Edit)이 허용되지 않았습니다.", "warn"); return; }

			string input = null;
			if (fi.PromptLabel != null)
			{
				input = DialogWindow.Prompt(Host, c.Name + " - " + fi.Label, fi.Confirm, fi.PromptLabel, fi.PromptDefault, fi.Label, fi.Danger);
				if (input == null) return;
			}
			else if (!DialogWindow.Confirm(Host, c.Name + " - " + fi.Label, fi.Confirm, fi.Label, fi.Danger)) return;

			Host.SetBusy(true);
			string menu = c.Menu ?? MenuId;
			FixResult r = await Task.Run(() => Fixes.Apply(c.FixId, input, menu));
			Host.SetBusy(false);
			Host.Toast(r.Message, r.Ok ? "success" : "error");
			await Host.ReloadCurrentAsync();
		}
	}
}
