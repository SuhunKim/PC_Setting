using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace PC_Setting
{
	public class SystemAccessManager
	{
		//암호 정책		[System Access]
		//	암호는 복잡성을 만족해야함(사용)		"PasswordComplexity"
		//최소 암호 길이(8문자)									"MinimumPasswordLength"


		#region class member
		// System Access
		clPasswordPolicy m_PasswordPolicy;
		#endregion

		#region class property
		public int m_iPasswordComplexity { get; set; }
		public int m_iMinimumPasswordLength { get; set; }

		#endregion

		#region class initialize
		public SystemAccessManager()
		{

		}
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

				//this.InfoDataChanged += OnInfodataChanged;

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
		private int GetIntValue(string line)
		{
			string[] split = line.Split('=');

			if (split.Length < 2)
				return 0;

			int value;

			if (int.TryParse(split[1].Trim(), out value))
				return value;

			return 0;
		}
		private bool SetMinPasswordLength(int length)
		{
			try
			{
				ProcessStartInfo processstartinfo = new ProcessStartInfo();

				processstartinfo.FileName = "cmd.exe";
				processstartinfo.Arguments = "/c net accounts /minpwlen:" + length;
				processstartinfo.Verb = "runas";
				processstartinfo.CreateNoWindow = true;
				processstartinfo.UseShellExecute = true;

				Process proc = Process.Start(processstartinfo);

				proc.WaitForExit();

				return proc.ExitCode == 0;
			}
			catch
			{
				return false;
			}
		}
		private bool SetPasswordComplexity(bool enabled)
		{
			try
			{
				string tempFile =
						Path.Combine(
								Path.GetTempPath(),
								"pwdcomplex.inf");

				StringBuilder sb =new StringBuilder();

				sb.AppendLine("[Unicode]");
				sb.AppendLine("Unicode=yes");
				sb.AppendLine("[System Access]");
				sb.AppendLine("PasswordComplexity = " +(enabled ? "1" : "0"));

				File.WriteAllText(tempFile,sb.ToString(),Encoding.Unicode);

				ProcessStartInfo processstartinfo =new ProcessStartInfo();

				processstartinfo.FileName = "cmd.exe";
				processstartinfo.Arguments ="/c secedit /configure /db secedit.sdb /cfg \"" +tempFile +"\" /areas SECURITYPOLICY";
				processstartinfo.Verb = "runas";
				processstartinfo.CreateNoWindow = true;
				processstartinfo.UseShellExecute = true;

				Process proc = Process.Start(processstartinfo);

				proc.WaitForExit();

				return proc.ExitCode == 0;
			}
			catch
			{
				return false;
			}
		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public clPasswordPolicy GetPasswordPolicy()
		{
			string tempFile = Path.Combine(Path.GetTempPath(),"policy.inf");

			ProcessStartInfo psi = new ProcessStartInfo();

			psi.FileName = "cmd.exe";
			psi.Arguments = "/c secedit /export /cfg \"" + tempFile + "\"";
			psi.CreateNoWindow = true;
			psi.UseShellExecute = false;

			Process proc = Process.Start(psi);
			proc.WaitForExit();

			string[] lines = File.ReadAllLines(tempFile);

			clPasswordPolicy model = new clPasswordPolicy();

			foreach (string line in lines)
			{
				if (line.StartsWith("MinimumPasswordLength"))   //최소 암호 길이
				{
					model.MinPasswordLength = GetIntValue(line);
				}
				else if (line.StartsWith("PasswordComplexity"))  //암호는 복잡성을 만족해야 함
				{
					model.PasswordComplexityEnabled =
							GetIntValue(line) == 1;
				}
				//else if (line.StartsWith("MaximumPasswordAge"))
				//{
				//	model.MaxPasswordAge = GetIntValue(line);
				//}
				//else if (line.StartsWith("MinimumPasswordAge"))
				//{
				//	model.MinPasswordAge = GetIntValue(line);
				//}
				//else if (line.StartsWith("PasswordHistorySize"))
				//{
				//	model.PasswordHistoryCount =
				//			GetIntValue(line);
				//}
			}

			return model;
		}
		/// <summary>
		/// 
		/// </summary>
		public bool SetPasswordPolicy(clPasswordPolicy model)
		{
			try
			{
				bool bSetLength =
			 SetMinPasswordLength(
					 model.MinPasswordLength);

				bool bSetComplexity =
						SetPasswordComplexity(
								model.PasswordComplexityEnabled);

				return bSetLength && bSetComplexity;
			}
			catch (Exception)
			{

				throw;
			}
		}

		#endregion


	}
}
