using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;


namespace PC_Setting
{
	// Views/UserControlBase.cs
	/// <summary>
	/// 모든 서브메뉴 UserControl의 기반 클래스
	/// IMenuPage 인터페이스 + 공통 헤더/색상 제공
	/// </summary>
	public abstract class UserControlBase : UserControl, IMenuPage
	{
		// ─── 공통 색상 상수 ───────────────────────────────────────
		protected static readonly Color C_BG_PANEL = Color.FromArgb(22, 27, 34);
		protected static readonly Color C_BG_CARD = Color.FromArgb(28, 35, 48);
		protected static readonly Color C_BG_DEEP = Color.FromArgb(13, 17, 23);
		protected static readonly Color C_BG_HOVER = Color.FromArgb(33, 38, 45);
		protected static readonly Color C_BORDER = Color.FromArgb(48, 54, 61);
		protected static readonly Color C_BORDER2 = Color.FromArgb(33, 38, 45);
		protected static readonly Color C_ACCENT = Color.FromArgb(47, 129, 247);
		protected static readonly Color C_ACCENT2 = Color.FromArgb(88, 166, 255);
		protected static readonly Color C_TEXT_PRI = Color.FromArgb(230, 237, 243);
		protected static readonly Color C_TEXT_SEC = Color.FromArgb(139, 148, 158);
		protected static readonly Color C_TEXT_DIM = Color.FromArgb(72, 79, 88);
		protected static readonly Color C_GREEN = Color.FromArgb(63, 185, 80);
		protected static readonly Color C_RED = Color.FromArgb(248, 81, 73);
		protected static readonly Color C_YELLOW = Color.FromArgb(210, 153, 34);

		// ─── IMenuPage ────────────────────────────────────────────
		public abstract string PageTitle { get; }
		public abstract void RefreshData();

		// ─── 공통 컨트롤 생성 헬퍼 ───────────────────────────────

		/// <summary>페이지 헤더 패널 생성 (아이콘, 제목, 버튼)</summary>
		protected Panel CreatePageHeader(
				string title, string subtitle,
				bool showRefresh = true, bool showApply = false,
				EventHandler  onRefresh = null, EventHandler  onApply = null)
		{
			var header = new Panel
			{
				Dock = DockStyle.Top,
				Height = 54,
				BackColor = C_BG_CARD
			};
			header.Paint += (s, e) =>
			{
				/*using*/ var p = new Pen(C_BORDER, 1);
				e.Graphics.DrawLine(p, 0, header.Height - 1, header.Width, header.Height - 1);
			};

			var lblTitle = new Label
			{
				Text = title,
				Location = new Point(16, 9),
				AutoSize = true,
				ForeColor = C_TEXT_PRI,
				BackColor = Color.Transparent,
				Font = new Font("맑은 고딕", 10.5F, FontStyle.Bold)
			};
			var lblSub = new Label
			{
				Text = subtitle,
				Location = new Point(16, 30),
				AutoSize = true,
				ForeColor = C_TEXT_SEC,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 8F)
			};

			header.Controls.Add(lblTitle);
			header.Controls.Add(lblSub);

			int btnRight = header.Width == 0 ? 580 : header.Width - 10;

			if (showApply)
			{
				var btnApply = CreateStyledButton("적용", C_ACCENT, Color.White);
				btnApply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
				header.Controls.Add(btnApply);
				if (onApply != null) btnApply.Click += onApply;
			}

			if (showRefresh)
			{
				var btnRefresh = CreateStyledButton("새로고침", Color.Transparent, C_TEXT_SEC, true);
				btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
				header.Controls.Add(btnRefresh);
				if (onRefresh != null) btnRefresh.Click += onRefresh;

				// 앵커 후 위치는 Resize 이벤트로 처리
				header.Layout += (s, e) =>
				{
					int right = header.Width - 10;
					if (showApply)
					{
						var btns = header.Controls.OfType<Button>().ToArray();
						if (btns.Length >= 2)
						{
							btns[0].Location = new Point(right - 58, 14); // Apply
							btns[1].Location = new Point(right - 120, 14); // Refresh
						}
					}
					else
					{
						btnRefresh.Location = new Point(right - 68, 14);
					}
				};
			}

			return header;
		}

		protected Button CreateStyledButton(
				string text,
				Color backColor, Color foreColor,
				bool bordered = false)
		{
			var btn = new Button
			{
				Text = text,
				Size = new Size(70, 26),
				FlatStyle = FlatStyle.Flat,
				BackColor = backColor,
				ForeColor = foreColor,
				Font = new Font("맑은 고딕", 8.5F),
				Cursor = Cursors.Hand,
				TabStop = false
			};
			btn.FlatAppearance.BorderSize = bordered ? 1 : 0;
			btn.FlatAppearance.BorderColor = C_BORDER;
			btn.FlatAppearance.MouseOverBackColor = bordered
					? C_BG_HOVER
					: Color.FromArgb(56, 139, 253);
			return btn;
		}

		/// <summary>스타일된 DataGridView 생성</summary>
		protected DataGridView CreateStyledGrid()
		{
			var grid = new DataGridView
			{
				Dock = DockStyle.Fill,
				BackgroundColor = C_BG_DEEP,
				ForeColor = C_TEXT_SEC,
				BorderStyle = BorderStyle.None,
				GridColor = C_BORDER2,
				RowHeadersVisible = false,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				AllowUserToResizeRows = false,
				AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				ReadOnly = true,
				Font = new Font("Consolas", 8.5F),
				CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
				ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
			};

			grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = C_BG_CARD,
				ForeColor = C_TEXT_DIM,
				Font = new Font("Consolas", 8F, FontStyle.Bold),
				Padding = new Padding(4, 0, 0, 0),
				SelectionBackColor = C_BG_CARD,
				SelectionForeColor = C_TEXT_DIM
			};
			grid.DefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = C_BG_DEEP,
				ForeColor = C_TEXT_SEC,
				SelectionBackColor = C_BG_HOVER,
				SelectionForeColor = C_TEXT_PRI,
				WrapMode = DataGridViewTriState.True,
				Padding = new Padding(4, 3, 4, 3)
			};
			grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
			{
				BackColor = C_BG_PANEL,
				SelectionBackColor = C_BG_HOVER,
				SelectionForeColor = C_TEXT_PRI
			};

			// PASS/FAIL 색상 강조
			grid.CellFormatting += (s, e) =>
			{
				if (e.Value is string val)
				{
					if (val == "PASS")
					{
						e.CellStyle.ForeColor = C_GREEN;
						e.CellStyle.BackColor = Color.FromArgb(15, 63, 185, 80);
					}
					else if (val == "FAIL")
					{
						e.CellStyle.ForeColor = C_RED;
						e.CellStyle.BackColor = Color.FromArgb(15, 248, 81, 73);
					}
					else if (val == "WARN")
					{
						e.CellStyle.ForeColor = C_YELLOW;
						e.CellStyle.BackColor = Color.FromArgb(15, 210, 153, 34);
					}
				}
			};

			return grid;
		}

		protected UserControlBase()
		{
			this.BackColor = C_BG_PANEL;
			this.DoubleBuffered = true;
		}
		public void OnMenuSelected()
		{

		}

	}
}


