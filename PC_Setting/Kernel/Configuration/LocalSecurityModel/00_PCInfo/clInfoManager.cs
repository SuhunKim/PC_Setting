using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC_Setting
{
	public class clInfoManager
	{
		#region class member
		private string m_sOSversionInfo;
		#endregion

		#region class properties

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public clInfoManager()
		{

		}
		/// <summary>
		/// 
		/// </summary>
		public bool Initialize()
		{
			try
			{
				bool bSuccess = true;

				string os = Environment.OSVersion.ToString();
				if (os is null)
				{
					bSuccess = false;
				}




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

		#endregion
	}
}
