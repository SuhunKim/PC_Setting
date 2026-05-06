using Kornic.BlockControlFoundation;
using System;
using System.Threading.Tasks;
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
		/// <summary>
		/// async Update Check
		/// </summary>
		private async void OnInformationClick(object sender, EventArgs e)
		{
			try
			{
				CrossThread.LabelCrossThread(m_lbUpdate, "업데이트 확인 중...");

				button2.Enabled = false;

				clPCInfo pcinfo = new clPCInfo();
				pcinfo.Updateinfo	= await Task.Run(()=>{
					return InfoManager.GetLastUpdate();
				});

				button2.Enabled = true;	// Update 확인 버튼 Encable

				m_lastUpdateCheckTime = DateTime.Now;
				pcinfo.lastUpdateCheckTime = DateTime.Now;
				
				RefreshUpdateInfo();
			}
			catch (Exception)
			{

			}
		}
		/// <summary>
		/// 
		/// </summary>
		private void RefreshUpdateInfo()
		{
			string sLastUpdate = InfoManager.LastUpdateToString;

			if (sLastUpdate is null)
			{
				CrossThread.LabelCrossThread(m_lbUpdate, string.Empty);
			}
			else
			{
				CrossThread.LabelCrossThread(m_lbUpdate, sLastUpdate);
			}
		}


		#endregion

		#region class public

		public void RefreshPCinfo()
		{
			try
			{
				clPCInfo pcinfo = InfoManager.GetPCInfo();

				CrossThread.LabelCrossThread(m_lbOS, pcinfo.OSVersion);
				CrossThread.LabelCrossThread(m_lbMacAddr, string.Join(" / ", pcinfo.MacAddress));
				//update는 비동기로 이동
				CrossThread.LabelCrossThread(m_lbfDesk, pcinfo.IsFDeskInstalled ? "설치됨" : "미설치");
				CrossThread.LabelCrossThread(m_lbEPS, pcinfo.IsEPSInstalled ? "설치됨" : "미설치");
				CrossThread.LabelCrossThread(m_lbV3, pcinfo.IsV3Installed ? "설치됨" : "미설치");
				//CrossThread.LabelCrossThread(m_lbfDesk, pcinfo.IsFDeskInstalled.ToString());
				//CrossThread.LabelCrossThread(m_lbEPS, pcinfo.IsEPSInstalled.ToString());
				//CrossThread.LabelCrossThread(m_lbV3, pcinfo.IsV3Installed.ToString());
			}
			catch (Exception)
			{

				throw;
			}
		}
		#endregion

		#region event method
		/// <summary>
		/// 
		/// </summary>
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
		/// <summary>
		/// 
		/// </summary>
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshPCinfo();
		}
		#endregion
	}
}
