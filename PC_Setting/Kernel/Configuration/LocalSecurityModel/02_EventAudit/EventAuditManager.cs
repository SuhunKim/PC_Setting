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
		}
		/// <summary>
		/// 
		/// </summary>
		private string GetAuditKRName(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditAccountManage: return "계정 관리";
				case eEventAudit.AuditAccountLogon: return "계정 로그온";
				case eEventAudit.AuditLogonEvents: return "로그온";
				case eEventAudit.AuditPolicyChange: return "정책 변경";
				case eEventAudit.AuditSystemEvents: return "시스템 이벤트";


				//N/A
				case eEventAudit.AuditObjectAccess: return "개체 액세스";
				case eEventAudit.AuditPrivilegeUse: return "권한 사용";
				case eEventAudit.AuditDSAccess: return "DS 액세스";
				case eEventAudit.AuditProcessTracking: return "세부 추적";
			}

			return string.Empty;
		}
		private string GetAuditGuid(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditObjectAccess:
					return "{6997984A-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditAccountManage:
					return "{6997984E-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditAccountLogon:
					return "{69979850-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditPrivilegeUse:
					return "{6997984B-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditDSAccess:
					return "{6997984F-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditSystemEvents:
					return "{0CCE9214-69AE-11D9-BED3-505054503030}";
				//return "{69979848-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditLogonEvents:
					return "{69979849-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditPolicyChange:
					return "{6997984D-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditProcessTracking:
					return "{6997984C-797A-11D9-BED3-505054503030}";
			}

			return string.Empty;
		}
		private void ApplySystemAudit(string success, string failure)
		{
			ProcessStartInfo psi =new ProcessStartInfo();

			psi.FileName = "auditpol.exe";

			psi.Arguments ="/set /category:\"시스템\" " +"/success:" + success +" /failure:" + failure;
			//psi.Arguments = "/set /category:\"" + guid + "\" /success:" + success + " /failure:" + failure;

			psi.Verb = "runas";
			psi.UseShellExecute = true;
			psi.CreateNoWindow = true;
			psi.WindowStyle =
					ProcessWindowStyle.Hidden;

			using (Process proc = Process.Start(psi))
			{
				proc.WaitForExit();

				System.Diagnostics.Debug.WriteLine("System ExitCode = " + proc.ExitCode);
			}
		}
		#endregion

		#region class public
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

							//if (line.Contains("시스템") || line.Contains("System"))
							//{

							//	break;
							//}

							if (line.Contains(krName))
							{
								int val = 0;
								if (line.Contains("성공")) val |= 2;
								if (line.Contains("실패")) val |= 1;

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

		/// <summary>
		/// 
		/// </summary>
		//public bool SetAuditPolicy(clEventAudit model, List<eEventAudit> enabledList)
		//{
		//	string arguments = "/set /category:\"{69979849-797A-11D9-BED3-505054503030}\" /success:enable /failure:enable";

		//	ProcessStartInfo psi = new ProcessStartInfo
		//	{
		//		FileName = "auditpol.exe",
		//		Arguments = arguments,
		//		Verb = "runas", // UAC 관리자 권한 상승 요청
		//		UseShellExecute = true, // Verb="runas"를 사용하기 위해 필수
		//		WindowStyle = ProcessWindowStyle.Hidden // 콘솔 창 숨김
		//	};
		//	try
		//	{
		//		Console.WriteLine("보안 정책 수정을 시도합니다...");

		//		using (Process process = Process.Start(psi))
		//		{
		//			process.WaitForExit(); // 명령어 실행이 끝날 때까지 대기

		//			// ExitCode가 0이면 성공
		//			if (process.ExitCode == 0)
		//			{
		//				Console.WriteLine("성공: '계정 로그온 이벤트 감사' 정책이 수정되었습니다.");
		//			}
		//			else
		//			{
		//				Console.WriteLine($"실패: 정책을 수정하지 못했습니다. (종료 코드: {process.ExitCode})");
		//				Console.WriteLine("프로그램이 관리자 권한으로 실행되었는지 확인하세요.");
		//			}
		//		}
		//	}
		//	catch (System.ComponentModel.Win32Exception)
		//	{
		//		// 사용자가 UAC 권한 상승 프롬프트에서 '아니요'를 누른 경우
		//		Console.WriteLine("작업 취소: 관리자 권한이 필요합니다.");
		//	}
		//	catch (Exception ex)
		//	{
		//		Console.WriteLine($"오류 발생: {ex.Message}");
		//	}

		//	Console.ReadLine();

		//	return true;
		//}
		public bool SetAuditPolicy(clEventAudit model, List<eEventAudit> enabledList)
		{
			bool result = true;

			try
			{
				foreach (eEventAudit type in enabledList)
					//foreach (eEventAudit type in Enum.GetValues(typeof(eEventAudit)))
				{
					int value;
					if (!model.AuditItems.ContainsKey(type))
					{

						value = 0;
						continue;
					}
					else
					{
						value = model.AuditItems[type];
					}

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

					if (type == eEventAudit.AuditSystemEvents)
					{
						ApplySystemAudit(success, failure);
					}
					else
					{
						string guid = GetAuditGuid(type);

						ProcessStartInfo psi =new ProcessStartInfo();

						psi.FileName = "auditpol.exe";

						psi.Arguments ="/set /category:\"" + guid +"\" /success:" + success +" /failure:" + failure;

						psi.Verb = "runas";
						psi.UseShellExecute = true;
						psi.CreateNoWindow = true;
						psi.WindowStyle = ProcessWindowStyle.Hidden;

						using (Process proc = Process.Start(psi))
						{
							proc.WaitForExit();
						}
					}
					
					//	string guid = GetAuditGuid(type);

					//if (string.IsNullOrEmpty(guid))
					//	continue;

					//string arguments = "/set /category:\"" + guid + "\" /success:" + success + " /failure:" + failure;

					//ProcessStartInfo psi =
					//	new ProcessStartInfo
					//	{
					//		FileName = "auditpol.exe",
					//		Arguments = arguments,
					//		Verb = "runas",
					//		UseShellExecute = true,
					//		CreateNoWindow = true,
					//		WindowStyle = ProcessWindowStyle.Hidden
					//	};

					//using (Process process =Process.Start(psi))
					//{
					//	process.WaitForExit();

					//	if (process.ExitCode != 0 )
					//	{
					//		result = false;

					//		System.Diagnostics.Debug.WriteLine("Audit Fail : " + type.ToString() + " ExitCode=" + process.ExitCode);
					//	}
					//	if (process.ExitCode == 0)
					//	{
					//		result = true;

					//		System.Diagnostics.Debug.WriteLine("Audit Success : " + type.ToString() + " ExitCode=" + process.ExitCode);
					//	}
					//}
				}
			}
			catch (Exception ex)
			{
				result = false;

				System.Diagnostics.Debug.WriteLine("SetAuditPolicy Error : " + ex.Message);
			}

			return result;
		}
		#endregion
	}
}
