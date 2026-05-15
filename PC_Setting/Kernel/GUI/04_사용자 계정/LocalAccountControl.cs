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
	public partial class LocalAccountControl : UserControl, IMenuPage
	{
		#region class member
		private MainForm m_mainControl;
		#endregion

		#region class properties
		public MainForm MainForm
		{
			get { return m_mainControl; }
			set { m_mainControl = value; }
		}

		public LocalAccountManager LocalAccountManager
		{
			get { return MainForm.LocalAccountManager; }
		}
		#endregion

		#region class initialize
		public LocalAccountControl()
		{
			InitializeComponent();
		}
		public bool Initiailze()
		{
			try
			{
				bool bSuccess = true;



				return bSuccess;
			}
			catch (Exception)
			{

				return false;
			}
		}
		#endregion

		#region class private

		/// <summary>
		/// 
		/// </summary>
		private void RefreshData()
		{



		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshData();
		}
		#endregion

	}
}
