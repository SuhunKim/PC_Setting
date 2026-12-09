using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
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

		/// <summary>
		/// UAC(사용자 계정 컨트롤)가 꺼진 PC에서 관리자 권한이 없을 때의 안내 문구.
		/// UAC가 꺼져 있으면 Windows가 권한 상승 자체를 막으므로 "다시 실행" 버튼이 효과가 없다.
		/// </summary>
		public const string AdminRequiredUacOffMessage =
			"※ 관리자 권한이 필요합니다. UAC가 꺼져 있어 자동으로 권한을 올릴 수 없으니 관리자 계정으로 로그인해 실행해 주세요. (조회 불가)";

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
			try
			{
				ProcessStartInfo psi = new ProcessStartInfo
				{
					FileName = Application.ExecutablePath,
					WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
					Arguments = StartupOptions.BuildArguments(menuTag, location),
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
