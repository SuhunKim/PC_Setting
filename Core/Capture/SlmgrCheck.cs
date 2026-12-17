using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace PC_Setting_AI
{
	/// <summary>
	/// 정품 인증(slmgr /xpr) 확인: Windows Script Host 팝업을 띄우고 그 창을 캡처해
	/// 클립보드와 PNG 파일로 남긴다. (원본의 "정품 인증 확인" 버튼과 같은 동작)
	/// </summary>
	public static class SlmgrCheck
	{
		[StructLayout(LayoutKind.Sequential)] private struct RECT { public int Left, Top, Right, Bottom; }
		[DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern IntPtr FindWindow(string cls, string title);
		[DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr h, out RECT r);
		[DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr h);

		/// <summary>저장한 PNG 경로를 돌려준다. 창을 찾지 못하면 null (팝업은 그대로 둔다)</summary>
		public static string Run(string outDir)
		{
			string vbs = Path.Combine(Environment.SystemDirectory, "slmgr.vbs");
			Process.Start(new ProcessStartInfo("wscript.exe", "\"" + vbs + "\" /xpr") { UseShellExecute = false });

			IntPtr h = IntPtr.Zero;
			for (int i = 0; i < 30; i++)
			{
				Thread.Sleep(400);
				h = FindWindow(null, "Windows Script Host");
				if (h != IntPtr.Zero) break;
			}
			if (h == IntPtr.Zero) return null;

			SetForegroundWindow(h);
			Thread.Sleep(350);
			RECT r;
			GetWindowRect(h, out r);
			int w = r.Right - r.Left, ht = r.Bottom - r.Top;
			if (w <= 0 || ht <= 0) return null;

			Directory.CreateDirectory(outDir);
			string file = Path.Combine(outDir, Environment.MachineName + "_Activation_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
			using (Bitmap bmp = new Bitmap(w, ht))
			{
				using (Graphics g = Graphics.FromImage(bmp)) g.CopyFromScreen(r.Left, r.Top, 0, 0, new Size(w, ht));
				bmp.Save(file, ImageFormat.Png);

				// 클립보드는 STA 스레드에서만 설정할 수 있다
				Bitmap copy = new Bitmap(bmp);
				Thread t = new Thread(() => { try { System.Windows.Forms.Clipboard.SetImage(copy); } catch { } });
				t.SetApartmentState(ApartmentState.STA);
				t.Start();
				t.Join(3000);
			}
			return file;
		}
	}
}
