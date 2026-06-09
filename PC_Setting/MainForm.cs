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
		/// 
		/// </summary>
		private int m_iCurrentMenu;

		private Button _currentActiveMenu = null;
		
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
		/// <summary>
		/// Hash CueeentMenu <Main,Sub>
		/// </summary>
		private Dictionary<int, int> m_lastMenuHistory = new Dictionary<int, int>();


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
		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public MainForm()
		{
			InitializeComponent();

			Initialize_MenuUI();
			//m_MenuCache = new Dictionary<int, Control>();
			m_iCurrentMenu = 0;

			m_lastMenuHistory[0] = 0;
			m_lastMenuHistory[10] = 11;
			m_lastMenuHistory[20] = 21;
			m_lastMenuHistory[30] = 31;
			m_lastMenuHistory[40] = 41;

			m_lastMenuHistory[90] = 91;

			Initialize();

			UIMenuChanged(m_iCurrentMenu);
		}

		private void Initialize_MenuUI()
		{
			panel2.BackColor = ColorRGB.C_BG_SIDEBAR;

			BindMenuButton(btnMenuDashboard, "Dashboard");
			BindMenuButton(btnMenuPrivilege, "Privilege");
			BindMenuButton(btnMenuLocalAccount, "LocalAccount");
			BindMenuButton(btnMenuEventLog, "EventLog");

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

				//Menu
				Initialize_Menu();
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
		private void Initialize_Menu()
		{
			try
			{
				int iIndex = 0;

				//Dictionary<eMainMenu, List<string>> hashMainToSubMenu = new Dictionary<eMainMenu, List<string>>();

				//foreach (Control control in m_listFormControl)
				//{
				//	Menu_Sub menu_Sub = new Menu_Sub();
				//	menu_Sub.Initialize("SubIcon.arrow_down.png");
				//	menu_Sub._SubMenu_Index = iIndex;
				//	menu_Sub._SubMenu_IsSelected = false;
				//	menu_Sub._SubMenu_TitleText = control.Text;
				//	menu_Sub.SubMenuClicked += OnSubMenuClicked;

				//	eMainMenu eMain = GetMainMenuEnum(iIndex);

				//	if (!hashMainToSubMenu.ContainsKey(eMain))
				//	{
				//		hashMainToSubMenu.Add(eMain, new List<Menu_Sub>());
				//	}

				//	hashMainToSubMenu[eMain].Add(menu_Sub);
				//	m_listMenuSub.Add(menu_Sub);

				//	iIndex++;
				//}

				//Initialize_SubMenuDetail(hashMainToSubMenu);
			}
			catch (System.Exception ex)
			{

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



					default:
						return null;
				}
			}
			catch (Exception)
			{
				return null;
			}
		}
		private void BindMenuButton(Button btn, string menuId)
		{
			if (btn == null) return;

			btn.Tag = menuId; // ID 저장
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.BackColor = ColorRGB.C_BG_SIDEBAR;
			btn.TextAlign = ContentAlignment.MiddleLeft;
			btn.Padding = new Padding(30, 0, 0, 0); // 서브메뉴 들여쓰기

			// Config에서 권한 확인
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(menuId);

			if (!cfg.Enable)
			{
				// 메뉴 비활성화 (클릭 불가, 흐린 색상)
				btn.ForeColor = ColorRGB.C_TEXT_DISABLED;
				btn.Enabled = false;
			}
			else
			{
				// 메뉴 활성화 (클릭 가능, Hover 이벤트 추가)
				btn.ForeColor = ColorRGB.C_TEXT_PRI;
				btn.Cursor = Cursors.Hand;
				btn.MouseEnter += (s, e) => { if (s != _currentActiveMenu) ((Button)s).BackColor = ColorRGB.C_BG_HOVER; };
				btn.MouseLeave += (s, e) => { if (s != _currentActiveMenu) ((Button)s).BackColor = ColorRGB.C_BG_SIDEBAR; };
				btn.Click += MenuButton_Click;
			}
		}
		private void HideAllSubMenus()
		{
			// 디자이너에 생성된 서브메뉴 패널들을 모두 숨깁니다.
			// pnlSubAccount.Visible = false;
			// pnlSubComputer.Visible = false;
			// pnlSubPolicy.Visible = false;
		}

		// 카테고리 버튼 클릭 이벤트 (예: '컴퓨터 관리' 클릭)
		private void btnCategoryComputer_Click(object sender, EventArgs e)
		{
			// ToggleSubMenu(pnlSubComputer);
		}

		// 실제 서브 메뉴 클릭 시
		private void MenuButton_Click(object sender, EventArgs e)
		{
			Button clickedBtn = sender as Button;
			if (clickedBtn == null) return;

			// 이전 활성화 메뉴 색상 복구
			if (_currentActiveMenu != null)
			{
				_currentActiveMenu.BackColor = ColorRGB.C_BG_SIDEBAR;
			}

			// 현재 메뉴 강조 (연한 배경색으로 표시 요청하신 부분)
			_currentActiveMenu = clickedBtn;
			_currentActiveMenu.BackColor =ColorRGB.C_BG_ACTIVE;

			string menuId = clickedBtn.Tag.ToString();
			LoadPage(menuId);
		}

		private void LoadPage(string menuId)
		{
			// menuId에 맞춰서 panel3에 컨트롤 로드 (기존 대리님 코드 유지)
			// if (menuId == "LocalAccount") { ... }
		}
		#endregion

		#region class public
		public void ToggleSubMenu(Panel subMenuPanel)
		{
			if (subMenuPanel.Visible == false)
			{
				HideAllSubMenus();
				subMenuPanel.Visible = true;
			}
			else
			{
				subMenuPanel.Visible = false;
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
		#endregion

	}
}
