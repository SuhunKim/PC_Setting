using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class BasicControl : UserControlBase//  UserControl, IMenuPage
	{
		#region class member
		public override string MenuId => "LocalAccount";
		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainControl;

		// 원형 그래프 애니메이션 및 드로잉을 위한 백업 변수
		private int m_percentage = 0;
		private int m_totalItems = 0;
		private int m_secureItems = 0;

		// DataGridView에 바인딩할 데이터 테이블
		private DataTable m_dtSecurityStatus;
		#endregion

		#region class properties
		public override string PageTitle => "종합 점검 > 메인 대시보드";
		/// <summary>
		/// 
		/// </summary>
		public MainForm MainForm
		{
			get
			{
				return m_mainControl;
			}
			set
			{
				m_mainControl = value;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public InfoManager InfoManager
		{
			get
			{
				return MainForm.InfoManager;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public PasswordPolicyManager SystemAccessManager
		{
			get
			{
				return MainForm.PasswordPolicyManager;
			}

		}
		public EventAuditManager EventAuditManager
		{
			get
			{
				return MainForm.EventAuditManager;
			}
		}
		public PrivilegeRightsManager PrivilegeRightsManager
		{
			get
			{
				return MainForm.PrivilegeRightsManager;
			}
		}
		public LocalAccountManager LocalAccountManager
		{
			get
			{
				return MainForm.LocalAccountManager;
			}
		}
		public EventLogPolicyManager EventLogPolicyManager
		{
			get
			{
				return MainForm.EventLogPolicyManager;
			}
		}
		public NetworkSecurityManager NetworkSecurityManager
		{
			get
			{
				return MainForm.NetworkSecurityManager;
			}
		}
		public NetbiosPolicyManager NetbiosPolicyManager
		{
			get
			{
				return MainForm.NetbiosPolicyManager;
			}
		}

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public BasicControl()
		{
			// 디자이너가 만들어둔 UI를 싹 불러옵니다.
			InitializeComponent();
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

			// 데이터 테이블 연결
			m_dtSecurityStatus = new DataTable();
			m_dtSecurityStatus.Columns.Add("Status", typeof(string));
			m_dtSecurityStatus.Columns.Add("Category", typeof(string));
			m_dtSecurityStatus.Columns.Add("PolicyName", typeof(string));
			dgvSecurityDetails.DataSource = m_dtSecurityStatus;
		}

		public bool Initialize()
		{
			try
			{


				//InfoManager.InfoDataChanged += OnInfoChangeEvent;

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
		/// 진행률 새로고침
		/// </summary>
		private void ExcuteRefresh()
		{
			UpdateSecurityProgress();
		}

		private void AddRow(bool isSecure, string category, string name)
		{
			m_totalItems++;
			if (isSecure) m_secureItems++;
			m_dtSecurityStatus.Rows.Add(isSecure ? "PASS" : "FAIL", category, name);
		}

		private void UpdateSecurityProgress()
		{
			m_totalItems = 0;
			m_secureItems = 0;
			if (m_dtSecurityStatus != null) m_dtSecurityStatus.Clear();

			// (기존의 각 Manager try-catch 수집 코드 생략. 이전처럼 1~5번 넣으시면 됩니다!)
			try
			{
				if (PrivilegeRightsManager != null)
				{
					var data = PrivilegeRightsManager.GetCurrentRights();
					if (data?.RightsMap != null) foreach (var kvp in data.RightsMap)
							AddRow(kvp.Value.IsSecure, "사용자 권한 할당", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }
			// ... (로컬 계정, 네트워크 보안 등 기존 try-catch 수집 로직 복붙 유지) ...

			try
			{
				int percentage = m_totalItems == 0 ? 0 : (int)Math.Round((double)m_secureItems / m_totalItems * 100);

				// 💡 컴포넌트의 Value와 ProgressColor 프로퍼티만 바꿔주면 스스로 알아서 애니메이션 & 텍스트를 그립니다!
				m_circularChart.Value = percentage;
				m_circularChart.ProgressColor = percentage == 100 ? ColorRGB.C_GREEN : (percentage >= 70 ? Color.FromArgb(210, 153, 34) : ColorRGB.C_RED);

				lblScoreDetail.Text = $"총 {m_totalItems}개 점검 항목 중\n[정상 운영: {m_secureItems}개]   [보안 취약: {m_totalItems - m_secureItems}개]";
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[UI Update Error] {ex.Message}"); }
		}
		public override void RefreshData()
		{
			ExcuteRefresh();
		}

		#endregion

		#region class public
		public void OnMenuSelected()
		{
			ExcuteRefresh();
		}

		#endregion

		#region class event

		private void OnRefreshClick(object sender, EventArgs e)
		{
			ExcuteRefresh();
		}

		private void OnDGVCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dgvSecurityDetails.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
			{
				string status = e.Value.ToString();
				if (status == "안전")
				{
					e.CellStyle.ForeColor = Color.Green;
					e.CellStyle.Font = new Font(dgvSecurityDetails.Font, FontStyle.Bold);
				}
				else if (status == "취약")
				{
					e.CellStyle.ForeColor = Color.Red;
					e.CellStyle.Font = new Font(dgvSecurityDetails.Font, FontStyle.Bold);
				}
			}
		}

		#endregion
	}
}
