using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class LocalAccountControl : UserControlBase
	{
		#region class constant	
		public const string DEF_COL_NAME = "항목";
		public const string DEF_COL_CURRENT = "현재 설정";
		public const string DEF_COL_STANDARD = "권장 기준";
		public const string DEF_COL_STATUS = "상태";

		#endregion

		#region class member
		private MainForm m_mainControl;
		public override string MenuId => "UserAccount";
		public override string PageTitle => "계정 정책 > 로컬 계정 보안";

		private DataGridView m_dgvAccounts;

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
			BuildGridLayout();
		}

		private void BuildGridLayout()
		{
			m_dgvAccounts = CreateStyledGrid();

			m_dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColName", HeaderText = "항목", Width = 150 });
			m_dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColCurrent", HeaderText = "현재 설정", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 });
			m_dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStandard", HeaderText = "권장 기준", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 50 });
			m_dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStatus", HeaderText = "상태", Width = 70 });

			m_dgvAccounts.Columns["ColName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			m_dgvAccounts.Columns["ColStatus"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			pnlGridContainer.Controls.Add(m_dgvAccounts);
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

		#endregion

		#region class private

		/// <summary>
		/// 
		/// </summary>
		public override void RefreshData()
		{
			try
			{
				if (LocalAccountManager == null)
					return;
				var data = LocalAccountManager.GetCurrentStatus();
				if (data == null) return;

				m_dgvAccounts.Rows.Clear();

				foreach (var entry in data.PolicyMap)
				{
					int rowIndex = m_dgvAccounts.Rows.Add();
					var row = m_dgvAccounts.Rows[rowIndex];

					row.Cells[0].Value = entry.Value.DisplayName;
					row.Cells[1].Value = entry.Value.CurrentValue;
					row.Cells[2].Value = entry.Value.StandardValue;
					row.Cells[3].Value = entry.Value.IsSecure ? "PASS" : "FAIL";
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"데이터 갱신 중 오류: {ex.Message}");
			}
		}

		private void ApplyStatusStyle(DataGridViewRow row, bool isSecure)
		{
			row.Cells[3].Value = isSecure ? "PASS" : "FAIL";
			row.Cells[3].Style.ForeColor = isSecure ? ColorRGB.Status_Success : ColorRGB.Status_Danger;
			row.DefaultCellStyle.BackColor = isSecure ? ColorRGB.Bg_Base : Color.FromArgb(30, ColorRGB.Status_Danger.R, ColorRGB.Status_Danger.G, ColorRGB.Status_Danger.B);
		}

		private void OnEditOpenClick(object sender, EventArgs e)
		{
			// Guest 계정 등 수정을 위한 로컬 사용자 관리 도구 호출
			try
			{
				Process.Start("mmc.exe", "lusrmgr.msc");
			}
			catch (Exception ex)
			{
				MessageBox.Show($"로컬 사용자 및 그룹 관리자를 열 수 없습니다: {ex.Message}");
			}
		}
		#endregion

		#region class event
		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}
		public override void OnPageSelected()
		{
			RefreshData();
		}
		#endregion

	}
}
