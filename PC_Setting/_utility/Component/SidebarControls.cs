using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	/// <summary>
	/// 사이드바 메뉴 항목. 기본 Button 의 사각 Flat 모양 대신 둥근 모서리(6px) 배경, 선 아이콘,
	/// hover/선택 상태, 좌측 액센트 바를 직접 그린다. Tag/Click/Enabled 는 일반 Button 그대로라
	/// 기존 메뉴 전환 로직(OnMainMenuClicked)을 바꾸지 않아도 된다.
	/// 항목 높이 안쪽 위아래 2px 는 항목 사이 간격으로 비워 둔다(Dock 은 Margin 을 무시하기 때문).
	/// </summary>
	public class SidebarButton : Button
	{
		private const int IconSize = 18;
		private const int PadLeft = 12;
		private const int IconTextGap = 12;
		private const int BarWidth = 3;
		private const int BarHeight = 16;

		private bool m_hover;
		private bool m_active;
		private SidebarIcon m_icon = SidebarIcon.None;

		public SidebarButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

			FlatStyle = FlatStyle.Flat;
			FlatAppearance.BorderSize = 0;
			Cursor = Cursors.Hand;
			Font = new Font("맑은 고딕", 9.75F);
			TextAlign = ContentAlignment.MiddleLeft;
		}

		[DefaultValue(SidebarIcon.None)]
		public SidebarIcon Icon
		{
			get { return m_icon; }
			set { m_icon = value; Invalidate(); }
		}

		/// <summary>현재 보고 있는 화면의 메뉴인지. 배경색 + 좌측 액센트 바로 이중 표시한다.</summary>
		[DefaultValue(false)]
		public bool Active
		{
			get { return m_active; }
			set { if (m_active != value) { m_active = value; Invalidate(); } }
		}

		protected override void OnMouseEnter(EventArgs e) { m_hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { m_hover = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
		protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
		protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(Parent != null ? Parent.BackColor : ColorRGB.C_BG_SIDEBAR);
			g.SmoothingMode = SmoothingMode.AntiAlias;

			RectangleF item = new RectangleF(0, 2, Width, Height - 4);

			// 배경: 선택 > hover. 선택 항목은 hover 해도 색이 바뀌지 않아야 현재 위치를 잃지 않는다.
			if (m_active)
				UiPaint.FillRounded(g, ColorRGB.Bg_Selected, item, UiPaint.RadiusButton);
			else if (m_hover && Enabled)
				UiPaint.FillRounded(g, ColorRGB.Bg_Hover, item, UiPaint.RadiusButton);

			// 키보드 포커스 링 (마우스 클릭 후에는 ShowFocusCues 가 false 라 나타나지 않는다)
			if (Focused && ShowFocusCues)
			{
				RectangleF ring = new RectangleF(item.X + 1, item.Y + 1, item.Width - 2, item.Height - 2);
				UiPaint.DrawRounded(g, ColorRGB.Accent, 2f, ring, UiPaint.RadiusButton);
			}

			Color textColor = !Enabled ? ColorRGB.Text_Disabled : ColorRGB.Text_Primary;
			Color iconColor = !Enabled ? ColorRGB.Text_Disabled : (m_active ? ColorRGB.Accent : ColorRGB.Text_Secondary);

			if (m_active)
			{
				RectangleF bar = new RectangleF(item.X, item.Y + (item.Height - BarHeight) / 2f, BarWidth, BarHeight);
				UiPaint.FillRounded(g, ColorRGB.Accent, bar, BarWidth / 2f);
			}

			int iconTop = (int)(item.Y + (item.Height - IconSize) / 2f);
			SidebarIcons.Draw(g, m_icon, new Rectangle(PadLeft, iconTop, IconSize, IconSize), iconColor);

			int textLeft = PadLeft + IconSize + IconTextGap;
			Rectangle textRect = new Rectangle(textLeft, (int)item.Y, Width - textLeft - 8, (int)item.Height);
			TextRenderer.DrawText(g, Text, Font, textRect, textColor,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
				TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
	}

	/// <summary>사이드바 그룹 제목("계정 정책" 등). 클릭되지 않는 보조 텍스트 라벨.</summary>
	public class SidebarSection : Control
	{
		public SidebarSection()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
			SetStyle(ControlStyles.Selectable, false);
			TabStop = false;
			Font = new Font("맑은 고딕", 8.25F, FontStyle.Bold);
		}

		protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.Clear(Parent != null ? Parent.BackColor : ColorRGB.C_BG_SIDEBAR);
			Rectangle rect = new Rectangle(12, 0, Width - 12, Height - 5);
			TextRenderer.DrawText(e.Graphics, Text, Font, rect, ColorRGB.Text_Secondary,
				TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis |
				TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
	}

	public enum SidebarBadgeKind
	{
		Success,
		Warning
	}

	/// <summary>사이드바 하단 상태 배지("관리자 권한"). 색 + 아이콘 + 글자를 함께 써서 색만으로 구분되지 않게 한다.</summary>
	public class SidebarBadge : Control
	{
		private SidebarBadgeKind m_kind = SidebarBadgeKind.Success;

		public SidebarBadge()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
			SetStyle(ControlStyles.Selectable, false);
			TabStop = false;
			Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
		}

		[DefaultValue(SidebarBadgeKind.Success)]
		public SidebarBadgeKind Kind
		{
			get { return m_kind; }
			set { m_kind = value; Invalidate(); }
		}

		protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(Parent != null ? Parent.BackColor : ColorRGB.C_BG_SIDEBAR);
			g.SmoothingMode = SmoothingMode.AntiAlias;

			Color tone = m_kind == SidebarBadgeKind.Success ? ColorRGB.Status_Success : ColorRGB.Status_Warning;
			RectangleF box = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

			// 상태색은 배지 안(옅은 배경/테두리/글자)에만 쓰고 면 전체를 채우지 않는다.
			UiPaint.FillRounded(g, Color.FromArgb(34, tone), box, UiPaint.RadiusButton);
			UiPaint.DrawRounded(g, Color.FromArgb(70, tone), 1f, box, UiPaint.RadiusButton);

			SidebarIcon glyph = m_kind == SidebarBadgeKind.Success ? SidebarIcon.Check : SidebarIcon.Alert;
			SidebarIcons.Draw(g, glyph, new Rectangle(12, (Height - 14) / 2, 14, 14), tone, 2f);

			Rectangle textRect = new Rectangle(34, 0, Width - 34 - 8, Height);
			TextRenderer.DrawText(g, Text, Font, textRect, tone,
				TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
				TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
	}
}
