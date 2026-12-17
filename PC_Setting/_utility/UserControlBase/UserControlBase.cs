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

			// 모든 화면이 같은 모양의 헤더(제목 + 부제 + 우측 액션)를 갖도록 만든다.
			// 헤더를 만들지 못해도 화면 자체는 기존대로 동작해야 하므로 예외는 삼킨다.
			try { BuildPageHeader(); }
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[PageHeader] {ex.Message}"); }

			// 카드 패널도 같은 방식으로 둥글게 한다(실패해도 화면 동작에는 영향 없음)
			try { StyleCards(this); }
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Cards] {ex.Message}"); }

			// Designer 로 만든 표(대시보드)는 상태 열이 있을 때 같은 표 스타일을 적용한다
			try { StyleDesignerGrids(this); }
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Grids] {ex.Message}"); }
		}

		#region 표 스타일
		private readonly System.Collections.Generic.HashSet<DataGridView> m_styledGrids = new System.Collections.Generic.HashSet<DataGridView>();

		private void StyleDesignerGrids(Control root)
		{
			foreach (Control c in root.Controls)
			{
				DataGridView grid = c as DataGridView;
				if (grid != null && !m_styledGrids.Contains(grid) && grid.Columns.Contains("ColStatus"))
					ApplyGridStyle(grid);

				StyleDesignerGrids(c);
			}
		}

		/// <summary>
		/// 표 공통 스타일: 세로선 없이 가는 가로 구분선, 높이를 키운 보조색 헤더, 선택 행은 옅은 액센트 톤,
		/// PASS/FAIL/N-A 셀은 알약 배지로 그린다(글자만으로 색을 구분하지 않도록 점 + 글자).
		/// CreateStyledGrid 가 만드는 표와 Designer 표(대시보드)가 같은 모양이 되도록 한 곳에서 처리한다.
		/// </summary>
		protected void ApplyGridStyle(DataGridView grid)
		{
			if (!m_styledGrids.Add(grid)) return;

			grid.BorderStyle = BorderStyle.None;
			grid.GridColor = ColorRGB.Border;
			grid.EnableHeadersVisualStyles = false;

			// 세로선 없이 각 행 아래에만 가는 선을 둔다. 헤더는 선 없이 배경색으로만 구분한다.
			grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			grid.AdvancedCellBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
			grid.AdvancedCellBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
			grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			grid.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
			grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			grid.ColumnHeadersHeight = 36;

			DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
			header.BackColor = ColorRGB.Bg_Panel;
			header.ForeColor = ColorRGB.Text_Secondary;
			header.SelectionBackColor = ColorRGB.Bg_Panel;
			header.SelectionForeColor = ColorRGB.Text_Secondary;
			header.Padding = new Padding(8, 0, 8, 0);

			DataGridViewCellStyle cell = grid.DefaultCellStyle;
			cell.SelectionBackColor = ColorRGB.Bg_Selected;
			cell.SelectionForeColor = ColorRGB.Text_Primary;
			cell.Padding = new Padding(8, 2, 8, 2);

			grid.CellPainting += (s, e) =>
			{
				if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
				string value = e.Value as string;
				if (value != "PASS" && value != "FAIL" && value != "N/A") return;

				// 배경/선택 표시/구분선은 그대로 그리고 글자만 알약 배지로 대신한다
				e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);

				Color tone = value == "PASS" ? ColorRGB.Status_Success : (value == "FAIL" ? ColorRGB.Status_Danger : ColorRGB.Text_Secondary);
				bool center = e.CellStyle.Alignment == DataGridViewContentAlignment.MiddleCenter;
				StatusLabel.DrawPill(e.Graphics, value, tone, e.CellBounds, e.CellStyle.Font ?? grid.Font, 20, 10, center);
				e.Handled = true;
			};
		}
		#endregion

		#region 카드 모서리
		/// <summary>
		/// 표(TableLayoutPanel) 칸에 놓인 Bg_Card 패널을 둥근 모서리(8px) + 1px 테두리 카드로 바꾼다.
		/// 패널 배경을 투명으로 두고 Paint 에서 직접 그리므로 자식 컨트롤/Designer 구조는 그대로다.
		/// 창 가장자리에 붙어 채우는 컨테이너(대시보드의 표 영역 등)는 표 칸이 아니라서 대상에서 빠진다.
		/// </summary>
		private static void StyleCards(Control root)
		{
			foreach (Control c in root.Controls)
			{
				Panel panel = c as Panel;
				// 높이 1px 짜리 빈 구분 패널 같은 것까지 카드로 그리면 선이 깨져 보이므로 카드다운 크기만 대상으로 한다
				if (panel != null && panel.Parent is TableLayoutPanel && panel.BackColor == ColorRGB.Bg_Card &&
					panel.Height >= 24 && panel.Width >= 24 && !HoldsFlushGrid(panel))
					StyleCard(panel);

				StyleCards(c);
			}
		}

		/// <summary>안쪽 여백 없이 표(DataGridView)가 꽉 채우는 컨테이너. 카드 테두리를 그리면 표와 겹쳐 보여서 제외한다.</summary>
		private static bool HoldsFlushGrid(Panel panel)
		{
			foreach (Control c in panel.Controls)
			{
				if (c is DataGridView && c.Dock == DockStyle.Fill && panel.Padding.Left < 8)
					return true;
			}
			return false;
		}

		private static void StyleCard(Panel card)
		{
			System.Reflection.PropertyInfo db = typeof(Control).GetProperty("DoubleBuffered",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
			if (db != null) db.SetValue(card, true, null);

			card.BackColor = Color.Transparent;
			card.Resize += (s, e) => card.Invalidate();
			card.Paint += (s, e) =>
			{
				e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
				RectangleF rect = new RectangleF(0.5f, 0.5f, card.Width - 2f, card.Height - 2f);
				UiPaint.FillRounded(e.Graphics, ColorRGB.Bg_Card, rect, UiPaint.RadiusCard);
				UiPaint.DrawRounded(e.Graphics, ColorRGB.Border, 1f, rect, UiPaint.RadiusCard);
			};
		}
		#endregion

		#region 공통 페이지 헤더
		// 대시보드 헤더(높이 60, 제목 (15,10) 12pt 굵게, 부제 (16,32))를 기준 모양으로 삼는다.
		private const int PageHeaderHeight = 60;
		private const int PageHeaderRightMargin = 24;
		private const int PageHeaderChipGap = 16;
		private const int PageHeaderChipTop = 14;
		private const int PageHeaderChipHeight = 32;
		private static readonly string[] ActionChipTexts = { "Refresh", "Apply", "Editor Open" };

		private Panel m_pnlPageHeader;
		private readonly System.Collections.Generic.List<Panel> m_headerChips = new System.Collections.Generic.List<Panel>();

		/// <summary>
		/// 화면이 이미 자기 헤더 패널을 갖고 있으면(대시보드) 그것을 돌려준다. null이면 공통 헤더를 새로 만든다.
		/// </summary>
		protected virtual Panel ExistingPageHeader { get { return null; } }

		private void BuildPageHeader()
		{
			Panel header = ExistingPageHeader;

			// 화면마다 따로 그려 둔 Refresh / Apply / Editor Open 버튼을 찾아 헤더 오른쪽으로 모은다
			System.Collections.Generic.List<Panel> chips = new System.Collections.Generic.List<Panel>();
			CollectActionChips(this, chips, header);
			chips.Sort((a, b) => Array.IndexOf(ActionChipTexts, ChipText(a)).CompareTo(Array.IndexOf(ActionChipTexts, ChipText(b))));

			if (header == null)
			{
				header = new Panel { Dock = DockStyle.Top, Height = PageHeaderHeight, BackColor = ColorRGB.Bg_Panel };

				string title = PageTitle ?? string.Empty;
				string sub = PageSubTitle;
				int sep = title.LastIndexOf('>');
				if (sep >= 0)
				{
					sub = title.Substring(0, sep).Trim();
					title = title.Substring(sep + 1).Trim();
				}

				header.Controls.Add(new Label { Text = title, Font = new Font("맑은 고딕", 12F, FontStyle.Bold), ForeColor = ColorRGB.Text_Primary, BackColor = Color.Transparent, Location = new Point(15, 10), AutoSize = true });
				header.Controls.Add(new Label { Text = sub, Font = new Font("맑은 고딕", 8F), ForeColor = ColorRGB.Text_Secondary, BackColor = Color.Transparent, Location = new Point(16, 32), AutoSize = true });

				this.Controls.Add(header);
				header.SendToBack();   // Dock=Top은 z-order가 뒤쪽일수록 먼저 자리를 잡는다 (Fill 본문이 나머지를 사용)
			}
			m_pnlPageHeader = header;

			// 버튼이 있던 줄이 비면 그 줄을 접는다 (헤더로 올라간 만큼 본문이 위로 올라온다)
			System.Collections.Generic.List<Control> oldParents = new System.Collections.Generic.List<Control>();
			foreach (Panel chip in chips)
			{
				if (chip.Parent != header) oldParents.Add(chip.Parent);
				MoveChipToHeader(chip, header);
			}
			foreach (Control oldParent in oldParents) CollapseEmptyRow(oldParent);

			header.SizeChanged += (s, e) => ArrangeHeaderChips();
			ArrangeHeaderChips();
		}

		private static string ChipText(Panel chip)
		{
			foreach (Control c in chip.Controls)
				if (c is Label) return c.Text;
			return string.Empty;
		}

		private static void CollectActionChips(Control root, System.Collections.Generic.List<Panel> result, Control header)
		{
			foreach (Control c in root.Controls)
			{
				Label lbl = c as Label;
				if (lbl != null && Array.IndexOf(ActionChipTexts, lbl.Text) >= 0)
				{
					Panel chip = lbl.Parent as Panel;
					if (chip != null && HasButton(chip) && !result.Contains(chip)) result.Add(chip);
				}
				CollectActionChips(c, result, header);
			}
		}

		private static bool HasButton(Control chip)
		{
			foreach (Control c in chip.Controls)
				if (c is Button) return true;
			return false;
		}

		/// <summary>
		/// 화면마다 따로 그려 둔 액션 칩(아이콘 이미지 + 굵은 글씨)을 공통 모양으로 바꾼다:
		/// 둥근 모서리(6px) 배경, 16px 선 아이콘, 일반 굵기 글씨. Apply 는 포인트 컬러로 채워 주 동작임을 드러내고
		/// 나머지는 테두리만 둔 보조 버튼으로 둔다. 클릭 이벤트는 기존 Label/Button 에 이미 연결돼 있어 그대로 쓴다.
		/// </summary>
		private static void StyleActionChip(Panel chip)
		{
			Label label = null;
			Button button = null;
			foreach (Control c in chip.Controls)
			{
				if (c is Label) label = (Label)c;
				else if (c is Button) button = (Button)c;
			}
			if (label == null || button == null) return;

			string text = label.Text;
			bool primary = text == "Apply";
			SidebarIcon icon = text == "Apply" ? SidebarIcon.Check : (text == "Editor Open" ? SidebarIcon.Open : SidebarIcon.Refresh);
			Color fore = ColorRGB.Text_Primary;

			chip.BackColor = Color.Transparent;

			button.BackColor = Color.Transparent;
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.FlatAppearance.MouseOverBackColor = Color.Transparent;
			button.FlatAppearance.MouseDownBackColor = Color.Transparent;
			button.BackgroundImage = SidebarIcons.ToBitmap(icon, 16, fore, primary ? 2f : 1.6f);
			button.BackgroundImageLayout = ImageLayout.Center;
			button.Dock = DockStyle.Left;
			button.Width = 34;
			button.TabStop = false;
			button.Cursor = Cursors.Hand;

			label.AutoSize = false;
			label.Font = new Font("맑은 고딕", 9.5F, primary ? FontStyle.Bold : FontStyle.Regular);
			label.ForeColor = fore;
			label.BackColor = Color.Transparent;
			label.TextAlign = ContentAlignment.MiddleLeft;
			label.Cursor = Cursors.Hand;
			label.Dock = DockStyle.Left;
			label.Width = TextRenderer.MeasureText(text, label.Font).Width + 14;

			bool hover = false;
			EventHandler enter = (s, e) => { hover = true; chip.Invalidate(); };
			EventHandler leave = (s, e) =>
			{
				// 자식 컨트롤 사이를 지날 때도 Leave 가 오므로 실제로 칩 밖으로 나갔을 때만 해제한다
				hover = chip.ClientRectangle.Contains(chip.PointToClient(Cursor.Position));
				chip.Invalidate();
			};
			foreach (Control c in new Control[] { chip, label, button })
			{
				c.MouseEnter += enter;
				c.MouseLeave += leave;
			}

			chip.Paint += (s, e) =>
			{
				e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
				RectangleF rect = new RectangleF(0.5f, 0.5f, chip.Width - 2f, chip.Height - 2f);
				if (primary)
				{
					UiPaint.FillRounded(e.Graphics, hover ? Color.FromArgb(75, 147, 249) : ColorRGB.Accent, rect, UiPaint.RadiusButton);
				}
				else
				{
					if (hover) UiPaint.FillRounded(e.Graphics, ColorRGB.Bg_Hover, rect, UiPaint.RadiusButton);
					UiPaint.DrawRounded(e.Graphics, ColorRGB.Border, 1f, rect, UiPaint.RadiusButton);
				}
			};
		}

		private void MoveChipToHeader(Panel chip, Panel header)
		{
			StyleActionChip(chip);

			int width = 0;
			foreach (Control c in chip.Controls) width += c.Width;   // 아이콘 + 문구 (안쪽은 왼쪽 Dock이라 딱 맞는다)

			if (chip.Parent != header)
			{
				chip.Parent.Controls.Remove(chip);
				header.Controls.Add(chip);
			}
			chip.Dock = DockStyle.None;
			chip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			chip.Size = new Size(width, PageHeaderChipHeight);
			chip.BringToFront();
			chip.VisibleChanged += (s, e) => ArrangeHeaderChips();
			m_headerChips.Add(chip);
		}

		/// <summary>보이는 버튼을 오른쪽 끝부터 같은 간격으로 늘어놓는다.</summary>
		private void ArrangeHeaderChips()
		{
			if (m_pnlPageHeader == null) return;
			int right = m_pnlPageHeader.ClientSize.Width - PageHeaderRightMargin;
			for (int i = m_headerChips.Count - 1; i >= 0; i--)
			{
				Panel chip = m_headerChips[i];
				if (!chip.Visible) continue;
				chip.Left = right - chip.Width;
				chip.Top = PageHeaderChipTop;
				right = chip.Left - PageHeaderChipGap;
			}
		}

		/// <summary>버튼이 빠져나간 컨테이너가 비었으면 그 컨테이너가 놓인 표(TableLayoutPanel) 행 높이를 0으로 만든다.</summary>
		private static void CollapseEmptyRow(Control container)
		{
			Control cell = container;
			while (cell != null && !(cell.Parent is TableLayoutPanel)) cell = cell.Parent;
			if (cell == null || HasVisibleContent(cell)) return;

			TableLayoutPanel table = (TableLayoutPanel)cell.Parent;
			int row = table.GetRow(cell);
			if (row >= 0 && row < table.RowStyles.Count)
			{
				table.RowStyles[row].SizeType = SizeType.Absolute;
				table.RowStyles[row].Height = 0;
			}
		}

		private static bool HasVisibleContent(Control c)
		{
			foreach (Control child in c.Controls)
			{
				if (!child.Visible) continue;
				if (child is Panel || child is TableLayoutPanel || child is FlowLayoutPanel)
				{
					if (HasVisibleContent(child)) return true;
				}
				else return true;
			}
			return false;
		}
		#endregion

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
				Text = AdminHelper.AdminRequiredMessage,
				Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold),
				ForeColor = ColorRGB.C_RED,
				BackColor = ColorRGB.Bg_Base,
				AutoSize = false,
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(24, 0, 0, 0)
			};
			banner.Controls.Add(lblMessage);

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

			// PASS/FAIL 은 ApplyGridStyle 이 알약 배지로 그린다
			ApplyGridStyle(grid);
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
