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
	public partial class GroupBoxRadio : UserControl
	{
		#region class property
		/// <summary>
		/// 
		/// </summary>
		public string _GroupboxText
		{
			get
			{
				return m_gbSetting1.Text;
			}
			set
			{
				m_gbSetting1.Text = value;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public string _IncludeText
		{
			get
			{
				return m_checkbox1.Text;
			}
			set
			{
				m_checkbox1.Text = value;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public bool _IncludeCheckValue
		{
			get
			{
				return m_checkbox1.Checked;
			}
			set
			{
				m_checkbox1.Checked = value;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public string _RadioText_1
		{
			get
			{
				return m_radioBtn1.Text;
			}
			set
			{
				m_radioBtn1.Text = value;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public string _RadioText_2
		{
			get
			{
				return m_radioBtn2.Text;
			}
			set
			{
				m_radioBtn2.Text = value;
			}
		}

		#endregion
		public GroupBoxRadio()
		{
			InitializeComponent();
		}
	}
}
