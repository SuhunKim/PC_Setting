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
	public partial class BasicControl : UserControl, IMenuPage
	{
		#region class member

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
			InitializeComponent();

			// 원형 그래프를 그릴 때 깜빡임을 방지하기 위한 더블 버퍼링 활성화
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

			InitDataGridView();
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
		private void InitDataGridView()
		{
			if (dgvSecurityDetails == null) return;

			m_dtSecurityStatus = new DataTable();
			m_dtSecurityStatus.Columns.Add("Status", typeof(string));     // 안전 / 취약
			m_dtSecurityStatus.Columns.Add("Category", typeof(string));   // 대분류
			m_dtSecurityStatus.Columns.Add("PolicyName", typeof(string)); // 상세 정책명

			dgvSecurityDetails.DataSource = m_dtSecurityStatus;


			dgvSecurityDetails.ReadOnly = true;
			dgvSecurityDetails.AllowUserToAddRows = false;
			dgvSecurityDetails.AllowUserToDeleteRows = false;
			dgvSecurityDetails.AllowUserToResizeRows = false; // 행 높이 조절 막기
			dgvSecurityDetails.AllowUserToResizeColumns = false; // 열 너비 조절 막기
			dgvSecurityDetails.RowHeadersVisible = false;      // 맨 왼쪽 빈 헤더 숨기기
			dgvSecurityDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 행 전체 선택
			dgvSecurityDetails.MultiSelect = false;


			dgvSecurityDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


			dgvSecurityDetails.ScrollBars = ScrollBars.Vertical;

			dgvSecurityDetails.Columns["Status"].HeaderText = "상태";
			dgvSecurityDetails.Columns["Status"].FillWeight = 15; 
			dgvSecurityDetails.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvSecurityDetails.Columns["Category"].HeaderText = "점검 분류";
			dgvSecurityDetails.Columns["Category"].FillWeight = 30; 
			dgvSecurityDetails.Columns["Category"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

			dgvSecurityDetails.Columns["PolicyName"].HeaderText = "보안 점검 항목";
			dgvSecurityDetails.Columns["PolicyName"].FillWeight = 55;
			dgvSecurityDetails.Columns["PolicyName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

			dgvSecurityDetails.EnableHeadersVisualStyles = false;
			dgvSecurityDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dgvSecurityDetails.ColumnHeadersHeight = 30; 

			dgvSecurityDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
			dgvSecurityDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
			dgvSecurityDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
			dgvSecurityDetails.ColumnHeadersDefaultCellStyle.Font = new Font(dgvSecurityDetails.Font, FontStyle.Bold);
			dgvSecurityDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			dgvSecurityDetails.RowTemplate.Height = 28;

			dgvSecurityDetails.CellFormatting += OnDGVCellFormatting;
		}
		#endregion

		#region class private

		private void Refresh()
		{
			UpdateSecurityProgress();

			//InfoManager.Refresh();
			//SystemAccessManager.Refresh();
			//EventAuditManager.Refresh();
			//PrivilegeRightsManager.Refresh();
		}

		private void UpdateSecurityProgress()
		{
			m_totalItems = 0;
			m_secureItems = 0;

			if (m_dtSecurityStatus != null)
				m_dtSecurityStatus.Clear();

			try
			{
				// 1. 사용자 권한 할당 (Privilege Rights)
				var privData = PrivilegeRightsManager.GetCurrentRights();
				foreach (var kvp in privData.RightsMap)
				{
					m_totalItems++;
					bool isSec = kvp.Value.IsSecure;
					if (isSec) m_secureItems++;
					m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "사용자 권한 할당", kvp.Key);
				}

				// 2. 로컬 계정 보안 (Local Account)
				var accountData = LocalAccountManager.GetCurrentStatus();
				foreach (var kvp in accountData.PolicyMap)
				{
					m_totalItems++;
					bool isSec = kvp.Value.IsSecure;
					if (isSec) m_secureItems++;
					m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "로컬 계정 보안", kvp.Key);
				}

				// 3. 이벤트 로그 정책 (Event Log Policy)
				var eventLogData = EventLogPolicyManager.GetCurrentStatus();
				foreach (var kvp in eventLogData.PolicyMap)
				{
					m_totalItems++;
					bool isSec = kvp.Value.IsSecure;
					if (isSec) m_secureItems++;
					m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "이벤트 로그 정책", kvp.Key);
				}

				// 4. 네트워크 보안 (Network Security)
				var netSecData = NetworkSecurityManager.GetCurrentStatus();
				foreach (var kvp in netSecData.PolicyMap)
				{
					m_totalItems++;
					bool isSec = kvp.Value.IsSecure;
					if (isSec) m_secureItems++;
					m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "네트워크 보안", kvp.Key);
				}

				/* ⚠️ 대리님 코드 주석 해제 영역 (필요시 사용)
				var pwdData = SystemAccessManager.GetCurrentStatus();
				foreach (var kvp in pwdData.PolicyMap) {
						m_totalItems++; bool isSec = kvp.Value.IsSecure; if (isSec) m_secureItems++;
						m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "암호 정책", kvp.Key);
				}
				var auditData = EventAuditManager.GetCurrentAuditPolicy();
				foreach (var kvp in auditData.AuditMap) {
						m_totalItems++; bool isSec = kvp.Value.IsSecure; if (isSec) m_secureItems++;
						m_dtSecurityStatus.Rows.Add(isSec ? "안전" : "취약", "감사 정책", kvp.Key);
				}
				*/

				// -------------------------------------------------------------
				// 퍼센트 계산 및 UI 텍스트 반영
				// -------------------------------------------------------------
				m_percentage = m_totalItems == 0 ? 0 : (int)Math.Round((double)m_secureItems / m_totalItems * 100);

				if (lblPercentage != null)
				{
					lblPercentage.Text = $"{m_percentage}%";
					lblPercentage.ForeColor = m_percentage == 100 ? Color.LimeGreen : (m_percentage >= 70 ? Color.Orange : Color.DarkRed);
				}

				if (lblScoreDetail != null)
				{
					int vulnerableItems = m_totalItems - m_secureItems;
					lblScoreDetail.Text = $"전체 {m_totalItems}개 항목 중  [안전: {m_secureItems}개]  [취약: {vulnerableItems}개]";
				}

				// 원형 프로그레스 바를 다시 그리도록 Paint 이벤트 강제 호출
				this.Invalidate();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"진행률 계산 중 오류: {ex.Message}");
			}
		}
		#endregion

		#region class public
		public void OnMenuSelected()
		{
			//Refresh();
		}
		#endregion

		#region class event
		private void OnRefreshClick(object sender, EventArgs e)
		{
			Refresh();
			//RefreshPage();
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
		/// <summary>
		/// 비주얼 퀄리티를 높이기 위해 배경에 두껍고 콤팩트한 원형 프로그레스바를 직접 드로잉합니다.
		/// </summary>
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e); // 부모 클래스의 기본 그리기 작업 수행

			// 💡 크기 및 두께 정의 (대시보드 스타일에 맞춘 황금 비율)
			int diameter = 95;   // 원의 지름 (더 콤팩트하게)
			int thickness = 26;  // 선의 두께 (더 묵직하게)

			// 원형 그래프를 그릴 위치 좌표 (기존 50, 40 위치 유지)
			// 💡 팁: lblPercentage 라벨을 이 원의 정중앙 영역에 얹어두시면 됩니다.
			Rectangle rect = new Rectangle(50, 40, diameter, diameter);

			// 계단 현상을 방지하고 선을 부드럽게 그리기 위한 안티앨리어싱 설정
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

			// 1. 배경 회색 원 (취약하거나 아직 채워지지 않은 기본 베이스 영역)
			using (Pen bgPen = new Pen(Color.FromArgb(240, 240, 243), thickness))
			{
				e.Graphics.DrawEllipse(bgPen, rect);
			}

			// 2. 보안 안전 비율 원형 호 (실제 성공한 항목만큼 채워지는 영역)
			if (m_percentage > 0)
			{
				float sweepAngle = (360f * m_percentage) / 100f;

				// 퍼센트 구간별 직관적인 테마 색상 (상용 보안 프로그램 스타일 고성능 컬러칩)
				Color progressColor = m_percentage == 100 ? Color.FromArgb(40, 167, 69) :   // 완벽 (초록)
														 (m_percentage >= 70 ? Color.FromArgb(253, 126, 20) :  // 주의 (주황)
																									 Color.FromArgb(220, 53, 69));   // 위험 (빨강)

				using (Pen progressPen = new Pen(progressColor, thickness))
				{
					// 양 끝을 부드럽고 둥글게 깎아서 모던한 느낌 연출
					progressPen.StartCap = LineCap.Round;
					progressPen.EndCap = LineCap.Round;

					// 12시 방향(-90도) 정점에서부터 계산된 각도만큼 드로잉
					e.Graphics.DrawArc(progressPen, rect, -90, sweepAngle);
				}
			}
		}
		#endregion
	}
}
