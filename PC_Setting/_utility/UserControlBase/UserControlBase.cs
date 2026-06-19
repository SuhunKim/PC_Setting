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

		protected virtual void OnRefreshClicked(object sender, EventArgs e) { RefreshData(); }
		protected virtual void OnApplyClicked(object sender, EventArgs e) { }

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
			this.BackColor = ColorRGB.C_BG_PANEL;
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
			//Panel autoHeader = CreatePageHeader(PageTitle, PageSubTitle, allowRefresh, allowEdit, OnRefreshClicked, OnApplyClicked);
			//this.Controls.Add(autoHeader);
			//autoHeader.BringToFront();
		}

		/// <summary>
		/// 하위 폼 컨트롤 색상 일괄 적용
		/// </summary>
		protected virtual void Initialize_Color()
		{
			this.BackColor = ColorRGB.C_BG_PANEL;
		}
		#endregion

		#region class private

		protected Panel CreatePageHeader(string title, string subtitle, bool showRefresh, bool showApply, EventHandler onRefresh, EventHandler onApply)
		{
			//1. 배경색
			Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = ColorRGB.C_BG_DEEP };


			Label lblTitle = new Label { Text = title, Font = new Font("맑은 고딕", 12, FontStyle.Bold), ForeColor = ColorRGB.C_TEXT_PRI, Location = new Point(15, 10), AutoSize = true };
			Label lblSub = new Label { Text = subtitle, Font = new Font("Segoe UI", 8, FontStyle.Regular), ForeColor = ColorRGB.C_TEXT_SEC, Location = new Point(16, 32), AutoSize = true };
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
					ForeColor = Color.White,
					BackColor = ColorRGB.C_ACCENT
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
					ForeColor = ColorRGB.C_TEXT_PRI,
					BackColor = ColorRGB.C_BG_HOVER
				};
				btnRef.FlatAppearance.BorderColor = ColorRGB.C_BORDER;

				// Config 권한에 따른 표시 여부 결정
				btnRef.Visible = cfg.AllowRefresh;

				if (onRefresh != null) btnRef.Click += onRefresh;
				header.Controls.Add(btnRef);
			}

			return header;
		}

		//protected DataGridView CreateStyledGrid()
		//{
		//	DataGridView grid = new DataGridView
		//	{
		//		Dock = DockStyle.Fill,
		//		BackgroundColor = ColorRGB.C_BG_PANEL,
		//		BorderStyle = BorderStyle.None,
		//		GridColor = ColorRGB.C_BORDER,
		//		RowHeadersVisible = false,
		//		AllowUserToAddRows = false,
		//		EnableHeadersVisualStyles = false,
		//		SelectionMode = DataGridViewSelectionMode.FullRowSelect,
		//		MultiSelect = false
		//	};

		//	grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
		//	{
		//		BackColor = ColorRGB.C_BG_DEEP,
		//		ForeColor = ColorRGB.C_TEXT_SEC,
		//		Font = new Font("맑은 고딕", 9, FontStyle.Bold),
		//		Alignment = DataGridViewContentAlignment.MiddleLeft
		//	};

		//	grid.DefaultCellStyle = new DataGridViewCellStyle
		//	{
		//		BackColor = ColorRGB.C_BG_PANEL,
		//		ForeColor = ColorRGB.C_TEXT_PRI,
		//		Font = new Font("맑은 고딕", 9),
		//		SelectionBackColor = ColorRGB.C_BG_HOVER,
		//		SelectionForeColor = ColorRGB.C_TEXT_PRI,
		//		WrapMode = DataGridViewTriState.True
		//	};

		//	grid.CellFormatting += (s, e) =>
		//	{
		//		if (e.Value is string val)
		//		{
		//			if (val == "PASS") { e.CellStyle.ForeColor = ColorRGB.C_GREEN; e.CellStyle.BackColor = Color.FromArgb(15, 63, 185, 80); }
		//			else if (val == "FAIL") { e.CellStyle.ForeColor = ColorRGB.C_RED; e.CellStyle.BackColor = Color.FromArgb(15, 248, 81, 73); }
		//		}
		//	};
		//	return grid;
		//}
		#endregion

		#region class public

		public virtual void OnPageSelected()
		{
			// 페이지가 선택될 때 필요한 작업을 여기에 구현
		}
		#endregion

	}
}
