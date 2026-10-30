using System;
using System.Collections.Generic;

namespace PC_Setting
{
	public class clPCInfo
	{
		#region class member

		#endregion

		#region class properties

		public string OSVersion
		{
			get;
			set;
		}
		public List<string> MacAddress
		{
			get;
			set;
		}
		public bool IsFDeskInstalled
		{
			get;
			set;
		}
		public bool IsEPSInstalled
		{
			get;
			set;
		}
		public bool IsV3Installed
		{
			get;
			set;
		}

		public string FDeskVersion
		{
			get;
			set;
		}
		/// <summary>EPS 키워드에 일치한 설치 프로그램 이름</summary>
		public List<string> EPSPrograms
		{
			get;
			set;
		} = new List<string>();
		/// <summary>V3 키워드에 일치한 설치 프로그램 이름</summary>
		public List<string> V3Programs
		{
			get;
			set;
		} = new List<string>();
		public clWindowsUpdateInfo Updateinfo
		{
			get; set;
		}
		public DateTime lastUpdateCheckTime
		{
			get;
			set;
		}
		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public

		#endregion
	}

	public class clWindowsUpdateInfo
	{
		public bool IsUpToDate { get; set; }
		public int UpdateCount { get; set; }
		public bool IsSuccess { get; set; }
		public string Message { get; set; }
	}

	public class WindowsUpdateChecker
	{
		public clWindowsUpdateInfo CheckUpdates()
		{
			clWindowsUpdateInfo result = new clWindowsUpdateInfo();

			try
			{
				Type t = Type.GetTypeFromProgID("Microsoft.Update.Session");

				if (t == null)
				{
					result.IsSuccess = false;
					result.Message = "Windows Update API 접근 실패";
					return result;
				}

				dynamic session = Activator.CreateInstance(t);
				dynamic searcher = session.CreateUpdateSearcher();


				dynamic searchResult = searcher.Search("IsInstalled=0");

				int count = searchResult.Updates.Count;

				result.UpdateCount = count;
				result.IsUpToDate = (count == 0);
				result.IsSuccess = true;
			}
			catch (Exception ex)
			{
				result.IsSuccess = false;
				result.Message = ex.Message;
				result.UpdateCount = -1;
			}

			return result;
		}
	}
}
