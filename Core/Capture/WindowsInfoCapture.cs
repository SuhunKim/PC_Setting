using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Automation;

namespace PC_Setting_AI
{
	/// <summary>
	/// Windows 설정 > 시스템 > 정보(ms-settings:about) 창을 열어 PNG 한 장으로 저장한다.
	/// (장치 사양 / Windows 사양까지 저장하고, '관련' 섹션 이하는 제외한다)
	///
	/// - 설정은 UWP(ApplicationFrameWindow)라 PrintWindow(PW_RENDERFULLCONTENT)로 캡처하고,
	///   보이는 프레임 영역(DWM extended frame bounds)만 잘라 쓴다. 렌더링이 비어 있으면
	///   창을 앞으로 가져와 화면 캡처로 한 번 더 시도한다.
	/// - 화면보다 긴 정보 화면(Windows 11 등)은 UI Automation ScrollPattern으로 스크롤하며 여러 장을
	///   찍고, 인접 캡처의 겹치는 영역을 픽셀 비교로 찾아 한 장으로 이어 붙인다. 한 화면에 다 들어가면
	///   (Windows 10 등) 한 장만 찍는다.
	/// - '관련'/'Related' 제목(UI Automation으로 찾음)이 보이는 지점까지만 찍고 그 위에서 자른다.
	///   제목이 없는 레이아웃(예: Windows 10의 'Related settings'는 오른쪽 열)은 자르지 않는다.
	/// - 우리가 연 설정 창은 캡처 후 닫고, 원래 열려 있던 창은 크기/최소화 상태를 되돌린다.
	/// - 대기(Thread.Sleep)가 있으므로 호출 측에서 Task.Run 등으로 백그라운드에서 실행한다.
	/// </summary>
	public static class WindowsInfoCapture
	{
		private const int CaptureWidth = 1000;
		private const int MaxPages = 12;
		private const int CutMargin = 20; // '관련' 제목 위로 남기는 여백(px)

		/// <summary>이 이름의 제목(섹션) 이하는 캡처에서 제외한다. 이름이 정확히 같을 때만 해당.</summary>
		private static readonly string[] CutHeadings = new string[] { "관련", "Related" };

		/// <summary>
		/// 설정 > 정보 화면을 캡처해 outDir에 저장하고 저장된 파일 경로를 반환한다.
		/// 파일명: &lt;PC이름&gt;_PCInfo_&lt;yyyyMMdd_HHmmss&gt;.png
		/// </summary>
		/// <param name="outDir">저장 폴더 (없으면 생성)</param>
		public static string Capture(string outDir)
		{
			return Capture(outDir, 0);
		}

