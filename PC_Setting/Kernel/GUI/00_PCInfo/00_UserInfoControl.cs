using Kornic.BlockControlFoundation;
using System;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class UserInforControl : UserControl
	{
		#region class member
		private DateTime m_lastUpdateCheckTime;

		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainForm;
		#endregion

		#region class properties

		/// <summary>
		/// 
		/// </summary>
		public MainForm MainForm
		{
			get
			{
				return m_mainForm;
			}
			set
			{
				m_mainForm = value;
			}
		}
		public InfoManager InfoManager
		{
			get
			{
				return MainForm.InfoManager;
			}

		}



		#endregion

		#region class initialize
		public UserInforControl()
		{
			InitializeComponent();
		}

		public bool Initialize()
		{
			try
			{


				InfoManager.InfoDataChanged += OnInfoChangeEvent;

				return true;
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

		public void RefreshPCinfo()
		{
			try
			{
				clPCInfo pcinfo = InfoManager.GetPCInfo();

				CrossThread.LabelCrossThread(m_lbOS, pcinfo.OSVersion);ㅊ
				CrossThread.LabelCrossThread(m_lbMacAddr, string.Join(" / ", pcinfo.MacAddress));

				if (m_lastUpdateCheckTime == null)
				{
					CrossThread.LabelCrossThread(m_lbUpdate, "업데이트 확인 필요.");
				}
				else
				{
					CrossThread.LabelCrossThread(m_lbUpdate, pcinfo.LastUpdate);
					//m_lastUpdateCheckTime
				}

				CrossThread.LabelCrossThread(m_lbfDesk, pcinfo.IsFDeskInstalled.ToString());
				CrossThread.LabelCrossThread(m_lbEPS, pcinfo.IsEPSInstalled.ToString());
				CrossThread.LabelCrossThread(m_lbV3, pcinfo.IsV3Installed.ToString());
			}
			catch (Exception)
			{

				throw;
			}
		}
		#endregion

		#region event method
		private void OnInfoChangeEvent()
		{
			try
			{
				RefreshPCinfo();
			}
			catch (Exception)
			{

			}
		}
		private void OnInformationClick(object sender, EventArgs e)
		{
			try
			{
				RefreshPCinfo();
			}
			catch (Exception)
			{

			}
		}


		#endregion
	}
}
