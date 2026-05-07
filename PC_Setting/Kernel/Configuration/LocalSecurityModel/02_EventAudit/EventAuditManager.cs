using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace PC_Setting
{
	public class EventAuditManager
	{
		//감사 정책			[Event Audit]
		//0 = 없음 / 1 = 성공 / 2 = 실패 / 3 = 성공 + 실패

		//계정 관리 감사						성공/실패 AuditAccountManage = 3
		//계정 로그온 이벤트 감사   성공/실패 AuditAccountLogon = 3
		//로그온 이벤트 감사				성공/실패 AuditLogonEvents = 3
		//정책 변경 감사						성공      AuditPolicyChange = 1
		//시스템 이벤트 감사				성공      AuditSystemEvents = 1

		//계정 관리 감사 성공/실패 AuditAccountManage = 3
		//계정 로그온 이벤트 감사   성공/실패 AuditAccountLogon = 3
		//로그온 이벤트 감사 성공/실패 AuditLogonEvents = 3
		//정책 변경 감사 성공         AuditPolicyChange = 1
		//시스템 이벤트 감사 성공      AuditSystemEvents = 1


		#region class member
		private clEventAudit m_eventAutidcl;
		private Dictionary<eEventAudit, int> m_hashEventAudit;

		#endregion

		#region class property
		public clEventAudit EventAudit
		{
			get
			{
				return m_eventAutidcl;
			}
		}
		#endregion

		#region class initialize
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
		private bool ConvertAuditType(string sName,out eEventAudit type)
		{
			foreach (eEventAudit item in Enum.GetValues(typeof(eEventAudit)))
			{
				string sKRName =GetAuditKRName(item);

				if (sKRName.Trim().Equals(sName.Trim()))        //if (sKRName.Contains(sName))
				{
					type = item;

					return true;
				}
			}

			type = eEventAudit.AuditObjectAccess;

			return false;
		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public bool SetAuditPolicy(clEventAudit model, List<eEventAudit> enabledList)
		{
			bool result = true;

			foreach (eEventAudit ekey in enabledList)
			{
				if (!model.AuditItems.ContainsKey(ekey))
					continue;

				int value = model.AuditItems[ekey];

				string success = "disable";
				string failure = "disable";

				switch (value)
				{
					case 1:
						success = "enable";
						break;

					case 2:
						failure = "enable";
						break;

					case 3:
						success = "enable";
						failure = "enable";
						break;
				}

				try
				{
					ProcessStartInfo psi = new ProcessStartInfo();

					psi.FileName = "cmd.exe";
					psi.Arguments = "/c auditpol /set /subcategory:\"" + ekey + "\" /success:" + success + " /failure:" + failure;
					psi.Verb = "runas";
					psi.UseShellExecute = true;
					psi.CreateNoWindow = true;

					Process proc = Process.Start(psi);

					proc.WaitForExit();

					if (proc.ExitCode != 0)
						result = false;
				}
				catch
				{
					result = false;
				}
			}

			return result;
		}
		/// <summary>
		/// 
		/// </summary>
		public clEventAudit GetAuditPolicy()
		{
			clEventAudit model = new clEventAudit();

			try
			{
				ProcessStartInfo psinfo = new ProcessStartInfo();

				psinfo.FileName = "cmd.exe";
				psinfo.Arguments = "/c auditpol /get /category:*";

				psinfo.RedirectStandardOutput = true;
				psinfo.StandardOutputEncoding =
					Encoding.Default;

				psinfo.UseShellExecute = false;
				psinfo.CreateNoWindow = true;

				Process proc = Process.Start(psinfo);

				string output = proc.StandardOutput.ReadToEnd();

				proc.WaitForExit();

				string[] lines = output.Split('\n');

				eEventAudit currentType = eEventAudit.AuditObjectAccess;

				bool hasCurrentType = false;

				string a = lines.FirstOrDefault(x => x.Contains("개체 액세스"));
				List<string> ss = lines.ToList();

				foreach (string raw in lines)
				{
					string line = raw.Trim();

					if (string.IsNullOrEmpty(line))
						continue;

					eEventAudit type;

					if (ConvertAuditType(line, out type))
					{
						currentType = type;

						hasCurrentType = true;

						if (!model.AuditItems.ContainsKey(type))
						{
							model.AuditItems[type] = 0;
						}

						continue;
					}




					if (!hasCurrentType)
						continue;

					bool success =
						line.Contains("성공") ||
						line.Contains("Success");

					bool failure =
						line.Contains("실패") ||
						line.Contains("Failure");

					int value = model.AuditItems[currentType];

					if (success)
					{
						value |= 1;
					}

					if (failure)
					{
						value |= 2;
					}

					model.AuditItems[currentType] = value;
				}
			}
			catch
			{

			}

			m_eventAutidcl = model;

			return model;
		}
		/// <summary>
		/// 
		/// </summary>
		public string GetAuditPolName(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditObjectAccess:
					return "Object Access";

				case eEventAudit.AuditAccountManage:
					return "Account Management";

				case eEventAudit.AuditAccountLogon:
					return "Account Logon";

				case eEventAudit.AuditPrivilegeUse:
					return "Privilege Use";

				case eEventAudit.AuditDSAccess:
					return "DS Access";

				case eEventAudit.AuditSystemEvents:
					return "System";

				case eEventAudit.AuditLogonEvents:
					return "Logon/Logoff";

				case eEventAudit.AuditPolicyChange:
					return "Policy Change";

				case eEventAudit.AuditProcessTracking:
					return "Detailed Tracking";
			}

			return string.Empty;
		}
		/// <summary>
		/// 
		/// </summary>
		public string GetAuditKRName(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditObjectAccess:
					return "개체 액세스";											 //return "개체 액세스 감사";

				case eEventAudit.AuditAccountManage:
					return "계정 관리";											  //return "계정 관리 감사";

				case eEventAudit.AuditAccountLogon:
					return "계정 로그온 이벤트";							 //return "계정 로그온 이벤트 감사";

				case eEventAudit.AuditPrivilegeUse:
					return "권한 사용";												//return "권한 사용 감사";

				case eEventAudit.AuditDSAccess:
					return "디렉터리 서비스 액세스";					      //return "디렉터리 서비스 액세스 감사";

				case eEventAudit.AuditSystemEvents:
					return "시스템 이벤트";									//return "시스템 이벤트 감사";

				case eEventAudit.AuditLogonEvents:
					return "로그온 이벤트";									//return "로그온 이벤트 감사";

				case eEventAudit.AuditPolicyChange:
					return "정책 변경";												//return "정책 변경 감사";

				case eEventAudit.AuditProcessTracking:			
					return "프로세스 추적";									  //return "프로세스 추적 감사";
			}

			return string.Empty;
		}
		#endregion
	}
}
