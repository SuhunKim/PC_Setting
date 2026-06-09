using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class PrivilegeRightsControl : UserControl, IMenuPage
	{
		#region class constant
		/// <summary>
		/// Column Header 
		/// </summary>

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
		public PrivilegeRightsControl()
		{
			InitializeComponent();
		}

		public bool Initialize()
		{
			try
			{
				bool bsuccess = true;

				bsuccess &= Initialize_DataGridView();
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private bool Initialize_DataGridView()
		{
			try
			{

				// Initialize() 또는 그리드 설정 부분에 추가
				dgvRights.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				dgvRights.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
				dgvRights.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dgvRights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // 수동 제어 우선
				dgvRights.RowHeadersVisible = false;      // 왼쪽 끝의 화살표 열 제거
				dgvRights.AllowUserToAddRows = false;     // 맨 아래 빈 줄 제거
				dgvRights.AllowUserToResizeRows = false;  // 행 높이 수동 조절 막기

				//그리드 기본 디자인 설정

				dgvRights.AllowUserToAddRows = false;

				// 1. 특정 컬럼이 남는 공간을 비율로 채우게 설정
				dgvRights.Columns[0].HeaderText = DEF_COL_NAME; // "항목";
				dgvRights.Columns[0].Width = 150;                                                               //dgvRights.Columns["ColName"].Width = 150;
				dgvRights.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 항목명은 왼쪽 정렬

				dgvRights.Columns[1].HeaderText = DEF_COL_CURRENT;
				dgvRights.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;                     //dgvRights.Columns["ColCurrent"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgvRights.Columns[1].FillWeight = 50; // 비율 50%																						 //dgvRights.Columns["ColCurrent"].FillWeight = 50; // 비율 50%
				dgvRights.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 계정 이름은 왼쪽 정렬

				dgvRights.Columns[2].HeaderText = DEF_COL_STANDARD;
				dgvRights.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;                    //dgvRights.Columns["ColStandard"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dgvRights.Columns[2].FillWeight = 40; // 비율 40%																						 //dgvRights.Columns["ColStandard"].FillWeight = 40; // 비율 40%
				dgvRights.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 권장 기준 설명도 왼쪽 정렬

				dgvRights.Columns[3].HeaderText = DEF_COL_STATUS;
				dgvRights.Columns[3].Width = 70;                                                              //dgvRights.Columns["ColStatus"].Width = 70;
				dgvRights.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // 상태는 중앙 정렬

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		#endregion

		#region class  private
		/// <summary>
		/// 
		/// </summary>
		private void RefreshData()
		{
			try
			{
				// Manager에서 데이터 가져오기
				var privilegeData = PrivilegeRightsManager.GetCurrentRights();

				// UI(DataGridView) 업데이트 로직
				UpdateGrid(privilegeData);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"데이터 갱신 중 오류: {ex.Message}");
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void UpdateGrid(clPrivilegeRights data)
		{
			dgvRights.Rows.Clear();
			foreach (ePrivilegeRight type in Enum.GetValues(typeof(ePrivilegeRight)))
			{
				if (!data.RightsMap.ContainsKey(type)) continue;

				var item = data.RightsMap[type];
				int rowIndex = dgvRights.Rows.Add();
				DataGridViewRow row = dgvRights.Rows[rowIndex];

				row.Cells["ColName"].Value = $"{item.DisplayName}\n({type})";
				row.Cells["ColCurrent"].Value = item.AssignedUsers;
				row.Cells["ColStandard"].Value = PrivilegeRightsManager.GetStandardDescription(type);

				// 상태 코드에 따른 스타일 적용
				ApplyStatusStyle(row, item.IsSecure);
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void ApplyStatusStyle(DataGridViewRow row, bool isSecure)
		{
			if (isSecure)
			{
				row.Cells[DEF_COLUMN_NUM_STATUS].Value = "PASS";
				row.Cells[DEF_COLUMN_NUM_STATUS].Style.ForeColor = Color.Green;
				row.DefaultCellStyle.BackColor = Color.White; // 정상은 하얀색
			}
			else
			{
				row.Cells[DEF_COLUMN_NUM_STATUS].Value = "FAIL";
				row.Cells[DEF_COLUMN_NUM_STATUS].Style.ForeColor = Color.Red;
				row.DefaultCellStyle.BackColor = Color.MistyRose; // 미흡은 연한 분홍색
			}
		}
		#endregion

		#region class public
		public void OnMenuSelected()
		{
			RefreshData();
		}

		#endregion

		#region class event
		private void OnRefreshClick(object sender, EventArgs e)
		{
			try
			{
				// 버튼 비활성화 (로딩 중 클릭 방지)
				if (sender is Button btn) btn.Enabled = false;

				// 1. Manager에서 데이터 긁어오기 (SID 검증 및 이름 변환 완료된 상태)
				var privilegeData = PrivilegeRightsManager.GetCurrentRights();

				// 2. DataGridView 갱신 시작
				dgvRights.Rows.Clear();

				foreach (ePrivilegeRight type in Enum.GetValues(typeof(ePrivilegeRight)))
				{
					if (!privilegeData.RightsMap.ContainsKey(type)) continue;

					var item = privilegeData.RightsMap[type];

					int rowIndex = dgvRights.Rows.Add();
					DataGridViewRow row = dgvRights.Rows[rowIndex];

					// [항목] (한글 이름 + 코드명)
					row.Cells[0].Value = string.Format("{0}\n", item.DisplayName);    //string.Format("{0}\n({1})", item.DisplayName, type);

					// [현재 설정] (번역된 계정 이름들)
					row.Cells[1].Value = item.AssignedUsers;

					// [권장 기준]
					row.Cells[2].Value = PrivilegeRightsManager.GetStandardDescription(type);

					// [상태]
					if (item.IsSecure)
					{
						row.Cells[3].Value = "PASS";
						row.Cells[3].Style.ForeColor = Color.Green;
						row.DefaultCellStyle.BackColor = Color.White;
					}
					else
					{
						row.Cells[3].Value = "FAIL";
						row.Cells[3].Style.ForeColor = Color.Red;
						row.DefaultCellStyle.BackColor = Color.MistyRose; // 직관적인 미흡 표시
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(string.Format("데이터 조회 중 오류: {0}", ex.Message));
			}
			finally
			{
				// 버튼 활성화 복구
				if (sender is Button btn) btn.Enabled = true;
			}
		}
		private void OnEditOpenClick(object sender, EventArgs e)
		{
			// 더블클릭 시 관리자에게 안내 후 보안 정책 창 열기
			var result = MessageBox.Show("설정을 변경하기 위해 로컬 보안 정책 창을 여시겠습니까?\n\n" +
																	 "[보안 설정] -> [로컬 정책] -> [사용자 권한 할당] 메뉴에서 수정하세요.\n" +
																	 "수정 후 다시 [ExcuteRefresh] 버튼을 눌러주세요.",
																	 "설정 변경 안내", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

			if (result == DialogResult.Yes)
			{
				try
				{
					// 로컬 보안 정책 관리 콘솔(msc) 실행	
					//Process.Start(new ProcessStartInfo("secpol.msc"));																	//방법 1 X 

					//Process.Start(new ProcessStartInfo("secpol.msc") { UseShellExecute = true });					// 방법 2 X

					//var psi = new ProcessStartInfo																											// 방법 3 X
					//{
					//	FileName = "secpol.msc",
					//	UseShellExecute = true, // 반드시 true여야 .msc 실행 가능
					//	Verb = "runas" // 관리자 권한으로 실행 시도
					//};
					//Process.Start(psi);


					Process.Start("mmc.exe", "secpol.msc");     //4 OK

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