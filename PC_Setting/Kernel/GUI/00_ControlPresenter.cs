using System;

namespace PC_Setting
{
	class ControlPresenter
	{
		#region class member
		private MainForm m_mainform;

		private BasicControl m_controlBasic;

		private UserInforControl m_controlUserInfo;
		private PasswordPolicyControl m_controlPasswordPolicy;
		private EventAuditControl m_controlUserEventAudit;

		private PrivilegeRightsControl m_controlPrivilegeRights;
		#endregion

		#region class properties
		/// <summary>
		/// BasicControl
		/// </summary>
		public BasicControl BasicControl
		{
			get
			{
				return m_controlBasic;
			}
		}
		/// <summary>
		/// PC Info
		/// </summary>
		public UserInforControl UserInforControl
		{
			get
			{
				return m_controlUserInfo;
			}
		}
		/// <summary>
		/// 암호 정책
		/// </summary>
		public PasswordPolicyControl AccountPolicyControl
		{
			get
			{
				return m_controlPasswordPolicy;
			}
		}
		/// <summary>
		/// 로컬 정책
		/// </summary>
		public EventAuditControl EventAuditControl
		{
			get
			{
				return m_controlUserEventAudit;
			}
		}

		public PrivilegeRightsControl PrivilegeRightsControl
		{
			get
			{
				return m_controlPrivilegeRights;
			}
		}
		#endregion

		#region class initialize
		public ControlPresenter(MainForm mainform)
		{
			m_mainform = mainform;
		}
		public bool Initialize()
		{
			try
			{
				bool bSuccess = false;

				bSuccess = Initialize_Control();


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
		private bool Initialize_Control()
		{
			try
			{
				bool bSuccess = true;
				bool bInitial = true;

				// 00 PC Info
				m_controlUserInfo = new UserInforControl();
				m_controlUserInfo.MainForm = m_mainform;
				bInitial &= m_controlUserInfo.Initialize();


				// 01 Password Policy
				m_controlPasswordPolicy = new PasswordPolicyControl();
				m_controlPasswordPolicy.MainForm = m_mainform;
				bInitial &= m_controlPasswordPolicy.Initialize();

				// 02 Local Policy
				m_controlUserEventAudit = new EventAuditControl();
				m_controlUserEventAudit.MainForm = m_mainform;
				//bInitial &= m_controlUserEventAudit.Initialize();

				m_controlPrivilegeRights = new PrivilegeRightsControl();
				m_controlPrivilegeRights.MainForm = m_mainform;
				//bInitial &= m_controlPrivilegeRights.Initialize();






				return bSuccess;
			}
			catch (Exception)
			{
				return false;
			}
		}
		#endregion

		#region class private

		#endregion

		#region class public

		#endregion

	}
}
