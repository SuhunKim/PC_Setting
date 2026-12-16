using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class MainForm : Form
	{
		#region class member
		private int m_iCurrentMenu;

		/// <summary>
		/// 현재 선택된 사이드바 메뉴. 선택 표시(배경색 + 좌측 액센트 바)는 SidebarButton.Active 가
		/// 직접 그린다 — 색만으로 구분하지 않도록 이중 표시(접근성).
		/// </summary>
		private SidebarButton _currentActiveMenu = null;
		private Dictionary<int, int> m_lastMenuHistory = new Dictionary<int, int>();  //카테고리별 메뉴 히스토리 기억

		/// <summary>
		/// Manager member
		/// </summary>
		private InfoManager m_infoManager;
		private PasswordPolicyManager m_PasswordPolicyManager;
		private EventAuditManager m_EventAuditManager;
		private PrivilegeRightsManager m_PrivilegeRightsManager;
		private LocalAccountManager m_LocalAccountManager;
		private EventLogPolicyManager m_EventLogPolicyManager;
		private NetworkSecurityManager m_NetworkSecurityManager;
		private NetbiosPolicyManager m_NetbiosPolicyManager;

		/// <summary>
		/// 
		/// </summary>
		private ControlPresenter m_controlPresenter;

		#endregion

		#region class properties
		/// <summary>
		/// Manager
		/// </summary>
		public InfoManager InfoManager
		{
			get
			{
				return m_infoManager;
			}
		}
		public PasswordPolicyManager PasswordPolicyManager
		{
			get
			{
				return m_PasswordPolicyManager;
			}
		}
		public EventAuditManager EventAuditManager
		{
			get
			{
				return m_EventAuditManager;
			}
		}
		public PrivilegeRightsManager PrivilegeRightsManager
		{
			get { return m_PrivilegeRightsManager; }
		}
		public LocalAccountManager LocalAccountManager
		{
			get { return m_LocalAccountManager; }
		}
		public EventLogPolicyManager EventLogPolicyManager
		{
			get { return m_EventLogPolicyManager; }
		}
		public NetworkSecurityManager NetworkSecurityManager
		{
			get { return m_NetworkSecurityManager; }
		}
		public NetbiosPolicyManager NetbiosPolicyManager
		{
			get { return m_NetbiosPolicyManager; }
		}

		/// <summary>
		/// GUI
		/// </summary>
		public BasicControl BasicControl
		{
			get
			{
				return m_controlPresenter.BasicControl;
			}
		}
		public UserInfoControl UserInforControl
		{
			get
			{
				return m_controlPresenter.UserInforControl;
			}
		}
		public PasswordPolicyControl PasswordPolicyControl
		{
			get
			{
				return m_controlPresenter.PasswordPolicyControl;
			}
		}
		public EventAuditControl EventAuditControl
		{
			get
			{
				return m_controlPresenter.EventAuditControl;
			}
		}
		public PrivilegeRightsControl PrivilegeRightsControl
		{
			get
			{
				return m_controlPresenter.PrivilegeRightsControl;
			}
		}
		public LocalAccountControl LocalAccountControl
		{
			get
			{
				return m_controlPresenter.LocalAccountControl;
			}
		}
		public EventLogPolicyControl EventLogPolicyControl
		{
			get
			{
				return m_controlPresenter.EventLogPolicyControl;
			}
		}
		public NetworkSecurityControl NetworkSecurityControl
		{
			get
			{
				return m_controlPresenter.NetworkSecurityControl;
			}
		}
		public NetBIOSsettingControl NetBIOSsettingControl
		{
			get
			{
				return m_controlPresenter.NetBIOSsettingControl;
			}
		}
		public SettingsControl SettingsControl
		{
			get
			{
				return m_controlPresenter.SettingsControl;
			}
		}
		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public MainForm()
		{
			InitializeComponent();

			m_iCurrentMenu = 0;

			m_lastMenuHistory[0] = 0;
			m_lastMenuHistory[10] = 11;
			m_lastMenuHistory[20] = 21;
			m_lastMenuHistory[30] = 31;
			m_lastMenuHistory[40] = 41;

			m_lastMenuHistory[90] = 91;

			
			//Default
			Initialize();

			RestoreStartMenu(StartupOptions.MenuTag ?? m_iCurrentMenu);
			ApplyStartLocation(StartupOptions.Location);
		}

		private void Initialize_MenuUI()
		{
			panel2.BackColor = ColorRGB.C_BG_SIDEBAR;

			// 모든 메뉴를 한 화면에 펼쳐 둔다(그룹 제목 + 항목). 예전 아코디언(펼침/접힘)은 한 번 더
			// 눌러야 원하는 화면에 닿고 어디에 뭐가 있는지 보이지 않아 없앴다.

			// 서브/메인 메뉴 버튼 연동
			BindMenuButton(m_MenuDashboard, "Dashboard");
			BindMenuButton(m_MenuInfo, "Information");

			// 계정 정책
			// Config.xml/ActiveMenuManager의 Menu ID(canonical key)와 반드시 일치해야
			// GetConfig(configId)가 실제 설정을 찾는다 (불일치 시 항상 기본값 Enable=true로 폴백되어
			// 환경설정에서 비활성화해도 메뉴가 계속 활성 상태로 보이는 원인이 됨)
			BindMenuButton(m_SubMenuPassword, "PasswordPolicy");
			BindMenuButton(m_SubMenuLocalAccount, "UserAccount");

			// 로컬 정책
			BindMenuButton(m_SubMenuAudit, "EventAudit");
			BindMenuButton(m_SubMenuPrivilege, "PrivilegeRight");

			// 컴퓨터 관리
			BindMenuButton(m_SubMenuEventLog, "EventLogPolicy");
			BindMenuButton(m_SubMenuNetwork, "NetworkSecurity");
			BindMenuButton(m_SubMenuNetBIOS, "NetBIOS");

			// 환경 설정
			BindMenuButton(m_MenuSettings, "Setting");

			// 사이드바 하단: 현재 권한과 버전
			bool isAdmin = AdminHelper.IsAdministrator;
			badgePrivilege.Kind = isAdmin ? SidebarBadgeKind.Success : SidebarBadgeKind.Warning;
			badgePrivilege.Text = isAdmin ? "관리자 권한" : "일반 권한";

			Version version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
			lblVersion.Text = "v" + version.Major + "." + version.Minor + "." + version.Build;
		}


		/// <summary>
		/// 
		/// </summary>
		/// <summary>
		/// 
		/// </summary>
		public void Initialize()
		{
			try
			{
				bool bSuccess = false;

				//EventLogPolicyManager Init
				bSuccess = Initialize_Manager();

				//Control Init
				bSuccess = Initialize_Control();

				//Menu Init
				Initialize_MenuUI();

				Initialize_Color();
			}
			catch (Exception)
			{

				throw;
			}
		}


		/// <summary>
		/// 
		/// </summary>
		private bool Initialize_Manager()
		{
			try
			{
				bool bSuccess = false;


				//PC Info 
				m_infoManager = new InfoManager();
				bSuccess = m_infoManager.Initialize();

				//암호정책
				m_PasswordPolicyManager = new PasswordPolicyManager();
				bSuccess = m_PasswordPolicyManager.Initialize();

				//감사정책
				m_EventAuditManager = new EventAuditManager();
				bSuccess = m_EventAuditManager.Initialize();

				//사용자 권한 할당 
				m_PrivilegeRightsManager = new PrivilegeRightsManager();
				bSuccess = m_PrivilegeRightsManager.Initialize();

				//사용자 계정 이름
				m_LocalAccountManager = new LocalAccountManager();
				bSuccess = m_LocalAccountManager.Initialize();

				//컴퓨터관리 - 이벤트 뷰어
				m_EventLogPolicyManager = new EventLogPolicyManager();
				bSuccess = m_EventLogPolicyManager.Initialize();

				//네트워크 보안 설정
				m_NetworkSecurityManager = new NetworkSecurityManager();
				bSuccess = m_NetworkSecurityManager.Initialize();

				m_NetbiosPolicyManager = new NetbiosPolicyManager();
				bSuccess = m_NetbiosPolicyManager.Initialize();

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
		/// <returns></returns>
		private bool Initialize_Control()
		{
			try
			{
				bool bSuccess = true;

				m_controlPresenter = new ControlPresenter(this);
				bSuccess &= m_controlPresenter.Initialize();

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
		private void Initialize_Color()
		{
			// 사이드바 항목/그룹 제목/배지는 부모(panel2)의 배경색 위에 직접 그리므로 패널 배경만 맞추면 된다.
			this.BackColor = ColorRGB.C_BG_SIDEBAR;
			panel2.BackColor = ColorRGB.C_BG_SIDEBAR;
			panel3.BackColor = ColorRGB.C_BG_SIDEBAR;
			pnlSidebarFooter.BackColor = ColorRGB.C_BG_SIDEBAR;
		}
		#endregion

		#region class private
		private UserControl GetPagetoTag(int iTag)
		{
			try
			{
				switch (iTag)
				{
					case (int)eMainMenu.Basic: return BasicControl;

					case (int)eMainMenu.Information: return UserInforControl;

					case (int)eMainMenu.Policy_Password: return PasswordPolicyControl;

					case (int)eMainMenu.Policy_EventAudit: return EventAuditControl;

					case (int)eMainMenu.Policy_PrivilegeRight: return PrivilegeRightsControl;

					case (int)eMainMenu.Policy_UserAccount: return LocalAccountControl;

					case (int)eMainMenu.Computer_EventLogPolicy: return EventLogPolicyControl;

					case (int)eMainMenu.Computer_NetworkSecurity: return NetworkSecurityControl;

					case (int)eMainMenu.Computer_NetBIOS: return NetBIOSsettingControl;

					case (int)eMainMenu.Setting: return SettingsControl;

					default:
						return null;
				}
			}
			catch (Exception)
			{
				return null;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void UIMenuChanged(int iTag)
		{
			try
			{
				UserControl currentpage = GetPagetoTag(iTag);

				if (currentpage == null)
					return;

				panel3.SuspendLayout();


				currentpage.Dock = DockStyle.Fill;
				panel3.Controls.Clear();
				panel3.Controls.Add(currentpage);

				panel3.ResumeLayout();

				m_iCurrentMenu = iTag;

				if (currentpage is IMenuPage menuPage)
				{
					menuPage.OnMenuSelected();
				}


			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		private void BindMenuButton(SidebarButton btn, string configId)
		{
			if (btn == null) return;

			// ConfigManager(ActiveMenuManager)에서 권한 확인
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(configId);

			// XML 설정에서 메뉴가 차단되면 비활성(회색, 클릭 불가). hover/선택 표시는 SidebarButton 이 처리한다.
			if (!cfg.Enable)
				btn.Enabled = false;
		}
		/// <summary>
		/// 사이드바에서 button을 활성 메뉴로 표시한다 (배경색 + 좌측 액센트 바).
		/// </summary>
		private void SetActiveMenuButton(Button button)
		{
			SidebarButton menu = button as SidebarButton;
			if (menu == null) return;

			if (_currentActiveMenu != null && _currentActiveMenu != menu)
				_currentActiveMenu.Active = false;

			_currentActiveMenu = menu;
			_currentActiveMenu.Active = true;
		}
		#endregion

		#region class public
		/// <summary>
		/// 관리자 권한으로 다시 실행한다. 보고 있던 메뉴와 창 위치를 넘겨 재시작 후 같은 화면에서
		/// 바로 이어지고, 새 프로세스가 시작되는 즉시 현재 창을 닫는다(확인창/추가 조작 없음).
		/// UAC 승인 창에서 취소하면 현재 창을 그대로 둔다.
		/// </summary>
		public void RestartAsAdministrator()
		{
			string error;
			if (AdminHelper.RestartAsAdministrator(m_iCurrentMenu, this.Location, out error))
			{
				this.Close();
				return;
			}

			// 취소(error == null)는 조용히 넘어가고, 그 외 실패만 알린다
			if (error != null)
				MessageBox.Show("관리자 권한으로 다시 실행하지 못했습니다.\n" + error, "다시 실행 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}

		/// <summary>
		/// 시작 시 지정한 메뉴 Tag의 화면으로 이동하고 사이드바에 활성 표시한다.
		/// 존재하지 않거나 비활성화된 메뉴면 대시보드로 시작한다.
		/// </summary>
		private void RestoreStartMenu(int tag)
		{
			Button button = FindMenuButton(tag) ?? m_MenuDashboard;
			tag = Convert.ToInt32(button.Tag);

			if (tag % 10 != 0)
				m_lastMenuHistory[(tag / 10) * 10] = tag;

			UIMenuChanged(tag);
			SetActiveMenuButton(button);
		}

		private Button FindMenuButton(int tag)
		{
			Button[] pageButtons =
			{
				m_MenuDashboard, m_MenuInfo,
				m_SubMenuPassword, m_SubMenuLocalAccount,
				m_SubMenuAudit, m_SubMenuPrivilege,
				m_SubMenuEventLog, m_SubMenuNetwork, m_SubMenuNetBIOS,
				m_MenuSettings
			};

			foreach (Button button in pageButtons)
			{
				if (button.Enabled && button.Tag != null && Convert.ToInt32(button.Tag) == tag)
					return button;
			}
			return null;
		}

		/// <summary>넘겨받은 창 위치가 현재 연결된 화면 안이면 그 위치로 시작한다.</summary>
		private void ApplyStartLocation(Point? location)
		{
			if (!location.HasValue) return;

			Rectangle bounds = new Rectangle(location.Value, this.Size);
			foreach (Screen screen in Screen.AllScreens)
			{
				if (screen.WorkingArea.IntersectsWith(bounds))
				{
					this.StartPosition = FormStartPosition.Manual;
					this.Location = location.Value;
					return;
				}
			}
		}
		#endregion

		#region  class event
		/// <summary>
		/// 
		/// </summary>
		private void OnMainMenuClicked(object sender, EventArgs e)
		{
			Button button = (Button)sender;

			if (button.Tag == null)
				return;

			SetActiveMenuButton(button);

			int iTag = Convert.ToInt32(button.Tag);
			int iCategory = (iTag / 10) * 10;
			int iSubMenu = iTag % 10;

			if (iSubMenu == 0)
			{
				if (m_lastMenuHistory.ContainsKey(iCategory))
				{
					iTag = m_lastMenuHistory[iCategory]; //히스토리로 지정
				}
				else
				{
					iTag = iCategory + 1; //첫번쨰 서브메뉴
				}
			}
			else
			{
				m_lastMenuHistory[iCategory] = iTag;
			}



			if (m_iCurrentMenu == iTag)
			{
				return;
			}

			UIMenuChanged(iTag);
		}
		#endregion

	}
}
