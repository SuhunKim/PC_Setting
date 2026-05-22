using System;
using System.Collections.Generic;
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

				foreach (var adapter in adapters)
				{
					lstAdapters.Items.Add(adapter); // ToString()이 호출되어 Description이 표시됨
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
				bool success = Manager.ApplyNetbiosSetting(selectedAdapter.Index, targetOption);

				if (success)
				{
					MessageBox.Show($"[{selectedAdapter.Description}]\n설정이 성공적으로 적용되었습니다.", "적용 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
					// 적용 완료 후 해당 아이템의 데이터 갱신을 위해 전체 목록 다시 불러오기
					//RefreshAllAdapters();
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
