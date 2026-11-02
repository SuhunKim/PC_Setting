using System.Security.Principal;

namespace PC_Setting
{
	/// <summary>
	/// 현재 프로세스의 관리자 권한(상승) 여부 확인.
	/// secedit / AuditQuerySystemPolicy 처럼 관리자 권한이 있어야 조회되는 항목은
	/// 권한이 없을 때 기본값(0)을 돌려주므로, 화면에서 조회 실패와 실제 값을 구분하는 데 사용한다.
	/// </summary>
	public static class AdminHelper
	{
		public const string AdminRequiredMessage =
			"※ 관리자 권한이 필요합니다. 관리자 권한으로 다시 실행해 주세요. (조회 불가)";

		private static bool? m_isAdministrator;

		public static bool IsAdministrator
		{
			get
			{
				if (!m_isAdministrator.HasValue)
				{
					using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
					{
						m_isAdministrator = new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
					}
				}

				return m_isAdministrator.Value;
			}
		}
	}
}
