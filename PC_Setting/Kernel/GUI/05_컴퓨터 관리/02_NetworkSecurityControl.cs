using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class NetworkSecurityControl : UserControl, IMenuPage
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
		public NetworkSecurityManager Manager 
		{
			get 
			{ 
				return MainForm.NetworkSecurityManager; 
			} 
		}
		#endregion

		#region class initialize
		public NetworkSecurityControl()
		{
			InitializeComponent();
		}

		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

				bSuccess &= Initialize_DataGridView();	

				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}
		private bool Initialize_DataGridView()
		{
			try
			{
				m_dgvNetwork.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				m_dgvNetwork.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
				m_dgvNetwork.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				m_dgvNetwork.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
				m_dgvNetwork.RowHeadersVisible = false;
				m_dgvNetwork.AllowUserToAddRows = false;
				m_dgvNetwork.AllowUserToResizeRows = false;

				m_dgvNetwork.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColName", HeaderText = "항목", Width = 150 });
				m_dgvNetwork.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColCurrent", HeaderText = "현재 설정", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 });
				m_dgvNetwork.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStandard", HeaderText = "권장 기준", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 });
				m_dgvNetwork.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStatus", HeaderText = "상태", Width = 70 });

				m_dgvNetwork.Columns["ColName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				m_dgvNetwork.Columns["ColCurrent"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				m_dgvNetwork.Columns["ColStandard"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				m_dgvNetwork.Columns["ColStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

				return true;
			}
			catch { return false; }
		}

		#endregion

		#region class private
		private void OnRefreshClick(object sender, EventArgs e) { RefreshData(); }

		private void RefreshData()
		{
			try
			{
				var data = Manager.GetCurrentStatus();
				UpdateGrid(data);
			}
			catch (Exception ex) { MessageBox.Show($"갱신 오류: {ex.Message}"); }
		}

		private void UpdateGrid(clNetworkSecurity data)
		{
			m_dgvNetwork.Rows.Clear();
			foreach (eNetworkPolicy type in Enum.GetValues(typeof(eNetworkPolicy)))
			{
				if (!data.PolicyMap.ContainsKey(type)) continue;

				var item = data.PolicyMap[type];
				int rowIndex = m_dgvNetwork.Rows.Add();
				var row = m_dgvNetwork.Rows[rowIndex];

				row.Cells["ColName"].Value = $"{item.DisplayName}\n({type})";
				row.Cells["ColCurrent"].Value = item.CurrentValue;
				row.Cells["ColStandard"].Value = item.StandardValue;

				ApplyStatusStyle(row, item.IsSecure);
			}
		}

		private void ApplyStatusStyle(DataGridViewRow row, bool isSecure)
		{
			if (isSecure)
			{
				row.Cells["ColStatus"].Value = "PASS";
				row.Cells["ColStatus"].Style.ForeColor = Color.Green;
				row.DefaultCellStyle.BackColor = Color.White;
			}
			else
			{
				row.Cells["ColStatus"].Value = "FAIL";
				row.Cells["ColStatus"].Style.ForeColor = Color.Red;
				row.DefaultCellStyle.BackColor = Color.MistyRose;
			}
		}

		#endregion

		#region class public

		#endregion

		#region event method
		public void OnMenuSelected()
		{ 
			RefreshData(); 
		}
		private void OnEditOpenClick(object sender, EventArgs e)
		{
			string guide = "관련 설정 도구를 엽니다.\n\n" +
										 //"1. 공유 폴더 관리 (fsmgmt.msc)\n" +
										 //"2. 네트워크 어댑터 관리 (ncpa.cpl)\n" +
										 //"3. 레지스트리 편집기 (regedit)\n\n" +
										 "레지스트리 편집기 (regedit)\n\n" +
										 "를 실행하시겠습니까?";

			if (MessageBox.Show(guide, "보안 설정 변경", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				try
				{
					//Process.Start("fsmgmt.msc");
					//Process.Start("ncpa.cpl");
					Process.Start("regedit");
				}
				catch { }
			}
		}
		#endregion
	}
}
