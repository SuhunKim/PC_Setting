using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;
using System.Windows.Forms;

namespace PC_Setting
{
	/// <summary>
	/// 현재 프로세스의 관리자 권한(상승) 여부 확인.
	/// secedit / AuditQuerySystemPolicy 처럼 관리자 권한이 있어야 조회되는 항목은
	/// 권한이 없을 때 기본값(0)을 돌려주므로, 화면에서 조회 실패와 실제 값을 구분하는 데 사용한다.
	/// </summary>
	public static class AdminHelper
	{
		public const string AdminRequiredMessage =
			"※ 관리자 권한이 필요합니다. 관리자 권한으로 다시 실행해 주세요. (조회 불가)";

		/// <summary>UAC 승인 창에서 사용자가 "아니요"를 눌렀을 때 ShellExecute가 돌려주는 오류 코드</summary>
		private const int ERROR_CANCELLED = 1223;

		private static bool? m_isAdministrator;

		public static bool IsAdministrator
		{
			get
			{
				if (!m_isAdministrator.HasValue)
				{
					using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
					{
						m_isAdministrator = new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
					}
				}

				return m_isAdministrator.Value;
			}
		}

		/// <summary>
		/// UAC가 켜져 있는지(HKLM\...\Policies\System\EnableLUA). 값을 읽지 못하면 켜진 것으로 본다(Windows 기본값).
		/// 꺼져 있으면 "관리자 권한으로 실행"(runas)이 아무 효과가 없어 재실행으로 권한을 올릴 수 없다.
		/// </summary>
		public static bool IsUacEnabled
		{
			get
			{
				try
				{
					using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"))
					{
						object value = key != null ? key.GetValue("EnableLUA") : null;
						return !(value is int) || (int)value != 0;
					}
				}
				catch
				{
					return true;
				}
			}
		}

		/// <summary>
		/// 같은 프로그램을 관리자 권한으로 새로 실행한다. 보고 있던 메뉴와 창 위치를 인자로 넘겨
		/// 재시작 후에도 같은 화면에서 바로 이어서 쓸 수 있게 한다(사용자 추가 조작 없음).
		/// </summary>
		/// <returns>
		/// 새 프로세스가 시작되었으면 true (호출 측이 현재 창을 닫는다).
		/// UAC 승인 창에서 취소했거나 실패하면 false. 취소는 error가 null, 그 외 실패는 error에 사유가 들어간다.
		/// </returns>
		public static bool RestartAsAdministrator(int menuTag, Point location, out string error)
		{
			error = null;
			string arguments = StartupOptions.BuildArguments(menuTag, location);
			try
			{
				// UAC가 꺼진 PC에서는 runas 동사가 권한을 올리지 못하고 지금과 같은 권한으로 다시 시작하기만 한다.
				// 이때는 이미 관리자 권한으로 떠 있는 탐색기에게 실행을 맡겨 새 프로세스가 그 권한을 물려받게 한다.
				if (!IsUacEnabled)
				{
					string detail;
					ElevatedLaunchResult result = ExplorerTokenLauncher.TryStart(Application.ExecutablePath, arguments, AppDomain.CurrentDomain.BaseDirectory, out detail);
					if (result == ElevatedLaunchResult.Started) return true;
					if (result == ElevatedLaunchResult.Failed)
					{
						error = detail;
						return false;
					}
					// NotApplicable: 탐색기도 관리자가 아님(표준 사용자 계정) → 아래 runas로 자격 증명 입력을 시도한다
				}

				ProcessStartInfo psi = new ProcessStartInfo
				{
					FileName = Application.ExecutablePath,
					WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
					Arguments = arguments,
					UseShellExecute = true,
					Verb = "runas"
				};
				Process.Start(psi);
				return true;
			}
			catch (Win32Exception ex)
			{
				if (ex.NativeErrorCode != ERROR_CANCELLED)
					error = ex.Message;
				return false;
			}
			catch (Exception ex)
			{
				error = ex.Message;
				return false;
			}
		}	}

	public enum ElevatedLaunchResult
	{
		/// <summary>새 프로세스를 시작했다</summary>
		Started,
		/// <summary>이 방식을 쓸 수 없다(관리자 권한의 탐색기가 없음). 호출 측이 다른 방법을 시도한다</summary>
		NotApplicable,
		/// <summary>시작을 시도했지만 실패했다</summary>
		Failed
	}