		/// <summary>
		/// windowHeight: 캡처 때 설정 창 높이(px). 0이면 화면 높이. 작게 주면 스크롤/이어 붙이기 경로를 확인할 수 있다.
		/// </summary>
		public static string Capture(string outDir, int windowHeight)
		{
			if (string.IsNullOrEmpty(outDir)) throw new ArgumentException("저장 폴더가 지정되지 않았습니다.", "outDir");
			Directory.CreateDirectory(outDir);

			// 호출 앱이 DPI 비인식이어도 다른 프로세스 창 좌표를 실제 픽셀로 얻도록 이 스레드만 Per-Monitor로 전환
			IntPtr prevDpi = NativeMethods.EnterPerMonitorDpi();
			IntPtr hWnd = IntPtr.Zero;
			bool openedByUs = false, resized = false, wasMinimized = false;
			NativeMethods.RECT origRect = new NativeMethods.RECT();
			try
			{
				openedByUs = FindSettingsWindow() == IntPtr.Zero;
				Process.Start(new ProcessStartInfo("ms-settings:about") { UseShellExecute = true });
				hWnd = WaitSettingsWindow();

				// 이미 열려 있던 창은 나중에 원래대로 되돌릴 수 있게 상태를 기록
				wasMinimized = NativeMethods.IsIconic(hWnd);
				if (wasMinimized) NativeMethods.ShowWindow(hWnd, 9); // SW_RESTORE
				NativeMethods.GetWindowRect(hWnd, out origRect);

				// 가능한 한 많이 보이도록 창을 키운다 (최대화 상태면 이미 충분히 큼)
				bool zoomed = NativeMethods.IsZoomed(hWnd);
				if (zoomed && windowHeight > 0) NativeMethods.ShowWindow(hWnd, 9); // 높이를 직접 지정하면 최대화 해제 후 적용
				if (!zoomed || windowHeight > 0)
				{
					int height = windowHeight > 0 ? windowHeight : NativeMethods.GetSystemMetrics(1); // SM_CYSCREEN
					NativeMethods.MoveWindow(hWnd, 0, 0, CaptureWidth, height, true);
					resized = true;
				}
				WaitContentReady(hWnd); // 시작 화면(스플래시)이 끝나고 '정보' 화면이 그려질 때까지 대기

				string file = Path.Combine(outDir, string.Format("{0}_PCInfo_{1:yyyyMMdd_HHmmss}.png",
					Environment.MachineName, DateTime.Now));
				using (Bitmap img = CaptureAllPages(hWnd))
					img.Save(file, ImageFormat.Png);
				return file;
			}
			finally
			{
				if (hWnd != IntPtr.Zero)
				{
					if (openedByUs)
					{
						NativeMethods.PostMessage(hWnd, 0x0010, IntPtr.Zero, IntPtr.Zero); // WM_CLOSE
					}
					else
					{
						if (resized)
							NativeMethods.MoveWindow(hWnd, origRect.L, origRect.T, origRect.R - origRect.L, origRect.B - origRect.T, true);
						if (wasMinimized) NativeMethods.ShowWindow(hWnd, 6); // SW_MINIMIZE
					}
				}
				NativeMethods.RestoreDpi(prevDpi);
			}
		}

		#region window lookup

