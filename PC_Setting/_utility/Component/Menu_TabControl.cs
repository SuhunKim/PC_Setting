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
	public partial class Menu_TabControl : UserControl
	{
		#region class member
		// System Access
		public int m_iPasswordComplexity { get; set; }
		public int m_iMinimumPasswordLength { get; set; }
		#endregion

		#region class property

		#endregion

		#region class initialize
		public Menu_TabControl()
		{
			InitializeComponent();
		}


		public void Initialize()
		{

		}
		#endregion

		#region class private

		#endregion

		#region class public

		#endregion

		private void OnMainMenuClicked(object sender, EventArgs e)
		{
			//Menu_Main menuMain = (Menu_Main)sender;
			Button button = (Button)sender;
			
			int iTag = Convert.ToInt32(button.Tag.ToString());



		}
	}
}
