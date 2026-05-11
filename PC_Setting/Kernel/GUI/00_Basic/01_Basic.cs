using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public BasicControl()
		{
			InitializeComponent();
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
		#endregion

		#region class private
		private void Refresh()
		{
			//InfoManager.Refresh();
			//SystemAccessManager.Refresh();
			//EventAuditManager.Refresh();
			//PrivilegeRightsManager.Refresh();
		}
		#endregion

		#region class public
		public void OnMenuSelected()
		{
			Refresh();
		}
		#endregion
	}
}
