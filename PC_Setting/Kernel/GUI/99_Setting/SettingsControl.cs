using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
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
						{ "Dashboard",      "메인 대시보드" },
						{ "Information",    "PC 정보" },
						{ "PasswordPolicy", "암호 정책 설정" },
						{ "UserAccount",    "로컬 계정" },
						{ "EventAudit",     "보안 정책" },
						{ "PrivilegeRight", "사용자 권한 할당 감사" },
						{ "EventLog",       "이벤트 로그 정책" },
						{ "EventLogPolicy", "이벤트 로그" },
						{ "NetworkSecurity","네트워크 보안 감사" },
						{ "NetBIOS",        "NetBIOS 설정 제어" },
						{ "Setting",        "환경 설정" },

            // --- 암호 정책 서브메뉴 매핑 ---
            { "MinLen",         "최소 암호 길이" },
						{ "Complexity",     "암호 복잡성" },
						{ "MaxAge",         "최대 암호 사용 기간" },
						{ "MinAge",         "최소 암호 사용 기간" },
						{ "History",        "최근 암호 기억" },

            // --- 감사 정책 서브메뉴 매핑 ---
            { "AuditObjectAccess",    "개체 액세스" },
						{ "AuditAccountManage",   "계정 관리" },
						{ "AuditAccountLogon",    "계정 로그온" },
						{ "AuditPrivilegeUse",    "권한 사용" },
						{ "AuditDSAccess",        "DS 액세스" },
						{ "AuditLogonEvents",     "로그온/로그오프" },
						{ "AuditSystemEvents",    "시스템" },
						{ "AuditPolicyChange",    "정책 변경" },
						{ "AuditProcessTracking", "세부 추적" }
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

			//Panel header = CreatePageHeader(
			//		"환경 설정 및 기능 통제", "SYSTEM INTEGRATION CONFIGURATION",
			//		showRefresh: true, showApply: true,
			//		onRefresh: (s, e) => RefreshData(),
			//		onApply: (s, e) => SaveSettingsToXml()
			//);

			//this.Controls.Add(header);
			//pnlGridContainer.Location = new Point(0, 60);
			//pnlGridContainer.Size = new Size(this.Width, this.Height - 60);
			//header.SendToBack();
			//pnlGridContainer.BringToFront();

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

				// 캡처 저장 경로: 사용 가능한 폴더인지 확인(없으면 생성)한 뒤 반영
				string captureDir = txtCapturePath.Text.Trim();
				if (captureDir.Length > 0)
				{
					try { Directory.CreateDirectory(ActiveMenuManager.ResolveDirectory(captureDir)); }
					catch (Exception ex)
					{
						MessageBox.Show($"캡처 저장 경로를 사용할 수 없습니다.\n{ex.Message}", "저장 경로 오류",
							MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
				}
				manager.CaptureDir = captureDir;

				foreach (DataGridViewRow row in dgvMenuSettings.Rows)
				{
					string tagStr = row.Tag as string;
					if (string.IsNullOrEmpty(tagStr)) continue;

					string[] parts = tagStr.Split('|');

					// 1. 메인 메뉴 저장 로직
					if (parts[0] == "Menu")
					{
						string menuId = parts[1];

						bool score = Convert.ToBoolean(row.Cells["colUseScore"].Value);
						bool enable = Convert.ToBoolean(row.Cells["colEnable"].Value);
						bool refresh = Convert.ToBoolean(row.Cells["colAllowRefresh"].Value);
						bool edit = Convert.ToBoolean(row.Cells["colAllowEdit"].Value);

						if (manager.Menus.ContainsKey(menuId))
						{
							manager.Menus[menuId].UseScore = score;
							manager.Menus[menuId].Enable = enable;
							manager.Menus[menuId].AllowRefresh = refresh; // 대리님 오타 수정됨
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
					// 2. 하위 옵션(Option) 저장 로직
					else if (parts[0] == "Option")
					{
						string parentId = parts[1];
						string optKey = parts[2];

						bool optEnable = Convert.ToBoolean(row.Cells["colEnable"].Value);

						if (manager.Menus.ContainsKey(parentId) && manager.Menus[parentId].Options.ContainsKey(optKey))
						{
							manager.Menus[parentId].Options[optKey] = optEnable;
						}
					}
				}

				manager.SaveConfig();
				MessageBox.Show("설정이 성공적으로 저장되었습니다.\n변경사항은 메뉴를 이동하거나 재시작할 때 반영됩니다.",
					 "저장 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);

				if (MainForm != null)
				{
					// MainForm.InitializeMenuUI();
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
			txtCapturePath.Text = ActiveMenuManager.Instance.CaptureDir;

			// 인스턴스 전역 조회
			var menuConfigs = ActiveMenuManager.Instance.Menus;

			foreach (var kvp in menuConfigs)
			{
				string menuId = kvp.Key;
				MenuConfig cfg = kvp.Value;

				string friendlyName = m_menuNameMapper.ContainsKey(menuId) ? m_menuNameMapper[menuId] : menuId;

				int rowIdx = dgvMenuSettings.Rows.Add();
				DataGridViewRow row = dgvMenuSettings.Rows[rowIdx];
				row.Tag = $"Menu|{menuId}";
				row.Cells["colMenuId"].Value = menuId;
				row.Cells["colMenuName"].Value = friendlyName;
				row.Cells["colUseScore"].Value = cfg.UseScore;
				row.Cells["colEnable"].Value = cfg.Enable;
				row.Cells["colAllowRefresh"].Value = cfg.AllowRefresh;
				row.Cells["colAllowEdit"].Value = cfg.AllowEdit;

				row.DefaultCellStyle.Font = new Font(dgvMenuSettings.Font, FontStyle.Bold);

				// 2. 하위 옵션(Options) 행 추가
				if (cfg.Options != null && cfg.Options.Count > 0)
				{
					foreach (var opt in cfg.Options)
					{
						string optKey = opt.Key;
						string optName = m_menuNameMapper.ContainsKey(optKey) ? m_menuNameMapper[optKey] : optKey;

						int childRowIdx = dgvMenuSettings.Rows.Add();
						DataGridViewRow childRow = dgvMenuSettings.Rows[childRowIdx];

						// Tag에 부모ID와 자신의 Key 보관
						childRow.Tag = $"Option|{menuId}|{optKey}";

						childRow.Cells["colMenuId"].Value = "    SubMenu"; // 하위 항목은 ID칸을 비움
						childRow.Cells["colMenuName"].Value = "  > " + optName; // 들여쓰기로 계층 표현

						// 하위 옵션은 Value(사용 여부)만 있으므로 Enable 컬럼에 매핑
						childRow.Cells["colEnable"].Value = opt.Value;

						// 나머지 컬럼은 사용하지 않으므로 체크박스 조작 금지 및 회색 처리
						childRow.Cells["colUseScore"].ReadOnly = true;
						childRow.Cells["colAllowRefresh"].ReadOnly = true;
						childRow.Cells["colAllowEdit"].ReadOnly = true;

						Color disabledColor = ColorRGB.C_BG_DISABLED;	// Color.FromArgb(40, 40, 40);
						childRow.Cells["colUseScore"].Style.BackColor = disabledColor;
						childRow.Cells["colAllowRefresh"].Style.BackColor = disabledColor;
						childRow.Cells["colAllowEdit"].Style.BackColor = disabledColor;
					}
				}
			}
		}
		#endregion

		#region class event handlers
		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}

		/// <summary>
		/// 캡처 저장 경로 폴더 선택
		/// </summary>
		private void OnBrowseCapturePath(object sender, EventArgs e)
		{
			using (FolderBrowserDialog dlg = new FolderBrowserDialog())
			{
				dlg.Description = "장치 관리자 캡처 이미지를 저장할 폴더를 선택하세요.";
				string current = txtCapturePath.Text.Trim();
				try { dlg.SelectedPath = ActiveMenuManager.ResolveDirectory(current); } catch { }
				if (dlg.ShowDialog(this) == DialogResult.OK)
					txtCapturePath.Text = dlg.SelectedPath;
			}
		}

		protected override void OnApplyClick(object sender, EventArgs e)
		{
			SaveSettingsToXml();
		}
		#endregion
	}

}
