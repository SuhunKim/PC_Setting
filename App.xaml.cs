using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace PC_Setting_AI
{
	public partial class App : Application
	{
		protected override void OnStartup(StartupEventArgs e)
		{
			base.OnStartup(e);
			StartupOptions.Parse(e.Args);
			AppPaths.SweepTemp();

			DispatcherUnhandledException += (s, ex) =>
			{
				try { File.AppendAllText(Path.Combine(AppPaths.DataDir, "error.log"), DateTime.Now + "\r\n" + ex.Exception + "\r\n\r\n"); } catch { }
				MessageBox.Show("예기치 않은 오류가 발생했습니다.\n" + ex.Exception.Message, "PC Setting AI", MessageBoxButton.OK, MessageBoxImage.Error);
				ex.Handled = true;
			};

			string selftest = null, mode = null;
			for (int i = 0; i + 1 < e.Args.Length; i++)
				if (e.Args[i] == "--selftest" || e.Args[i] == "--selftest-write" || e.Args[i] == "--selftest-guard" || e.Args[i] == "--selftest-capture") { mode = e.Args[i]; selftest = e.Args[i + 1]; }
			if (selftest != null)
			{
				ShutdownMode = ShutdownMode.OnExplicitShutdown;
				// 쓰기 점검은 실제 시스템 값을 바꿨다가 되돌린다 → 배포본에서 실수로 실행되지 않도록 환경 변수로 명시 허용한 경우에만 동작
				if (mode == "--selftest-write" && Environment.GetEnvironmentVariable("PCSETTING_AI_ALLOW_WRITE_TEST") != "1")
				{
					try { File.WriteAllText(selftest, "--selftest-write 는 시스템 설정을 변경할 수 있어 기본적으로 비활성화되어 있습니다.\r\n환경 변수 PCSETTING_AI_ALLOW_WRITE_TEST=1 을 설정한 뒤 실행하세요.\r\n", Encoding.UTF8); } catch { }
					Shutdown();
					return;
				}
				if (mode == "--selftest") SelfTest.Run(selftest);
				else if (mode == "--selftest-write") SelfTest.RunWrite(selftest);
				else if (mode == "--selftest-guard") SelfTest.RunGuard(selftest);
				else SelfTest.RunCapture(selftest);
				Shutdown();
				return;
			}

			ThemeManager.Apply(UserPrefs.Load().Theme != "light");
			MainWindow w = new MainWindow();
			MainWindow = w;
			w.Show();
		}
	}
}
