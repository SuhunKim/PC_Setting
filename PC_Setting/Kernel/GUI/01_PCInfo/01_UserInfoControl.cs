using Kornic.BlockControlFoundation;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class UserInfoControl : UserControlBase /* UserControl, IMenuPage*/
	{
		#region class member
		public override string MenuId => "UserInfo";

		private DateTime m_lastUpdateCheckTime;

		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainForm;
		#endregion

		#region class properties

		/// <summary>
		/// 
		/// </summary>
		public MainForm MainForm
		{
			get
			{
				return m_mainForm;
			}
			set
			{
				m_mainForm = value;
			}
		}
		public InfoManager InfoManager
		{
			get
			{
				return MainForm.InfoManager;
			}

		}



		#endregion

		#region class initialize
		public UserInfoControl()
		{
			InitializeComponent();
		}

		public bool Initialize()
		{
			try
			{


				InfoManager.InfoDataChanged += OnInfoChangeEvent;

				return true;
			}
			catch (Exception)
			{
				return false;
			}


		}

		#endregion

		#region class private
		/// <summary>
		/// async Update Check
		/// </summary>
		private async void OnCheckUpdateClick(object sender, EventArgs e)
		{
			try
			{
				CrossThread.LabelCrossThread(m_lbUpdate, "업데이트 확인 중...");

				button2.Enabled = false;

				clPCInfo pcinfo = new clPCInfo();
				pcinfo.Updateinfo = await Task.Run(() =>
				{
					return InfoManager.GetLastUpdate();
				});

				button2.Enabled = true; // Update 확인 버튼 Encable

				m_lastUpdateCheckTime = DateTime.Now;
				pcinfo.lastUpdateCheckTime = DateTime.Now;

				RefreshUpdateInfo();
			}
			catch (Exception)
			{

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void RefreshUpdateInfo()
		{
			string sLastUpdate = InfoManager.LastUpdateToString;

			if (sLastUpdate is null)
			{
				CrossThread.LabelCrossThread(m_lbUpdate, string.Empty);
			}
			else
			{
				CrossThread.LabelCrossThread(m_lbUpdate, sLastUpdate);
			}
		}


		#endregion

		#region class public
		public void OnMenuSelected()
		{
			RefreshPCinfo();
		}

		public void RefreshPCinfo()
		{
			try
			{
				clPCInfo pcinfo = InfoManager.GetPCInfo();

				CrossThread.TextBoxCrossThread(m_tbOS, pcinfo.OSVersion);
				CrossThread.TextBoxCrossThread(m_tbMacAddr, string.Join("\r\n", pcinfo.MacAddress));

				//update는 비동기로 이동
				if (InfoManager.PCInfo.Updateinfo is null)
					CrossThread.LabelCrossThread(m_lbUpdate, "업데이트 확인 필요."/*InfoManager.LastUpdateToString*/);

				CrossThread.LabelCrossThread(m_lbfDesk, pcinfo.IsFDeskInstalled ? "설치됨" : "미설치");

				CrossThread.LabelCrossThread(m_lbfDeskVersion, pcinfo.IsFDeskInstalled ? pcinfo.FDeskVersion : "");

				CrossThread.LabelCrossThread(m_lbEPS, pcinfo.IsEPSInstalled ? "설치됨" : "미설치");
				CrossThread.LabelCrossThread(m_lbV3, pcinfo.IsV3Installed ? "설치됨" : "미설치");

			}
			catch (Exception)
			{

				throw;
			}
		}
		#endregion

		#region event method
		/// <summary>
		/// 
		/// </summary>
		private void OnInfoChangeEvent()
		{
			try
			{
				RefreshPCinfo();
			}
			catch (Exception)
			{

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshPCinfo();
		}
		/// <summary>
		/// 
		/// </summary>
		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hWnd, out Rectangle rect);
		private async void OnCheckWindowSN(object sender, EventArgs e)
		{
			try
			{
				//ProcessStartInfo psi = new ProcessStartInfo();
				//psi.FileName = "cmd.exe";

				//// & 기호를 사용해서 여러 명령어를 순차적으로 실행합니다.
				//// 1. echo [명령어] : 화면에 어떤 명령을 실행할지 출력
				//// 2. slmgr /xpr : 실제 정품 인증 확인 실행
				//// 3. 다시 echo로 안내 메시지 출력
				//string command = "echo [실행 명령어] : slmgr /xpr & slmgr /xpr & echo. & echo 작업이 완료되었습니다. 팝업창을 확인하세요.";

				//psi.Arguments = $"/k {command}";

				//psi.Verb = "runas";
				//psi.UseShellExecute = true;

				//Process.Start(psi);
				// 1. CMD 실행 (slmgr /xpr)
				Process.Start(new ProcessStartInfo("cmd.exe", "/c slmgr /xpr") { Verb = "runas", UseShellExecute = true });

				// 2. 팝업창이 뜰 때까지 비동기로 대기 (최대 10초)
				IntPtr hWnd = IntPtr.Zero;
				for (int i = 0; i < 20; i++)
				{
					await Task.Delay(500); // 0.5초 간격으로 확인
																 // slmgr 팝업의 창 제목은 보통 "Windows Script Host"입니다.
					hWnd = FindWindow(null, "Windows Script Host");
					if (hWnd != IntPtr.Zero) break;
				}

				if (hWnd != IntPtr.Zero)
				{
					// 3. 해당 팝업 창의 위치 계산
					Rectangle rect;
					GetWindowRect(hWnd, out rect);
					int width = rect.Width - rect.X;
					int height = rect.Height - rect.Y;

					// 4. 화면 캡처
					using (Bitmap bitmap = new Bitmap(width, height))
					{
						using (Graphics g = Graphics.FromImage(bitmap))
						{
							g.CopyFromScreen(rect.X, rect.Y, 0, 0, new Size(width, height));
						}

						// 5. 클립보드에 복사
						Clipboard.SetImage(bitmap);
					}
					//MessageBox.Show("정품 인증 팝업을 캡처하여 클립보드에 저장했습니다!");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"CMD 실행 실패: {ex.Message}");
			}
		}
		#endregion

	}
}
