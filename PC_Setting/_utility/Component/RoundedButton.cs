using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	/// <summary>
	/// 본문 카드 안에서 쓰는 보조 버튼. 둥근 모서리(6px) + 1px 테두리 + hover/눌림 배경을 직접 그린다.
	/// 클릭/Enabled/Text/Font 는 일반 Button 그대로라 기존 핸들러를 건드리지 않고 타입만 바꿔 쓴다.
	/// </summary>
	public class RoundedButton : Button
	{
		private bool m_hover;
		private bool m_pressed;

		public RoundedButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
			FlatStyle = FlatStyle.Flat;
			FlatAppearance.BorderSize = 0;
			Cursor = Cursors.Hand;
		}

		protected override void OnMouseEnter(EventArgs e) { m_hover = true; Invalidate(); base.OnMouseEnter(e); }
		protected override void OnMouseLeave(EventArgs e) { m_hover = false; m_pressed = false; Invalidate(); base.OnMouseLeave(e); }
		protected override void OnMouseDown(MouseEventArgs e) { m_pressed = true; Invalidate(); base.OnMouseDown(e); }
		protected override void OnMouseUp(MouseEventArgs e) { m_pressed = false; Invalidate(); base.OnMouseUp(e); }
		protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
		protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
		protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.Clear(Parent != null && Parent.BackColor != Color.Transparent ? Parent.BackColor : ColorRGB.Bg_Card);
			g.SmoothingMode = SmoothingMode.AntiAlias;

			RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);

			Color fill = ColorRGB.Bg_Hover;
			if (Enabled && m_pressed) fill = ColorRGB.Bg_Selected;
			else if (Enabled && m_hover) fill = Color.FromArgb(54, 57, 63);

			UiPaint.FillRounded(g, fill, rect, UiPaint.RadiusButton);
			UiPaint.DrawRounded(g, Focused && ShowFocusCues ? ColorRGB.Accent : ColorRGB.Border, Focused && ShowFocusCues ? 2f : 1f, rect, UiPaint.RadiusButton);

			TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height),
				Enabled ? ColorRGB.Text_Primary : ColorRGB.Text_Disabled,
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
				TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
	}
}
