using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class EventLogPolicyControl : UserControl, IMenuPage
	{
		#region class member
		private MainForm m_mainControl;

		#endregion

		#region class properties
		public MainForm MainForm
		{
			get { return m_mainControl; }
			set { m_mainControl = value; }
		}

		public EventLogPolicyManager EventLogPolicyManager
		{
			get { return MainForm.EventLogPolicyManager; }
		}

		#endregion

		#region class initialize
		public EventLogPolicyControl()
		{
			InitializeComponent();
		}

		#endregion

		#region class private

		private void RefreshData()
		{
			try
			{
				var data = EventLogPolicyManager.GetCurrentStatus();

				// 1. 상세 정보 라벨 업데이트 (디자이너에서 라벨 추가 필요)
				lblLogName.Text = data.LogName;
				lblLogPath.Text = data.LogPath;
				lblMaxSize.Text = data.MaxSize;

				// 2. 정책 상태 라벨 업데이트
				if (data.PolicyMap.ContainsKey(eEventLogPolicy.SecurityLogRetention))
				{
					var item = data.PolicyMap[eEventLogPolicy.SecurityLogRetention];

					lblStandard.Text = item.StandardValue;
					lblCurrent.Text = item.CurrentValue;

					lblStatus.Text = item.IsSecure ? "PASS" : "FAIL";
					lblStatus.ForeColor = item.IsSecure ? Color.Green : Color.Red;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"데이터 갱신 중 오류: {ex.Message}");
			}
		}
		#endregion

		#region class public
		/// <summary>
		///  IMenuPage 인터페이스 구현
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshData();
		}

		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;



				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}

		#endregion

		#region class event
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}
		private void OnEditOpenClick(object sender, EventArgs e)
		{
			var result = MessageBox.Show("이벤트 뷰어 창을 여시겠습니까?\n\n" +
																				 "[Windows 로그] -> [보안] 우클릭 -> [속성]에서 설정을 변경할 수 있습니다.",
																				 "설정 변경 안내", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

			if (result == DialogResult.Yes)
			{
				try
				{
					// 이벤트 뷰어(eventvwr.msc) 다이렉트 실행
					Process.Start("mmc.exe", "eventvwr.msc");
				}
				catch (Exception ex)
				{
					MessageBox.Show($"이벤트 뷰어를 열 수 없습니다: {ex.Message}");
				}
			}
		}

		#endregion



	}
}
