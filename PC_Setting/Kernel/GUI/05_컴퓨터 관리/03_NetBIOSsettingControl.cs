using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class NetBIOSsettingControl : UserControl, IMenuPage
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
		public NetbiosPolicyManager Manager
		{
			get { return MainForm.NetbiosPolicyManager; }
		}
		#endregion

		#region class initialize
		public NetBIOSsettingControl()
		{
			InitializeComponent();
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

		#region class private

		#endregion

		#region class public

		#endregion

		#region event method
		/// <summary>
		/// 
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshAllAdapters();
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshAllAdapters();
		}
		#endregion



		/// <summary>
		/// 
		/// </summary>
		private void RefreshAllAdapters()
		{
			try
			{
				lstAdapters.Items.Clear();
				List<clNetbiosPolicy> adapters = Manager.GetAdapters();

				bool isAllSecure = true; // 전체 PASS 여부를 판별할 변수

				foreach (var adapter in adapters)
				{
					lstAdapters.Items.Add(adapter);

					// 어댑터 중 단 하나라도 2(사용 안 함)가 아니라면 보안 취약(FAIL)으로 간주합니다.
					if (adapter.NetbiosOptions != 2)
					{
						isAllSecure = false;
					}
				}

				// 어댑터가 아예 없는 예외 상황 방지
				if (adapters.Count == 0) isAllSecure = false;

				// 💡 디자이너에 추가된 m_lbGlobalStatus 라벨의 텍스트와 색상 변경
				if (m_lbGlobalStatus != null)
				{
					if (isAllSecure)
					{
						m_lbGlobalStatus.Text = "PASS";
						m_lbGlobalStatus.ForeColor = Color.Green;
					}
					else
					{
						m_lbGlobalStatus.Text = "FAIL";
						m_lbGlobalStatus.ForeColor = Color.Red;
					}
				}

				if (lstAdapters.Items.Count > 0)
				{
					lstAdapters.SelectedIndex = 0; // 첫 번째 항목 자동 선택
				}
				else
				{
					// 어댑터가 없을 경우 라디오 버튼 초기화
					rbDefault.Checked = false;
					rbEnable.Checked = false;
					rbDisable.Checked = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"목록 갱신 중 오류: {ex.Message}");
			}
		}

		/// <summary>
		/// 
		/// </summary>
		private void LstAdapters_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (lstAdapters.SelectedItem is clNetbiosPolicy selectedAdapter)
			{
				switch (selectedAdapter.NetbiosOptions)
				{
					case 0: rbDefault.Checked = true; break;
					case 1: rbEnable.Checked = true; break;
					case 2: rbDisable.Checked = true; break;
					default: rbDefault.Checked = true; break; // 예외 처리
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		private void OnApplyClick(object sender, EventArgs e)
		{
			if (lstAdapters.SelectedItem is clNetbiosPolicy selectedAdapter)
			{
				// 어떤 라디오 버튼이 체크되어 있는지 확인
				uint targetOption = 0;
				if (rbDefault.Checked) targetOption = 0;
				else if (rbEnable.Checked) targetOption = 1;
				else if (rbDisable.Checked) targetOption = 2;

				// 이미 같은 설정이면 무시
				if (selectedAdapter.NetbiosOptions == targetOption)
				{
					//MessageBox.Show("이미 동일한 설정이 적용되어 있습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				// Manager를 통해 실제 설정 적용
				bool success = Manager.ApplyNetbiosSetting(selectedAdapter.SettingGUID, targetOption);

				if (success)
				{
					MessageBox.Show($"[{selectedAdapter.Description}]\n설정이 성공적으로 적용되었습니다.", "적용 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
					RefreshAllAdapters();
				}
				else
				{
					MessageBox.Show("설정 적용에 실패했습니다. 프로그램을 관리자 권한으로 실행했는지 확인해 주세요.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				MessageBox.Show("적용할 어댑터를 먼저 선택해 주세요.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}




	}
}
