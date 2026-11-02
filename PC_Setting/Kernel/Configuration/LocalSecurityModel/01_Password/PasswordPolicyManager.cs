using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace PC_Setting
{
	public class PasswordPolicyManager
	{
		//암호 정책		[System Access]
		//암호는 복잡성을 만족해야함(사용)		"PasswordComplexity"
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
		public PasswordPolicyManager()
		{
			m_PasswordPolicy = new clPasswordPolicy();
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
		/// <summary>
		/// 최소 암호 길이
		/// </summary>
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
		/// <summary>
		/// 암호 복잡성
		/// </summary>
		private bool SetPasswordComplexity(bool enabled)
		{
			string path = Path.Combine(Path.GetTempPath(), "PCSetting_" + Path.GetRandomFileName() + ".inf");
			string sdbPath = Path.Combine(Path.GetTempPath(), "PCSetting_" + Path.GetRandomFileName() + ".sdb");

			try
			{
				// 1. 현재 정책 export
				ProcessStartInfo exportPsi = new ProcessStartInfo();

				exportPsi.FileName = "cmd.exe";
				exportPsi.Arguments = "/c secedit /export /cfg \"" + path + "\"";
				exportPsi.Verb = "runas";
				exportPsi.CreateNoWindow = true;
				exportPsi.UseShellExecute = true;

				Process exportProc = Process.Start(exportPsi);

				exportProc.WaitForExit();

				if (!File.Exists(path))
					return false;

				// 2. 파일 수정
				string text = File.ReadAllText(path, Encoding.Unicode);

				text = Regex.Replace(text, @"PasswordComplexity\s*=\s*\d", "PasswordComplexity = " + (enabled ? "1" : "0"));

				File.WriteAllText(path, text, Encoding.Unicode);

				// 3. 다시 적용
				ProcessStartInfo importPsi = new ProcessStartInfo();

				importPsi.FileName = "cmd.exe";
				importPsi.Arguments = "/c secedit /configure /db \"" + sdbPath + "\" /cfg \"" + path + "\" /areas SECURITYPOLICY";
				importPsi.Verb = "runas";
				importPsi.CreateNoWindow = true;
				importPsi.UseShellExecute = true;

				Process importProc = Process.Start(importPsi);

				importProc.WaitForExit();

				return importProc.ExitCode == 0;
			}
			catch
			{
				return false;
			}
			finally
			{
				try
				{
					if (File.Exists(path))
						File.Delete(path);
				}
				catch { }

				try
				{
					if (File.Exists(sdbPath))
						File.Delete(sdbPath);
				}
				catch { }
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
			string tempFile = Path.Combine(Path.GetTempPath(), "PCSetting_" + Path.GetRandomFileName() + ".inf");
			clPasswordPolicy clmodel = new clPasswordPolicy();

			try
			{
				ProcessStartInfo psi = new ProcessStartInfo();

				psi.FileName = "cmd.exe";
				psi.Arguments = "/c secedit /export /cfg \"" + tempFile + "\"";
				psi.CreateNoWindow = true;
				psi.UseShellExecute = false;

				Process proc = Process.Start(psi);

				if (proc == null)
					return clmodel;

				proc.WaitForExit();

				if (!File.Exists(tempFile))
					return clmodel;

				string[] lines = File.ReadAllLines(tempFile);

				foreach (string line in lines)
				{
					if (line.StartsWith("MinimumPasswordLength"))   //최소 암호 길이
					{
						clmodel.MinPasswordLength = GetIntValue(line);
						m_PasswordPolicy.MinPasswordLength = clmodel.MinPasswordLength;
					}
					else if (line.StartsWith("PasswordComplexity"))  //암호는 복잡성을 만족해야 함
					{
						clmodel.PasswordComplexityEnabled = GetIntValue(line) == 1;
						m_PasswordPolicy.PasswordComplexityEnabled = clmodel.PasswordComplexityEnabled;
					}
					else if (line.StartsWith("MaximumPasswordAge"))  //최대 암호 사용 기간 (-1 = 만료 없음 → 0으로 표시)
					{
						clmodel.MaxPasswordAge = Math.Max(0, GetIntValue(line));
					}
					else if (line.StartsWith("MinimumPasswordAge"))  //최소 암호 사용 기간
					{
						clmodel.MinPasswordAge = Math.Max(0, GetIntValue(line));
					}
					else if (line.StartsWith("PasswordHistorySize"))  //최근 암호 기억
					{
						clmodel.PasswordHistoryCount = Math.Max(0, GetIntValue(line));
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine("GetPasswordPolicy Error: " + ex.Message);
			}
			finally
			{
				try
				{
					if (File.Exists(tempFile))
						File.Delete(tempFile);
				}
				catch { }
			}

			return clmodel;
		}
		/// <summary>
		/// 
		/// </summary>
		public bool SetPasswordPolicy(clPasswordPolicy model)
		{
			return SetPasswordPolicy(model, true, true);
		}

		/// <summary>
		/// 설정 화면에서 비활성화한 항목은 applyMinLen/applyComplexity를 false로 넘겨
		/// 해당 시스템 명령 자체를 실행하지 않도록 한다(막아둔 항목 무수정 보장).
		/// </summary>
		public bool SetPasswordPolicy(clPasswordPolicy model, bool applyMinLen, bool applyComplexity)
		{
			try
			{
				bool bSetLength = !applyMinLen || SetMinPasswordLength(model.MinPasswordLength);

				bool bSetComplexity = !applyComplexity || SetPasswordComplexity(model.PasswordComplexityEnabled);

				return bSetLength && bSetComplexity;
			}
			catch (Exception)
			{

				throw;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public CompareResult ComparePolicy(clPasswordPolicy oldvalue, clPasswordPolicy newvalue)
		{
			CompareResult result = new CompareResult();

			if (oldvalue.MinPasswordLength != newvalue.MinPasswordLength)
			{
				result.IsChanged = true;
				result.ChangedItems.Add("최소 암호 길이");
			}

			if (oldvalue.PasswordComplexityEnabled != newvalue.PasswordComplexityEnabled)
			{
				result.IsChanged = true;
				result.ChangedItems.Add("암호 복잡성");
			}

			return result;
		}
		#endregion


	}

}
