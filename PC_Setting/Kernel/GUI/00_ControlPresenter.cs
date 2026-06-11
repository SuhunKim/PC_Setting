using System;

namespace PC_Setting
{
public	class ControlPresenter
	{
		#region class member
		private MainForm m_mainform;

		private BasicControl m_controlBasic;

		private UserInfoControl m_controlUserInfo;
		private PasswordPolicyControl m_controlPasswordPolicy;
		private EventAuditControl m_controlEventAudit;

		private PrivilegeRightsControl m_controlPrivilegeRights;

		private LocalAccountControl m_LocalAccountControl;

		private EventLogPolicyControl m_EventLogPolicyControl;

		private NetworkSecurityControl m_NetworkSecurityControl;
		private NetBIOSsettingControl m_NetBIOSsettingControl;

		private SettingsControl m_settingsControl;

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
		public UserInfoControl UserInforControl
		{
			get
			{
				return m_controlUserInfo;
			}
		}
		/// <summary>
		/// 암호 정책
		/// </summary>
		public PasswordPolicyControl PasswordPolicyControl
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
				return m_controlEventAudit;
			}
		}

		public PrivilegeRightsControl PrivilegeRightsControl
		{
			get
			{
				return m_controlPrivilegeRights;
			}
		}
		public LocalAccountControl LocalAccountControl
		{
			get
			{
				return m_LocalAccountControl;
			}
		}
		public EventLogPolicyControl EventLogPolicyControl
		{
			get
			{
				return m_EventLogPolicyControl;
			}
		}
		public NetworkSecurityControl NetworkSecurityControl
		{
			get
			{
				return m_NetworkSecurityControl;
			}
		}
		public NetBIOSsettingControl NetBIOSsettingControl
		{
			get
			{
				return m_NetBIOSsettingControl;
			}
		}
		public SettingsControl SettingsControl
		{
			get
			{
				return m_settingsControl;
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

				m_controlBasic = new BasicControl();
				m_controlBasic.MainForm = m_mainform;
				bInitial &= m_controlBasic.Initialize();


				// 00 PC Info
				m_controlUserInfo = new UserInfoControl();
				m_controlUserInfo.MainForm = m_mainform;
				bInitial &= m_controlUserInfo.Initialize();


				// 01 Password Policy
				m_controlPasswordPolicy = new PasswordPolicyControl();
				m_controlPasswordPolicy.MainForm = m_mainform;
				bInitial &= m_controlPasswordPolicy.Initialize();

				// Local Policy - Event Audit
				m_controlEventAudit = new EventAuditControl();
				m_controlEventAudit.MainForm = m_mainform;
				bInitial &= m_controlEventAudit.Initialize();

				// Local Policy - Privilege Rights
				m_controlPrivilegeRights = new PrivilegeRightsControl();
				m_controlPrivilegeRights.MainForm = m_mainform;
				bInitial &= m_controlPrivilegeRights.Initialize();

				// Local Account 
				m_LocalAccountControl = new LocalAccountControl();
				m_LocalAccountControl.MainForm = m_mainform;
				bInitial &= m_LocalAccountControl.Initialize();

				m_EventLogPolicyControl = new EventLogPolicyControl();
				m_EventLogPolicyControl.MainForm = m_mainform;
				bInitial &= m_EventLogPolicyControl.Initialize();

				m_NetworkSecurityControl = new NetworkSecurityControl();
				m_NetworkSecurityControl.MainForm = m_mainform;
				bInitial &= m_NetworkSecurityControl.Initialize();

				m_NetBIOSsettingControl = new NetBIOSsettingControl();
				m_NetBIOSsettingControl.MainForm = m_mainform;
				bInitial &= m_NetBIOSsettingControl.Initialize();

				m_settingsControl = new SettingsControl();
				m_settingsControl.MainForm = m_mainform;
				bInitial &= m_settingsControl.Initialize();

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

	public interface IMenuPage
	{
		/// <summary>
		/// menu 선택 시 호출되는 함수
		/// </summary>
		void OnMenuSelected();

	}
}