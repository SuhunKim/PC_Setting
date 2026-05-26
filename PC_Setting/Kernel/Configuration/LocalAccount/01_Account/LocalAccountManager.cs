using System;
using System.Management;

namespace PC_Setting
{
	public class LocalAccountManager
	{
		#region class member

		#endregion

		#region class properties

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

		#endregion

		#region class public
		/// <summary>
		/// 
		/// </summary>
		public clLocalAccount GetCurrentStatus()
		{
			clLocalAccount model = new clLocalAccount();

			try
			{
				// 1. Administrator 계정 확인 (SID -500 추적)
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%-500'"))
				{
					foreach (ManagementObject user in searcher.Get())
					{
						string name = user["Name"]?.ToString() ?? "";
						string upperName = name.ToUpper();

						// 검사: ADM, ADMIN, ROOT 포함 여부 확인
						bool isSecure = !upperName.Contains("ADMIN") &&
														!upperName.Contains("ADM") &&
														!upperName.Contains("ROOT");

						model.PolicyMap[eLocalAccountPolicy.AdministratorRename] = new AccountPolicyItem
						{
							DisplayName = "Administrator 계정 이름",
							CurrentValue = name,
							StandardValue = "ADM, ADMIN, root 미포함 (권장: APS)",
							IsSecure = isSecure
						};
					}
				}

				// 2. Guest 계정 확인 (SID -501 추적)
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_UserAccount WHERE LocalAccount = True AND SID LIKE '%-501'"))
				{
					foreach (ManagementObject user in searcher.Get())
					{
						bool isDisabled = (bool)(user["Disabled"] ?? false);

						model.PolicyMap[eLocalAccountPolicy.GuestAccountDisable] = new AccountPolicyItem
						{
							DisplayName = "Guest 계정 상태",
							CurrentValue = isDisabled ? "사용 안 함" : "사용 중",
							StandardValue = "계정 사용 안 함",
							IsSecure = isDisabled
						};
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}

			return model;
		}

		#endregion

	}
}
