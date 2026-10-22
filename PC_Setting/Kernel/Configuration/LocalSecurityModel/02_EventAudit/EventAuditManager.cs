using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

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

		#region native
		[StructLayout(LayoutKind.Sequential)]
		private struct AUDIT_POLICY_INFORMATION
		{
			public Guid AuditSubCategoryGuid;
			public uint AuditingInformation;
			public Guid AuditCategoryGuid;
		}

		private const uint POLICY_AUDIT_EVENT_SUCCESS = 0x1;
		private const uint POLICY_AUDIT_EVENT_FAILURE = 0x2;

		[DllImport("advapi32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.U1)]
		private static extern bool AuditQuerySystemPolicy(Guid[] pSubCategoryGuids, uint dwPolicyCount, out IntPtr ppAuditPolicy);

		[DllImport("advapi32.dll")]
		private static extern void AuditFree(IntPtr buffer);
		#endregion

		#region class private
		/// <summary>
		/// 범주 값을 대표하는 서브카테고리 GUID (OS 언어와 무관)
		/// </summary>
		/// <remarks>
		/// 기존에는 auditpol /get /category:* 의 한글 출력에서 범주명(계정 관리 등)이 포함된 줄마다
		/// 값을 덮어써서, 범주명이 포함된 "마지막 줄"의 서브카테고리 값이 범주 값이 되었다.
		/// 한글 Windows에서의 결과를 그대로 유지하기 위해 그 서브카테고리를 GUID로 직접 읽는다.
		/// DS 액세스 / 세부 추적은 범주명이 포함된 서브카테고리 줄이 없어 항상 0이었으므로 그대로 둔다.
		/// </remarks>
		private string GetAuditSubCategoryGuid(eEventAudit type)
		{
			switch (type)
			{
				case eEventAudit.AuditAccountManage:
					return "{0CCE9235-69AE-11D9-BED3-505054503030}";   //사용자 계정 관리

				case eEventAudit.AuditAccountLogon:
					return "{0CCE9241-69AE-11D9-BED3-505054503030}";   //기타 계정 로그온 이벤트

				case eEventAudit.AuditLogonEvents:
					return "{0CCE921C-69AE-11D9-BED3-505054503030}";   //기타 로그온/로그오프 이벤트

				case eEventAudit.AuditPolicyChange:
					return "{0CCE9234-69AE-11D9-BED3-505054503030}";   //기타 정책 변경 이벤트

				case eEventAudit.AuditSystemEvents:
					return "{0CCE9214-69AE-11D9-BED3-505054503030}";   //기타 시스템 이벤트

				case eEventAudit.AuditObjectAccess:
					return "{0CCE9227-69AE-11D9-BED3-505054503030}";   //기타 개체 액세스 이벤트

				case eEventAudit.AuditPrivilegeUse:
					return "{0CCE9228-69AE-11D9-BED3-505054503030}";   //중요한 권한 사용

				//N/A (기존에도 항상 0)
				case eEventAudit.AuditDSAccess:
				case eEventAudit.AuditProcessTracking:
					return string.Empty;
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
					return "{69979848-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditLogonEvents:
					return "{69979849-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditPolicyChange:
					return "{6997984D-797A-11D9-BED3-505054503030}";

				case eEventAudit.AuditProcessTracking:
					return "{6997984C-797A-11D9-BED3-505054503030}";
			}

			return string.Empty;
		}
		private bool ApplySystemAudit(string success, string failure)
		{
			string guid = GetAuditGuid(eEventAudit.AuditSystemEvents);

			ProcessStartInfo psi =new ProcessStartInfo();

			psi.FileName = "auditpol.exe";

			psi.Arguments = "/set /category:\"" + guid + "\" /success:" + success + " /failure:" + failure;

			psi.Verb = "runas";
			psi.UseShellExecute = true;
			psi.CreateNoWindow = true;
			psi.WindowStyle =
					ProcessWindowStyle.Hidden;

			using (Process proc = Process.Start(psi))
			{
				proc.WaitForExit();

				System.Diagnostics.Debug.WriteLine("System ExitCode = " + proc.ExitCode);

				return proc.ExitCode == 0;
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
				//auditpol 출력은 OS 언어(및 콘솔 코드 페이지)에 따라 지역화되므로 문자열 대신
				//서브카테고리 GUID로 시스템 감사 정책을 직접 조회한다.
				Dictionary<Guid, eEventAudit> guidMap = new Dictionary<Guid, eEventAudit>();

				foreach (eEventAudit item in Enum.GetValues(typeof(eEventAudit)))
				{
					string guid = GetAuditSubCategoryGuid(item);
					if (string.IsNullOrEmpty(guid)) continue;

					guidMap[new Guid(guid)] = item;
				}

				Guid[] guids = new Guid[guidMap.Count];
				guidMap.Keys.CopyTo(guids, 0);

				IntPtr buffer;
				if (!AuditQuerySystemPolicy(guids, (uint)guids.Length, out buffer))
				{
					System.Diagnostics.Debug.WriteLine("AuditQuerySystemPolicy Error : " + Marshal.GetLastWin32Error());
				}
				else
				{
					try
					{
						int size = Marshal.SizeOf(typeof(AUDIT_POLICY_INFORMATION));

						for (int i = 0; i < guids.Length; i++)
						{
							AUDIT_POLICY_INFORMATION info = (AUDIT_POLICY_INFORMATION)Marshal.PtrToStructure(
									new IntPtr(buffer.ToInt64() + (long)i * size), typeof(AUDIT_POLICY_INFORMATION));

							eEventAudit type;
							if (!guidMap.TryGetValue(info.AuditSubCategoryGuid, out type)) continue;

							//기존 값 체계 유지 : 성공 = 2 / 실패 = 1 / 성공 + 실패 = 3
							int val = 0;
							if ((info.AuditingInformation & POLICY_AUDIT_EVENT_SUCCESS) != 0) val |= 2;
							if ((info.AuditingInformation & POLICY_AUDIT_EVENT_FAILURE) != 0) val |= 1;

							model.AuditItems[type] = val;
						}
					}
					finally
					{
						AuditFree(buffer);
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
							failure = "enable";
							break;

						case 2:
							success = "enable";
							break;

						case 3:
							success = "enable";
							failure = "enable";
							break;
					}

					if (type == eEventAudit.AuditSystemEvents)
					{
						if (!ApplySystemAudit(success, failure))
						{
							result = false;
						}
					}
					else
					{
						string guid = GetAuditGuid(type);

						if (string.IsNullOrEmpty(guid))
						{
							result = false;
							continue;
						}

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

							if (proc.ExitCode != 0)
							{
								result = false;

								System.Diagnostics.Debug.WriteLine("Audit Fail : " + type.ToString() + " ExitCode=" + proc.ExitCode);
							}
						}
					}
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