		/// <summary>
		/// 설정(SystemSettings) 앱을 호스팅하는 ApplicationFrameWindow를 찾는다. 없으면 IntPtr.Zero.
		/// </summary>
		private static IntPtr FindSettingsWindow()
		{
			IntPtr found = IntPtr.Zero;
			NativeMethods.EnumWindows((h, l) =>
			{
				StringBuilder cls = new StringBuilder(64);
				NativeMethods.GetClassName(h, cls, 64);
				if (cls.ToString() != "ApplicationFrameWindow") return true;
				int cloaked;
				if (NativeMethods.DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true; // DWMWA_CLOAKED
				if (!IsSettingsFrame(h)) return true;
				found = h;
				return false;
			}, IntPtr.Zero);
			return found;
		}

		private static bool IsSettingsFrame(IntPtr frame)
		{
			// 1) 프레임 안의 CoreWindow가 SystemSettings 프로세스 소유인지 확인
			IntPtr core = NativeMethods.FindWindowEx(frame, IntPtr.Zero, "Windows.UI.Core.CoreWindow", null);
			if (core != IntPtr.Zero)
			{
				uint pid;
				NativeMethods.GetWindowThreadProcessId(core, out pid);
				try
				{
					using (Process p = Process.GetProcessById((int)pid))
						return string.Equals(p.ProcessName, "SystemSettings", StringComparison.OrdinalIgnoreCase);
				}
				catch { return false; }
			}

			// 2) 앱이 일시 중단/재연결 중이면 프레임에 CoreWindow가 보이지 않을 수 있다.
			//    이때는 SystemSettings 프로세스의 창 제목(OS 언어에 맞게 표시되는 '설정'/'Settings')과 프레임 제목을 비교한다.
			StringBuilder title = new StringBuilder(256);
			NativeMethods.GetWindowText(frame, title, 256);
			if (title.Length == 0) return false;
			foreach (Process p in Process.GetProcessesByName("SystemSettings"))
			{
				try
				{
					if (p.MainWindowTitle.Length > 0 && string.Equals(p.MainWindowTitle, title.ToString(), StringComparison.Ordinal))
						return true;
				}
				catch { }
				finally { p.Dispose(); }
			}
			return false;
		}

		/// <summary>
		/// 설정 창에 '정보' 화면의 항목(AutomationId가 SystemSettings_PCSystem_ 로 시작, OS 언어와 무관)이 나타날 때까지
		/// 기다린다. 앱 시작 화면(스플래시)이나 다른 페이지가 보이는 동안 캡처하는 것을 막는다.
		/// 끝내 못 찾아도(레이아웃 차이 등) 예외 없이 진행한다.
		/// </summary>
		private static void WaitContentReady(IntPtr h)
		{
			DateTime until = DateTime.Now.AddSeconds(25);
			while (DateTime.Now < until)
			{
				try
				{
					AutomationElementCollection texts = AutomationElement.FromHandle(h).FindAll(TreeScope.Descendants,
						new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
					foreach (AutomationElement t in texts)
					{
						if (t.Current.AutomationId.StartsWith("SystemSettings_PCSystem_", StringComparison.Ordinal))
						{
							Thread.Sleep(800); // 첫 렌더링이 끝나도록 잠깐 더 대기
							return;
						}
					}
				}
				catch (ElementNotAvailableException) { }
				catch (InvalidOperationException) { }
				Thread.Sleep(500);
			}
		}

		private static IntPtr WaitSettingsWindow()
		{
			for (int i = 0; i < 100; i++)
			{
				Thread.Sleep(300);
				IntPtr h = FindSettingsWindow();
				if (h != IntPtr.Zero) return h;
			}
			throw new Exception("설정 창을 찾지 못했습니다.");
		}

		#endregion

		#region capture

		/// <summary>스크롤하며 찍은 한 장 (스크롤 위치와 '관련' 제목 위치 포함)</summary>
		private class Page
		{
			public Bitmap Image;
			public double Percent;        // 스크롤 위치(%)
			public double ViewPercent;    // 전체 대비 보이는 영역(%)
			public double ViewportPx;     // 보이는 영역 높이(px)
			public double ViewportTop;    // 보이는 영역의 위쪽 y(px, 캡처 이미지 기준). 그 위는 고정 헤더
			public double HeadingY = -1;  // 이 캡처 안에서 '관련' 제목의 위쪽 y(px). 보이지 않으면 -1
		}

		private class Scroller
		{
			public AutomationElement Element;
			public ScrollPattern Pattern;
		}

		/// <summary>
		/// 맨 위부터 '관련' 제목(또는 끝)까지 스크롤하며 찍은 페이지들을 한 장으로 합쳐 반환한다.
		/// </summary>
		private static Bitmap CaptureAllPages(IntPtr h)
		{
			double scale = GetUiaScale(h);
			Scroller sc = FindVerticalScroller(h);
			if (sc != null)
			{
				try { sc.Pattern.SetScrollPercent(ScrollPattern.NoScroll, 0); Thread.Sleep(600); }
				catch { sc = null; }
			}

			List<Page> pages = new List<Page>();
			try
			{
				pages.Add(GrabPage(h, sc, scale, 0));
				if (sc != null && pages[0].HeadingY < 0)
				{
					double captured = 0; // 마지막으로 캡처한 스크롤 위치(%)
					int retries = 0;
					for (int i = 0; i < MaxPages; )
					{
						try
						{
							if (captured >= 99.5) break;
							// 보이는 영역의 약 75%만 내려 이전 캡처와 겹치는 구간을 남긴다(이어 붙일 기준).
							// ScrollPercent는 (전체-보이는 영역) 기준, ViewSize는 전체 대비 보이는 영역 비율(%)이다.
							double view = sc.Pattern.Current.VerticalViewSize;
							double step = view >= 100 ? 100 : 75.0 * view / (100.0 - view);
							sc.Pattern.SetScrollPercent(ScrollPattern.NoScroll, Math.Min(100.0, captured + step));
							Thread.Sleep(700);
							double now = sc.Pattern.Current.VerticalScrollPercent;
							if (now <= captured) break;
							Page pg = GrabPage(h, sc, scale, now);
							pages.Add(pg);
							captured = now;
							i++;
							if (pg.HeadingY >= 0) break; // '관련' 제목까지 찍었으면 더 내려갈 필요 없음
						}
						catch (ElementNotAvailableException)
						{
							// 스크롤 중 페이지가 다시 그려지며 UIA 요소가 바뀐 경우: 요소를 다시 찾아 같은 위치부터 재시도
							// (목표를 마지막 캡처 위치 기준으로 계산하므로 건너뛰는 구간이 생기지 않는다)
							if (++retries > 5) break;
							sc = FindVerticalScroller(h);
							if (sc == null) break;
						}
					}
				}
				return Stitch(pages);
			}
			finally
			{
				foreach (Page p in pages) p.Image.Dispose();
			}
		}

		private static Page GrabPage(IntPtr h, Scroller sc, double scale, double percent)
		{
			Page p = new Page();
			p.Image = GrabFrame(h);
			p.Percent = percent;
			try
			{
				if (sc != null)
				{
					p.ViewPercent = sc.Pattern.Current.VerticalViewSize;
					p.ViewportPx = sc.Element.Current.BoundingRectangle.Height / scale;
					p.ViewportTop = ToImageY(h, sc.Element.Current.BoundingRectangle.Top, scale);
				}
				p.HeadingY = FindHeadingY(h, sc, scale);
			}
			catch (ElementNotAvailableException) { }
			return p;
		}

		/// <summary>
		/// UI Automation 좌표(화면 px, DPI 배율이 다를 수 있음)를 창 캡처 px로 바꾸는 배율. 못 구하면 1.
		/// </summary>
		private static double GetUiaScale(IntPtr h)
		{
			try
			{
				NativeMethods.RECT win;
				NativeMethods.GetWindowRect(h, out win);
				double uiaW = AutomationElement.FromHandle(h).Current.BoundingRectangle.Width;
				double winW = win.R - win.L;
				if (uiaW > 0 && winW > 0) return uiaW / winW;
			}
			catch { }
			return 1.0;
		}

		/// <summary>
		/// '관련'/'Related' 제목이 스크롤 영역 안에 온전히 보이면, 캡처 이미지 기준 위쪽 y(px)를 반환한다. 아니면 -1.
		/// </summary>
		private static double FindHeadingY(IntPtr h, Scroller sc, double scale)
		{
			try
			{
				AutomationElement frame = AutomationElement.FromHandle(h);
				List<Condition> names = new List<Condition>();
				foreach (string n in CutHeadings)
					names.Add(new PropertyCondition(AutomationElement.NameProperty, n, PropertyConditionFlags.IgnoreCase));
				Condition nameCond = names.Count == 1 ? names[0] : new OrCondition(names.ToArray());
				AutomationElement heading = frame.FindFirst(TreeScope.Descendants, new AndCondition(
					new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text), nameCond));
				if (heading == null) return -1;

				System.Windows.Rect r = heading.Current.BoundingRectangle;
				if (r.IsEmpty || double.IsInfinity(r.Top) || double.IsInfinity(r.Bottom)) return -1;
				if (sc != null)
				{
					System.Windows.Rect vp = sc.Element.Current.BoundingRectangle;
					if (r.Top < vp.Top || r.Bottom > vp.Bottom) return -1; // 스크롤 영역 안에 온전히 보일 때만
				}

				return ToImageY(h, r.Top, scale);
			}
			catch (ElementNotAvailableException) { return -1; }
			catch (InvalidOperationException) { return -1; }
		}

		/// <summary>
		/// UI Automation의 화면 y(px)를 GrabFrame이 돌려준 이미지 기준 y(px)로 바꾼다.
		/// </summary>
		private static double ToImageY(IntPtr h, double screenY, double scale)
		{
			NativeMethods.RECT win, vis;
			NativeMethods.GetWindowRect(h, out win);
			if (NativeMethods.DwmGetWindowAttribute(h, 9, out vis, 16) != 0) vis = win;
			System.Windows.Rect fr = AutomationElement.FromHandle(h).Current.BoundingRectangle;
			return (screenY - fr.Top) / scale - (vis.T - win.T);
		}

		/// <summary>
		/// 설정 창에서 세로로 스크롤 가능한 가장 큰 영역. 없으면(한 화면에 다 들어가면) null.
		/// </summary>
		private static Scroller FindVerticalScroller(IntPtr h)
		{
			try
			{
				AutomationElement root = AutomationElement.FromHandle(h);
				AutomationElementCollection all = root.FindAll(TreeScope.Descendants,
					new PropertyCondition(AutomationElement.IsScrollPatternAvailableProperty, true));
				Scroller best = null;
				double bestArea = 0;
				foreach (AutomationElement e in all)
				{
					ScrollPattern sp = e.GetCurrentPattern(ScrollPattern.Pattern) as ScrollPattern;
					if (sp == null || !sp.Current.VerticallyScrollable) continue;
					System.Windows.Rect r = e.Current.BoundingRectangle;
					double area = r.Width * r.Height;
					if (area > bestArea)
					{
						bestArea = area;
						best = new Scroller { Element = e, Pattern = sp };
					}
				}
				return best;
			}
			catch { return null; }
		}

		/// <summary>
		/// 설정 창의 보이는 프레임 영역을 한 장 캡처한다.
		/// </summary>
		private static Bitmap GrabFrame(IntPtr h)
		{
			NativeMethods.RECT win, vis;
			NativeMethods.GetWindowRect(h, out win);
			if (NativeMethods.DwmGetWindowAttribute(h, 9, out vis, 16) != 0) vis = win; // DWMWA_EXTENDED_FRAME_BOUNDS
			int w = vis.R - vis.L, ht = vis.B - vis.T;
			if (w < 1 || ht < 1) throw new Exception("설정 창 크기를 읽지 못했습니다.");

			Bitmap result = new Bitmap(w, ht);
			try
			{
				using (Bitmap full = new Bitmap(win.R - win.L, win.B - win.T))
				{
					using (Graphics g = Graphics.FromImage(full))
					{
						IntPtr hdc = g.GetHdc();
						NativeMethods.PrintWindow(h, hdc, 2); // PW_RENDERFULLCONTENT
						g.ReleaseHdc(hdc);
					}
					using (Graphics rg = Graphics.FromImage(result))
						rg.DrawImage(full, new Rectangle(0, 0, w, ht),
							new Rectangle(vis.L - win.L, vis.T - win.T, w, ht), GraphicsUnit.Pixel);
				}

				if (IsBlank(result))
				{
					// 렌더링이 비어 있으면 창을 앞으로 가져와 화면에서 직접 캡처
					NativeMethods.SetForegroundWindow(h);
					Thread.Sleep(800);
					NativeMethods.GetWindowRect(h, out win);
					if (NativeMethods.DwmGetWindowAttribute(h, 9, out vis, 16) != 0) vis = win;
					using (Graphics rg = Graphics.FromImage(result))
						rg.CopyFromScreen(vis.L, vis.T, 0, 0, new Size(w, ht));
					if (IsBlank(result)) throw new Exception("설정 창 이미지를 캡처하지 못했습니다(렌더링 실패).");
				}
				return result;
			}
			catch
			{
				result.Dispose();
				throw;
			}
		}

		/// <summary>
		/// 격자로 샘플링해 한 가지 색(전부 검정/흰색 등)뿐이면 빈 이미지로 본다.
		/// </summary>
		private static bool IsBlank(Bitmap bmp)
		{
			int first = bmp.GetPixel(0, 0).ToArgb();
			for (int y = 0; y < bmp.Height; y += Math.Max(1, bmp.Height / 24))
				for (int x = 0; x < bmp.Width; x += Math.Max(1, bmp.Width / 24))
					if (bmp.GetPixel(x, y).ToArgb() != first) return false;
			return true;
		}

		#endregion

		#region stitch

		/// <summary>
		/// 위에서 아래로 스크롤하며 찍은 페이지들을 세로로 이어 붙이고, '관련' 제목이 찍힌 경우 그 위에서 자른다.
		/// 겹침을 못 찾으면 거기까지만 합친다.
		/// 첫 페이지는 창 전체(제목/사이드바 포함)를 쓰고, 이어지는 조각에는 스크롤되는 본문 열만 복사해
		/// 사이드바 같은 고정 영역이 반복되지 않게 한다(고정 영역은 배경색으로 채움).
		/// </summary>
		private static Bitmap Stitch(List<Page> pages)
		{
			int w = pages[0].Image.Width, h = pages[0].Image.Height;
			int usable = h - 1; // 맨 아래 행은 창 테두리라 제외(이음매에 선이 생기지 않게)

			List<int> deltas = new List<int>();
			int[] first = ReadPixels(pages[0].Image), prev = first, second = null;
			for (int k = 1; k < pages.Count; k++)
			{
				int[] cur = ReadPixels(pages[k].Image);
				int d = FindShift(prev, cur, w, h, ExpectedShift(pages[k - 1], pages[k]), Math.Max(0, (int)pages[k].ViewportTop));
				if (d <= 0) break;
				if (second == null) second = cur;
				deltas.Add(d);
				prev = cur;
			}

			// 페이지 k의 y행 = 이어 붙인 이미지의 (offset[k] + y)행
			int[] offset = new int[deltas.Count + 1];
			for (int k = 1; k < offset.Length; k++) offset[k] = offset[k - 1] + deltas[k - 1];

			int total = usable;
			foreach (int d in deltas) total += d;

			// '관련' 제목이 이어 붙인 범위 안에서 찍혔으면 그 위에서 자른다
			int cutY = total;
			for (int k = 0; k <= deltas.Count; k++)
			{
				if (pages[k].HeadingY < 0) continue;
				int y = offset[k] + (int)pages[k].HeadingY - CutMargin;
				if (y > 0 && y < cutY) cutY = y;
				break;
			}

			Bitmap result;
			if (deltas.Count == 0)
			{
				// 한 화면이거나 이어 붙이지 못한 경우: 첫 페이지 한 장
				result = new Bitmap(w, Math.Min(h, cutY));
				using (Graphics g = Graphics.FromImage(result))
					g.DrawImage(pages[0].Image, new Rectangle(0, 0, w, result.Height),
						new Rectangle(0, 0, w, result.Height), GraphicsUnit.Pixel);
				return result;
			}

			int contentX = DetectContentX(first, second, w, h);
			int rightX = w - 12; // 오른쪽 스크롤바 막대는 위치가 조각마다 달라 제외
			Color leftFill = pages[0].Image.GetPixel(Math.Max(0, contentX - 8), h - 8);
			Color rightFill = pages[0].Image.GetPixel(w - 20, h - 8);

			result = new Bitmap(w, cutY);
			using (Graphics g = Graphics.FromImage(result))
			using (Brush lb = new SolidBrush(leftFill))
			using (Brush rb = new SolidBrush(rightFill))
			{
				g.DrawImage(pages[0].Image, new Rectangle(0, 0, w, Math.Min(usable, cutY)),
					new Rectangle(0, 0, w, Math.Min(usable, cutY)), GraphicsUnit.Pixel);
				int bottom = usable;
				for (int k = 0; k < deltas.Count && bottom < cutY; k++)
				{
					int d = deltas[k];
					// 새 페이지의 y행은 이전 페이지의 y+d행과 같다. 아직 그리지 않은 아래쪽 d행만 이어 붙인다.
					g.FillRectangle(lb, 0, bottom, contentX, d);
					g.FillRectangle(rb, rightX, bottom, w - rightX, d);
					g.DrawImage(pages[k + 1].Image, new Rectangle(contentX, bottom, rightX - contentX, d),
						new Rectangle(contentX, usable - d, rightX - contentX, d), GraphicsUnit.Pixel);
					bottom += d;
				}
			}
			return result;
		}

		/// <summary>
		/// UI Automation의 스크롤 위치(%)로 계산한 두 캡처 사이의 예상 이동량(px). 알 수 없으면 0.
		/// 스크롤 가능한 전체 길이(px) = 보이는 영역(px) x (100/ViewSize - 1).
		/// </summary>
		private static int ExpectedShift(Page a, Page b)
		{
			if (b.ViewPercent <= 0 || b.ViewPercent >= 100 || b.ViewportPx <= 0) return 0;
			double range = b.ViewportPx * (100.0 / b.ViewPercent - 1.0);
			return (int)Math.Round((b.Percent - a.Percent) / 100.0 * range);
		}

		/// <summary>
		/// 스크롤 전/후 캡처에서 내용이 실제로 바뀐 첫 열(= 스크롤되는 본문의 왼쪽 끝)을 찾는다.
		/// 사이드바처럼 고정된 열은 두 캡처가 같으므로 변화가 없다. 못 찾으면 폭의 31%.
		/// </summary>
		private static int DetectContentX(int[] a, int[] b, int w, int h)
		{
			// 글자가 적은 열(제목의 첫 글자 등)도 잡도록 낮은 임계값을 쓴다. 고정 영역은 변화가 0이라 오탐이 없다.
			int y0 = h / 6, y1 = h - 6, need = Math.Max(3, (int)((y1 - y0) * 0.01));
			for (int x = 0; x < w; x++)
			{
				int diff = 0;
				for (int y = y0; y < y1; y++)
					if (ColorDiff(a[y * w + x], b[y * w + x]) > PixelTolerance) diff++;
				if (diff >= need) return Math.Max(0, x - 6);
			}
			return (int)(w * 0.31);
		}

		private const int BandRows = 60; // 이동량이 큰 경우 위쪽 고정 헤더에 가려지는 띠가 많아, 글자를 더 담도록 높게 잡는다

		/// <summary>
		/// 이전 페이지(prev)의 아래쪽 띠가 다음 페이지(cur)의 어느 위치에 나타나는지 찾아 스크롤 이동량(행)을 반환한다. 못 찾으면 0.
		/// 예상 이동량(expected)이 있으면 그 근처만 먼저 좁게 찾고, 실패하면 전체 범위에서 찾는다.
		/// - 고정 영역(사이드바 등)을 피하려고 오른쪽 콘텐츠 영역의 세로 띠만 비교한다.
		/// - Windows 11의 반투명(Mica) 배경은 화면상 위치가 바뀌면 같은 내용도 픽셀값이 미세하게 달라지므로
		///   완전 일치가 아니라 허용 오차(PixelTolerance)로 비교한다.
		/// - 글자 가장자리가 충분한 띠만 기준으로 삼는다(빈 여백/배경 그라데이션 띠는 위치를 특정할 수 없음).
		/// </summary>
		private static int FindShift(int[] prev, int[] cur, int w, int h, int expected, int minY)
		{
			int x0 = (int)(w * 0.45), x1 = (int)(w * 0.95), sw = x1 - x0;
			if (expected > 0)
			{
				int d = FindShiftNear(prev, cur, w, h, x0, sw, expected, 8, minY);
				if (d > 0) return d;
			}
			return FindShiftFull(prev, cur, w, h, x0, sw, minY);
		}

		private static int FindShiftNear(int[] prev, int[] cur, int w, int h, int x0, int sw, int expected, int slack, int minY)
		{
			for (int y0 = h - BandRows - 6; y0 > h / 3; y0 -= BandRows / 3)
			{
				int strong = CountStrong(prev, w, x0, sw, y0, BandRows);
				if (strong < 60) continue;
				int accept = (int)(strong * 0.15), cap = strong;
				int best = int.MaxValue, bestD = 0;
				for (int d = Math.Max(1, expected - slack); d <= expected + slack; d++)
				{
					int y = y0 - d;
					if (y < minY) break; // 새 페이지에서 고정 헤더에 가려지는 위치는 비교하지 않는다
					int mm = Mismatches(prev, cur, w, x0, sw, y0, y, BandRows, cap);
					if (mm < best) { best = mm; bestD = d; }
				}
				if (bestD > 0 && best <= accept) return bestD;
			}
			return 0;
		}

		private static int FindShiftFull(int[] prev, int[] cur, int w, int h, int x0, int sw, int minY)
		{
			for (int y0 = h - BandRows - 6; y0 > h / 3; y0 -= BandRows / 3)
			{
				int strong = CountStrong(prev, w, x0, sw, y0, BandRows);
				if (strong < 60) continue;
				int accept = (int)(strong * 0.15);   // 맞는 위치에서 허용하는 불일치
				int distinct = (int)(strong * 0.5);  // 다른 위치는 이 이상 어긋나야 '뚜렷하게 다름'
				int cap = distinct + (distinct / 6) + 1;

				int best = int.MaxValue, bestY = -1, second = int.MaxValue;
				for (int y = minY; y < y0; y++)
				{
					int mm = Mismatches(prev, cur, w, x0, sw, y0, y, BandRows, cap);
					if (mm < best)
					{
						if (bestY < 0 || Math.Abs(y - bestY) > 3) second = best; // 인접한 위치는 같은 후보로 본다
						best = mm; bestY = y;
					}
					else if (Math.Abs(y - bestY) > 3 && mm < second) second = mm;
				}
				if (bestY >= 0 && best <= accept && second >= distinct) return y0 - bestY;
			}
			return 0;
		}

		private const int PixelTolerance = 60; // 세 채널 차이의 합이 이 값을 넘으면 서로 다른 픽셀

		private static int ColorDiff(int a, int b)
		{
			return Math.Abs(((a >> 16) & 255) - ((b >> 16) & 255))
				+ Math.Abs(((a >> 8) & 255) - ((b >> 8) & 255))
				+ Math.Abs((a & 255) - (b & 255));
		}

		/// <summary>
		/// prev의 ay행부터 rows행 띠와 cur의 by행부터 rows행 띠에서 서로 다른 픽셀 수. cap에 닿으면 중단.
		/// </summary>
		private static int Mismatches(int[] a, int[] b, int w, int x0, int sw, int ay, int by, int rows, int cap)
		{
			int mm = 0;
			for (int r = 0; r < rows; r++)
			{
				int ai = (ay + r) * w + x0, bi = (by + r) * w + x0;
				for (int x = 0; x < sw; x++)
				{
					if (ColorDiff(a[ai + x], b[bi + x]) > PixelTolerance && ++mm >= cap) return cap;
				}
			}
			return mm;
		}

		/// <summary>
		/// 띠 안의 글자 가장자리(가로로 인접한 픽셀 간 고대비) 개수. 배경색이 어둡든 밝든 같은 기준이고,
		/// 배경 그라데이션뿐인 여백은 0에 가깝다.
		/// </summary>
		private static int CountStrong(int[] px, int w, int x0, int sw, int y0, int rows)
		{
			int edges = 0;
			for (int r = 0; r < rows; r++)
			{
				int i = (y0 + r) * w + x0;
				for (int x = 0; x < sw - 2; x++)
					if (ColorDiff(px[i + x], px[i + x + 2]) > 150) edges++;
			}
			return edges;
		}

		private static int[] ReadPixels(Bitmap bmp)
		{
			Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
			BitmapData data = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			try
			{
				int[] px = new int[bmp.Width * bmp.Height];
				Marshal.Copy(data.Scan0, px, 0, px.Length);
				return px;
			}
			finally { bmp.UnlockBits(data); }
		}

		#endregion

		#region native

		private static class NativeMethods
		{
			public delegate bool EnumProc(IntPtr h, IntPtr l);

			[StructLayout(LayoutKind.Sequential)]
			public struct RECT { public int L, T, R, B; }

			[DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
			[DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int max);
			[DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern int GetWindowText(IntPtr h, StringBuilder sb, int max);
			[DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
			[DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
			[DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
			[DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
			[DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h);
			[DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int ht, bool repaint);
			[DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
			[DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
			[DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
			[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
			[DllImport("user32.dll")] public static extern int GetSystemMetrics(int idx);
			[DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr ctx);
			[DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out RECT r, int size);
			[DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int v, int size);

			/// <summary>
			/// 현재 스레드를 Per-Monitor V2 DPI 인식으로 전환하고 이전 값을 반환한다 (Win10 1703 미만이면 IntPtr.Zero).
			/// </summary>
			public static IntPtr EnterPerMonitorDpi()
			{
				try { return SetThreadDpiAwarenessContext(new IntPtr(-4)); } // DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2
				catch (EntryPointNotFoundException) { return IntPtr.Zero; }
			}

			public static void RestoreDpi(IntPtr prev)
			{
				if (prev == IntPtr.Zero) return;
				try { SetThreadDpiAwarenessContext(prev); } catch (EntryPointNotFoundException) { }
			}
		}

		#endregion
	}
}
