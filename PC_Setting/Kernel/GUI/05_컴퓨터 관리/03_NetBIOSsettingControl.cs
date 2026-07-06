using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class NetBIOSsettingControl : UserControlBase
	{
		#region class member
		private MainForm m_mainControl;
		public override string MenuId => "Computer_NetBIOS";
		public override string PageTitle => "컴퓨터 관리 > NetBIOS 설정";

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

		/// <summary>
		/// 
		/// </summary>
		//		private void RefreshAllAdapters()
		public override void RefreshData()

		{
			try
			{
				if (Manager == null) return;
				lstAdapters.Items.Clear();
				List<clNetbiosPolicy> adapters = Manager.GetAdapters();

				bool isAllSecure = true;

				foreach (var adapter in adapters)
				{
					lstAdapters.Items.Add(adapter);

					if (adapter.NetbiosOptions != 2)
					{
						isAllSecure = false;
					}
				}

				if (adapters.Count == 0) isAllSecure = false;

				if (m_lbGlobalStatus != null)
				{
					m_lbGlobalStatus.Text = isAllSecure ? "PASS" : "FAIL";
					m_lbGlobalStatus.ForeColor = isAllSecure ? ColorRGB.C_GREEN : ColorRGB.C_RED;
				}

				if (lstAdapters.Items.Count > 0)
				{
					lstAdapters.SelectedIndex = 0;
				}
				else
				{
					rbDefault.Checked = false;
					rbEnable.Checked = false;
					rbDisable.Checked = false;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"목록 갱신 중 오류: {ex.Message}");
			}
		}
		#endregion

		#region class public

		public override void OnPageSelected()
		{
			RefreshData();
		}
		#endregion

		#region class event 
		/// <summary>
		/// 
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshData();
		}
		/// <summary>
		/// 
		/// </summary>
		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}
		protected override void OnApplyClick(object sender, EventArgs e)
		{

			try
			{

				if (lstAdapters.SelectedItem is clNetbiosPolicy selectedAdapter)
				{
					uint targetOption = 0;
					if (rbDefault.Checked) targetOption = 0;
					else if (rbEnable.Checked) targetOption = 1;
					else if (rbDisable.Checked) targetOption = 2;

					if (selectedAdapter.NetbiosOptions == targetOption) return;

					bool success = Manager.ApplyNetbiosSetting(selectedAdapter.SettingGUID, targetOption);

					if (success)
					{
						MessageBox.Show($"[{selectedAdapter.Description}]\n설정이 성공적으로 적용되었습니다.", "적용 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
						RefreshData();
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
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void OnSelectedIndexChanged(object sender, EventArgs e)
		{
			if (lstAdapters.SelectedItem is clNetbiosPolicy selectedAdapter)
			{
				m_lbSelected.Text = selectedAdapter.Description;

				switch (selectedAdapter.NetbiosOptions)
				{
					case 0: rbDefault.Checked = true; break;
					case 1: rbEnable.Checked = true; break;
					case 2: rbDisable.Checked = true; break;
					default: rbDefault.Checked = true; break;
				}
			}
		}
		#endregion








	}
}
