using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class MainForm : Form
	{
		#region class member
		/// <summary>
		/// Mouse Move
		/// </summary>
		private bool mouseDown;
		private Point lastLocation;
		/// <summary>
		/// Menu Animation 
		/// </summary>
		private Timer m_timerMenu = new Timer();
		private Panel m_pnlTargetExpand = null;
		private Panel m_pnlTargetCollapse = null;

		private int m_iCurrentMenu;
		private List<Panel> m_listSubPanels = new List<Panel>();
		private Button _currentActiveMenu = null;
		private Dictionary<int, int> m_lastMenuHistory = new Dictionary<int, int>();  //카테고리별 메뉴 히스토리 기억

		/// <summary>
		/// 활성 메뉴 좌측에 표시되는 3px 액센트 바.
		/// 기존에는 활성 메뉴를 배경색 변경만으로 표시해 색만으로 구분해야 했음(접근성 문제) —
		/// 배경색 변경 시 이 바를 함께 이동시켜 이중으로 표시한다.
		/// </summary>
		private Panel m_pnlActiveIndicator = null;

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

			//Menu Animation Timer 
			m_timerMenu.Interval = 10;
			m_timerMenu.Tick += TimerMenu_Tick;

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
			m_listSubPanels.Clear();


			// 1.  서브 패널 등
			SetupAccordionPanel(pnlSubAccount);
			SetupAccordionPanel(pnlSubPolicy);
			SetupAccordionPanel(pnlSubComputer);

			// 2. 카테고리
			BindCategoryButton(m_MenuPolicy, pnlSubAccount);       // 계정 정책
			BindCategoryButton(m_MenuLocalPolicy, pnlSubPolicy);   // 로컬 정책 (디자이너에 추가함)
			BindCategoryButton(m_MenuComputerMgr, pnlSubComputer); // 컴퓨터 관리


			// 3. 서브/메인 메뉴 버튼 연동
			BindMenuButton(m_MenuDashboard, "Dashboard");
			BindMenuButton(m_MenuInfo, "Information");

			// pnlSubAccount 내부
			// Config.xml/ActiveMenuManager의 Menu ID(canonical key)와 반드시 일치해야
			// GetConfig(configId)가 실제 설정을 찾는다 (불일치 시 항상 기본값 Enable=true로 폴백되어
			// 환경설정에서 비활성화해도 메뉴가 계속 활성 상태로 보이는 원인이 됨)
			BindMenuButton(m_SubMenuPassword, "PasswordPolicy");
			BindMenuButton(m_SubMenuLocalAccount, "UserAccount");

			// pnlSubPolicy 내부
			BindMenuButton(m_SubMenuAudit, "EventAudit");
			BindMenuButton(m_SubMenuPrivilege, "PrivilegeRight");

			// pnlSubComputer 내부
			BindMenuButton(m_SubMenuEventLog, "EventLogPolicy");
			BindMenuButton(m_SubMenuNetwork, "NetworkSecurity");
			BindMenuButton(m_SubMenuNetBIOS, "NetBIOS");

			// 환경 설정
			BindMenuButton(m_MenuSettings, "Setting");

			// 초기 상태: 서브메뉴 패널 모두 숨김
			HideAllSubMenus();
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
			this.BackColor = ColorRGB.C_BG_SIDEBAR;
			panel2.BackColor = ColorRGB.C_BG_SIDEBAR;
			panel3.BackColor = ColorRGB.C_BG_SIDEBAR;

			//Panel
			pnlSubComputer.BackColor = ColorRGB.C_BG_SIDEBAR;
			pnlSubAccount.BackColor = ColorRGB.C_BG_SIDEBAR;
			pnlSubPolicy.BackColor = ColorRGB.C_BG_SIDEBAR;

			//Menu
			m_MenuDashboard.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_MenuInfo.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_MenuPolicy.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_MenuComputerMgr.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_MenuLocalPolicy.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_MenuSettings.BackColor = ColorRGB.C_BG_SIDEBAR;

			//SubMenu
			m_SubMenuPassword.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_SubMenuLocalAccount.BackColor = ColorRGB.C_BG_SIDEBAR;

			m_SubMenuAudit.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_SubMenuPrivilege.BackColor = ColorRGB.C_BG_SIDEBAR;

			m_SubMenuEventLog.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_SubMenuNetwork.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_SubMenuNetBIOS.BackColor = ColorRGB.C_BG_SIDEBAR;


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
		private void BindCategoryButton(Button btn, Panel targetSubPanel)
		{
			if (btn == null || targetSubPanel == null) return;

			// 기본 디자인 세팅
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.BackColor = ColorRGB.C_BG_SIDEBAR;
			btn.ForeColor = ColorRGB.C_TEXT_PRI;
			btn.Cursor = Cursors.Hand;

			btn.Click += (s, e) => ToggleSubMenu(targetSubPanel);
		}
		private void BindMenuButton(Button btn, string configId)
		{
			if (btn == null) return;

			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.BackColor = ColorRGB.C_BG_SIDEBAR;

			// ConfigManager(ActiveMenuManager)에서 권한 확인
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(configId);

			if (!cfg.Enable)
			{
				// XML 설정에서 메뉴가 차단됨 (회색 처리, 클릭 이벤트 연결 안 함)
				btn.ForeColor = ColorRGB.C_TEXT_DISABLED;
				btn.Enabled = false;
			}
			else
			{
				// 정상 활성화 메뉴
				btn.ForeColor = ColorRGB.C_TEXT_PRI;
				btn.Cursor = Cursors.Hand;

				// 마우스 Hover
				btn.MouseEnter += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_HOVER; };
				btn.MouseLeave += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_SIDEBAR; };

			}
		}
		/// <summary>
		/// 사이드바에서 button을 활성 메뉴로 표시한다 (배경색 + 좌측 액센트 바).
		/// </summary>
		private void SetActiveMenuButton(Button button)
		{
			if (button == null) return;

			if (_currentActiveMenu != null && _currentActiveMenu != button)
			{
				_currentActiveMenu.BackColor = ColorRGB.C_BG_SIDEBAR;
			}
			_currentActiveMenu = button;
			_currentActiveMenu.BackColor = ColorRGB.C_BG_ACTIVE;

			if (m_pnlActiveIndicator == null)
			{
				m_pnlActiveIndicator = new Panel { Width = 3, BackColor = ColorRGB.Accent };
			}
			m_pnlActiveIndicator.Parent = button.Parent;
			m_pnlActiveIndicator.Location = new Point(0, button.Top);
			m_pnlActiveIndicator.Height = button.Height;
			m_pnlActiveIndicator.Visible = true;
			m_pnlActiveIndicator.BringToFront();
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
		/// 서브 메뉴면 소속 아코디언을 애니메이션 없이 즉시 펼친다.
		/// 존재하지 않거나 비활성화된 메뉴면 대시보드로 시작한다.
		/// </summary>
		private void RestoreStartMenu(int tag)
		{
			Button button = FindMenuButton(tag) ?? m_MenuDashboard;
			tag = Convert.ToInt32(button.Tag);

			Panel parent = button.Parent as Panel;
			if (parent != null && m_listSubPanels.Contains(parent))
				parent.Height = Convert.ToInt32(parent.Tag);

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

		/// <summary>
		/// 
		/// </summary>
		public void ToggleSubMenu(Panel subMenuPanel)
		{
			if (subMenuPanel == null) return;
			if (m_timerMenu.Enabled) return; //꼬임 방지

			if (subMenuPanel.Height > 0)
			{
				m_pnlTargetCollapse = subMenuPanel;
				m_pnlTargetExpand = null;
			}
			else
			{
				m_pnlTargetExpand = subMenuPanel;
				m_pnlTargetCollapse = null;

				foreach (var pnl in m_listSubPanels)
				{
					if (pnl != subMenuPanel && pnl.Height > 0)
					{
						m_pnlTargetCollapse = pnl;
						break;
					}
				}
			}
			m_timerMenu.Start();

			//if (subMenuPanel == null) return;
			//bool isCurrentlyVisible = subMenuPanel.Visible;

			//HideAllSubMenus();

			//subMenuPanel.Visible = !isCurrentlyVisible;
		}
		/// <summary>
		/// 
		/// </summary>
		private void TimerMenu_Tick(object sender, EventArgs e)
		{
			int step = 20; // 애니메이션 속도 조절
			bool isDone = true;

			// 열려있는 패널 접기
			if (m_pnlTargetCollapse != null)
			{
				m_pnlTargetCollapse.Height -= step;
				if (m_pnlTargetCollapse.Height <= 0)
				{
					m_pnlTargetCollapse.Height = 0;
				}
				else { isDone = false; }
			}

			// 누른 패널 펼치기
			if (m_pnlTargetExpand != null)
			{
				int maxHeight = Convert.ToInt32(m_pnlTargetExpand.Tag); 
				m_pnlTargetExpand.Height += step;
				if (m_pnlTargetExpand.Height >= maxHeight)
				{
					m_pnlTargetExpand.Height = maxHeight;
				}
				else { isDone = false; }
			}

			if (isDone)
			{
				m_timerMenu.Stop();
				m_pnlTargetCollapse = null;
				m_pnlTargetExpand = null;
			}
		}
		private void HideAllSubMenus()
		{
			foreach (var pnl in m_listSubPanels)
			{
				if (pnl != null) pnl.Height = 0;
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

		#region class utility
		/// <summary>
		/// 
		/// </summary>
		private void OntTitleMouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				mouseDown = true;
				lastLocation = e.Location;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnTitleMouseUp(object sender, MouseEventArgs e)
		{
			mouseDown = false;
		}
		/// <summary>
		/// 
		/// </summary>
		private void OnTitleMouseMove(object sender, MouseEventArgs e)
		{
			if (mouseDown)
			{
				this.Location = new Point(
						(this.Location.X - lastLocation.X) + e.X,
						(this.Location.Y - lastLocation.Y) + e.Y);

				this.Update();
			}
		}
		/// <summary>
		/// minimum
		/// </summary>
		private void OnMinMouseClick(object sender, MouseEventArgs e)
		{
			this.WindowState = FormWindowState.Minimized;
		}
		/// <summary>
		/// 
		/// </summary>
		private void UIMaxMouseClick(object sender, MouseEventArgs e)
		{

		}
		/// <summary>
		/// 
		/// </summary>
		private void UICloseMouseClick(object sender, MouseEventArgs e)
		{
			this.Close();
		}
		/// <summary>
		/// 
		/// </summary>
		private void SetupAccordionPanel(Panel pnl)
		{
			if (pnl == null) return;
			pnl.Tag = pnl.Height; // 펼쳐졌을 때의 목표 높이를 Tag에 저장! (예: 90, 135 등)
			pnl.Height = 0;       // 높이를 0으로 만들어 접어둠
			pnl.Visible = true;   // Visible은 true로 둬야 애니메이션이 보입니다.
			m_listSubPanels.Add(pnl);
		}
		#endregion

	}
}
