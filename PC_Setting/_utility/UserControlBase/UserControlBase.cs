using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	//public partial class UserControlBase : UserControl, IMenuPage
	public partial class UserControlBase : UserControl, IMenuPage
	{
		#region class Constants
		#endregion

		#region class member	
		private MainForm m_mainControl;
		public virtual string MenuId => "Default";

		protected virtual void OnRefreshClick(object sender, EventArgs e) { RefreshData(); }
		protected virtual void OnApplyClick(object sender, EventArgs e) { }

		#endregion

		#region class properties

		public MainForm MainForm
		{
			get { return m_mainControl; }
			set { m_mainControl = value; }
		}
		public virtual string PageTitle { get; }
		public virtual string PageSubTitle => "SECURITY CONFIGURATION";
		public virtual void RefreshData()
		{

		}

		public void OnMenuSelected()
		{
			RefreshData(); // MainForm이 OnMenuSelected를 때리면 자동으로 데이터 갱신
		}

		#endregion

		#region class initialize
		protected UserControlBase()
		{
			this.BackColor = ColorRGB.Bg_Base;
			this.DoubleBuffered = true;

			this.Load += UserControlBase_Load;

		}
		private void UserControlBase_Load(object sender, EventArgs e)
		{
			// 디자이너 모드에서는 동적 생성 로직을 실행하지 않음 (디자이너 오류 방지)
			if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
				return;

			bool allowRefresh = true;
			bool allowEdit = false;

			// Config에서 현재 메뉴의 권한 데이터 조회
			if (ActiveMenuManager.Instance.Menus.ContainsKey(this.MenuId))
			{
				allowRefresh = ActiveMenuManager.Instance.Menus[this.MenuId].AllowRefresh;
				allowEdit = ActiveMenuManager.Instance.Menus[this.MenuId].AllowEdit;
			}

			// 헤더 자동 생성 및 최상단 배치
			//Panel autoHeader = CreatePageHeader(PageTitle, PageSubTitle, allowRefresh, allowEdit, OnRefreshClick, OnApplyClick);
			//this.Controls.Add(autoHeader);
			//autoHeader.BringToFront();
		}

		/// <summary>
		/// 하위 폼 컨트롤 색상 일괄 적용
		/// </summary>
		protected virtual void Initialize_Color()
		{
			this.BackColor = ColorRGB.Bg_Base;
		}
		#endregion

		#region class private
		private Panel m_pnlAdminRequired;

		/// <summary>
		/// 관리자 권한이 없어 정보를 조회할 수 없는 메뉴의 화면 상단에 안내 문구와
		/// "관리자로 다시 실행" 버튼을 표시/숨김한다.
		/// </summary>
		protected void ShowAdminRequiredBanner(bool show)
		{
			if (m_pnlAdminRequired == null)
			{
				if (!show) return;

				m_pnlAdminRequired = CreateAdminRequiredBanner();
				this.Controls.Add(m_pnlAdminRequired);
			}

			m_pnlAdminRequired.Visible = show;

			// Dock 배치는 z-order가 가장 뒤(인덱스가 큰) 컨트롤부터 처리되므로, 맨 뒤로 보내야
			// 안내 문구가 위쪽을 먼저 차지하고 Fill 컨트롤이 나머지 영역을 사용한다
			if (show) m_pnlAdminRequired.SendToBack();
		}

		private Panel CreateAdminRequiredBanner()
		{
			Panel banner = new Panel
			{
				Dock = DockStyle.Top,
				Height = 40,
				BackColor = ColorRGB.Bg_Base,
				Padding = new Padding(0, 6, 24, 6)
			};

			// Dock 처리 순서상 Fill 라벨을 먼저 추가하고 Right 버튼을 나중에 추가해야 버튼이 오른쪽을 먼저 차지한다
			Label lblMessage = new Label
			{
				Text = AdminHelper.IsUacEnabled ? AdminHelper.AdminRequiredMessage : AdminHelper.AdminRequiredUacOffMessage,
				Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold),
				ForeColor = ColorRGB.C_RED,
				BackColor = ColorRGB.Bg_Base,
				AutoSize = false,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(24, 0, 0, 0)
			};
			banner.Controls.Add(lblMessage);

			// UAC가 꺼진 PC에서는 재실행해도 권한이 오르지 않으므로 효과 없는 버튼은 만들지 않고 안내 문구만 보인다
			if (!AdminHelper.IsUacEnabled) return banner;

			Button btnRestart = new Button
			{
				Text = "관리자로 다시 실행",
				Font = new Font("맑은 고딕", 9F, FontStyle.Bold),
				Width = 150,
				Dock = DockStyle.Right,
				FlatStyle = FlatStyle.Flat,
				ForeColor = ColorRGB.Text_Primary,
				BackColor = ColorRGB.Accent,
				Cursor = Cursors.Hand,
				UseVisualStyleBackColor = false
			};
			btnRestart.FlatAppearance.BorderSize = 0;
			btnRestart.Click += (s, e) =>
			{
				// 대부분의 화면 컨트롤이 MainForm 속성을 자체 선언(CS0108)해 base.MainForm이 비어 있으므로
				// 속성에 의존하지 않고 이 컨트롤이 올라가 있는 폼을 직접 찾는다
				MainForm owner = this.FindForm() as MainForm;
				if (owner != null) owner.RestartAsAdministrator();
			};
			banner.Controls.Add(btnRestart);

			return banner;
		}

		protected Panel CreatePageHeader(string title, string subtitle, bool showRefresh, bool showApply, EventHandler onRefresh, EventHandler onApply)
		{
			//1. 배경색
			Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = ColorRGB.Bg_Panel };


			Label lblTitle = new Label { Text = title, Font = new Font("맑은 고딕", 12, FontStyle.Bold), ForeColor = ColorRGB.Text_Primary, Location = new Point(15, 10), AutoSize = true };
			Label lblSub = new Label { Text = subtitle, Font = new Font("Segoe UI", 8, FontStyle.Regular), ForeColor = ColorRGB.Text_Secondary, Location = new Point(16, 32), AutoSize = true };
			header.Controls.Add(lblTitle);
			header.Controls.Add(lblSub);

			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(this.MenuId);

			if (showApply)
			{
				Button btnApply = new Button
				{
					Text = "Apply Settings",
					Size = new Size(110, 30),
					Location = new Point(header.Width - 125, 15),
					Anchor = AnchorStyles.Top | AnchorStyles.Right,
					FlatStyle = FlatStyle.Flat,
					ForeColor = ColorRGB.Text_Primary,
					BackColor = ColorRGB.Accent
			};
				btnApply.FlatAppearance.BorderSize = 0;

				// Config 권한에 따른 표시 여부 결정
				btnApply.Visible = cfg.AllowEdit;

				if (onApply != null) btnApply.Click += onApply;
				header.Controls.Add(btnApply);
			}

			if (showRefresh)
			{
				Button btnRef = new Button
				{
					Text = "Refresh",
					Size = new Size(80, 30),
					Location = new Point(header.Width - (showApply ? 215 : 95), 15),
					Anchor = AnchorStyles.Top | AnchorStyles.Right,
					FlatStyle = FlatStyle.Flat,
					ForeColor = ColorRGB.Text_Primary,
					BackColor = ColorRGB.Bg_Hover
				};
				btnRef.FlatAppearance.BorderColor = ColorRGB.Border;

				// Config 권한에 따른 표시 여부 결정
				btnRef.Visible = cfg.AllowRefresh;

				if (onRefresh != null) btnRef.Click += onRefresh;
				header.Controls.Add(btnRef);
			}

			return header;
		}

		protected DataGridView CreateStyledGrid()
		{
			DataGridView grid = new DataGridView
			{
				Dock = DockStyle.Fill,
				BackgroundColor = ColorRGB.Bg_Base,
				BorderStyle = BorderStyle.None,
				GridColor = ColorRGB.Border,
				RowHeadersVisible = false,
				AllowUserToAddRows = false,
				EnableHeadersVisualStyles = false,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				MultiSelect = false
			};

			grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = ColorRGB.Bg_Panel,
				ForeColor = ColorRGB.Text_Secondary,
				Font = new Font("맑은 고딕", 9, FontStyle.Bold),
				Alignment = DataGridViewContentAlignment.MiddleLeft
			};

			grid.DefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = ColorRGB.Bg_Base,
				ForeColor = ColorRGB.Text_Primary,
				Font = new Font("맑은 고딕", 9),
				SelectionBackColor = ColorRGB.Bg_Hover,
				SelectionForeColor = ColorRGB.Text_Primary,
				WrapMode = DataGridViewTriState.True
			};

			grid.CellFormatting += (s, e) =>
			{
				if (e.Value is string val)
				{
					if (val == "PASS") { e.CellStyle.ForeColor = ColorRGB.Status_Success; e.CellStyle.BackColor = Color.FromArgb(15, 63, 185, 80); }
					else if (val == "FAIL") { e.CellStyle.ForeColor = ColorRGB.Status_Danger; e.CellStyle.BackColor = Color.FromArgb(15, 248, 81, 73); }
				}
			};
			return grid;
		}
		#endregion

		#region class public

		public virtual void OnPageSelected()
		{
			// 페이지가 선택될 때 필요한 작업을 여기에 구현
		}
		#endregion

	}
}
