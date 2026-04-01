using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Kornic.BlockControlFoundation;
using LocalSecurityEditor;

namespace PC_Setting
{
	public partial class MainForm : Form
	{
		#region class member
		// System Access
		public int m_iPasswordComplexity { get; set; }
		public int m_iMinimumPasswordLength { get; set; }

		// Event Audit
		public int m_iAuditAccountManage { get; set; }
		public int m_iAuditAccountLogon { get; set; }
		public int m_iAuditLogonEvents { get; set; }
		public int m_iAuditPolicyChange { get; set; }
		public int m_iAuditSystemEvents { get; set; }

		// Privilege Rights
		public string m_sSeSecurityPrivilege { get; set; }
		public string m_sSeNetworkLogonRight { get; set; }
		public string m_sSeInteractiveLogonRight { get; set; }
		public string m_sSeShutdownPrivilege { get; set; }
		public string m_sSeRemoteShutdownPrivilege { get; set; }
		public string m_sSeTakeOwnershipPrivilege { get; set; }
		public string m_sSeAuditPrivilege { get; set; }

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public MainForm()
		{
			InitializeComponent();
		}
		/// <summary>
		/// 
		/// </summary>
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

		private void OnSubMenuClicked(object sender, EventArgs e)
		{

		}

		private void button6_Click(object sender, EventArgs e)
		{
			Label m_lb_test = new Label();

			m_lb_test.Location = new Point(225, 100);
			m_lb_test.Text = "TEST";

			//UserRights Nuget
			UserRights userrights = new UserRights();
			var a = UserRights.Get();
			
			



			SetPassWordComplexity(true);


		}
		/// <summary>
		/// 
		/// </summary>
		private void SetPassWordComplexity(bool bComplex)
		{
			try
			{
				string sProjectPath = System.Environment.CurrentDirectory;
				string tempPath = Path.Combine(sProjectPath, "exportBackup.inf");
				string dbPath = Path.Combine(sProjectPath, "secedit.sdb");

				// 1. 현재 정책 export
				RunProcess("secedit", $"/export /cfg \"{tempPath}\"");

				// 2. 파일 읽기
				var lines = File.ReadAllLines(tempPath).ToList();

				bool bfound = false;


				for (int i = 0; i < lines.Count; i++)
				{
					//암호 복잡성 만족 - PasswordComplexity
					if (lines[i].Trim().StartsWith("PasswordComplexity"))
					{
						//lines[i] = $"PasswordComplexity = {(bComplex ? 1 : 0)}";
						//found = true;
						break;
					}
					//암호 최소 길이 
				}


				int iIndex = 0;
				
				string sPasswordComplexity = lines.FirstOrDefault(x => x.Contains("PasswordComplexity"));
				iIndex = lines.IndexOf(sPasswordComplexity);

				sPasswordComplexity = sPasswordComplexity.Replace("= 0", "= 1");	//적용 되는 것 확인완료 
				lines[iIndex] = sPasswordComplexity;



				//ReWrite
				File.WriteAllLines(tempPath, lines);

				// 4. 다시 적용
				RunProcess("secedit", $"/configure /db \"{dbPath}\" /cfg \"{tempPath}\" /areas SECURITYPOLICY");


			}
			catch (Exception ex )
			{

				throw;
			}		
		}
		/// <summary>
		/// 
		/// </summary>
		private void RunProcess(string file, string args)
		{
			try
			{

			Process p = new Process();
			p.StartInfo.FileName = file;
			p.StartInfo.Arguments = args;
			p.StartInfo.Verb = "runas"; // 관리자 권한
			p.StartInfo.UseShellExecute = true;
			p.Start();

			p.WaitForExit();
			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
