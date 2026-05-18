using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	internal class shTheme
	{
		MainForm m_mainform;
		#region Pallet

		// ─── 색상 팔레트 ───────────────────────────────────────────────
		public static readonly Color C_BG_DEEP = Color.FromArgb(13, 17, 23);
		public static readonly Color C_BG_PANEL = Color.FromArgb(22, 27, 34);
		public static readonly Color C_BG_SIDEBAR = Color.FromArgb(13, 17, 23);
		public static readonly Color C_BG_HOVER = Color.FromArgb(33, 38, 45);
		public static readonly Color C_BG_ACTIVE = Color.FromArgb(31, 58, 95);
		public static readonly Color C_ACCENT = Color.FromArgb(47, 129, 247);
		public static readonly Color C_ACCENT2 = Color.FromArgb(88, 166, 255);
		public static readonly Color C_BORDER = Color.FromArgb(48, 54, 61);
		public static readonly Color C_TEXT_PRI = Color.FromArgb(230, 237, 243);
		public static readonly Color C_TEXT_SEC = Color.FromArgb(139, 148, 158);
		public static readonly Color C_TEXT_DIM = Color.FromArgb(72, 79, 88);
		public static readonly Color C_GREEN = Color.FromArgb(63, 185, 80);
		public static readonly Color C_RED = Color.FromArgb(248, 81, 73);
		public static readonly Color C_YELLOW = Color.FromArgb(210, 153, 34);
		// ─── 사이즈 상수 ────────────────────────────────────────────────
		public const int SIDEBAR_WIDTH = 220;
		public const int HEADER_HEIGHT = 52;
		public const int MENU_BTN_H = 40;
		public const int CONTENT_W = 600;
		public const int CONTENT_H = 500;
		// ─── 컨트롤 ────────────────────────────────────────────────────
		public Panel _pnlTitleBar;
		public Panel _pnlSidebar;
		public Panel _pnlContent;
		public Panel _pnlPageHost;
		// 600x500 고정 패널
		public Label _lblBreadcrumb;
		public Panel _pnlBreadcrumb;
		// 현재 열린 서브메뉴 패널
		public Panel _openSubMenu;
		// 현재 활성 메인메뉴 버튼
		public Panel _activeMainBtn;
		#endregion


		public shTheme(MainForm mainform)
		{
			m_mainform = mainform;

		}
		public void Initialize(MainForm mainform)
		{
			//m_mainform = mainform;
			BuildUI(m_mainform);

		}

		// ════════════════════════════════════════════════════════════════
		//  UI 구축
		// ════════════════════════════════════════════════════════════════
		private void BuildUI(MainForm mainform)
		{
			// ── Form 자체 설정 ─────────────────────────────────────────
			mainform.Text = "PC Security Manager";
			mainform.BackColor = C_BG_DEEP;
			mainform.ForeColor = C_TEXT_PRI;
			mainform.FormBorderStyle = FormBorderStyle.None;     // 커스텀 타이틀바
			mainform.StartPosition = FormStartPosition.CenterScreen;
			mainform.Size = new Size(880, 620);
			mainform.Font = new Font("맑은 고딕", 9F, FontStyle.Regular);
			//mainform.DoubleBuffered = true;

			BuildTitleBar();
			BuildSidebar();
			BuildContentArea();

			// 기본 페이지 로드
			//LoadPage(new PwPolicyControlEX(), "로컬 보안 정책 > 계정 정책 > 암호 정책");
		}

		// ────────────────────────────────────────────────────────────────
		// TITLE BAR
		// ────────────────────────────────────────────────────────────────
		public void BuildTitleBar()
		{
			_pnlTitleBar = new Panel
			{
				Dock = DockStyle.Top,
				Height = HEADER_HEIGHT,
				BackColor = C_BG_PANEL
			};

			// 아이콘
			var icon = new Panel
			{
				Size = new Size(28, 28),
				Location = new Point(14, 12),
				BackColor = C_ACCENT
			};
			icon.Paint += (s, e) =>
			{
				e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
				/*using*/
				var p = new Pen(Color.White, 2f);
				// 자물쇠 아이콘 (간단 SVG)
				e.Graphics.DrawRectangle(p, 4, 11, 20, 12);
				e.Graphics.DrawArc(p, 7, 3, 14, 14, 180, 180);
			};
			icon.Region = RoundedRegion(icon.Size, 5);

			// 타이틀
			var lblTitle = new Label
			{
				Text = "PC Security Manager",
				Location = new Point(50, 0),
				Size = new Size(220, HEADER_HEIGHT),
				TextAlign = ContentAlignment.MiddleLeft,
				ForeColor = C_TEXT_PRI,
				Font = new Font("Consolas", 11F, FontStyle.Bold),
				BackColor = Color.Transparent
			};

			// 버전 배지
			var lblVer = new Label
			{
				Text = "v1.0",
				AutoSize = true,
				Location = new Point(270, 17),
				ForeColor = C_TEXT_DIM,
				Font = new Font("Consolas", 8.5F),
				BackColor = Color.Transparent
			};

			// 닫기 버튼
			var btnClose = MakeTitleButton(
					m_mainform.Width - 46, 0, 46, HEADER_HEIGHT,
					"X", () => Application.Exit()
			);

			// 최소화 버튼
			var btnMin = MakeTitleButton(
					m_mainform.Width - 92, 0, 46, HEADER_HEIGHT,
					"-", () => m_mainform.WindowState = FormWindowState.Minimized
			);

			// 드래그 이동
			_pnlTitleBar.MouseDown += (s, e) =>
			{
				if (e.Button == MouseButtons.Left)
				{
					NativeMethods.ReleaseCapture();
					//NativeMethods.SendMessage(e., 0xA1, 0x2, 0);
				}
			};

			_pnlTitleBar.Controls.AddRange(new Control[]
					{ icon, lblTitle, lblVer, btnMin, btnClose });

			// 하단 보더 선
			_pnlTitleBar.Paint += (s, e) =>
			{
				/*using */
				var p = new Pen(C_BORDER, 1);
				e.Graphics.DrawLine(p, 0, HEADER_HEIGHT - 1, _pnlTitleBar.Width, HEADER_HEIGHT - 1);
			};

			m_mainform.Controls.Add(_pnlTitleBar);
		}

		private Button MakeTitleButton(int x, int y, int w, int h, string text, Action onClick)
		{
			var btn = new Button
			{
				Text = text,
				Location = new Point(x, y),
				Size = new Size(w, h),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.Transparent,
				ForeColor = C_TEXT_SEC,
				Font = new Font("Consolas", 10F),
				Cursor = Cursors.Hand,
				TabStop = false
			};
			btn.FlatAppearance.BorderSize = 0;
			btn.FlatAppearance.MouseOverBackColor = text == "X"
					? C_RED
					: C_BG_HOVER;
			btn.Click += (s, e) => onClick();
			return btn;
		}

		// ────────────────────────────────────────────────────────────────
		// SIDEBAR
		// ────────────────────────────────────────────────────────────────
		public void BuildSidebar()
		{
			_pnlSidebar = new Panel
			{
				Dock = DockStyle.Left,
				Width = SIDEBAR_WIDTH,
				BackColor = C_BG_SIDEBAR,
				Padding = new Padding(0, HEADER_HEIGHT, 0, 0)
			};

			// 우측 보더
			_pnlSidebar.Paint += (s, e) =>
			{
				/*using*/
				var p = new Pen(C_BORDER, 1);
				e.Graphics.DrawLine(p, _pnlSidebar.Width - 1, 0,
															 _pnlSidebar.Width - 1, _pnlSidebar.Height);
			};

			// 메뉴 영역 스택 패널
			var flow = new FlowLayoutPanel
			{
				Dock = DockStyle.Fill,
				FlowDirection = FlowDirection.TopDown,
				WrapContents = false,
				AutoScroll = false,
				BackColor = Color.Transparent,
				Padding = new Padding(0, 4, 0, 0)
			};

			// ── 메뉴 그룹 ────────────────────────────────────────────
			flow.Controls.Add(MakeSectionLabel("NAVIGATION"));
			flow.Controls.Add(MakeMainMenu("대시보드", DrawIconGrid, null, "dashboard"));
			flow.Controls.Add(MakeDivider());

			// PC 정보 (서브메뉴 있음)
			var subPcInfo = new[]
			{
												("Windows 버전 정보",     (Func<UserControl>)(() => new UserInforControl()))
								//("Windows 버전 정보",     (Func<UserControl>)(() => new PcInfoControl())),
								//("MAC 주소",              () => new PcMacControl()),
								//("프로그램 설치 현황",    () => new PcProgramControl()),
								//("Windows Update",        () => new PcUpdateControl()),
						};
			flow.Controls.Add(MakeExpandableMenu(
					"PC 정보", DrawIconMonitor, subPcInfo));

			flow.Controls.Add(MakeSectionLabel("로컬 보안 정책"));

			var subAccPolicy = new[]
			{
								("암호 정책",       (Func<UserControl>)(() => new PwPolicyControlEX())),
								//("계정 잠금 정책",  () => new LockoutPolicyControl()),
						};
			flow.Controls.Add(MakeExpandableMenu(
					"계정 정책", DrawIconUser, subAccPolicy));

			var subLocPolicy = new[]
			{
												("감사 정책",           (Func<UserControl>)(() => new EventAuditControl())),
								//("감사 정책",           (Func<UserControl>)(() => new AuditPolicyControl())),
								//("사용자 권한 할당",    () => new UserRightsControl()),
								//("보안 옵션",           () => new SecurityOptionsControl()),
						};
			flow.Controls.Add(MakeExpandableMenu(
					"로컬 정책", DrawIconDoc, subLocPolicy));

			flow.Controls.Add(MakeDivider());
			flow.Controls.Add(MakeMainMenu("방화벽 설정", DrawIconShield, null, "firewall"));

			_pnlSidebar.Controls.Add(flow);
			m_mainform.Controls.Add(_pnlSidebar);
			//this.Controls.Add(_pnlSidebar);
		}

		// ── 섹션 라벨 ────────────────────────────────────────────────
		private Label MakeSectionLabel(string text)
		{
			return new Label
			{
				Text = text,
				AutoSize = false,
				Width = SIDEBAR_WIDTH,
				Height = 28,
				Padding = new Padding(14, 8, 0, 0),
				ForeColor = C_TEXT_DIM,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 7.5F, FontStyle.Bold)
			};
		}

		// ── 구분선 ─────────────────────────────────────────────────
		private Panel MakeDivider()
		{
			var p = new Panel
			{
				Width = SIDEBAR_WIDTH,
				Height = 1,
				BackColor = C_BORDER,
				Margin = new Padding(12, 4, 12, 4)
			};
			return p;
		}

		// ── 서브메뉴 없는 메인 메뉴 버튼 ─────────────────────────
		private Panel MakeMainMenu(
				string label,
				Action<Graphics, Rectangle, bool> drawIcon,
				Func<UserControl> pageFactory,
				string pageKey)
		{
			var container = new Panel
			{
				Width = SIDEBAR_WIDTH,
				Height = MENU_BTN_H,
				BackColor = Color.Transparent,
				Cursor = Cursors.Hand,
				Tag = pageKey
			};

			bool isHover = false;

			container.Paint += (s, e) =>
			{
				var g = e.Graphics;
				g.SmoothingMode = SmoothingMode.AntiAlias;

				bool isActive = (_activeMainBtn == container);
				var bg = isActive ? C_BG_ACTIVE : (isHover ? C_BG_HOVER : Color.Transparent);

				// 배경
				g.FillRectangle(new SolidBrush(bg), 0, 0, container.Width, container.Height);

				// 왼쪽 액센트 바
				if (isActive)
					g.FillRectangle(new SolidBrush(C_ACCENT), 0, 0, 2, container.Height);

				// 아이콘
				var iconRect = new Rectangle(14, 11, 18, 18);
				var iconColor = isActive ? C_ACCENT2 : C_TEXT_SEC;
				drawIcon(g, iconRect, isActive);

				// 텍스트
				/*using*/
				var tf = new StringFormat
				{
					Alignment = StringAlignment.Near,
					LineAlignment = StringAlignment.Center
				};
				/*using*/
				var brush = new SolidBrush(isActive ? C_TEXT_PRI : C_TEXT_SEC);
				g.DrawString(label, new Font("맑은 고딕", 9.5F,
										 isActive ? FontStyle.Regular : FontStyle.Regular),
										 brush,
										 new RectangleF(40, 0, container.Width - 60, MENU_BTN_H),
										 tf);
			};

			container.MouseEnter += (s, e) => { isHover = true; container.Invalidate(); };
			container.MouseLeave += (s, e) => { isHover = false; container.Invalidate(); };
			container.Click += (s, e) =>
			{
				SetActiveMainBtn(container);
				if (_openSubMenu != null) { _openSubMenu.Visible = false; _openSubMenu = null; }
				if (pageFactory != null)
					LoadPage(pageFactory(), label);
			};

			return container;
		}

		// ── 서브메뉴 있는 확장형 메뉴 ───────────────────────────────
		private Panel MakeExpandableMenu(
				string label,
				Action<Graphics, Rectangle, bool> drawIcon,
				(string Title, Func<UserControl> Factory)[] subItems)
		{
			// 서브메뉴 패널 (초기 숨김)
			var subPanel = new Panel
			{
				Width = SIDEBAR_WIDTH,
				Height = subItems.Length * 34,
				BackColor = Color.Transparent,
				Visible = false
			};

			// 서브메뉴 아이템 생성
			for (int i = 0; i < subItems.Length; i++)
			{
				var (title, factory) = subItems[i];
				int idx = i;
				bool subHov = false;
				bool subAct = false;

				var subBtn = new Panel
				{
					Width = SIDEBAR_WIDTH,
					Height = 34,
					Location = new Point(0, i * 34),
					BackColor = Color.Transparent,
					Cursor = Cursors.Hand,
					Tag = factory
				};

				subBtn.Paint += (s, e) =>
				{
					var g = e.Graphics;
					var bg = subAct ? Color.FromArgb(20, 47, 129, 247)
								 : subHov ? C_BG_HOVER
								 : Color.Transparent;
					g.FillRectangle(new SolidBrush(bg), 0, 0, subBtn.Width, subBtn.Height);
					if (subAct) g.FillRectangle(new SolidBrush(C_ACCENT), 0, 0, 2, subBtn.Height);

					// 도트
					var dotColor = subAct ? C_ACCENT : subHov ? C_TEXT_SEC : C_TEXT_DIM;
					g.FillEllipse(new SolidBrush(dotColor), 28, 15, 5, 5);

					/*using*/
					var tf = new StringFormat
					{ Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
					/*using*/
					var br = new SolidBrush(subAct ? C_ACCENT2 : subHov ? C_TEXT_PRI : C_TEXT_SEC);
					g.DrawString(title, new Font("맑은 고딕", 9F), br,
											 new RectangleF(40, 0, subBtn.Width - 50, 34), tf);
				};

				subBtn.MouseEnter += (s, e) => { subHov = true; subBtn.Invalidate(); };
				subBtn.MouseLeave += (s, e) => { subHov = false; subBtn.Invalidate(); };
				subBtn.Click += (s, e) =>
				{
					// 이전 active 해제
					foreach (Control c in subPanel.Controls)
						c.Tag = (c.Tag is Func<UserControl> f) ? (object)f : c.Tag;
					// 현재 active
					subAct = true;
					subBtn.Invalidate();

					var uc = factory();
					LoadPage(uc, $"{label} > {title}");
				};

				subPanel.Controls.Add(subBtn);
			}

			// 메인 버튼 (헤더)
			bool expanded = false;
			bool isHov = false;
			bool isAct = false;

			var header = new Panel
			{
				Width = SIDEBAR_WIDTH,
				Height = MENU_BTN_H,
				BackColor = Color.Transparent,
				Cursor = Cursors.Hand
			};

			header.Paint += (s, e) =>
			{
				var g = e.Graphics;
				g.SmoothingMode = SmoothingMode.AntiAlias;
				var bg = isAct ? C_BG_ACTIVE : isHov ? C_BG_HOVER : Color.Transparent;
				g.FillRectangle(new SolidBrush(bg), 0, 0, header.Width, header.Height);
				if (isAct) g.FillRectangle(new SolidBrush(C_ACCENT), 0, 0, 2, header.Height);

				drawIcon(g, new Rectangle(14, 11, 18, 18), isAct);

				/*using*/
				var tf = new StringFormat
				{ Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
				/*using*/
				var br = new SolidBrush(isAct ? C_TEXT_PRI : C_TEXT_SEC);
				g.DrawString(label, new Font("맑은 고딕", 9.5F), br,
										 new RectangleF(40, 0, header.Width - 65, MENU_BTN_H), tf);

				// Chevron
				DrawChevron(g, header.Width - 26, MENU_BTN_H / 2, expanded);
			};

			header.MouseEnter += (s, e) => { isHov = true; header.Invalidate(); };
			header.MouseLeave += (s, e) => { isHov = false; header.Invalidate(); };
			header.Click += (s, e) =>
			{
				expanded = !expanded;
				// 다른 서브메뉴 닫기
				if (expanded && _openSubMenu != null && _openSubMenu != subPanel)
					_openSubMenu.Visible = false;

				subPanel.Visible = expanded;
				_openSubMenu = expanded ? subPanel : null;
				isAct = expanded;
				SetActiveMainBtn(header);
				header.Invalidate();

				// 레이아웃 재조정
				header.Parent?.PerformLayout();
			};

			// 컨테이너 래퍼
			var wrapper = new Panel
			{
				Width = SIDEBAR_WIDTH,
				AutoSize = true,
				BackColor = Color.Transparent
			};
			wrapper.Controls.Add(header);
			wrapper.Controls.Add(subPanel);
			subPanel.Top = MENU_BTN_H;

			return wrapper;
		}

		// ────────────────────────────────────────────────────────────────
		// CONTENT AREA (브레드크럼 + 600x500 패널)
		// ────────────────────────────────────────────────────────────────


		// ════════════════════════════════════════════════════════════════
		//  페이지 로드 (IMenuPage 자동 RefreshData 호출)
		// ════════════════════════════════════════════════════════════════
		public void LoadPage(UserControl page, string breadcrumb)
		{
			_pnlPageHost.Controls.Clear();

			page.Dock = DockStyle.Fill;
			_pnlPageHost.Controls.Add(page);

			// IMenuPage 인터페이스 확인 후 자동 RefreshData 호출
			if (page is IMenuPage menuPage)
			{
				//_lblBreadcrumb.Text = $"보안 관리자  >  {menuPage.PageTitle}";
				try
				{
					//menuPage.RefreshData();
				}
				catch (Exception ex)
				{
					MessageBox.Show($"데이터 로드 오류: {ex.Message}", "오류",
													MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			else
			{
				_lblBreadcrumb.Text = $"보안 관리자  >  {breadcrumb}";
			}
		}

		// ════════════════════════════════════════════════════════════════
		//  Helper Methods
		// ════════════════════════════════════════════════════════════════
		private void SetActiveMainBtn(Panel btn)
		{
			_activeMainBtn = btn;
			// 전체 재그리기
			_pnlSidebar.Invalidate(true);
		}

		private static Region RoundedRegion(Size s, int r)
		{
			/*using*/
			var path = new GraphicsPath();
			path.AddArc(0, 0, r * 2, r * 2, 180, 90);
			path.AddArc(s.Width - r * 2, 0, r * 2, r * 2, 270, 90);
			path.AddArc(s.Width - r * 2, s.Height - r * 2, r * 2, r * 2, 0, 90);
			path.AddArc(0, s.Height - r * 2, r * 2, r * 2, 90, 90);
			path.CloseFigure();
			return new Region(path);
		}

		private static void DrawChevron(Graphics g, int x, int y, bool down)
		{
			/*using */
			var p = new Pen(Color.FromArgb(72, 79, 88), 1.8f);
			p.SetLineCap(LineCap.Round, LineCap.Round, DashCap.Round);
			if (down)
			{
				g.DrawLines(p, new[] { new Point(x - 4, y - 3), new Point(x, y + 3), new Point(x + 4, y - 3) });
			}
			else
			{
				g.DrawLines(p, new[] { new Point(x - 3, y - 4), new Point(x + 3, y), new Point(x - 3, y + 4) });
			}
		}

		// ─── 아이콘 드로우 메서드들 ──────────────────────────────────
		private static void DrawIconGrid(Graphics g, Rectangle r, bool active)
		{
			/*using*/
			var p = new Pen(active ? C_ACCENT2 : C_TEXT_SEC, 1.5f);
			int hw = r.Width / 2 - 1, hh = r.Height / 2 - 1;
			g.DrawRectangle(p, r.X, r.Y, hw, hh);
			g.DrawRectangle(p, r.X + hw + 2, r.Y, hw, hh);
			g.DrawRectangle(p, r.X, r.Y + hh + 2, hw, hh);
			g.DrawRectangle(p, r.X + hw + 2, r.Y + hh + 2, hw, hh);
		}

		private static void DrawIconMonitor(Graphics g, Rectangle r, bool active)
		{
			/*using*/
			var p = new Pen(active ? C_ACCENT2 : C_TEXT_SEC, 1.5f);
			g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height - 5);
			g.DrawLine(p, r.X + r.Width / 2, r.Bottom - 5, r.X + r.Width / 2, r.Bottom);
			g.DrawLine(p, r.X + 3, r.Bottom, r.Right - 3, r.Bottom);
		}

		private static void DrawIconUser(Graphics g, Rectangle r, bool active)
		{
			/*using*/
			var p = new Pen(active ? C_ACCENT2 : C_TEXT_SEC, 1.5f);
			g.DrawEllipse(p, r.X + 4, r.Y, r.Width - 8, r.Height / 2);
			g.DrawArc(p, r.X, r.Y + r.Height / 2, r.Width, r.Height / 2, 180, 180);
		}

		private static void DrawIconDoc(Graphics g, Rectangle r, bool active)
		{
			/*using*/
			var p = new Pen(active ? C_ACCENT2 : C_TEXT_SEC, 1.5f);
			g.DrawRectangle(p, r.X + 2, r.Y, r.Width - 8, r.Height);
			g.DrawLine(p, r.X + 5, r.Y + 5, r.Right - 8, r.Y + 5);
			g.DrawLine(p, r.X + 5, r.Y + 9, r.Right - 8, r.Y + 9);
			g.DrawLine(p, r.X + 5, r.Y + 13, r.X + r.Width / 2, r.Y + 13);
		}

		private static void DrawIconShield(Graphics g, Rectangle r, bool active)
		{
			/*using*/
			var p = new Pen(active ? C_ACCENT2 : C_TEXT_SEC, 1.5f);
			var pts = new[]
			{
								new PointF(r.X + r.Width / 2f, r.Y),
								new PointF(r.Right, r.Y + 4),
								new PointF(r.Right, r.Y + r.Height * 0.55f),
								new PointF(r.X + r.Width / 2f, r.Bottom),
								new PointF(r.X, r.Y + r.Height * 0.55f),
								new PointF(r.X, r.Y + 4),
						};
			g.DrawPolygon(p, Array.ConvertAll(pts, pt => new Point((int)pt.X, (int)pt.Y)));
		}




		#region public method
		public void BuildContentArea()
		{
			_pnlContent = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = C_BG_DEEP,
				Padding = new Padding(HEADER_HEIGHT, 0, 0, 0)
			};

			// 브레드크럼
			_pnlBreadcrumb = new Panel
			{
				Dock = DockStyle.Top,
				Height = 36,
				BackColor = C_BG_PANEL
			};
			_pnlBreadcrumb.Paint += (s, e) =>
			{
				/*using*/
				var p = new Pen(C_BORDER, 1);
				e.Graphics.DrawLine(p, 0, _pnlBreadcrumb.Height - 1,
															 _pnlBreadcrumb.Width, _pnlBreadcrumb.Height - 1);
			};

			_lblBreadcrumb = new Label
			{
				Dock = DockStyle.Fill,
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(16, 0, 0, 0),
				ForeColor = C_TEXT_SEC,
				BackColor = Color.Transparent,
				Font = new Font("Consolas", 8.5F)
			};
			_pnlBreadcrumb.Controls.Add(_lblBreadcrumb);

			// 고정 600x500 호스트 패널
			_pnlPageHost = new Panel
			{
				Width = CONTENT_W,
				Height = CONTENT_H,
				BackColor = C_BG_PANEL
			};
			// 테두리 효과
			_pnlPageHost.Paint += (s, e) =>
			{
				/*using*/
				var p = new Pen(C_BORDER, 1);
				e.Graphics.DrawRectangle(p, 0, 0, _pnlPageHost.Width - 1, _pnlPageHost.Height - 1);
			};

			// 가운데 정렬 컨테이너
			var center = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = C_BG_DEEP
			};
			center.Controls.Add(_pnlPageHost);

			// 가운데 배치
			center.Resize += (s, e) =>
			{
				_pnlPageHost.Location = new Point(
						(center.Width - CONTENT_W) / 2,
						(center.Height - CONTENT_H) / 2
				);
			};

			_pnlContent.Controls.Add(center);
			_pnlContent.Controls.Add(_pnlBreadcrumb);

			m_mainform.Controls.Add(_pnlContent);
		}
		#endregion
	}
}