using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
		private bool ConvertAuditType(string sName, out eEventAudit type)
		{
			foreach (eEventAudit item in Enum.GetValues(typeof(eEventAudit)))
			{
				string sKRName = GetAuditKRName(item);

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
				string success = (value & 1) != 0 ? "enable" : "disable";
				string failure = (value & 2) != 0 ? "enable" : "disable";

				// [핵심] Enum 이름 대신 auditpol이 알아듣는 한글 명칭(또는 GUID)을 가져와야 함
				string categoryName = GetAuditKRName(ekey);

				try
				{
					ProcessStartInfo psi = new ProcessStartInfo();
					psi.FileName = "auditpol.exe"; // cmd.exe 거치지 않고 직접 호출이 더 안정적

					// 카테고리 명칭에 공백이 있을 수 있으므로 반드시 큰따옴표로 감쌉니다.
					psi.Arguments = $"/set /category:\"{categoryName}\" /success:{success} /failure:{failure}";

					psi.Verb = "runas";         // 관리자 권한 필수
					psi.UseShellExecute = true; // Verb="runas"를 위해 true 유지
					psi.CreateNoWindow = true;
					psi.WindowStyle = ProcessWindowStyle.Hidden;

					using (Process proc = Process.Start(psi))
					{
						proc.WaitForExit();
						if (proc.ExitCode != 0)
						{
							// 에러 발생 시 디버그 출력 (어떤 항목에서 에러 났는지 확인용)
							System.Diagnostics.Debug.WriteLine($"Failed: {categoryName}, ExitCode: {proc.ExitCode}");
							result = false;
						}
					}
				}
				catch (Exception ex)
				{
					System.Diagnostics.Debug.WriteLine(ex.Message);
					result = false;
				}
			}

			return result;
		}

		//public bool SetAuditPolicy(clEventAudit model, List<eEventAudit> enabledList)
		//{
		//	bool result = true;

		//	foreach (eEventAudit ekey in enabledList)
		//	{
		//		if (!model.AuditItems.ContainsKey(ekey))
		//			continue;

		//		int value = model.AuditItems[ekey];

		//		//string success = "disable";
		//		//string failure = "disable";

		//		//if (value == 3)
		//		//{
		//		//	success = "enable";
		//		//	failure = "enable";
		//		//}
		//		//else if (value == 1)
		//		//{
		//		//	success = "enable";
		//		//}
		//		//else if (value == 2)
		//		//{
		//		//	failure = "enable";
		//		//}
		//		string success = (value & 1) != 0 ? "enable" : "disable";
		//		string failure = (value & 2) != 0 ? "enable" : "disable";

		//		try
		//		{
		//			ProcessStartInfo psi = new ProcessStartInfo();

		//			psi.FileName = "cmd.exe";
		//			psi.Arguments = "/c auditpol /set /category:\"" + GetAuditKRName(ekey) + "\" /success:" + success + " /failure:" + failure;
		//			//psi.Arguments = "/c auditpol /set /category:\"" + ekey + "\" /success:" + success + " /failure:" + failure;
		//			psi.Verb = "runas";
		//			psi.UseShellExecute = true;
		//			psi.CreateNoWindow = true;

		//			Process proc = Process.Start(psi);

		//			proc.WaitForExit();

		//			if (proc.ExitCode != 0)
		//				result = false;
		//		}
		//		catch
		//		{
		//			result = false;
		//		}
		//	}

		//	return result;
		//}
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

				// 1. 리다이렉션 방지 경로 설정
				string windir = Environment.GetEnvironmentVariable("WinDir");
				string sysnative = Path.Combine(windir, "Sysnative");
				string system32 = Path.Combine(windir, "System32");

				// Sysnative 폴더가 존재하면(32비트로 실행 중이면) Sysnative 사용, 아니면 System32 사용
				string auditPolPath = Directory.Exists(sysnative)
						? Path.Combine(sysnative, "auditpol.exe")
						: Path.Combine(system32, "auditpol.exe");

				psinfo.FileName = auditPolPath;
				psinfo.Arguments = "/get /category:*"; // 또는 "/get /category:*"

				psinfo.RedirectStandardOutput = true;
				psinfo.UseShellExecute = false;
				psinfo.CreateNoWindow = true;
				psinfo.StandardOutputEncoding = Encoding.GetEncoding(949);

				using (Process proc = Process.Start(psinfo))
				{
					if (proc == null) return model;

					string output = proc.StandardOutput.ReadToEnd();
					proc.WaitForExit();

					// 디버깅용: 출력 결과가 비어있거나 도움말이면 바로 알림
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

					// 파싱 로직 부분 수정
					var sortedTypes = Enum.GetValues(typeof(eEventAudit))
							.Cast<eEventAudit>()
							.OrderByDescending(t => GetAuditKRName(t).Length) // 글자 수가 긴 것부터 정렬
							.ToList();

					foreach (string rawLine in lines)
					{
						string line = rawLine.Trim();

						foreach (eEventAudit type in sortedTypes)
						{
							string krName = GetAuditKRName(type);

							// 핵심: IndexOf나 Contains를 쓰되, '계정 로그온'이 '로그온'을 가로채지 않도록 긴 것부터 검사
							if (line.Contains(krName))
							{
								int val = 0;
								if (line.Contains("성공")) val |= 2;
								if (line.Contains("실패")) val |= 1;

								model.AuditItems[type] = val;

								// ★중요: 여기서 break를 해줘야 '계정 로그온'이 '로그온'에서 또 걸리지 않습니다.
								break;
							}
						}
					}
				}
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }

			m_eventAutidcl = model;
			return model;
		}


		//public clEventAudit GetAuditPolicy()
		//{
		//	clEventAudit model = new clEventAudit();

		//	try
		//	{
		//		ProcessStartInfo psinfo = new ProcessStartInfo();

		//		psinfo.FileName = "cmd.exe";
		//		psinfo.Arguments = "/c auditpol /get /category:*";

		//		psinfo.RedirectStandardOutput = true;
		//		psinfo.StandardOutputEncoding =
		//			Encoding.Default;

		//		psinfo.UseShellExecute = false;
		//		psinfo.CreateNoWindow = true;

		//		Process proc = Process.Start(psinfo);

		//		string output = proc.StandardOutput.ReadToEnd();

		//		proc.WaitForExit();

		//		string[] lines = output.Split('\n');

		//		eEventAudit currentType = eEventAudit.AuditObjectAccess;

		//		bool hasCurrentType = false;

		//		string a = lines.FirstOrDefault(x => x.Contains("개체 액세스"));
		//		List<string> ss = lines.ToList();

		//		foreach (string raw in lines)
		//		{
		//			string line = raw.Trim();

		//			if (string.IsNullOrEmpty(line))
		//				continue;

		//			eEventAudit type;

		//			if (ConvertAuditType(line, out type))
		//			{
		//				currentType = type;

		//				hasCurrentType = true;

		//				if (!model.AuditItems.ContainsKey(type))
		//				{
		//					model.AuditItems[type] = 0;
		//				}

		//				continue;
		//			}




		//			if (!hasCurrentType)
		//				continue;

		//			bool success =
		//				line.Contains("성공") ||
		//				line.Contains("Success");

		//			bool failure =
		//				line.Contains("실패") ||
		//				line.Contains("Failure");

		//			int value = model.AuditItems[currentType];

		//			if (success)
		//			{
		//				value |= 1;
		//			}

		//			if (failure)
		//			{
		//				value |= 2;
		//			}

		//			model.AuditItems[currentType] = value;
		//		}
		//	}
		//	catch
		//	{

		//	}

		//	m_eventAutidcl = model;

		//	return model;
		//}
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
				case eEventAudit.AuditObjectAccess:			return "개체 액세스";
				case eEventAudit.AuditAccountManage:		return "계정 관리";
				case eEventAudit.AuditAccountLogon:			return "계정 로그온";
				case eEventAudit.AuditPrivilegeUse:			return "권한 사용";
				case eEventAudit.AuditDSAccess:					return "DS 액세스";
				case eEventAudit.AuditSystemEvents:			return "시스템";
				case eEventAudit.AuditLogonEvents:			return "로그온/로그오프";
				case eEventAudit.AuditPolicyChange:			return "정책 변경";
				case eEventAudit.AuditProcessTracking:	return "세부 추적";
			}

			return string.Empty;
		}
		public string GetAuditGuid(eEventAudit type)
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
	}
}
