using System;
using System.Runtime.InteropServices;

namespace PC_Setting
{
	internal static class NativeMethods
	{
		//타이틀바 드래그용

		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		[DllImport("user32.dll")]
		public static extern IntPtr SendMessage(
				IntPtr hWnd, int msg, int wParam, int lParam);
	}

}
