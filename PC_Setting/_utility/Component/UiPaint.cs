using System.Drawing;
using System.Drawing.Drawing2D;

namespace PC_Setting
{
	/// <summary>
	/// 둥근 모서리 등 공통 그리기 도구. 라운드는 docs/design/ui-ux-guidelines.md 2장의 3단계만 쓴다.
	/// </summary>
	public static class UiPaint
	{
		/// <summary>작은 컨트롤(입력 필드/체크박스)</summary>
		public const int RadiusControl = 4;
		/// <summary>버튼, 사이드바 메뉴 항목</summary>
		public const int RadiusButton = 6;
		/// <summary>카드 / 패널</summary>
		public const int RadiusCard = 8;

		/// <summary>안티앨리어싱을 켠 채로 그릴 수 있게 모서리가 둥근 사각형 경로를 만든다.</summary>
		public static GraphicsPath RoundedRect(RectangleF rect, float radius)
		{
			GraphicsPath path = new GraphicsPath();
			float d = radius * 2f;
			if (radius <= 0f || d > rect.Width || d > rect.Height)
			{
				path.AddRectangle(rect);
				return path;
			}

			path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
			path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
			path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
			path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
			path.CloseFigure();
			return path;
		}

		public static void FillRounded(Graphics g, Color color, RectangleF rect, float radius)
		{
			using (GraphicsPath path = RoundedRect(rect, radius))
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.FillPath(brush, path);
			}
		}

		public static void DrawRounded(Graphics g, Color color, float width, RectangleF rect, float radius)
		{
			using (GraphicsPath path = RoundedRect(rect, radius))
			using (Pen pen = new Pen(color, width))
			{
				g.DrawPath(pen, path);
			}
		}
	}
}
