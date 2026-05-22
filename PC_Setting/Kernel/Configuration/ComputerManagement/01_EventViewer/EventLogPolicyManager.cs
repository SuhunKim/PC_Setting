using System;
using System.Diagnostics.Eventing.Reader; // 이벤트 로그 구성을 읽기 위해 필수 추가
using System.IO;

namespace PC_Setting
{
	public class EventLogPolicyManager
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
		public clEventLogPolicy GetCurrentStatus()
		{
			clEventLogPolicy model = new clEventLogPolicy();

			try
			{
				using (EventLogConfiguration config = new EventLogConfiguration("Security"))
				{
					// 1. 상세 정보 추출
					string rawPath = config.LogFilePath;
					// %SystemRoot% 같은 환경 변수를 실제 C:\Windows 등으로 변환
					string expandedPath = Environment.ExpandEnvironmentVariables(rawPath);
					model.LogPath = expandedPath;

					// 최대 로그 크기 계산 (바이트 -> MB 변환) - 수정된 부분!
					double maxMb = config.MaximumSizeInBytes / 1024.0 / 1024.0;
					model.MaxSize = string.Format("{0:F2} MB", maxMb);


					// 2. 정책 상태 평가 (사진 속 라디오 버튼 상태)
					bool isSecure = (config.LogMode == EventLogMode.AutoBackup);

					string currentModeText = "";
					switch (config.LogMode)
					{
						case EventLogMode.AutoBackup:
							currentModeText = "로그 보관. 이벤트를 덮어쓰지 않음(A)";
							break;
						case EventLogMode.Circular:
							currentModeText = "필요한 경우 이벤트 덮어쓰기";
							break;
						case EventLogMode.Retain:
							currentModeText = "이벤트를 덮어쓰지 않음(수동으로 지우기)";
							break;
						default:
							currentModeText = "알 수 없는 설정";
							break;
					}

					model.PolicyMap[eEventLogPolicy.SecurityLogRetention] = new EventLogPolicyItem
					{
						//DisplayName = "보안 로그 최대 크기 도달 시 (SecurityLogRetention)",
						CurrentValue = currentModeText,
						StandardValue = "로그 보관. 이벤트를 덮어쓰지 않음(A)",
						IsSecure = isSecure
					};
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"EventLogPolicyManager 오류: {ex.Message}");
			}

			return model;
		}

		#endregion
	}
}