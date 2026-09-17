using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace PC_Setting
{
	/// <summary>
	/// LocalSecurityModel 매니저들이 secedit export 용으로 생성하는 임시파일 중
	/// 강제 종료 등으로 삭제되지 못하고 남은 잔여 파일을 앱 시작 시 정리한다.
	/// </summary>
	internal static class TempFileCleanup
	{
		private const string DEF_TEMP_FILE_PREFIX = "PCSetting_";

		// 이번 수정 이전에 고정 파일명으로 생성되던 레거시 파일들
		private static readonly string[] DEF_LEGACY_TEMP_FILE_NAMES = { "policy.inf", "priv_dump.inf" };
		private const string DEF_LEGACY_CWD_FILE_NAME = "security.inf";

		public static void SweepOrphanedTempFiles()
		{
			try
			{
				string tempDir = Path.GetTempPath();

				var candidates = Directory.EnumerateFiles(tempDir, DEF_TEMP_FILE_PREFIX + "*.inf")
					.Concat(DEF_LEGACY_TEMP_FILE_NAMES.Select(name => Path.Combine(tempDir, name)));

				foreach (string file in candidates)
					DeleteQuietly(file);

				DeleteQuietly(Path.Combine(Environment.CurrentDirectory, DEF_LEGACY_CWD_FILE_NAME));
			}
			catch (Exception ex)
			{
				Debug.WriteLine("[TempFileCleanup] sweep failed: " + ex.Message);
			}
		}

		private static void DeleteQuietly(string path)
		{
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
					Debug.WriteLine("[TempFileCleanup] swept: " + path);
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine("[TempFileCleanup] failed to delete " + path + ": " + ex.Message);
			}
		}
	}
}
