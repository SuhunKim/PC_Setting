using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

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
		private clEventAudit m_eventAutitcl;
		#endregion

		#region class property
		public clEventAudit EventAudit
		{
			get
			{
				return m_eventAutitcl;
			}
		}
		#endregion

		#region class initialize
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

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
		//private bool ConvertAuditType(string sName, out eEventAudit type)
		//{
		//	foreach (eEventAudit item in Enum.GetValues(typeof(eEventAudit)))
		//	{
		//		string sKRName = GetAuditKRName(item);

		//		if (sKRName.Trim().Equals(sName.Trim()))        //if (sKRName.Contains(sName))
		//		{
		//			type = item;

		//			return true;
		//		}
		//	}

		//	type = eEventAudit.AuditObjectAccess;

		//	return false;
		//}
		private List<string> GetSubCategoryList(
			eEventAudit type)
		{
			List<string> list =
				new List<string>();

			switch (type)
			{
				case eEventAudit.AuditObjectAccess:

					list.Add("파일 시스템");
					list.Add("레지스트리");
					list.Add("커널 개체");

					break;

				case eEventAudit.AuditAccountManage:

					list.Add("사용자 계정 관리");
					list.Add("보안 그룹 관리");

					break;

				case eEventAudit.AuditAccountLogon:

					list.Add("자격 증명 유효성 검사");

					break;

				case eEventAudit.AuditPrivilegeUse:

					list.Add("민감한 권한 사용");

					break;

				case eEventAudit.AuditDSAccess:

					list.Add("디렉터리 서비스 액세스");

					break;

				case eEventAudit.AuditSystemEvents:

					list.Add("보안 상태 변경");
					list.Add("시스템 무결성");

					break;

				case eEventAudit.AuditLogonEvents:

					list.Add("로그온");
					list.Add("로그오프");

					break;

				case eEventAudit.AuditPolicyChange:

					list.Add("감사 정책 변경");

					break;

				case eEventAudit.AuditProcessTracking:

					list.Add("프로세스 생성");

					break;
			}

			return list;
		}   /// <summary>
				/// 
				/// </summary>
		private string GetAuditPolName(eEventAudit type)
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
		private string GetAuditKRName(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditObjectAccess: return "개체 액세스";
				case eEventAudit.AuditAccountManage: return "계정 관리";
				case eEventAudit.AuditAccountLogon: return "계정 로그온";
				case eEventAudit.AuditPrivilegeUse: return "권한 사용";
				case eEventAudit.AuditDSAccess: return "DS 액세스";
				case eEventAudit.AuditSystemEvents: return "시스템";
				case eEventAudit.AuditLogonEvents: return "로그온";
				case eEventAudit.AuditPolicyChange: return "정책 변경";
				case eEventAudit.AuditProcessTracking: return "세부 추적";
			}

			return string.Empty;
		}
		private string GetAuditGuid(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditObjectAccess: return "{69174300-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditAccountManage: return "{69174305-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditAccountLogon: return "{69174302-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditPrivilegeUse: return "{69174303-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditDSAccess: return "{69174304-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditSystemEvents: return "{69174306-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditLogonEvents: return "{69174301-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditPolicyChange: return "{69174307-0328-11D0-A547-00A0C9223196}";
				case eEventAudit.AuditProcessTracking: return "{69174308-0328-11D0-A547-00A0C9223196}";
			}
			return string.Empty;
		}
		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public bool SetAuditPolicy(clEventAudit model, List<eEventAudit> enabledList)
		{
			bool result = true;

			try
			{
				// 1. secpol.msc가 실제로 읽어오는 로컬 GPO 템플릿 경로 찾기
				string sysDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
				string gpoDir = Path.Combine(sysDir, @"GroupPolicy\Machine\Microsoft\Windows NT\SecEdit");
				string gpoPath = Path.Combine(gpoDir, "GptTmpl.inf");


				if (!Directory.Exists(gpoDir))
				{
					Directory.CreateDirectory(gpoDir);
				}


				List<string> lines = new List<string>();
				if (File.Exists(gpoPath))
				{
					lines = File.ReadAllLines(gpoPath, Encoding.Unicode).ToList();
				}
				else
				{
					lines.Add("[Unicode]");
					lines.Add("Unicode=yes");
					lines.Add("[Version]");
					lines.Add("signature=\"$CHICAGO$\"");
					lines.Add("Revision=1");
				}

				List<string> newLines = new List<string>();
				bool inAuditSection = false;

				foreach (string line in lines)
				{
					string trimLine = line.Trim();
					if (trimLine.StartsWith("["))
					{
						if (trimLine.Equals("[Event Audit]", StringComparison.OrdinalIgnoreCase))
						{
							inAuditSection = true;
							continue; 
						}
						else
						{
							inAuditSection = false;
						}
					}

					if (!inAuditSection)
					{
						newLines.Add(line);
					}
				}


				newLines.Add("[Event Audit]");
				foreach (eEventAudit ekey in enabledList)
				{
					if (!model.AuditItems.ContainsKey(ekey)) continue;

					int value = model.AuditItems[ekey];
					newLines.Add(string.Format("{0}={1}", ekey.ToString(), value));
				}


				File.WriteAllLines(gpoPath, newLines, Encoding.Unicode);


				ProcessStartInfo psi = new ProcessStartInfo();
				psi.FileName = "secedit.exe";

				psi.Arguments = string.Format("/configure /cfg \"{0}\" /db \"{1}\\security\\database\\secedit.sdb\" /areas SECURITYPOLICY", gpoPath, Environment.GetEnvironmentVariable("WinDir"));
				psi.Verb = "runas";
				psi.UseShellExecute = true;
				psi.CreateNoWindow = true;
				psi.WindowStyle = ProcessWindowStyle.Hidden;

				using (Process proc = Process.Start(psi))
				{
					proc.WaitForExit();

					if (proc.ExitCode != 0 && proc.ExitCode != 1)
					{
						System.Diagnostics.Debug.WriteLine("secedit Failed, ExitCode: " + proc.ExitCode);
						result = false;
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine(ex.Message);
				result = false;
			}

			return result;
		}

		/// <summary>
		/// 
		/// </summary>

		public clEventAudit GetAuditPolicy()
		{
			clEventAudit model = new clEventAudit();
			foreach (eEventAudit item in Enum.GetValues(typeof(eEventAudit)))
				model.AuditItems[item] = 0;

			try
			{
				ProcessStartInfo psinfo = new ProcessStartInfo();

				string windir = Environment.GetEnvironmentVariable("WinDir");
				string sysnative = Path.Combine(windir, "Sysnative");
				string system32 = Path.Combine(windir, "System32");

				string auditPolPath = Directory.Exists(sysnative)
						? Path.Combine(sysnative, "auditpol.exe")
						: Path.Combine(system32, "auditpol.exe");

				psinfo.FileName = auditPolPath;
				psinfo.Arguments = "/get /category:*";

				psinfo.RedirectStandardOutput = true;
				psinfo.UseShellExecute = false;
				psinfo.CreateNoWindow = true;
				psinfo.StandardOutputEncoding = Encoding.GetEncoding(949);

				using (Process proc = Process.Start(psinfo))
				{
					if (proc == null) return model;

					string output = proc.StandardOutput.ReadToEnd();
					proc.WaitForExit();

					if (string.IsNullOrEmpty(output) || output.Contains("사용법:"))
					{
						psinfo.Arguments = "/c \"auditpol /get /subcategory:*\"";
						using (Process procSub = Process.Start(psinfo))
						{
							output = procSub.StandardOutput.ReadToEnd();
							procSub.WaitForExit();
						};
					}

					string[] lines = output.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

					var sortedTypes = Enum.GetValues(typeof(eEventAudit))
							.Cast<eEventAudit>()
							.OrderByDescending(t => GetAuditKRName(t).Length)
							.ToList();

					foreach (string rawLine in lines)
					{
						string line = rawLine.Trim();

						foreach (eEventAudit type in sortedTypes)
						{
							string krName = GetAuditKRName(type);

							if (line.Contains(krName))
							{
								int val = 0;
								if (line.Contains("성공")) val |= 1;
								if (line.Contains("실패")) val |= 2;

								model.AuditItems[type] = val;

								break;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine(ex.Message);
			}

			m_eventAutitcl = model;
			return model;
		}



		#endregion
	}
}