	/// <summary>
	/// UAC가 꺼진 PC에서 권한이 낮은 상태(제한된 토큰)로 실행 중일 때, 같은 세션의 관리자 권한 탐색기에게
	/// 프로그램 실행을 맡긴다(탐색기 바탕화면 뷰의 Application.ShellExecute). 이렇게 시작한 프로세스는
	/// 탐색기의 토큰을 물려받으므로 사용자 승인 창이나 비밀번호 입력 없이 관리자 권한으로 뜬다.
	/// (탐색기 프로세스를 부모로 직접 지정하는 방식은 제한된 토큰에서 접근이 거부되어 쓰지 않는다.)
	/// </summary>
	internal static class ExplorerTokenLauncher
	{
		private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
		private const uint TOKEN_QUERY = 0x0008;
		private const int TokenElevation = 20;
		private const int CSIDL_DESKTOP = 0;
		private const int SWC_DESKTOP = 8;
		private const int SWFO_NEEDDISPATCH = 1;

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool CloseHandle(IntPtr handle);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);

		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool GetTokenInformation(IntPtr token, int infoClass, out int info, int length, out int returned);

		public static ElevatedLaunchResult TryStart(string exePath, string arguments, string workingDirectory, out string detail)
		{
			detail = null;
			if (!IsShellElevated()) return ElevatedLaunchResult.NotApplicable;

			try
			{
				dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
				dynamic windows = shell.Windows();
				object location = CSIDL_DESKTOP;
				object root = Type.Missing;
				int hwnd;
				dynamic desktop = windows.FindWindowSW(ref location, ref root, SWC_DESKTOP, out hwnd, SWFO_NEEDDISPATCH);
				// "open" 동사 + 일반 표시(1). 실행은 탐색기 프로세스가 대신 하므로 그 토큰(관리자)으로 시작된다
				desktop.Document.Application.ShellExecute(exePath, arguments, workingDirectory, "open", 1);
				return ElevatedLaunchResult.Started;
			}
			catch (Exception ex)
			{
				detail = "탐색기를 통해 관리자 권한으로 시작하지 못했습니다. (" + ex.Message + ")";
				return ElevatedLaunchResult.Failed;
			}
		}

		/// <summary>같은 세션의 탐색기 토큰이 관리자 권한으로 상승된 상태인지. 확인 못 하면 false.</summary>
		private static bool IsShellElevated()
		{
			int sessionId = Process.GetCurrentProcess().SessionId;
			foreach (Process candidate in Process.GetProcessesByName("explorer"))
			{
				using (candidate)
				{
					if (candidate.SessionId == sessionId) return IsElevated(candidate.Id);
				}
			}
			return false;
		}

		private static bool IsElevated(int pid)
		{
			IntPtr process = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
			if (process == IntPtr.Zero) return false;
			IntPtr token = IntPtr.Zero;
			try
			{
				if (!OpenProcessToken(process, TOKEN_QUERY, out token)) return false;
				int elevated, returned;
				return GetTokenInformation(token, TokenElevation, out elevated, sizeof(int), out returned) && elevated != 0;
			}
			finally
			{
				if (token != IntPtr.Zero) CloseHandle(token);
				CloseHandle(process);
			}
		}
	}
	/// <summary>
	/// 관리자 권한 재시작 때 넘겨받는 시작 옵션(시작 메뉴, 창 위치).
	/// 인자가 없거나 형식이 잘못되면 모두 무시하고 기본 동작(대시보드, 화면 중앙)으로 시작한다.
	/// </summary>
	public static class StartupOptions
	{
		private const string ARG_MENU = "--menu";
		private const string ARG_POS = "--pos";

		/// <summary>시작할 메뉴 Tag (없으면 null)</summary>
		public static int? MenuTag { get; private set; }

		/// <summary>시작할 창 위치 (없으면 null)</summary>
		public static Point? Location { get; private set; }

		public static string BuildArguments(int menuTag, Point location)
		{
			return string.Format("{0} {1} {2} {3},{4}", ARG_MENU, menuTag, ARG_POS, location.X, location.Y);
		}

		public static void Parse(string[] args)
		{
			MenuTag = null;
			Location = null;
			if (args == null) return;

			for (int i = 0; i + 1 < args.Length; i++)
			{
				if (args[i] == ARG_MENU)
				{
					int tag;
					if (int.TryParse(args[i + 1], out tag)) MenuTag = tag;
				}
				else if (args[i] == ARG_POS)
				{
					string[] xy = args[i + 1].Split(',');
					int x, y;
					if (xy.Length == 2 && int.TryParse(xy[0], out x) && int.TryParse(xy[1], out y))
						Location = new Point(x, y);
				}
			}
		}
	}
}
