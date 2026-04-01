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
	public partial class GroupBoxCheck : UserControl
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
		public string _numValue
		{
			get
			{
				return m_numericUD.Value.ToString();
			}
			set
			{
				m_numericUD.Value = Convert.ToInt32(value);
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public Color _BackColor
		{
			get
			{
				return this.BackColor;
			}
			set
			{
				this.BackColor = value;
			}
		}

		#endregion
		public GroupBoxCheck()
		{
			InitializeComponent();
		}
	}
}
