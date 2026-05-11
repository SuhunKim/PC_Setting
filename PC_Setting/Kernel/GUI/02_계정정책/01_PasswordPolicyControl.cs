using Kornic.BlockControlFoundation;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class PasswordPolicyControl : UserControl, IMenuPage
	{
		#region class member

		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainControl;

		private bool m_bSelectedComplexity;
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
		public PasswordPolicyManager PasswordPolicyManager
		{
			get
			{
				return MainForm.PasswordPolicyManager;
			}

		}
		#endregion

		#region class initialize
		public PasswordPolicyControl()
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
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private bool IsLocalSecurityPolicyRunning()
		{
			Process[] list = Process.GetProcessesByName("secpol");

			return list.Length > 0;
		}
		private bool IsSecurityPolicyEditorRunning()
		{
			Process[] list =
					Process.GetProcessesByName("mmc");

			foreach (Process p in list)
			{
				try
				{
					string title =
							p.MainWindowTitle.ToLower();

					if (title.Contains("로컬 보안 정책") ||
							title.Contains("local security policy"))
					{
						return true;
					}
				}
				catch
				{

				}
			}

			return false;
		}


		#endregion

		#region class public
		public void RefreshPasswordPolicy()
		{
			try
			{
				clPasswordPolicy model = PasswordPolicyManager.GetPasswordPolicy();

				int ilength = model.MinPasswordLength;
				bool bComplexity = model.PasswordComplexityEnabled;

				CrossThread.NumericUpDownCrossThread(m_numericPasswordLen, ilength);

				if (bComplexity)
				{
					CrossThread.RadioButtonCrossThread(m_radioComplexity, true);

				}
				else
				{
					CrossThread.RadioButtonCrossThread(m_radioComplexityNotuse, true);
				}
				//CrossThread.LabelCrossThread(m_lbMaxPasswordAge,		model.MaxPasswordAge.ToString());
				//CrossThread.LabelCrossThread(m_lbMinPasswordAge,		model.MinPasswordAge.ToString());
				//CrossThread.LabelCrossThread(m_lbHistory, model.PasswordHistoryCount.ToString());

			}
			catch (Exception ex)
			{

			}
		}
		public void OnMenuSelected()
		{
			RefreshPasswordPolicy();
		}
		#endregion

		#region event
		/// <summary>
		/// 
		/// </summary>
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshPasswordPolicy();
		}
		private void OnSaveClick(object sender, EventArgs e)
		{

			try
			{
				clPasswordPolicy newclModel =new clPasswordPolicy();
				newclModel.MinPasswordLength =Convert.ToInt32(m_numericPasswordLen.Value);
				newclModel.PasswordComplexityEnabled =m_radioComplexity.Checked;
				
				CompareResult compare =PasswordPolicyManager.ComparePolicy(PasswordPolicyManager.GetPasswordPolicy(), newclModel);

				if (!compare.IsChanged)
				{
					MessageBox.Show("변경된 항목이 없습니다.");
					return;
				}

				//실행 중인 창 확인
				if (IsLocalSecurityPolicyRunning() || IsSecurityPolicyEditorRunning())
				{
					MessageBox.Show(
							"로컬 보안 정책 창이 열려 있습니다.\n닫은 후 다시 시도해주세요.");

					return;
				}

				newclModel.MinPasswordLength = Convert.ToInt32(m_numericPasswordLen.Text);
				newclModel.PasswordComplexityEnabled = m_radioComplexity.Checked;

				bool bApply = PasswordPolicyManager.SetPasswordPolicy(newclModel);

				if (bApply)
				{
					MessageBox.Show("적용 완료");

					RefreshPasswordPolicy();
				}
				else
				{
					MessageBox.Show("적용 실패");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		#endregion

	}
}
