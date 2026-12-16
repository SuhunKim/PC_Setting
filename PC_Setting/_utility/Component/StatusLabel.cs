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
			if (string.IsNullOrEmpty(Text)) return;

			Graphics g = e.Graphics;
			g.SmoothingMode = SmoothingMode.AntiAlias;

			Font font = new Font(Font.FontFamily, 9F, FontStyle.Bold);
			try
			{
				Size textSize = TextRenderer.MeasureText(g, Text, font, new Size(int.MaxValue, int.MaxValue),
					TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
				int width = Math.Min(Width - 2, PadX + DotSize + DotGap + textSize.Width + PadX);
				RectangleF pill = new RectangleF((Width - width) / 2f, (Height - PillHeight) / 2f, width, PillHeight);

				UiPaint.FillRounded(g, Color.FromArgb(36, ForeColor), pill, PillHeight / 2f);

				float dotY = pill.Top + (PillHeight - DotSize) / 2f;
				using (SolidBrush dot = new SolidBrush(ForeColor))
					g.FillEllipse(dot, pill.Left + PadX, dotY, DotSize, DotSize);

				Rectangle textRect = new Rectangle((int)(pill.Left + PadX + DotSize + DotGap), (int)pill.Top,
					(int)(pill.Width - PadX - DotSize - DotGap), PillHeight);
				TextRenderer.DrawText(g, Text, font, textRect, ForeColor,
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
					TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			}
			finally
			{
				font.Dispose();
			}
		}
	}
}
