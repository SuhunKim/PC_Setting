using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace PC_Setting_AI
{
	/// <summary>외부 프로세스(secedit, auditpol, net, wevtutil ...)를 숨김 창으로 실행하고 출력을 돌려준다.</summary>
	public static class Proc
	{
		public class Result
		{
			public bool Started;
			public int ExitCode = -1;
			public string Out = "";
			public string Err = "";
			public bool Ok { get { return Started && ExitCode == 0; } }
			public string Message
			{
				get
				{
					string m = (Err ?? "").Trim();
					if (m.Length == 0) m = (Out ?? "").Trim();
					return m;
				}
			}
		}

		public static Result Run(string file, string args, int timeoutMs = 90000)
		{
			Result r = new Result();
			try
			{
				Encoding enc = Encoding.Default;
				try { enc = Encoding.GetEncoding(System.Globalization.CultureInfo.CurrentCulture.TextInfo.OEMCodePage); } catch { }

				ProcessStartInfo psi = new ProcessStartInfo(file, args)
				{
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
					StandardOutputEncoding = enc,
					StandardErrorEncoding = enc
				};

				using (Process p = Process.Start(psi))
				{
					if (p == null) return r;
					r.Started = true;
					StringBuilder so = new StringBuilder(), se = new StringBuilder();
					p.OutputDataReceived += (s, e) => { if (e.Data != null) so.AppendLine(e.Data); };
					p.ErrorDataReceived += (s, e) => { if (e.Data != null) se.AppendLine(e.Data); };
					p.BeginOutputReadLine();
					p.BeginErrorReadLine();
					if (!p.WaitForExit(timeoutMs))
					{
						try { p.Kill(); } catch { }
						r.Err = "시간 초과";
						return r;
					}
					p.WaitForExit();
					r.ExitCode = p.ExitCode;
					r.Out = so.ToString();
					r.Err = se.ToString();
				}
			}
			catch (Exception ex)
			{
				r.Err = ex.Message;
			}
			return r;
		}

		/// <summary>탐색기 등 GUI 도구를 연다(실패하면 메시지를 돌려준다).</summary>
		public static string Open(string file, string args = null)
		{
			try
			{
				ProcessStartInfo psi = new ProcessStartInfo(file) { UseShellExecute = true };
				if (args != null) psi.Arguments = args;
				Process.Start(psi);
				return null;
			}
			catch (Exception ex) { return ex.Message; }
		}
	}

	public static class Json
	{
		private static JavaScriptSerializer Make()
		{
			return new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
		}
		public static string Serialize(object o) { return Make().Serialize(o); }
		public static T Deserialize<T>(string s) { return Make().Deserialize<T>(s); }
	}

	public static class AppPaths
	{
		public static string BaseDir { get { return AppDomain.CurrentDomain.BaseDirectory; } }
		public static string ConfigPath { get { return Path.Combine(BaseDir, "Config.xml"); } }

		/// <summary>이력/변경 기록 등 실행 중 생기는 데이터(%LOCALAPPDATA%\PC_Setting_AI)</summary>
		public static string DataDir
		{
			get
			{
				string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PC_Setting_AI");
				try { Directory.CreateDirectory(d); } catch { }
				return d;
			}
		}
		public static string ExePath
		{
			get
			{
				try { return Process.GetCurrentProcess().MainModule.FileName; } catch { return System.Reflection.Assembly.GetExecutingAssembly().Location; }
			}
		}
		public static string TempInf()
		{
			return Path.Combine(Path.GetTempPath(), "PCSettingAI_" + Path.GetRandomFileName() + ".inf");
		}
		public static void DeleteQuietly(params string[] paths)
		{
			foreach (string p in paths)
			{
				try { if (!string.IsNullOrEmpty(p) && File.Exists(p)) File.Delete(p); } catch { }
			}
		}
		/// <summary>비정상 종료로 남은 임시 inf 파일 정리</summary>
		public static void SweepTemp()
		{
			try
			{
				foreach (string f in Directory.EnumerateFiles(Path.GetTempPath(), "PCSettingAI_*"))
					DeleteQuietly(f);
			}
			catch { }
		}
	}

	/// <summary>현재 프로세스의 관리자 권한(상승) 여부와, 관리자 권한으로 다시 실행하는 기능.</summary>
	public static class AdminHelper
	{
		private const int ERROR_CANCELLED = 1223;
		private static bool? m_isAdmin;

		public static bool IsAdministrator
		{
			get
			{
				if (!m_isAdmin.HasValue)
				{
					using (WindowsIdentity id = WindowsIdentity.GetCurrent())
						m_isAdmin = new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
				}
				return m_isAdmin.Value;
			}
		}

		/// <summary>UAC 가 켜져 있는지(EnableLUA). 읽지 못하면 켜진 것으로 본다.</summary>
		public static bool IsUacEnabled
		{
			get
			{
				try
				{
					using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System"))
					{
						object v = key != null ? key.GetValue("EnableLUA") : null;
						return !(v is int) || (int)v != 0;
					}
				}
				catch { return true; }
			}
		}

		/// <summary>
		/// 같은 exe 를 관리자 권한으로 새로 실행한다. 성공하면 true(호출 측이 현재 창을 닫는다).
		/// UAC 승인 창에서 취소하면 false + error=null, 그 외 실패는 error 에 사유.
		/// </summary>
		public static bool RestartAsAdministrator(string arguments, out string error)
		{
			error = null;
			string exe = AppPaths.ExePath;
			try
			{
				if (!IsUacEnabled)
				{
					string detail;
					ElevatedLaunchResult r = ExplorerTokenLauncher.TryStart(exe, arguments, AppDomain.CurrentDomain.BaseDirectory, out detail);
					if (r == ElevatedLaunchResult.Started) return true;
					if (r == ElevatedLaunchResult.Failed) { error = detail; return false; }
				}

				Process.Start(new ProcessStartInfo
				{
					FileName = exe,
					WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory,
					Arguments = arguments,
					UseShellExecute = true,
					Verb = "runas"
				});
				return true;
			}
			catch (Win32Exception ex)
			{
				if (ex.NativeErrorCode != ERROR_CANCELLED) error = ex.Message;
				return false;
			}
			catch (Exception ex)
			{
				error = ex.Message;
				return false;
			}
		}
	}

	public enum ElevatedLaunchResult { Started, NotApplicable, Failed }

	/// <summary>
	/// UAC 가 꺼진 PC 에서 제한된 토큰으로 실행 중일 때, 관리자 권한 탐색기에게 실행을 맡겨 권한을 물려받는다.
	/// </summary>
	internal static class ExplorerTokenLauncher
	{
		private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
		private const uint TOKEN_QUERY = 0x0008;
		private const int TokenElevation = 20;
		private const int CSIDL_DESKTOP = 0;
		private const int SWC_DESKTOP = 8;
		private const int SWFO_NEEDDISPATCH = 1;

		[DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
		[DllImport("kernel32.dll", SetLastError = true)] private static extern bool CloseHandle(IntPtr handle);
		[DllImport("advapi32.dll", SetLastError = true)] private static extern bool OpenProcessToken(IntPtr process, uint access, out IntPtr token);
		[DllImport("advapi32.dll", SetLastError = true)] private static extern bool GetTokenInformation(IntPtr token, int infoClass, out int info, int length, out int returned);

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
				desktop.Document.Application.ShellExecute(exePath, arguments, workingDirectory, "open", 1);
				return ElevatedLaunchResult.Started;
			}
			catch (Exception ex)
			{
				detail = "탐색기를 통해 관리자 권한으로 시작하지 못했습니다. (" + ex.Message + ")";
				return ElevatedLaunchResult.Failed;
			}
		}

		private static bool IsShellElevated()
		{
			int sessionId = Process.GetCurrentProcess().SessionId;
			foreach (Process c in Process.GetProcessesByName("explorer"))
			{
				using (c) { if (c.SessionId == sessionId) return IsElevated(c.Id); }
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

	/// <summary>시작 인자: --menu &lt;MenuId&gt;, --shot &lt;폴더&gt;</summary>
	public static class StartupOptions
	{
		public static string MenuId { get; private set; }
		public static string ShotDir { get; private set; }
		public static double? Left { get; private set; }
		public static double? Top { get; private set; }

		public static void Parse(string[] args)
		{
			if (args == null) return;
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] == "--menu" && i + 1 < args.Length) MenuId = args[++i];
				else if (args[i] == "--shot" && i + 1 < args.Length) ShotDir = args[++i];
				else if (args[i] == "--pos" && i + 1 < args.Length)
				{
					string[] xy = args[++i].Split(',');
					double x, y;
					if (xy.Length == 2 && double.TryParse(xy[0], out x) && double.TryParse(xy[1], out y)) { Left = x; Top = y; }
				}
			}
		}

		public static string BuildArguments(string menuId, double left, double top)
		{
			return string.Format(System.Globalization.CultureInfo.InvariantCulture, "--menu {0} --pos {1:0},{2:0}", menuId, left, top);
		}
	}
}
