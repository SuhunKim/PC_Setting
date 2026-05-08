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

		/// <summary>
		/// 
		/// </summary>
		private InfoManager m_infoManager;
		private PasswordPolicyManager m_PasswordPolicyManager;
		private EventAuditManager m_EventAuditManager;
		private PrivilegeRightsManager m_PrivilegeRightsManager;

		/// <summary>
		/// 
		/// </summary>
		private ControlPresenter m_controlPresenter;
		/// <summary>
		/// HashMenu
		/// </summary>
		private Dictionary<int, Control> m_MenuCache = new Dictionary<int, Control>();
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
		public UserInforControl UserInforControl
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

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public MainForm()
		{
			InitializeComponent();

			m_MenuCache = new Dictionary<int, Control>();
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
		/// <summary>
		/// 
		/// </summary>
		public void Initialize()
		{
			try
			{
				bool bSuccess = false;

				//Manager Init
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

		#endregion

		#region class public

		#endregion

		#region  event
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

			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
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

					case (int)eMainMenu.Local_PrivilegeRight: return null;

					case (int)eMainMenu.ComputerMgr: return null;

					case (int)eMainMenu.Setting: return null;

					default:
						return null;
				}
			}
			catch (Exception)
			{
				return null;
			}
		}
		#endregion

		#region class utility
		/// <summary>
		/// 
		/// </summary>
		private void lbl_title_MouseDown(object sender, MouseEventArgs e)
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
		private void lbl_title_MouseUp(object sender, MouseEventArgs e)
		{
			mouseDown = false;
		}
		/// <summary>
		/// 
		/// </summary>
		private void lbl_title_MouseMove(object sender, MouseEventArgs e)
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



		private void button6_Click(object sender, EventArgs e)
		{
			//Label m_lb_test = new Label();

			//m_lb_test.Location = new Point(225, 100);
			//m_lb_test.Text = "TEST";

			////UserRights Nuget
			//UserRights userrights = new UserRights();
			//var a = UserRights.Get();





			//SetPassWordComplexity(true);


		}


		/*	Test

/// <summary>
/// 
/// </summary>
private void SetPassWordComplexity(bool bComplex)
{
	try
	{
		string sProjectPath = System.Environment.CurrentDirectory;
		string tempPath = Path.Combine(sProjectPath, "exportBackup.inf");
		string dbPath = Path.Combine(sProjectPath, "secedit.sdb");

		// 1. 현재 정책 export
		RunProcess("secedit", $"/export /cfg \"{tempPath}\"");

		// 2. 파일 읽기
		var lines = File.ReadAllLines(tempPath).ToList();

		bool bfound = false;


		for (int i = 0; i < lines.Count; i++)
		{
			//암호 복잡성 만족 - PasswordComplexity
			if (lines[i].Trim().StartsWith("PasswordComplexity"))
			{
				//lines[i] = $"PasswordComplexity = {(bComplex ? 1 : 0)}";
				//found = true;
				break;
			}
			//암호 최소 길이 
		}


		int iIndex = 0;

		string sPasswordComplexity = lines.FirstOrDefault(x => x.Contains("PasswordComplexity"));
		iIndex = lines.IndexOf(sPasswordComplexity);

		sPasswordComplexity = sPasswordComplexity.Replace("= 0", "= 1");  //적용 되는 것 확인완료 
		lines[iIndex] = sPasswordComplexity;



		//ReWrite
		File.WriteAllLines(tempPath, lines);

		// 4. 다시 적용
		RunProcess("secedit", $"/configure /db \"{dbPath}\" /cfg \"{tempPath}\" /areas SECURITYPOLICY");


	}
	catch (Exception ex)
	{

		throw;
	}
}
/// <summary>
/// 
/// </summary>
private void RunProcess(string file, string args)
{
	try
	{

		Process p = new Process();
		p.StartInfo.FileName = file;
		p.StartInfo.Arguments = args;
		p.StartInfo.Verb = "runas"; // 관리자 권한
		p.StartInfo.UseShellExecute = true;
		p.Start();

		p.WaitForExit();
	}
	catch (Exception)
	{

		throw;
	}
}

*/
	}
}
