using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class EventLogPolicyControl : UserControlBase
	{
		#region class member
		private MainForm m_mainControl;

		public override string MenuId => "Computer_EventLogPolicy";
		public override string PageTitle => "컴퓨터 관리 > 이벤트 로그 정책";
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
		public bool Initialize()
		{
			try
			{
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		#endregion

		#region class private

		public override void RefreshData()

		{
			try
			{
				if (EventLogPolicyManager == null) return;
				var data = EventLogPolicyManager.GetCurrentStatus();

				lblLogName.Text = data.LogName;
				lblLogPath.Text = data.LogPath;
				lblMaxSize.Text = data.MaxSize;

				if (data.PolicyMap.ContainsKey(eEventLogPolicy.SecurityLogRetention))
				{
					var item = data.PolicyMap[eEventLogPolicy.SecurityLogRetention];
					lblStandard.Text = item.StandardValue;
					lblCurrent.Text = item.CurrentValue;

					lblStatus.Text = item.IsSecure ? "PASS" : "FAIL";
					lblStatus.ForeColor = item.IsSecure ? ColorRGB.C_GREEN : ColorRGB.C_RED;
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
		public override void OnPageSelected()

		{
			RefreshData();
		}


		#endregion

		#region class event
		protected override void OnRefreshClick(object sender, EventArgs e)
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
