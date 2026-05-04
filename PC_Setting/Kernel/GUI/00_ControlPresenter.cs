using System;

namespace PC_Setting
{
	class ControlPresenter
	{
		#region class member
		private MainForm m_mainform;

		private UserInforControl m_controlUserInfo;
		private AccountPolicyControl m_controlUserAccountPolicy;
		private EventAuditControl m_controlUserEventAudit;
		private PrivilegeRightsControl m_controlPrivilegeRights;
		#endregion

		#region class properties
		public UserInforControl UserInforControl
		{
			get
			{
				return m_controlUserInfo;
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
				m_controlUserAccountPolicy = new AccountPolicyControl();
				m_controlUserAccountPolicy.MainForm = m_mainform;

				// 02 Local Policy
				m_controlUserEventAudit = new EventAuditControl();
				m_controlUserEventAudit.MainForm = m_mainform;

				m_controlPrivilegeRights = new PrivilegeRightsControl();
				m_controlPrivilegeRights.MainForm = m_mainform;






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
