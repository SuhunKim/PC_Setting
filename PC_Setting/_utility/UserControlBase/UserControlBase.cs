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
		}
		#endregion

		#region class private
		protected Panel CreatePageHeader(string title, string subtitle, bool showRefresh, bool showApply, EventHandler onRefresh, EventHandler onApply)
		{
			Panel header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = ColorRGB.C_BG_DEEP };
			// (라벨 생성 코드 생략...)

			// 💡 핵심: Config 매니저에서 현재 페이지의 권한을 조회합니다!
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(this.MenuId);

			if (showApply)
			{
				Button btnApply = new Button { Text = "Apply Settings" /* 생략 */ };

				// Config에 Edit=False로 되어 있다면 Apply 버튼을 숨기거나 비활성화
				btnApply.Visible = cfg.AllowEdit;

				if (onApply != null) btnApply.Click += onApply;
				header.Controls.Add(btnApply);
			}

			if (showRefresh)
			{
				Button btnRef = new Button { Text = "Refresh" /* 생략 */ };

				// Config에 Refresh=False로 되어 있다면 Refresh 버튼 비활성화
				btnRef.Visible = cfg.AllowRefresh;

				if (onRefresh != null) btnRef.Click += onRefresh;
				header.Controls.Add(btnRef);
			}

			return header;
		}

		// 다크 테마 전용 자동 색상 변경 DataGridView 팩토리
		protected DataGridView CreateStyledGrid()
		{
			DataGridView grid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = ColorRGB.C_BG_PANEL, BorderStyle = BorderStyle.None, GridColor = ColorRGB.C_BORDER, RowHeadersVisible = false, AllowUserToAddRows = false, EnableHeadersVisualStyles = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
			
			grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = ColorRGB.C_BG_DEEP, ForeColor = ColorRGB.C_TEXT_SEC, Font = new Font("맑은 고딕", 9, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleLeft };
			
			grid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = ColorRGB.C_BG_PANEL, ForeColor = ColorRGB.C_TEXT_PRI, Font = new Font("맑은 고딕", 9), SelectionBackColor = ColorRGB.C_BG_HOVER, SelectionForeColor = ColorRGB.C_TEXT_PRI, WrapMode = DataGridViewTriState.True };

			grid.CellFormatting += (s, e) =>
			{
				if (e.Value is string val)
				{
					if (val == "PASS") { e.CellStyle.ForeColor = ColorRGB.C_GREEN; e.CellStyle.BackColor = Color.FromArgb(15, 63, 185, 80); }
					else if (val == "FAIL") { e.CellStyle.ForeColor = ColorRGB.C_RED; e.CellStyle.BackColor = Color.FromArgb(15, 248, 81, 73); }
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
