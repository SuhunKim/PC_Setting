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



			//Menu Init
			Initialize_MenuUI();

			m_iCurrentMenu = 0;

			m_lastMenuHistory[0] = 0;
			m_lastMenuHistory[10] = 11;
			m_lastMenuHistory[20] = 21;
			m_lastMenuHistory[30] = 31;
			m_lastMenuHistory[40] = 41;

			m_lastMenuHistory[90] = 91;

			
			//Default
			Initialize();

			UIMenuChanged(m_iCurrentMenu);
		}

		private void Initialize_MenuUI()
		{
			panel2.BackColor = ColorRGB.C_BG_SIDEBAR;
			m_listSubPanels.Clear();


			SetupAccordionPanel(pnlSubAccount);
			SetupAccordionPanel(pnlSubPolicy);
			SetupAccordionPanel(pnlSubComputer);

			// 1.  서브 패널 등
			m_listSubPanels.Clear();
			m_listSubPanels.Add(pnlSubAccount);
			m_listSubPanels.Add(pnlSubPolicy);
			m_listSubPanels.Add(pnlSubComputer);

			// 2. 카테고리
			BindCategoryButton(m_MenuPolicy, pnlSubAccount);       // 계정 정책
			BindCategoryButton(btnCatLocalPolicy, pnlSubPolicy);   // 로컬 정책 (디자이너에 추가함)
			BindCategoryButton(m_MenuComputerMgr, pnlSubComputer); // 컴퓨터 관리


			// 3. 서브/메인 메뉴 버튼 연동
			BindMenuButton(btnMenuDashboard, "Dashboard");
			BindMenuButton(m_MenuInfo, "Information");

			// pnlSubAccount 내부
			BindMenuButton(m_SubMenuPassword, "Policy_Password");
			BindMenuButton(btnMenuLocalAccount, "Policy_UserAccount");

			// pnlSubPolicy 내부
			BindMenuButton(m_SubMenuAudit, "Policy_EventAudit");
			BindMenuButton(m_SubMenuPrivilege, "Policy_PrivilegeRight");

			// pnlSubComputer 내부
			BindMenuButton(button2, "Computer_EventLogPolicy");
			BindMenuButton(button3, "Computer_NetworkSecurity");
			BindMenuButton(button1, "Computer_NetBIOS");

			// 환경 설정
			BindMenuButton(btnMenuSettings, "Setting");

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
		private Button CreateMenuButton(string title, string configId, int tagValue, bool isSubMenu)
		{
			Button btn = new Button
			{
				Text = title,
				Tag = tagValue,
				Dock = DockStyle.Top,
				Height = 45,
				FlatStyle = FlatStyle.Flat,
				BackColor = ColorRGB.C_BG_SIDEBAR,
				Font = new Font("맑은 고딕", 9, FontStyle.Regular),
				TextAlign = ContentAlignment.MiddleLeft,
				Padding = new Padding(isSubMenu ? 35 : 15, 0, 0, 0)
			};
			btn.FlatAppearance.BorderSize = 0;

			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(configId);
			if (!cfg.Enable)
			{
				btn.ForeColor = ColorRGB.C_TEXT_DISABLED;
				btn.Enabled = false;
			}
			else
			{
				btn.ForeColor = ColorRGB.C_TEXT_PRI;
				btn.Cursor = Cursors.Hand;
				btn.MouseEnter += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_HOVER; };
				btn.MouseLeave += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_SIDEBAR; };

				btn.Click += OnMainMenuClicked;
			}
			return btn;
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

				// 마우스 올렸을 때 다크 테마 Hover 효과
				btn.MouseEnter += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_HOVER; };
				btn.MouseLeave += (s, e) => { if (s != _currentActiveMenu) btn.BackColor = ColorRGB.C_BG_SIDEBAR; };

				// 💡 대리님의 기존 화면 전환 로직에 클릭 이벤트 매핑!
				btn.Click += OnMainMenuClicked;
			}
		}
		#endregion

		#region class public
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

			// 둘 다 목표치에 도달했다면 타이머 정지 (챡!)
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
				if (pnl != null) pnl.Visible = false;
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

			if (_currentActiveMenu != null && _currentActiveMenu != button)
			{
				_currentActiveMenu.BackColor = ColorRGB.C_BG_SIDEBAR;
			}
			_currentActiveMenu = button;
			_currentActiveMenu.BackColor = ColorRGB.C_BG_ACTIVE;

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
