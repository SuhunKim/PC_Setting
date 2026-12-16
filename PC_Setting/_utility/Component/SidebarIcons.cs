using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace PC_Setting
{
	public enum SidebarIcon
	{
		None,
		Home,       // 대시보드
		Laptop,     // PC 정보
		Lock,       // 암호 정책
		User,       // 로컬 계정
		Eye,        // 감사 정책
		Key,        // 사용자 권한 할당
		File,       // 이벤트 로그
		Globe,      // 네트워크 보안
		Monitor,    // NetBIOS 설정
		Gear,       // 환경 설정
		Check,      // 배지: 정상 / 헤더: 적용
		Alert,      // 배지: 주의
		Refresh,    // 헤더: 새로 고침
		Open        // 헤더: 편집기 열기
	}

	/// <summary>
	/// 사이드바 선 아이콘. 이미지 리소스 없이 24x24 격자 기준 벡터로 그려서 색(hover/선택/비활성)을
	/// 코드에서 바꿀 수 있고 어떤 크기에서도 흐려지지 않는다.
	/// </summary>
	public static class SidebarIcons
	{
		public static void Draw(Graphics g, SidebarIcon icon, Rectangle bounds, Color color, float strokeWidth = 1.6f)
		{
			if (icon == SidebarIcon.None) return;

			GraphicsState state = g.Save();
			try
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;

				// 24 격자 좌표를 bounds 에 맞춘다. 펜 굵기는 확대 비율에 따라 같이 늘어나므로 미리 나눠 둔다.
				float scale = bounds.Width / 24f;
				g.TranslateTransform(bounds.Left, bounds.Top);
				g.ScaleTransform(scale, scale);

				using (Pen pen = new Pen(color, strokeWidth / scale))
				{
					pen.StartCap = LineCap.Round;
					pen.EndCap = LineCap.Round;
					pen.LineJoin = LineJoin.Round;
					DrawShape(g, pen, icon);
				}
			}
			finally
			{
				g.Restore(state);
			}
		}

		/// <summary>버튼 BackgroundImage 처럼 이미지가 필요한 곳에 쓰는 아이콘 비트맵.</summary>
		public static Bitmap ToBitmap(SidebarIcon icon, int size, Color color, float strokeWidth = 1.6f)
		{
			Bitmap bmp = new Bitmap(size, size);
			using (Graphics g = Graphics.FromImage(bmp))
			{
				Draw(g, icon, new Rectangle(0, 0, size, size), color, strokeWidth);
			}
			return bmp;
		}

		private static void DrawShape(Graphics g, Pen pen, SidebarIcon icon)
		{
			switch (icon)
			{
				case SidebarIcon.Home:
					g.DrawLines(pen, new[] { P(3, 11), P(12, 3), P(21, 11) });
					g.DrawLines(pen, new[] { P(5, 9.5f), P(5, 21), P(19, 21), P(19, 9.5f) });
					g.DrawLines(pen, new[] { P(10, 21), P(10, 14), P(14, 14), P(14, 21) });
					break;

				case SidebarIcon.Laptop:
					RoundRect(g, pen, 5, 5, 14, 10, 1.5f);
					g.DrawLine(pen, P(2, 19), P(22, 19));
					break;

				case SidebarIcon.Lock:
					RoundRect(g, pen, 5, 11, 14, 10, 2f);
					using (GraphicsPath shackle = new GraphicsPath())
					{
						shackle.AddLine(8, 11, 8, 7);
						shackle.AddArc(8, 3, 8, 8, 180, 180);
						shackle.AddLine(16, 7, 16, 11);
						g.DrawPath(pen, shackle);
					}
					break;

				case SidebarIcon.User:
					g.DrawEllipse(pen, 8f, 4f, 8f, 8f);
					g.DrawArc(pen, 5f, 14f, 14f, 14f, 180, 180);
					break;

				case SidebarIcon.Eye:
					using (GraphicsPath eye = new GraphicsPath())
					{
						eye.AddBezier(P(2, 12), P(6, 5), P(18, 5), P(22, 12));
						eye.AddBezier(P(22, 12), P(18, 19), P(6, 19), P(2, 12));
						g.DrawPath(pen, eye);
					}
					g.DrawEllipse(pen, 9f, 9f, 6f, 6f);
					break;

				case SidebarIcon.Key:
					g.DrawEllipse(pen, 3f, 13f, 8f, 8f);
					g.DrawLine(pen, P(9.7f, 14.3f), P(20, 4));
					g.DrawLine(pen, P(16, 8), P(19, 11));
					g.DrawLine(pen, P(13.5f, 10.5f), P(16, 13));
					break;

				case SidebarIcon.File:
					g.DrawLines(pen, new[] { P(5, 2), P(13, 2), P(19, 8), P(19, 22), P(5, 22), P(5, 2) });
					g.DrawLines(pen, new[] { P(13, 2), P(13, 8), P(19, 8) });
					break;

				case SidebarIcon.Globe:
					g.DrawEllipse(pen, 3f, 3f, 18f, 18f);
					g.DrawEllipse(pen, 8f, 3f, 8f, 18f);
					g.DrawLine(pen, P(3, 12), P(21, 12));
					break;

				case SidebarIcon.Monitor:
					RoundRect(g, pen, 3, 4, 18, 12, 2f);
					g.DrawLine(pen, P(8, 20), P(16, 20));
					g.DrawLine(pen, P(12, 16), P(12, 20));
					break;

				case SidebarIcon.Gear:
					g.DrawEllipse(pen, 9f, 9f, 6f, 6f);
					g.DrawEllipse(pen, 5f, 5f, 14f, 14f);
					for (int i = 0; i < 8; i++)
					{
						double a = i * Math.PI / 4;
						float cos = (float)Math.Cos(a), sin = (float)Math.Sin(a);
						g.DrawLine(pen, P(12 + cos * 7f, 12 + sin * 7f), P(12 + cos * 10f, 12 + sin * 10f));
					}
					break;

				case SidebarIcon.Check:
					g.DrawLines(pen, new[] { P(4, 12.5f), P(9.5f, 18), P(20, 6.5f) });
					break;

				case SidebarIcon.Refresh:
					g.DrawArc(pen, 4f, 4f, 16f, 16f, -7f, -313f);
					g.DrawLines(pen, new[] { P(20, 4), P(20, 11), P(13, 11) });
					break;

				case SidebarIcon.Open:
					g.DrawLines(pen, new[] { P(11, 6), P(5, 6), P(5, 19), P(18, 19), P(18, 13) });
					g.DrawLines(pen, new[] { P(14, 3), P(21, 3), P(21, 10) });
					g.DrawLine(pen, P(21, 3), P(10, 14));
					break;

				case SidebarIcon.Alert:
					g.DrawEllipse(pen, 3f, 3f, 18f, 18f);
					g.DrawLine(pen, P(12, 7.5f), P(12, 13));
					g.DrawLine(pen, P(12, 16.5f), P(12, 16.6f));
					break;
			}
		}

		private static PointF P(float x, float y)
		{
			return new PointF(x, y);
		}

		private static void RoundRect(Graphics g, Pen pen, float x, float y, float w, float h, float r)
		{
			using (GraphicsPath path = UiPaint.RoundedRect(new RectangleF(x, y, w, h), r))
			{
				g.DrawPath(pen, path);
			}
		}
	}
}
