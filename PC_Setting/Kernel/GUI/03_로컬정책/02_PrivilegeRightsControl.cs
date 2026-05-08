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
	public partial class PrivilegeRightsControl : UserControl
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
		public PrivilegeRightsManager PrivilegeRightsManager
		{
			get
			{
				return MainForm.PrivilegeRightsManager;
			}
		}
		#endregion

		#region class initialize
		public PrivilegeRightsControl()
		{
			InitializeComponent();
		}
		public bool Initialize()
		{
			try
			{
				//InfoManager.InfoDataChanged += OnInfoChangeEvent;

				//Initial_AuditRows();

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		#endregion

		#region class private
		private void UpdateUI(clPrivilegeRights data)
		{
			// 예: 리스트뷰 항목 갱신
			// listView1.Items.Clear();
			foreach (var entry in data.RightsMap)
			{
				var item = new ListViewItem(entry.Key.ToString());
				item.SubItems.Add(entry.Value.AssignedUsers);
				item.BackColor = entry.Value.IsSecure ? Color.LightGreen : Color.LightPink;
				// listView1.Items.Add(item);
			}
		}

		#endregion

		#region class public

		#endregion

		#region event
		private void OnCheckClick(object sender, EventArgs e)
		{
			// 1. 데이터 가져오기 (Manager 호출)
			var resultModel = PrivilegeRightsManager.GetCurrentRights();

			// 2. UI 갱신 (ListView나 Grid 등에 데이터 뿌리기)
			UpdateUI(resultModel);
		}

		#endregion


	}
}
