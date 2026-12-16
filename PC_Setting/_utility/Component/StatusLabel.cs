using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	/// <summary>
	/// PASS / FAIL / N/A 상태 표시용 라벨. 글자색(ForeColor)을 그대로 쓰되 옅은 같은 색 알약 배경과 점을 함께
	/// 그려, 색만으로 구분하지 않고 모양(점 + 글자)으로도 상태를 읽을 수 있게 한다.
	/// 기존 코드가 Text/ForeColor 만 바꾸면 되므로 판정 로직(SetStatusLabel 등)은 그대로 둔다.
	/// 상태색은 배지 안(옅은 배경/점/글자)에만 쓰고 면 전체를 채우지 않는다.
	/// </summary>
	public class StatusLabel : Label
	{
		private const int PillHeight = 24;
		private const int PadX = 12;
		private const int DotSize = 6;
		private const int DotGap = 6;

		public StatusLabel()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
				ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
				ControlStyles.SupportsTransparentBackColor, true);
			BackColor = Color.Transparent;
			AutoSize = false;
		}

		protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
		protected override void OnForeColorChanged(EventArgs e) { Invalidate(); base.OnForeColorChanged(e); }

		protected override void OnPaint(PaintEventArgs e)
		{
			DrawPill(e.Graphics, Text, ForeColor, new Rectangle(0, 0, Width, Height), Font, PillHeight, PadX, true);
		}

		/// <summary>
		/// area 안에 상태 알약(옅은 배경 + 점 + 글자)을 그린다. 상태 라벨과 표(DataGridView)의 상태 셀이 함께 쓴다.
		/// center 가 false 면 area 왼쪽에서 8px 띄워 붙인다.
		/// </summary>
		public static void DrawPill(Graphics g, string text, Color tone, Rectangle area, Font baseFont, int pillHeight, int padX, bool center)
		{
			if (string.IsNullOrEmpty(text)) return;

			SmoothingMode oldMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;

			Font font = new Font(baseFont.FontFamily, 9F, FontStyle.Bold);
			try
			{
				Size textSize = TextRenderer.MeasureText(g, text, font, new Size(int.MaxValue, int.MaxValue),
					TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
				int width = Math.Min(area.Width - 2, padX + DotSize + DotGap + textSize.Width + padX);
				int height = Math.Min(pillHeight, area.Height - 2);
				float left = center ? area.Left + (area.Width - width) / 2f : area.Left + 8;
				RectangleF pill = new RectangleF(left, area.Top + (area.Height - height) / 2f, width, height);

				UiPaint.FillRounded(g, Color.FromArgb(36, tone), pill, height / 2f);

				using (SolidBrush dot = new SolidBrush(tone))
					g.FillEllipse(dot, pill.Left + padX, pill.Top + (height - DotSize) / 2f, DotSize, DotSize);

				int textLeft = (int)(pill.Left + padX + DotSize + DotGap);
				Rectangle textRect = new Rectangle(textLeft, (int)pill.Top, (int)(pill.Right - textLeft), height);
				TextRenderer.DrawText(g, text, font, textRect, tone,
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
					TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			}
			finally
			{
				font.Dispose();
				g.SmoothingMode = oldMode;
			}
		}
	}
}
