using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PC_Setting_AI
{
	/// <summary>
	/// 장치 관리자(devmgmt.msc)를 열어 지정한 카테고리를 펼친 뒤, 전체 트리를 PNG 한 장으로 저장한다.
	///
	/// - UI Automation은 장치 관리자 트리(SysTreeView32)를 노출하지 않으므로 트리뷰 Win32 메시지로 직접 제어한다.
	///   항목 이름은 mmc 프로세스 메모리(VirtualAllocEx/ReadProcessMemory)로 읽는다.
	/// - 창 이미지는 PrintWindow로 얻어 다른 창에 가려져 있어도 장치 관리자만 찍힌다.
	/// - 화면보다 긴 트리는 스크롤하며 찍어 한 장으로 이어 붙인다.
	/// - UI 스레드를 막으므로(대기/스크롤) 호출 측에서 Task.Run 등으로 백그라운드에서 실행한다.
	/// </summary>
	public static class DeviceManagerCapture
	{
		/// <summary>
		/// 기본으로 펼칠 카테고리 (한글/영문 OS 이름 모두)
		/// </summary>
		public static readonly string[] DefaultCategories = new string[]
		{
			"네트워크 어댑터", "Network adapters",
			"디스크 드라이브", "Disk drives",
			"디스플레이 어댑터", "Display adapters",
			"컴퓨터", "Computer",
			"프로세서", "Processors"
		};

		/// <summary>
		/// 장치 관리자를 캡처해 outDir에 저장하고 저장된 파일 경로를 반환한다.
		/// 파일명: &lt;PC이름&gt;_DeviceManager_&lt;yyyyMMdd_HHmmss&gt;.png
		/// </summary>
		/// <param name="outDir">저장 폴더 (없으면 생성)</param>
		/// <param name="categories">펼칠 카테고리 이름. null이면 DefaultCategories</param>
		public static string Capture(string outDir, IEnumerable<string> categories = null)
		{
			if (string.IsNullOrEmpty(outDir)) throw new ArgumentException("저장 폴더가 지정되지 않았습니다.", "outDir");
			Directory.CreateDirectory(outDir);

			// 호출 앱이 DPI 비인식이어도 다른 프로세스 창 좌표를 실제 픽셀로 얻도록 이 스레드만 Per-Monitor로 전환
			IntPtr prevDpi = NativeMethods.EnterPerMonitorDpi();
			if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
				throw new Exception("32비트로 실행 중이라 64비트 장치 관리자를 제어할 수 없습니다. (AnyCPU/x64로 실행 필요)");

			// mmc.exe가 실행 직후 다른 프로세스로 넘기고 종료하는 경우가 있어,
			// 시작한 Process 객체 대신 실행 후 새로 생긴 mmc의 장치 관리자 창을 찾아 사용한다.
			HashSet<int> before = new HashSet<int>();
			foreach (Process p in Process.GetProcessesByName("mmc")) { before.Add(p.Id); p.Dispose(); }
			int mmcPid = 0;
			try
			{
				using (Process.Start(new ProcessStartInfo("mmc.exe", "devmgmt.msc") { UseShellExecute = true })) { }

				IntPtr hMain = WaitMainWindow(before, out mmcPid);
				NativeMethods.ShowWindow(hMain, 9); // SW_RESTORE
				NativeMethods.MoveWindow(hMain, 0, 0, 1000, NativeMethods.GetSystemMetrics(1), true); // SM_CYSCREEN
				Thread.Sleep(500);

				RemoteTreeView tv = new RemoteTreeView(WaitTree(hMain));
				try
				{
					WaitPopulated(tv);
					ExpandCategories(tv, categories ?? DefaultCategories);
					Thread.Sleep(500);

					string file = Path.Combine(outDir, string.Format("{0}_DeviceManager_{1:yyyyMMdd_HHmmss}.png",
						Environment.MachineName, DateTime.Now));
					CaptureStitched(hMain, tv, file);
					return file;
				}
				finally { tv.Close(); }
			}
			finally
			{
				if (mmcPid != 0)
				{
					try { using (Process p = Process.GetProcessById(mmcPid)) p.Kill(); } catch { }
				}
				NativeMethods.RestoreDpi(prevDpi);
			}
		}

		#region private

		/// <summary>
		/// 실행 전에 없던 mmc 프로세스의 장치 트리를 가진 최상위 창을 기다려 반환한다.
		/// </summary>
		private static IntPtr WaitMainWindow(HashSet<int> before, out int pid)
		{
			for (int i = 0; i < 100; i++)
			{
				Thread.Sleep(300);
				IntPtr found = IntPtr.Zero;
				int foundPid = 0;
				NativeMethods.EnumWindows((h, l) =>
				{
					if (!NativeMethods.IsWindowVisible(h)) return true;
					uint wp;
					NativeMethods.GetWindowThreadProcessId(h, out wp);
					if (before.Contains((int)wp)) return true;
					try
					{
						using (Process pr = Process.GetProcessById((int)wp))
						{
							if (!string.Equals(pr.ProcessName, "mmc", StringComparison.OrdinalIgnoreCase)) return true;
						}
					}
					catch { return true; }
					if (FindTree(h) == IntPtr.Zero) return true; // 스플래시 등 트리가 없는 창 제외
					found = h; foundPid = (int)wp;
					return false;
				}, IntPtr.Zero);
				if (found != IntPtr.Zero) { pid = foundPid; return found; }
			}
			pid = 0;
			throw new Exception("장치 관리자 창을 찾지 못했습니다.");
		}

		private static IntPtr FindTree(IntPtr main)
		{
			IntPtr found = IntPtr.Zero;
			NativeMethods.EnumChildWindows(main, (c, l) =>
			{
				StringBuilder sb = new StringBuilder(64);
				NativeMethods.GetClassName(c, sb, 64);
				if (sb.ToString() == "SysTreeView32") { found = c; return false; }
				return true;
			}, IntPtr.Zero);
			return found;
		}

		private static IntPtr WaitTree(IntPtr main)
		{
			for (int i = 0; i < 100; i++)
			{
				IntPtr tree = FindTree(main);
				if (tree != IntPtr.Zero) return tree;
				Thread.Sleep(300);
			}
			throw new Exception("장치 트리를 찾지 못했습니다.");
		}
		/// <summary>
		/// 장치 열거가 끝나 카테고리 수가 안정될 때까지 대기
		/// </summary>
		private static void WaitPopulated(RemoteTreeView tv)
		{
			int last = -1, stable = 0;
			for (int i = 0; i < 100 && stable < 4; i++)
			{
				Thread.Sleep(300);
				long root = tv.Root();
				if (root == 0) continue;
				int n = 0;
				for (long c = tv.Child(root); c != 0; c = tv.Next(c)) n++;
				if (n > 0 && n == last) stable++; else stable = 0;
				last = n;
			}
			if (last <= 0) throw new Exception("장치 목록이 로드되지 않았습니다.");
		}

		private static void ExpandCategories(RemoteTreeView tv, IEnumerable<string> categories)
		{
			List<string> cats = new List<string>(categories);
			long root = tv.Root();
			tv.Expand(root);
			for (long c = tv.Child(root); c != 0; c = tv.Next(c))
			{
				string name = tv.Text(c).Trim();
				if (cats.Exists(s => string.Equals(s, name, StringComparison.OrdinalIgnoreCase)))
					tv.Expand(c);
			}
		}

		private static Bitmap PrintWin(IntPtr h)
		{
			NativeMethods.RECT r;
			NativeMethods.GetWindowRect(h, out r);
			Bitmap bmp = new Bitmap(r.R - r.L, r.B - r.T);
			using (Graphics g = Graphics.FromImage(bmp))
			{
				IntPtr hdc = g.GetHdc();
				NativeMethods.PrintWindow(h, hdc, 2); // PW_RENDERFULLCONTENT
				g.ReleaseHdc(hdc);
			}
			return bmp;
		}

		/// <summary>
		/// 트리 전체 행을 스크롤하며 캡처해 한 장으로 이어 붙인다 (창 제목/메뉴 영역 포함)
		/// </summary>
		private static void CaptureStitched(IntPtr h, RemoteTreeView tv, string file)
		{
			List<long> rows = new List<long>();
			for (long it = tv.Root(); it != 0; it = tv.NextVisible(it)) rows.Add(it);
			int itemH = tv.ItemHeight();
			int perPage = tv.VisibleCount();
			if (itemH < 1 || perPage < 1) throw new Exception("트리 크기 정보를 읽지 못했습니다.");

			NativeMethods.RECT win, vis, cr;
			NativeMethods.GetWindowRect(h, out win);
			if (NativeMethods.DwmGetWindowAttribute(h, 9, out vis, 16) != 0) vis = win; // DWMWA_EXTENDED_FRAME_BOUNDS
			NativeMethods.GetClientRect(tv.Hwnd, out cr);
			NativeMethods.POINT pt = new NativeMethods.POINT();
			NativeMethods.ClientToScreen(tv.Hwnd, ref pt);

			int treeX = pt.X - vis.L, treeY = pt.Y - vis.T;   // 보이는 프레임 기준 트리 클라이언트 위치
			int cw = cr.R - cr.L, ch = cr.B - cr.T;
			int offX = vis.L - win.L, offY = vis.T - win.T;    // PrintWindow 비트맵 내 프레임 시작점
			int visW = vis.R - vis.L;

			using (Bitmap result = new Bitmap(visW, treeY + rows.Count * itemH + 4))
			using (Graphics rg = Graphics.FromImage(result))
			{
				rg.Clear(Color.White);
				int f = 0;
				bool headerDone = false;
				while (true)
				{
					tv.ScrollToTop(rows[f]);
					Thread.Sleep(300);
					int actual = rows.IndexOf(tv.FirstVisible());
					if (actual < 0) actual = f;
					using (Bitmap page = PrintWin(h))
					{
						if (!headerDone)
						{
							rg.DrawImage(page, new Rectangle(0, 0, visW, treeY),
								new Rectangle(offX, offY, visW, treeY), GraphicsUnit.Pixel);
							headerDone = true;
						}
						rg.DrawImage(page, new Rectangle(treeX, treeY + actual * itemH, cw, ch),
							new Rectangle(offX + treeX, offY + treeY, cw, ch), GraphicsUnit.Pixel);
					}
					if (actual + perPage >= rows.Count) break;
					f = actual + perPage;
				}
				result.Save(file, ImageFormat.Png);
			}
		}

		#endregion

		#region native

		/// <summary>
		/// 다른 프로세스(mmc)의 SysTreeView32를 Win32 메시지로 조회/제어하는 래퍼
		/// </summary>
		private class RemoteTreeView
		{
			const uint TVM_EXPAND = 0x1102, TVM_GETNEXTITEM = 0x110A, TVM_SELECTITEM = 0x110B,
					   TVM_GETITEMW = 0x113E, TVM_GETVISIBLECOUNT = 0x1110, TVM_GETITEMHEIGHT = 0x111C;
			const int TVGN_ROOT = 0, TVGN_NEXT = 1, TVGN_CHILD = 4, TVGN_FIRSTVISIBLE = 5, TVGN_NEXTVISIBLE = 6;
			const int TVE_EXPAND = 2;
			const int TextOff = 256;

			public readonly IntPtr Hwnd;
			private IntPtr m_hProc, m_remote;

			public RemoteTreeView(IntPtr hwnd)
			{
				Hwnd = hwnd;
				uint pid;
				NativeMethods.GetWindowThreadProcessId(hwnd, out pid);
				m_hProc = NativeMethods.OpenProcess(0x38, false, pid); // VM_OPERATION | VM_READ | VM_WRITE
				if (m_hProc == IntPtr.Zero) throw new Exception("장치 관리자 프로세스를 열 수 없습니다.");
				m_remote = NativeMethods.VirtualAllocEx(m_hProc, IntPtr.Zero, new UIntPtr(4096), 0x3000, 4);
				if (m_remote == IntPtr.Zero) { Close(); throw new Exception("원격 메모리 할당 실패"); }
			}

			public void Close()
			{
				if (m_remote != IntPtr.Zero) NativeMethods.VirtualFreeEx(m_hProc, m_remote, UIntPtr.Zero, 0x8000);
				if (m_hProc != IntPtr.Zero) NativeMethods.CloseHandle(m_hProc);
				m_remote = IntPtr.Zero; m_hProc = IntPtr.Zero;
			}

			private long Send(uint msg, long w, long l)
			{
				return NativeMethods.SendMessage(Hwnd, msg, new IntPtr(w), new IntPtr(l)).ToInt64();
			}

			public long Root() { return Send(TVM_GETNEXTITEM, TVGN_ROOT, 0); }
			public long Child(long item) { return Send(TVM_GETNEXTITEM, TVGN_CHILD, item); }
			public long Next(long item) { return Send(TVM_GETNEXTITEM, TVGN_NEXT, item); }
			public long NextVisible(long item) { return Send(TVM_GETNEXTITEM, TVGN_NEXTVISIBLE, item); }
			public long FirstVisible() { return Send(TVM_GETNEXTITEM, TVGN_FIRSTVISIBLE, 0); }
			public void Expand(long item) { Send(TVM_EXPAND, TVE_EXPAND, item); }
			public void ScrollToTop(long item) { Send(TVM_SELECTITEM, TVGN_FIRSTVISIBLE, item); }
			public int VisibleCount() { return (int)Send(TVM_GETVISIBLECOUNT, 0, 0); }
			public int ItemHeight() { return (int)Send(TVM_GETITEMHEIGHT, 0, 0); }

			public string Text(long item)
			{
				// TVITEMW: mask, hItem, pszText, cchTextMax 위치는 mmc 프로세스 비트수(= 이 프로세스 비트수)에 따라 다르다
				bool x64 = IntPtr.Size == 8;
				int size = x64 ? 56 : 40;
				byte[] buf = new byte[size];
				BitConverter.GetBytes((uint)1).CopyTo(buf, 0); // TVIF_TEXT
				long textPtr = m_remote.ToInt64() + TextOff;
				if (x64)
				{
					BitConverter.GetBytes(item).CopyTo(buf, 8);
					BitConverter.GetBytes(textPtr).CopyTo(buf, 24);
					BitConverter.GetBytes(200).CopyTo(buf, 32);
				}
				else
				{
					BitConverter.GetBytes((int)item).CopyTo(buf, 4);
					BitConverter.GetBytes((int)textPtr).CopyTo(buf, 16);
					BitConverter.GetBytes(200).CopyTo(buf, 20);
				}
				IntPtr n;
				NativeMethods.WriteProcessMemory(m_hProc, m_remote, buf, size, out n);
				Send(TVM_GETITEMW, 0, m_remote.ToInt64());
				byte[] tb = new byte[400];
				NativeMethods.ReadProcessMemory(m_hProc, new IntPtr(textPtr), tb, 400, out n);
				string s = Encoding.Unicode.GetString(tb);
				int z = s.IndexOf('\0');
				return z >= 0 ? s.Substring(0, z) : s;
			}
		}

		private static class NativeMethods
		{
			public delegate bool EnumProc(IntPtr h, IntPtr l);

			[StructLayout(LayoutKind.Sequential)]
			public struct RECT { public int L, T, R, B; }
			[StructLayout(LayoutKind.Sequential)]
			public struct POINT { public int X, Y; }

			[DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
			[DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int ht, bool repaint);
			[DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
			[DllImport("user32.dll")] public static extern bool GetClientRect(IntPtr h, out RECT r);
			[DllImport("user32.dll")] public static extern bool ClientToScreen(IntPtr h, ref POINT p);
			[DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr hdc, uint flags);
			[DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
			[DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr p, EnumProc cb, IntPtr l);
			[DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
			[DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
			[DllImport("user32.dll", CharSet = CharSet.Auto)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int max);
			[DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
			[DllImport("user32.dll")] public static extern int GetSystemMetrics(int idx);
			[DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr ctx);
			[DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr h, int attr, out RECT r, int size);
			[DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
			[DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
			[DllImport("kernel32.dll")] public static extern IntPtr VirtualAllocEx(IntPtr p, IntPtr addr, UIntPtr size, uint type, uint prot);
			[DllImport("kernel32.dll")] public static extern bool VirtualFreeEx(IntPtr p, IntPtr addr, UIntPtr size, uint type);
			[DllImport("kernel32.dll")] public static extern bool WriteProcessMemory(IntPtr p, IntPtr addr, byte[] buf, int n, out IntPtr w);
			[DllImport("kernel32.dll")] public static extern bool ReadProcessMemory(IntPtr p, IntPtr addr, byte[] buf, int n, out IntPtr r);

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
