using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class LocalAccountControl : UserControl, IMenuPage
	{
		#region class constant	
		public const string DEF_COL_NAME = "항목";
		public const string DEF_COL_CURRENT = "현재 설정";
		public const string DEF_COL_STANDARD = "권장 기준";
		public const string DEF_COL_STATUS = "상태";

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

		public LocalAccountManager LocalAccountManager
		{
			get { return MainForm.LocalAccountManager; }
		}
		#endregion

		#region class initialize
		public LocalAccountControl()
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

		/// <summary>
		/// 
		/// </summary>
		private bool Initialize_DataGridView()
		{
			try
			{

				// Initialize() 또는 그리드 설정 부분에 추가
				m_dgvAccounts.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				m_dgvAccounts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
				m_dgvAccounts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				m_dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; // 수동 제어 우선
				m_dgvAccounts.RowHeadersVisible = false;      // 왼쪽 끝의 화살표 열 제거
				m_dgvAccounts.AllowUserToAddRows = false;     // 맨 아래 빈 줄 제거
				m_dgvAccounts.AllowUserToResizeRows = false;  // 행 높이 수동 조절 막기

				//그리드 기본 디자인 설정

				m_dgvAccounts.AllowUserToAddRows = false;

				// 1. 특정 컬럼이 남는 공간을 비율로 채우게 설정
				m_dgvAccounts.Columns[0].HeaderText = DEF_COL_NAME; // "항목";
				m_dgvAccounts.Columns[0].Width = 150;                                                               //dgvRights.Columns["ColName"].Width = 150;
				m_dgvAccounts.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 항목명은 왼쪽 정렬

				m_dgvAccounts.Columns[1].HeaderText = DEF_COL_CURRENT;
				m_dgvAccounts.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;                     //dgvRights.Columns["ColCurrent"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				m_dgvAccounts.Columns[1].FillWeight = 50; // 비율 50%																						 //dgvRights.Columns["ColCurrent"].FillWeight = 50; // 비율 50%
				m_dgvAccounts.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 계정 이름은 왼쪽 정렬

				m_dgvAccounts.Columns[2].HeaderText = DEF_COL_STANDARD;
				m_dgvAccounts.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;                    //dgvRights.Columns["ColStandard"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				m_dgvAccounts.Columns[2].FillWeight = 40; // 비율 40%																						 //dgvRights.Columns["ColStandard"].FillWeight = 40; // 비율 40%
				m_dgvAccounts.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; // 권장 기준 설명도 왼쪽 정렬

				m_dgvAccounts.Columns[3].HeaderText = DEF_COL_STATUS;
				m_dgvAccounts.Columns[3].Width = 70;                                                              //dgvRights.Columns["ColStatus"].Width = 70;
				m_dgvAccounts.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // 상태는 중앙 정렬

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
		/// 
		/// </summary>
		private void RefreshData()
		{
			var data = LocalAccountManager.GetCurrentStatus();

			if (data is null)
			{
				return;
			}
			else
			{

				UpdateGrid(data);
			}


		}
		private void UpdateGrid(clLocalAccount data)
		{
			m_dgvAccounts.Rows.Clear();
			foreach (var entry in data.PolicyMap)
			{
				int rowIndex = m_dgvAccounts.Rows.Add();
				var row = m_dgvAccounts.Rows[rowIndex];

				row.Cells[0].Value = entry.Value.DisplayName;
				row.Cells[1].Value = entry.Value.CurrentValue;
				row.Cells[2].Value = entry.Value.StandardValue;

				ApplyStatusStyle(row, entry.Value.IsSecure);
			}
		}

		private void ApplyStatusStyle(DataGridViewRow row, bool isSecure)
		{
			row.Cells[3].Value = isSecure ? "PASS" : "FAIL";
			row.Cells[3].Style.ForeColor = isSecure ? Color.Green : Color.Red;
			row.DefaultCellStyle.BackColor = isSecure ? Color.White : Color.MistyRose;
		}

		private void OnEditOpenClick(object sender, EventArgs e)
		{
			// Guest 계정 등 수정을 위한 로컬 사용자 관리 도구 호출
			Process.Start("mmc.exe", "lusrmgr.msc");
		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshData();
		}
		#endregion

		#region class event

		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}
		#endregion
	}
}
