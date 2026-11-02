using System.Collections.Generic;

namespace PC_Setting
{
	public class clPasswordPolicy
	{
		#region class member

		#endregion

		#region class properties
		public int MinPasswordLength { get; set; }

		public int MaxPasswordAge { get; set; }

		public int MinPasswordAge { get; set; }

		public bool PasswordComplexityEnabled { get; set; }

		public int PasswordHistoryCount { get; set; }

		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public
		/// <summary>최소 암호 길이: 8자 이상이면 안전</summary>
		public bool IsMinLengthSecure { get { return MinPasswordLength >= 8; } }

		/// <summary>최대 암호 사용 기간: 1~90일(0은 만료 없음)이면 안전</summary>
		public bool IsMaxAgeSecure { get { return MaxPasswordAge > 0 && MaxPasswordAge <= 90; } }

		/// <summary>최소 암호 사용 기간: 1일 이상이면 안전</summary>
		public bool IsMinAgeSecure { get { return MinPasswordAge >= 1; } }

		/// <summary>최근 암호 기억: 1개 이상이면 안전</summary>
		public bool IsHistorySecure { get { return PasswordHistoryCount >= 1; } }
		#endregion
	}
	public class CompareResult
	{
		public bool IsChanged { get; set; }
		public List<string> ChangedItems { get; set; }
		public CompareResult()
		{
			ChangedItems = new List<string>();
		}
	}
}