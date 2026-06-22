using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class SettingsControl : UserControlBase //UserControl
	{

		#region class member
		//상속
		public override string PageTitle => "시스템 설정 > 권한 및 동작 제어";
		private readonly Dictionary<string, string> m_menuNameMapper = new Dictionary<string, string>
		{
			{ "Dashboard",    "메인 대시보드" },

			{ "Information", "PC 정보" },
			{ "PasswordPolicy", "암호 정책 설정" },
			{ "UserAccount", "로컬 계정" },
			{ "EventAudit", "보안 정책" },
			{ "PrivilegeRight",    "사용자 권한 할당 감사" },
			
			{ "EventLog",     "이벤트 로그 정책" },
			{ "EventLogPolicy", "이벤트 로그" },

			{ "NetworkSecurity", "네트워크 보안 감사" },
			{ "NetBIOS",      "NetBIOS 설정 제어" }

		};

		#endregion

		#region class properties

		#endregion

		#region class initialize
		public SettingsControl()
		{
			InitializeComponent();
			BuildLayoutWithHeader();
		}
		private void BuildLayoutWithHeader()
		{
			this.SuspendLayout();

			Panel header = CreatePageHeader(
				"환경 설정 및 기능 통제", "SYSTEM INTEGRATION CONFIGURATION",
				showRefresh: true, showApply: true,
				onRefresh: (s, e) => RefreshData(),
				onApply: (s, e) => SaveSettingsToXml()
			);

			this.Controls.Add(header);
			pnlGridContainer.Location = new Point(0, 60);
			pnlGridContainer.Size = new Size(this.Width, this.Height - 60);
			header.SendToBack();
			pnlGridContainer.BringToFront();

			this.ResumeLayout(false);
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
		/// 버튼 클릭 시 그리드의 체크박스 상태를 XML에 저장
		/// </summary>
		private void SaveSettingsToXml()
		{
			try
			{
				dgvMenuSettings.EndEdit();  //편집모드 종료 후 진행

				var manager = ActiveMenuManager.Instance;

				foreach (DataGridViewRow row in dgvMenuSettings.Rows)
				{
					if (row.Cells["colMenuId"].Value == null) continue;

					string menuId = row.Cells["colMenuId"].Value.ToString();

					bool score = Convert.ToBoolean(row.Cells["colUseScore"].Value);
					bool enable = Convert.ToBoolean(row.Cells["colEnable"].Value);
					bool refresh = Convert.ToBoolean(row.Cells["colAllowRefresh"].Value);
					bool edit = Convert.ToBoolean(row.Cells["colAllowEdit"].Value);

					if (manager.Menus.ContainsKey(menuId))
					{
						manager.Menus[menuId].UseScore = score;
						manager.Menus[menuId].Enable = enable;
						manager.Menus[manager.Menus[menuId].MenuId].AllowRefresh = refresh; // 
						manager.Menus[menuId].AllowEdit = edit;
					}
					else
					{
						manager.Menus[menuId] = new MenuConfig
						{
							MenuId = menuId,
							UseScore = score,
							Enable = enable,
							AllowRefresh = refresh,
							AllowEdit = edit
						};
					}
				}

				manager.SaveConfig();

				MessageBox.Show("설정이 성공적으로 저장되었습니다.\n변경사항은 메뉴를 이동하거나 재시작할 때 반영됩니다.",
					"저장 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);

				if (MainForm != null)
				{
					// MainForm.InitializeMenuUI(); // 메인 폼에 메뉴 동적 갱신 함수가 있다면 때려줌
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"설정 저장 중 Error 발생:\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		#endregion

		#region class public
		/// <summary>
		/// XML 데이터를 그리드 행으로 렌더링
		/// </summary>
		public override void RefreshData()
		{
			if (dgvMenuSettings == null) return;

			dgvMenuSettings.Rows.Clear();

			// 인스턴스 전역 조회
			var menuConfigs = ActiveMenuManager.Instance.Menus;

			foreach (var kvp in menuConfigs)
			{
				string menuId = kvp.Key;
				MenuConfig cfg = kvp.Value;

				string friendlyName = m_menuNameMapper.ContainsKey(menuId) ? m_menuNameMapper[menuId] : menuId;

				int rowIdx = dgvMenuSettings.Rows.Add();
				DataGridViewRow row = dgvMenuSettings.Rows[rowIdx];

				row.Cells["colMenuId"].Value = menuId;
				row.Cells["colMenuName"].Value = friendlyName;
				row.Cells["colUseScore"].Value = cfg.UseScore;
				row.Cells["colEnable"].Value = cfg.Enable;
				row.Cells["colAllowRefresh"].Value = cfg.AllowRefresh;
				row.Cells["colAllowEdit"].Value = cfg.AllowEdit;
			}
		}



		#endregion


	}

}
