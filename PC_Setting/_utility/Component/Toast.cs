using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PC_Setting
{
	/// <summary>토스트 알림 종류. 아이콘/강조색(ColorRGB.Status_*)을 결정한다.</summary>
	public enum ToastType
	{
		Success,
		Warning,
		Error
	}

	/// <summary>
	/// 비모달 토스트 알림(공통 컴포넌트). 단순 성공 알림처럼 사용자가 확인 버튼을 눌러야 할
	/// 이유가 없는 결과 표시에 쓴다. 실패/오류, 되돌릴 수 없는 작업의 확인 질문은 계속
	/// MessageBox 를 쓴다(docs/design/components/Toast.md 참고).
	///
	/// 호출 컨트롤이 속한 최상위 Form 의 우측 하단에 소유(Owner) 폼으로 띄운다.
	/// 별도 윈도우를 쓰는 이유는 자식 컨트롤로는 부모 위 반투명 페이드가 불가능하고,
	/// 다른 형제 컨트롤에 가려질 수 있기 때문이다. 활성화되지 않으므로(WS_EX_NOACTIVATE)
	/// 입력 포커스를 가로채지 않는다.
	/// </summary>
	public static class Toast
	{
		public const int DefaultDurationMs = 3000;

		// 같은 폼에 동시에 보이는 최대 개수. 넘치면 가장 오래된 것부터 치운다.
		private const int MaxVisible = 3;

		// UI 스레드에서만 접근한다(Show 가 BeginInvoke 로 UI 스레드로 넘긴다).
		private static readonly List<ToastForm> s_active = new List<ToastForm>();

		public static void Success(Control source, string message, int durationMs = DefaultDurationMs)
		{
			Show(source, message, ToastType.Success, durationMs);
		}

		public static void Warning(Control source, string message, int durationMs = DefaultDurationMs)
		{
			Show(source, message, ToastType.Warning, durationMs);
		}

		public static void Error(Control source, string message, int durationMs = DefaultDurationMs)
		{
			Show(source, message, ToastType.Error, durationMs);
		}

		/// <param name="source">호출한 컨트롤. 이 컨트롤의 최상위 Form 에 토스트를 띄운다. UI 스레드 밖에서 호출해도 된다.</param>
		public static void Show(Control source, string message, ToastType type = ToastType.Success, int durationMs = DefaultDurationMs)
		{
			if (string.IsNullOrEmpty(message)) return;

			try
			{
				Control marshal = source;
				if (marshal == null && Application.OpenForms.Count > 0) marshal = Application.OpenForms[0];

				if (marshal != null && marshal.IsHandleCreated && marshal.InvokeRequired)
				{
					marshal.BeginInvoke(new Action(() => ShowCore(source, message, type, durationMs)));
					return;
				}

				ShowCore(source, message, type, durationMs);
			}
			catch (Exception ex)
			{
				// 알림 실패가 본래 작업(적용/저장) 흐름을 깨뜨리면 안 된다.
				Debug.WriteLine($"[Toast] {ex.Message}");
			}
		}

		private static void ShowCore(Control source, string message, ToastType type, int durationMs)
		{
			Form owner = ResolveOwner(source);
			if (owner == null)
			{
				// 띄울 창이 없으면(폼이 아직 없거나 이미 닫힘) 알림이 사라지지 않게 MessageBox 로 대체한다.
				MessageBox.Show(message, "알림", MessageBoxButtons.OK, ToIcon(type));
				return;
			}

			// 최소화된 상태에서는 보여줄 곳이 없다.
			if (owner.WindowState == FormWindowState.Minimized) return;

			// 같은 알림이 연달아 오면(연타) 쌓지 않고 표시 시간만 연장한다.
			foreach (ToastForm t in s_active)
			{
				if (t.OwnerForm == owner && t.ToastType == type && t.Message == message)
				{
					t.Restart(durationMs);
					return;
				}
			}

			// 최대 개수를 넘으면 가장 오래된 것을 즉시 치운다.
			int count = 0;
			foreach (ToastForm t in s_active) if (t.OwnerForm == owner) count++;
			for (int i = 0; i < s_active.Count && count >= MaxVisible; i++)
			{
				if (s_active[i].OwnerForm != owner) continue;
				ToastForm victim = s_active[i];
				victim.Close();         // FormClosed 에서 s_active 에서도 제거된다
				s_active.Remove(victim);   // (이미 제거됐으면 아무 일도 없음)
				i--;
				count--;
			}

			ToastForm toast = new ToastForm(owner, message, type, durationMs);
			toast.FormClosed += OnToastClosed;
			s_active.Add(toast);
			Reflow(owner);
			toast.Show(owner);
		}

		private static void OnToastClosed(object sender, FormClosedEventArgs e)
		{
			ToastForm toast = (ToastForm)sender;
			toast.FormClosed -= OnToastClosed;
			s_active.Remove(toast);
			Reflow(toast.OwnerForm);
		}

		private static Form ResolveOwner(Control source)
		{
			Form owner = source != null ? source.TopLevelControl as Form : null;
			if (owner == null) owner = Form.ActiveForm;
			if (owner == null && Application.OpenForms.Count > 0) owner = Application.OpenForms[0];
			if (owner == null || owner.IsDisposed || !owner.IsHandleCreated) return null;
			return owner;
		}

		private static MessageBoxIcon ToIcon(ToastType type)
		{
			switch (type)
			{
				case ToastType.Warning: return MessageBoxIcon.Warning;
				case ToastType.Error: return MessageBoxIcon.Error;
				default: return MessageBoxIcon.Information;
			}
		}

		/// <summary>owner 의 클라이언트 영역 우측 하단 기준으로 토스트를 아래(최신)에서 위(오래됨) 순으로 쌓는다.</summary>
		internal static void Reflow(Form owner)
		{
			if (owner == null || owner.IsDisposed || !owner.IsHandleCreated) return;
			if (owner.WindowState == FormWindowState.Minimized) return;

			float scale = owner.DeviceDpi / 96f;
			int margin = (int)(24 * scale);
			int gap = (int)(8 * scale);

			Rectangle client = owner.RectangleToScreen(owner.ClientRectangle);
			int right = client.Right - margin;
			int bottom = client.Bottom - margin;

			for (int i = s_active.Count - 1; i >= 0; i--)
			{
				ToastForm t = s_active[i];
				if (t.OwnerForm != owner || t.IsDisposed) continue;
				t.Location = new Point(right - t.Width, bottom - t.Height);
				bottom -= t.Height + gap;
			}
		}
	}

	/// <summary>토스트 한 개를 그리는 윈도우. 외부에서는 Toast 정적 클래스를 통해서만 만든다.</summary>
	internal sealed class ToastForm : Form
	{
		private const int WS_EX_NOACTIVATE = 0x08000000;
		private const int WS_EX_TOOLWINDOW = 0x00000080;
		private const int WM_MOUSEACTIVATE = 0x0021;
		private const int MA_NOACTIVATE = 3;

		private const int FadeInMs = 150;
		private const int FadeOutMs = 300;

		private enum Phase { FadeIn, Hold, FadeOut }

		private readonly Form m_owner;
		private readonly string m_message;
		private readonly ToastType m_type;
		private readonly Color m_accent;
		private readonly Font m_font;
		private readonly float m_scale;
		private readonly Timer m_timer;
		private readonly Stopwatch m_watch = new Stopwatch();

		private int m_holdMs;
		private Phase m_phase = Phase.FadeIn;
		private Rectangle m_iconRect;
		private Rectangle m_textRect;

		private const TextFormatFlags TextFlags =
			TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.Left | TextFormatFlags.VerticalCenter;

		public Form OwnerForm { get { return m_owner; } }
		public ToastType ToastType { get { return m_type; } }
		public string Message { get { return m_message; } }

		public ToastForm(Form owner, string message, ToastType type, int holdMs)
		{
			m_owner = owner;
			m_message = message;
			m_type = type;
			m_holdMs = holdMs;
			m_scale = owner.DeviceDpi / 96f;

			switch (type)
			{
				case ToastType.Warning: m_accent = ColorRGB.Status_Warning; break;
				case ToastType.Error: m_accent = ColorRGB.Status_Danger; break;
				default: m_accent = ColorRGB.Status_Success; break;
			}

			SetStyle(ControlStyles.Selectable, false);
			DoubleBuffered = true;
			FormBorderStyle = FormBorderStyle.None;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.Manual;
			BackColor = ColorRGB.Bg_Card;
			Opacity = 0;
			Cursor = Cursors.Hand;   // 클릭하면 바로 닫힘을 암시

			m_font = new Font("Malgun Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point);
			Font = m_font;

			LayoutToast();

			m_timer = new Timer { Interval = 15 };
			m_timer.Tick += OnTick;
			m_watch.Start();
			m_timer.Start();

			m_owner.LocationChanged += OnOwnerMoved;
			m_owner.SizeChanged += OnOwnerMoved;
			m_owner.FormClosing += OnOwnerClosing;
		}

		/// <summary>같은 알림이 다시 요청되면 표시 시간을 처음부터 다시 센다(페이드아웃 중이었다면 되살린다).</summary>
		public void Restart(int holdMs)
		{
			m_holdMs = holdMs;
			m_phase = Phase.Hold;
			Opacity = 1;
			m_watch.Restart();
		}

		// 크기/아이콘/텍스트 영역 계산 (8px 배수 기준: 패딩 16, 아이콘 20 + 간격 12, 외곽 여백은 Toast.Reflow 의 24)
		private void LayoutToast()
		{
			int pad = (int)(16 * m_scale);
			int icon = (int)(20 * m_scale);
			int gap = (int)(12 * m_scale);
			int maxTextW = (int)(320 * m_scale);
			int minTextW = (int)(160 * m_scale);

			Size measured = TextRenderer.MeasureText(m_message, m_font, new Size(maxTextW, 0), TextFlags);
			int textW = Math.Max(minTextW, Math.Min(maxTextW, measured.Width));
			int textH = Math.Max(icon, measured.Height);

			ClientSize = new Size(pad * 2 + icon + gap + textW, pad * 2 + textH);

			m_iconRect = new Rectangle(pad, pad + (textH - icon) / 2, icon, icon);
			m_textRect = new Rectangle(pad + icon + gap, pad, textW, textH);

			// 모서리 라운드: 가이드 4/6/8px 중 카드/패널급인 8px
			using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, Width, Height), (int)(8 * m_scale)))
			{
				Region = new Region(path);
			}
		}

		private static GraphicsPath RoundedRect(Rectangle r, int radius)
		{
			int d = radius * 2;
			GraphicsPath p = new GraphicsPath();
			p.AddArc(r.X, r.Y, d, d, 180, 90);
			p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
			p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
			p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
			p.CloseFigure();
			return p;
		}

		// 포커스를 가로채지 않는다.
		protected override bool ShowWithoutActivation { get { return true; } }

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams cp = base.CreateParams;
				cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
				return cp;
			}
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == WM_MOUSEACTIVATE)
			{
				m.Result = (IntPtr)MA_NOACTIVATE;   // 클릭해도 활성화(포커스 이동)하지 않음
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
			BeginFadeOut();
		}

		private void BeginFadeOut()
		{
			if (m_phase == Phase.FadeOut) return;
			m_phase = Phase.FadeOut;
			m_watch.Restart();
		}

		private void OnTick(object sender, EventArgs e)
		{
			long elapsed = m_watch.ElapsedMilliseconds;
			switch (m_phase)
			{
				case Phase.FadeIn:
					Opacity = Math.Min(1.0, (double)elapsed / FadeInMs);
					if (elapsed >= FadeInMs)
					{
						m_phase = Phase.Hold;
						m_watch.Restart();
					}
					break;

				case Phase.Hold:
					// 마우스를 올려두고 읽는 중이면 사라지지 않게 시간을 다시 센다.
					if (Bounds.Contains(Cursor.Position))
					{
						m_watch.Restart();
					}
					else if (elapsed >= m_holdMs)
					{
						BeginFadeOut();
					}
					break;

				case Phase.FadeOut:
					Opacity = Math.Max(0.0, 1.0 - (double)elapsed / FadeOutMs);
					if (elapsed >= FadeOutMs) Close();
					break;
			}
		}

		private void OnOwnerMoved(object sender, EventArgs e)
		{
			Toast.Reflow(m_owner);
		}

		private void OnOwnerClosing(object sender, FormClosingEventArgs e)
		{
			if (!e.Cancel) Close();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Graphics g = e.Graphics;
			g.SmoothingMode = SmoothingMode.AntiAlias;

			// 1px 보더 (Region 안쪽에 그려지도록 0.5px 안쪽으로)
			using (GraphicsPath border = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), (int)(8 * m_scale)))
			using (Pen pen = new Pen(ColorRGB.Border, 1f))
			{
				g.DrawPath(pen, border);
			}

			// 상태 아이콘: 상태색 원 + 배경색 글리프(순수 흑백 미사용)
			using (SolidBrush b = new SolidBrush(m_accent))
			{
				g.FillEllipse(b, m_iconRect);
			}
			DrawGlyph(g);

			TextRenderer.DrawText(g, m_message, m_font, m_textRect, ColorRGB.Text_Primary, TextFlags);
		}

		private void DrawGlyph(Graphics g)
		{
			float w = Math.Max(2f, 2f * m_scale);
			using (Pen pen = new Pen(ColorRGB.Bg_Card, w) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
			using (SolidBrush dot = new SolidBrush(ColorRGB.Bg_Card))
			{
				float x = m_iconRect.X, y = m_iconRect.Y, s = m_iconRect.Width;
				switch (m_type)
				{
					case ToastType.Success:
						g.DrawLines(pen, new[]
						{
							new PointF(x + s * 0.28f, y + s * 0.52f),
							new PointF(x + s * 0.44f, y + s * 0.68f),
							new PointF(x + s * 0.74f, y + s * 0.34f)
						});
						break;

					case ToastType.Warning:
						g.DrawLine(pen, x + s * 0.5f, y + s * 0.26f, x + s * 0.5f, y + s * 0.56f);
						g.FillEllipse(dot, x + s * 0.5f - w / 2f, y + s * 0.70f - w / 2f, w, w);
						break;

					default:
						g.DrawLine(pen, x + s * 0.32f, y + s * 0.32f, x + s * 0.68f, y + s * 0.68f);
						g.DrawLine(pen, x + s * 0.68f, y + s * 0.32f, x + s * 0.32f, y + s * 0.68f);
						break;
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				m_owner.LocationChanged -= OnOwnerMoved;
				m_owner.SizeChanged -= OnOwnerMoved;
				m_owner.FormClosing -= OnOwnerClosing;
				m_timer.Stop();
				m_timer.Dispose();
				m_font.Dispose();
			}
			base.Dispose(disposing);
		}
	}
}
