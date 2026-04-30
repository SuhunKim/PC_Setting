using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC_Setting
{
	public class clSystemAccessMgr
	{
		//암호 정책		[System Access]
		//	암호는 복잡성을 만족해야함(사용)		"PasswordComplexity"
		//최소 암호 길이(8문자)									"MinimumPasswordLength"


		#region class member
		// System Access
		public int m_iPasswordComplexity { get; set; }
		public int m_iMinimumPasswordLength { get; set; }
		#endregion

		#region class property

		#endregion

		#region class initialize
		public clSystemAccessMgr()
		{

		}
		public void Initialize()
		{

		}
		#endregion

		#region class private

		#endregion

		#region class public

		#endregion


	}
}
