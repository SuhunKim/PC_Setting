using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class BasicControl : UserControlBase//  UserControl, IMenuPage
	{
		#region class member
		public override string MenuId => "Dashboard";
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

		/// <summary>대시보드는 자기 헤더(제목·부제)를 이미 갖고 있으므로 공통 헤더를 새로 만들지 않고 버튼 위치만 맞춘다.</summary>
		protected override Panel ExistingPageHeader { get { return pnlHeader; } }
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
		public PasswordPolicyManager PasswordPolicyManager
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
		protected override void Initialize_Color()
		{
			base.Initialize_Color(); // 부모의 기본 배경색 적용

			m_circularChart.ProgressColor = ColorRGB.C_PROGRESS_GOOD;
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

		/// <summary>
		/// 환경설정에서 해당 메뉴가 비활성(Enable=false)이거나 점수 미반영(UseScore=false)으로
		/// 지정된 경우 대시보드 집계 대상에서 통째로 제외한다.
		/// </summary>
		private bool IsMenuCountedOnDashboard(string menuId)
		{
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(menuId);
			return cfg.Enable && cfg.UseScore;
		}

		/// <summary>관리자 권한이 없어 조회하지 못해 집계에서 제외한 메뉴 이름</summary>
		private readonly List<string> m_adminSkipped = new List<string>();

		/// <summary>
		/// 집계 대상 메뉴이면서 조회 가능한지 확인한다. secedit/감사 정책 조회가 필요한 메뉴는
		/// 관리자 권한이 없으면 0/FAIL로 오판정되므로 집계에서 제외하고 안내 문구에 남긴다.
		/// </summary>
		private bool CanQueryOnDashboard(string menuId, string displayName)
		{
			if (!IsMenuCountedOnDashboard(menuId)) return false;
			if (AdminHelper.IsAdministrator) return true;

			m_adminSkipped.Add(displayName);
			return false;
		}

		private void UpdateSecurityProgress()
		{
			m_totalItems = 0;
			m_secureItems = 0;
			m_adminSkipped.Clear();
			ShowAdminRequiredBanner(!AdminHelper.IsAdministrator);
			if (m_dtSecurityStatus != null) m_dtSecurityStatus.Clear();

			// 1. 암호 정책
			try
			{
				if (PasswordPolicyManager != null && CanQueryOnDashboard("PasswordPolicy", "암호 정책"))
				{
					clPasswordPolicy data = PasswordPolicyManager.GetPasswordPolicy();  //GetCurrentStatus();
					if (!(data is null))	//.PasswordComplexityEnabled != null ||data.MinPasswordLength >=0 )
					{
						// 암호 정책 화면과 동일하게 Config.xml 옵션이 켜진 항목만 점수에 반영한다
						MenuConfig pwdCfg = ActiveMenuManager.Instance.GetConfig("PasswordPolicy");

						if (pwdCfg.IsOptionOn("Complexity", true))
							AddRow(data.PasswordComplexityEnabled, "암호 정책", "암호는 복잡성을 만족해야 함");
						if (pwdCfg.IsOptionOn("MinLen", true))
							AddRow(data.IsMinLengthSecure, "암호 정책", "최소 암호 길이");
						if (pwdCfg.IsOptionOn("MaxAge", false))
							AddRow(data.IsMaxAgeSecure, "암호 정책", "최대 암호 사용 기간");
						if (pwdCfg.IsOptionOn("MinAge", false))
							AddRow(data.IsMinAgeSecure, "암호 정책", "최소 암호 사용 기간");
						if (pwdCfg.IsOptionOn("History", false))
							AddRow(data.IsHistorySecure, "암호 정책", "최근 암호 기억");



					}
				}
			}
			catch { }

			// 2. 로컬 계정 보안
			try
			{
				if (LocalAccountManager != null && IsMenuCountedOnDashboard("UserAccount"))
				{
					var data = LocalAccountManager.GetCurrentStatus();
					if (data?.PolicyMap != null) foreach (var kvp in data.PolicyMap)
							AddRow(kvp.Value.IsSecure, "로컬 계정 보안", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }

			// 3. 감사 정책
			try
			{
				if (EventAuditManager != null && CanQueryOnDashboard("EventAudit", "감사 정책"))
				{
					var data = EventAuditManager.GetAuditPolicy();  //GetCurrentAuditPolicy();
					if (!(data is null))
					{
						AddRow(data.AuditItems[eEventAudit.AuditAccountManage]==3, "감사 정책", "계정 관리");
						AddRow(data.AuditItems[eEventAudit.AuditAccountLogon]==3, "감사 정책", "계정 로그온");
						AddRow(data.AuditItems[eEventAudit.AuditLogonEvents]==3, "감사 정책", "로그온");
						AddRow(data.AuditItems[eEventAudit.AuditPolicyChange]==2, "감사 정책", "정책 변경");
						AddRow(data.AuditItems[eEventAudit.AuditSystemEvents]==2, "감사 정책", "시스템 이벤트");


						//				case eEventAudit.AuditAccountManage:		return "계정 관리";
						//case eEventAudit.AuditAccountLogon:							return "계정 로그온";
						//case eEventAudit.AuditLogonEvents:							return "로그온";
						//case eEventAudit.AuditPolicyChange:							return "정책 변경";
						//case eEventAudit.AuditSystemEvents:							return "시스템 이벤트";

					}
					//if (data?.AuditMap != null) foreach (var kvp in data.AuditMap)
					//	AddRow(kvp.Value.IsSecure, "감사 정책", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }

			// 4. 사용자 권한 할당
			try
			{
				if (PrivilegeRightsManager != null && CanQueryOnDashboard("PrivilegeRight", "사용자 권한 할당"))
				{
					var data = PrivilegeRightsManager.GetCurrentRights();
					if (data?.RightsMap != null) foreach (var kvp in data.RightsMap)
							AddRow(kvp.Value.IsSecure, "사용자 권한 할당", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }

			// 5. 이벤트 로그 정책
			try
			{
				if (EventLogPolicyManager != null && IsMenuCountedOnDashboard("EventLogPolicy"))
				{
					var data = EventLogPolicyManager.GetCurrentStatus();
					if (data?.PolicyMap != null) foreach (var kvp in data.PolicyMap)
							AddRow(kvp.Value.IsSecure, "이벤트 로그 정책", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }

			// 6. 네트워크 보안
			try
			{
				if (NetworkSecurityManager != null && IsMenuCountedOnDashboard("NetworkSecurity"))
				{
					var data = NetworkSecurityManager.GetCurrentStatus();
					if (data?.PolicyMap != null) foreach (var kvp in data.PolicyMap)
							AddRow(kvp.Value.IsSecure, "네트워크 보안", kvp.Value.DisplayName ?? kvp.Key.ToString());
				}
			}
			catch { }

			// 7. NetBIOS 설정
			try
			{
				if (NetbiosPolicyManager != null && IsMenuCountedOnDashboard("NetBIOS"))
				{
					var data = NetbiosPolicyManager.GetAdapters();
					if (data != null) foreach (var item in data)
							AddRow(item.NetbiosOptions == 2, "NetBIOS 설정", item.Description ?? item.Index.ToString());
				}
			}
			catch { }

			// 차트 및 UI 텍스트 갱신
			try
			{
				int percentage = m_totalItems == 0 ? 0 : (int)Math.Round((double)m_secureItems / m_totalItems * 100);

				if (m_circularChart != null)
				{
					m_circularChart.Value = percentage;
					m_circularChart.ProgressColor = percentage == 100 ? ColorRGB.C_GREEN : (percentage >= 70 ? ColorRGB.C_YELLOW : ColorRGB.C_RED);
				}

				if (lblScoreDetail != null)
				{
					lblScoreDetail.Text = string.Format("총 {0}개 점검 항목 중\n[정상 운영: {1}개]   [보안 취약: {2}개]", m_totalItems, m_secureItems, m_totalItems - m_secureItems);

					if (m_adminSkipped.Count > 0)
						lblScoreDetail.Text += "\n※ 관리자 권한이 필요해 집계에서 제외\n   (" + string.Join(", ", m_adminSkipped) + ")";
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine(string.Format("\"[UI Update Error] {0}", ex.Message));

			}

		}

		/// <summary>
		/// 메뉴 진입 시 MainForm이 IMenuPage.OnMenuSelected()로 호출하는 base 구현이
		/// RefreshData()를 부르므로, 대시보드 갱신은 여기서 수행한다.
		/// </summary>
		public override void RefreshData()
		{
			ExcuteRefresh();
		}

		#endregion

		#region class event

		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			ExcuteRefresh();
		}

		private void OnDGVCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dgvSecurityDetails.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
			{
				string status = e.Value.ToString();
				if (status == "PASS")
				{
					e.CellStyle.ForeColor = ColorRGB.C_GREEN;
					e.CellStyle.Font = new Font(dgvSecurityDetails.Font, FontStyle.Bold);
				}
				else if (status == "FAIL")
				{
					e.CellStyle.ForeColor = ColorRGB.C_RED;
					e.CellStyle.Font = new Font(dgvSecurityDetails.Font, FontStyle.Bold);
				}
			}
		}
		#endregion
	}
}
