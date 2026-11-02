using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class PrivilegeRightsControl : UserControlBase
	{
		#region class constant
		public const int DEF_COLUMN_NUM_NAME = 0;
		public const int DEF_COLUMN_NUM_CURRENT = 1;
		public const int DEF_COLUMN_NUM_STANDARD = 2;
		public const int DEF_COLUMN_NUM_STATUS = 3;
		public const string DEF_COL_NAME = "Name";
		public const string DEF_COL_CURRENT = "Current";
		public const string DEF_COL_STANDARD = "Standard";
		public const string DEF_COL_STATUS = "Status";

		#endregion

		#region class member
		private MainForm m_mainControl;

		public override string MenuId => "PrivilegeRight";
		public override string PageTitle => "로컬 정책 > 사용자 권한 할당";

		private DataGridView dgvRights;
		#endregion

		#region class properties
		public MainForm MainForm
		{
			get { return m_mainControl; }
			set { m_mainControl = value; }
		}

		public PrivilegeRightsManager PrivilegeRightsManager
		{
			get { return MainForm.PrivilegeRightsManager; }
		}
		#endregion

		#region class initialize
		public bool Initialize()
		{
			try
			{
				bool bsuccess = true;

				//bsuccess &= Initialize_DataGridView();
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		public PrivilegeRightsControl()
		{
			InitializeComponent();
			BuildGridLayout();
		}

		//private void BuildGridLayout()
		//{
		//	dgvRights = CreateStyledGrid();

		//	dgvRights.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColName", HeaderText = "Name", Width = 150 });
		//	dgvRights.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColCurrent", HeaderText = "Current", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 });
		//	dgvRights.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStandard", HeaderText = "Standard", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 40 });
		//	dgvRights.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStatus", HeaderText = "Status", Width = 70 });

		//	dgvRights.Columns["ColName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
		//	dgvRights.Columns["ColStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

		//	pnlGridContainer.Controls.Add(dgvRights);
		//}
		private void BuildGridLayout()
		{
			// 1. 부모(UserControlBase)의 공통 다크 테마 그리드 뼈대 생성
			dgvRights = CreateStyledGrid();

			// 2. PrivilegeRightsControl 전용 디테일 설정 (대리님 원본 로직 복구)
			dgvRights.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			dgvRights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // 수동 제어 우선
			dgvRights.AllowUserToResizeRows = false;

			// 컬럼 0: Name
			var colName = new DataGridViewTextBoxColumn { Name = "ColName", HeaderText = "Name", Width = 150 };
			colName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgvRights.Columns.Add(colName);

			// 컬럼 1: Current (비율 50%)
			var colCurrent = new DataGridViewTextBoxColumn { Name = "ColCurrent", HeaderText = "Current", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 };
			colCurrent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgvRights.Columns.Add(colCurrent);

			// 컬럼 2: Standard (비율 40%)
			var colStandard = new DataGridViewTextBoxColumn { Name = "ColStandard", HeaderText = "Standard", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 40 };
			colStandard.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dgvRights.Columns.Add(colStandard);

			// 컬럼 3: Status
			var colStatus = new DataGridViewTextBoxColumn { Name = "ColStatus", HeaderText = "Status", Width = 70 };
			colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dgvRights.Columns.Add(colStatus);

			// 컨테이너 패널에 부착
			pnlGridContainer.Controls.Add(dgvRights);
		}
		#endregion

		#region class public & private
		public override void RefreshData()
		{
			try
			{
				if (PrivilegeRightsManager == null) return;

				// 관리자 권한이 없으면 secedit 내보내기가 실패해 목록이 비므로, 안내만 하고 표를 비운다
				ShowAdminRequiredBanner(!AdminHelper.IsAdministrator);
				if (!AdminHelper.IsAdministrator)
				{
					dgvRights.Rows.Clear();
					return;
				}

				var privilegeData = PrivilegeRightsManager.GetCurrentRights();
				if (privilegeData == null) return;

				dgvRights.Rows.Clear();

				foreach (ePrivilegeRight type in Enum.GetValues(typeof(ePrivilegeRight)))
				{
					if (!privilegeData.RightsMap.ContainsKey(type)) continue;

					var item = privilegeData.RightsMap[type];

					int rowIndex = dgvRights.Rows.Add();
					DataGridViewRow row = dgvRights.Rows[rowIndex];

					row.Cells[DEF_COLUMN_NUM_NAME].Value = $"{item.DisplayName}\n({type})";
					row.Cells[DEF_COLUMN_NUM_CURRENT].Value = item.AssignedUsers;
					row.Cells[DEF_COLUMN_NUM_STANDARD].Value = PrivilegeRightsManager.GetStandardDescription(type);
					row.Cells[DEF_COLUMN_NUM_STATUS].Value = item.IsSecure ? "PASS" : "FAIL";
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"데이터 조회 중 오류: {ex.Message}");
			}
		}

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
			var result = MessageBox.Show("설정을 변경하기 위해 로컬 보안 정책 창을 여시겠습니까?\n\n" +
										 "[보안 설정] -> [로컬 정책] -> [사용자 권한 할당] 메뉴에서 수정하세요.\n" +
										 "수정 후 다시 [Refresh] 버튼을 눌러주세요.",
										 "설정 변경 안내", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

			if (result == DialogResult.Yes)
			{
				try
				{
					Process.Start("mmc.exe", "secpol.msc");
				}
				catch (Exception ex)
				{
					MessageBox.Show($"편집기를 열 수 없습니다: {ex.Message}");
				}
			}
		}

		#endregion


	}
}