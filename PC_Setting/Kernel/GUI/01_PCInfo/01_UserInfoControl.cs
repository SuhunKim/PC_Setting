using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class UserInfoControl : UserControlBase
	{
		#region class member
		public override string MenuId => "Information";
		public override string PageTitle => "PC 정보 > 시스템 상세 정보";

		private DateTime m_lastUpdateCheckTime;
		private MainForm m_mainForm;
		private readonly ToolTip m_toolTip = new ToolTip();
		#endregion

		#region class properties
		public MainForm MainForm
		{
			get { return m_mainForm; }
			set { m_mainForm = value; }
		}

		public InfoManager InfoManager
		{
			get { return MainForm?.InfoManager; }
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
				if (InfoManager != null)
				{
					InfoManager.InfoDataChanged += OnInfoChangeEvent;
				}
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
		/// 설치 판정에 일치한 프로그램 이름을 표시한다. 여러 개면 첫 이름 + "외 N개"로 줄이고
		/// 전체 목록은 마우스를 올렸을 때 툴팁으로 보여준다.
		/// </summary>
		private void ShowProgramNames(Label lbl, List<string> names)
		{
			string text = "";
			string tip = "";

			if (names != null && names.Count > 0)
			{
				text = names.Count == 1 ? names[0] : string.Format("{0} 외 {1}개", names[0], names.Count - 1);
				tip = string.Join("\r\n", names);
			}

			SetLabelText(lbl, text);
			m_toolTip.SetToolTip(lbl, tip);
		}

		// UI 스레드 안전 업데이트 및 설치 상태 텍스트 색상 처리 헬퍼
		private void UpdateStatusLabel(Label lbl, bool isInstalled, string version = "")
		{
			if (lbl.InvokeRequired)
			{
				lbl.Invoke(new Action(() => UpdateStatusLabel(lbl, isInstalled, version)));
				return;
			}

			lbl.Text = isInstalled ? "설치됨" : "미설치";
			lbl.ForeColor = isInstalled ? ColorRGB.C_GREEN : ColorRGB.C_RED;
		}

		private void SetLabelText(Label lbl, string text)
		{
			if (lbl.InvokeRequired) lbl.Invoke(new Action(() => lbl.Text = text));
			else lbl.Text = text;
		}

		private void SetTextBoxText(TextBox txt, string text)
		{
			if (txt.InvokeRequired)
			{
				txt.Invoke(new Action(() => txt.Text = text));
			}
			else
			{
				txt.Text = text;
			}

		}

		/// <summary>
		/// Windows Update 비동기 확인 처리
		/// </summary>
		private async void OnCheckUpdateClick(object sender, EventArgs e)
		{
			try
			{
				SetLabelText(lblUpdateStatus, "업데이트 확인 중...");
				m_btnCheckUpdate.Enabled = false;

				clPCInfo pcinfo = new clPCInfo();
				pcinfo.Updateinfo = await Task.Run(() =>
				{
					return InfoManager.GetLastUpdate();
				});

				m_btnCheckUpdate.Enabled = true;

				m_lastUpdateCheckTime = DateTime.Now;
				pcinfo.lastUpdateCheckTime = DateTime.Now;

				RefreshUpdateInfo();
			}
			catch (Exception) { }
		}

		private void RefreshUpdateInfo()
		{
			string sLastUpdate = InfoManager?.LastUpdateToString;
			if (string.IsNullOrEmpty(sLastUpdate))
			{
				SetLabelText(lblUpdateStatus, "업데이트 확인 필요");
			}
			else
			{
				SetLabelText(lblUpdateStatus, sLastUpdate);
			}

			SetLabelText(lblUpdateAdvanced, InfoManager?.UpdateAdvancedOptionToString);
		}
		#endregion

		#region class public
		public override void RefreshData()
		{
			RefreshPCinfo();
		}

		public void RefreshPCinfo()
		{
			try
			{
				clPCInfo pcinfo = InfoManager.GetPCInfo();

				SetLabelText(lblOSVersion, pcinfo.OSVersion);
				string sMacText = string.Format("{0}\r\n{1}\r\n{2}", "MAC Address", "=================== ", string.Join("\r\n", pcinfo.MacAddress));
				SetTextBoxText(m_txtMacAddr, sMacText);	// string.Join("\r\n", pcinfo.MacAddress));

				// 확인 전에도 OS가 기록한 마지막 검색 성공 시각과 고급 옵션 상태를 함께 보여준다
				RefreshUpdateInfo();

				UpdateStatusLabel(lblFDeskStatus, pcinfo.IsFDeskInstalled);
				SetLabelText(lblFDeskVer, pcinfo.IsFDeskInstalled ? pcinfo.FDeskVersion : "");

				UpdateStatusLabel(lblEPSStatus, pcinfo.IsEPSInstalled);
				ShowProgramNames(lblEPSName, pcinfo.EPSPrograms);
				UpdateStatusLabel(lblV3Status, pcinfo.IsV3Installed);
				ShowProgramNames(lblV3Name, pcinfo.V3Programs);
			}
			catch (Exception) { throw; }
		}
		#endregion

		#region event method
		private void OnInfoChangeEvent()
		{
			try { RefreshPCinfo(); }
			catch (Exception) { }
		}

		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshPCinfo();
		}


		#endregion

		#region Utility
		[DllImport("user32.dll")]
		private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

		[DllImport("user32.dll")]
		private static extern bool GetWindowRect(IntPtr hWnd, out Rectangle rect);

		/// <summary>
		/// 정품 인증 팝업 호출 및 비동기 화면 캡처 처리
		/// </summary>
		private async void OnCheckWindowSN(object sender, EventArgs e)
		{
			try
			{
				Process.Start(new ProcessStartInfo("cmd.exe", "/c slmgr /xpr") { Verb = "runas", UseShellExecute = true });

				IntPtr hWnd = IntPtr.Zero;
				for (int i = 0; i < 20; i++)
				{
					await Task.Delay(500);
					hWnd = FindWindow(null, "Windows Script Host");
					if (hWnd != IntPtr.Zero) break;
				}

				if (hWnd != IntPtr.Zero)
				{
					Rectangle rect;
					GetWindowRect(hWnd, out rect);
					int width = rect.Width - rect.X;
					int height = rect.Height - rect.Y;

					using (Bitmap bitmap = new Bitmap(width, height))
					{
						using (Graphics g = Graphics.FromImage(bitmap))
						{
							g.CopyFromScreen(rect.X, rect.Y, 0, 0, new Size(width, height));
						}
						Clipboard.SetImage(bitmap);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"CMD 실행 실패: {ex.Message}");
			}
		}

		/// <summary>
		/// Windows 설정 앱의 시스템 > 정보 화면 열기
		/// </summary>
		private void OnOpenWindowsAbout(object sender, EventArgs e)
		{
			try
			{
				Process.Start(new ProcessStartInfo("ms-settings:about") { UseShellExecute = true });
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Windows 설정 열기 실패: {ex.Message}");
			}
		}

		/// <summary>
		/// 장치 관리자(devmgmt.msc) 열기
		/// </summary>
		private void OnOpenDeviceManager(object sender, EventArgs e)
		{
			try
			{
				Process.Start(new ProcessStartInfo("devmgmt.msc") { UseShellExecute = true });
			}
			catch (Exception ex)
			{
				MessageBox.Show($"장치 관리자 열기 실패: {ex.Message}");
			}
		}

		/// <summary>
		/// 장치 관리자의 주요 카테고리(네트워크/디스크/디스플레이/컴퓨터/프로세서)를 펼쳐
		/// 전체를 PNG 한 장으로 저장 (환경설정의 캡처 저장 경로, 비어 있으면 바탕화면)
		/// </summary>
		private async void OnCaptureDeviceManager(object sender, EventArgs e)
		{
			string btnText = m_btnDevCapture.Text;
			m_btnDevCapture.Enabled = false;
			m_btnDevCapture.Text = "캡처 중...";
			try
			{
				string dir = ActiveMenuManager.Instance.GetCaptureDirectory();
				string file = await Task.Run(() => DeviceManagerCapture.Capture(dir));

				MessageBox.Show($"장치 관리자 캡처 저장 완료\n{file}");
				Process.Start("explorer.exe", $"/select,\"{file}\"");
			}
			catch (Exception ex)
			{
				MessageBox.Show($"장치 관리자 캡처 실패: {ex.Message}");
			}
			finally
			{
				m_btnDevCapture.Text = btnText;
				m_btnDevCapture.Enabled = true;
			}
		}

		/// <summary>
		/// Windows 설정 > 시스템 > 정보 화면('관련' 이전까지)을 PNG 한 장으로 저장 (환경설정의 캡처 저장 경로)
		/// </summary>
		private async void OnCapturePCInfo(object sender, EventArgs e)
		{
			string btnText = m_btnInfoCapture.Text;
			m_btnInfoCapture.Enabled = false;
			m_btnInfoCapture.Text = "캡처 중...";
			try
			{
				string dir = ActiveMenuManager.Instance.GetCaptureDirectory();
				string file = await Task.Run(() => WindowsInfoCapture.Capture(dir));

				MessageBox.Show($"PC 정보 캡처 저장 완료\n{file}");
				Process.Start("explorer.exe", $"/select,\"{file}\"");
			}
			catch (Exception ex)
			{
				MessageBox.Show($"PC 정보 캡처 실패: {ex.Message}");
			}
			finally
			{
				m_btnInfoCapture.Text = btnText;
				m_btnInfoCapture.Enabled = true;
			}
		}

		#endregion

	}
}