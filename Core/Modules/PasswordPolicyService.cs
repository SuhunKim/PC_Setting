using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace PC_Setting_AI
{
	public class PasswordPolicy
	{
		public int MinLength;
		public int MaxAge;            // 0 = 만료 없음
		public int MinAge;
		public int History;
		public bool Complexity;
		public bool Loaded;           // secedit 조회 성공 여부

		/// <summary>최소 암호 길이: 8자 이상이면 안전</summary>
		public bool MinLengthSecure { get { return MinLength >= 8; } }
		/// <summary>최대 암호 사용 기간: 1~90일(0은 만료 없음)이면 안전</summary>
		public bool MaxAgeSecure { get { return MaxAge > 0 && MaxAge <= 90; } }
		/// <summary>최소 암호 사용 기간: 1일 이상이면 안전</summary>
		public bool MinAgeSecure { get { return MinAge >= 1; } }
		/// <summary>최근 암호 기억: 1개 이상이면 안전</summary>
		public bool HistorySecure { get { return History >= 1; } }

		public PasswordPolicy Clone() { return (PasswordPolicy)MemberwiseClone(); }
	}

	/// <summary>암호 정책 (secedit 로 조회 / 최소 inf 로 적용)</summary>
	public static class PasswordPolicyService
	{
		public const string Menu = "PasswordPolicy";
		public const string Cat = "암호 정책";

		public static PasswordPolicy Get()
		{
			PasswordPolicy p = new PasswordPolicy();
			string tmp = AppPaths.TempInf();
			try
			{
				Proc.Result r = Proc.Run("secedit.exe", "/export /cfg \"" + tmp + "\" /areas SECURITYPOLICY");
				if (!File.Exists(tmp)) return p;

				foreach (string raw in File.ReadAllLines(tmp))
				{
					string line = raw.Trim();
					if (line.StartsWith("MinimumPasswordLength")) p.MinLength = IntValue(line);
					else if (line.StartsWith("PasswordComplexity")) p.Complexity = IntValue(line) == 1;
					else if (line.StartsWith("MaximumPasswordAge")) p.MaxAge = Math.Max(0, IntValue(line));   // -1 = 만료 없음 → 0
					else if (line.StartsWith("MinimumPasswordAge")) p.MinAge = Math.Max(0, IntValue(line));
					else if (line.StartsWith("PasswordHistorySize")) p.History = Math.Max(0, IntValue(line));
				}
				p.Loaded = true;
			}
			catch (Exception ex) { System.Diagnostics.Debug.WriteLine("PasswordPolicy.Get: " + ex.Message); }
			finally { AppPaths.DeleteQuietly(tmp); }
			return p;
		}

		private static int IntValue(string line)
		{
			string[] s = line.Split('=');
			int v;
			return s.Length >= 2 && int.TryParse(s[1].Trim(), out v) ? v : 0;
		}

		/// <summary>
		/// 지정한 항목만 적용한다. 요청하지 않은 항목은 inf 에 넣지 않으므로 시스템에서 변경되지 않는다.
		/// (전체 정책을 export→재적용하지 않고 필요한 키만 담은 최소 inf 를 사용한다.)
		/// </summary>
		public static FixResult Apply(PasswordPolicy p, bool minLen, bool complexity, bool maxAge, bool minAge, bool history)
		{
			if (!(minLen || complexity || maxAge || minAge || history)) return FixResult.Success("변경할 항목이 없습니다.");
			if (!AdminHelper.IsAdministrator) return FixResult.Fail("관리자 권한이 필요합니다.");

			string inf = AppPaths.TempInf();
			string sdb = Path.ChangeExtension(AppPaths.TempInf(), ".sdb");
			try
			{
				StringBuilder sb = new StringBuilder();
				sb.AppendLine("[Unicode]");
				sb.AppendLine("Unicode=yes");
				sb.AppendLine("[Version]");
				sb.AppendLine("signature=\"$CHICAGO$\"");
				sb.AppendLine("Revision=1");
				sb.AppendLine("[System Access]");
				if (minLen) sb.AppendLine("MinimumPasswordLength = " + p.MinLength);
				if (complexity) sb.AppendLine("PasswordComplexity = " + (p.Complexity ? 1 : 0));
				if (maxAge) sb.AppendLine("MaximumPasswordAge = " + (p.MaxAge <= 0 ? -1 : p.MaxAge));
				if (minAge) sb.AppendLine("MinimumPasswordAge = " + p.MinAge);
				if (history) sb.AppendLine("PasswordHistorySize = " + p.History);
				File.WriteAllText(inf, sb.ToString(), Encoding.Unicode);

				Proc.Result r = Proc.Run("secedit.exe", "/configure /db \"" + sdb + "\" /cfg \"" + inf + "\" /areas SECURITYPOLICY /quiet");
				if (!r.Ok) return FixResult.Fail("암호 정책 적용 실패: " + (r.Message.Length > 0 ? r.Message : "종료 코드 " + r.ExitCode));
				return FixResult.Success("암호 정책을 적용했습니다.");
			}
			catch (Exception ex) { return FixResult.Fail(ex.Message); }
			finally { AppPaths.DeleteQuietly(inf, sdb, Path.ChangeExtension(sdb, ".jfm"), sdb + ".jfm", Path.ChangeExtension(sdb, ".log")); }
		}

		/// <summary>Config.xml 옵션에 따라 점검 대상인 항목만 돌려준다(대시보드/화면 공통)</summary>
		public static List<Check> GetChecks(PasswordPolicy d)
		{
			MenuConfig cfg = ConfigManager.Instance.GetConfig(Menu);
			List<Check> list = new List<Check>();
			if (d == null || !d.Loaded) return list;

			if (cfg.IsOptionOn("Complexity", true))
				list.Add(new Check { Id = "pwd.complexity", Menu = Menu, Category = Cat, Name = "암호는 복잡성을 만족해야 함", Current = d.Complexity ? "사용" : "사용 안 함", Standard = "사용", Secure = d.Complexity });
			if (cfg.IsOptionOn("MinLen", true))
				list.Add(new Check { Id = "pwd.minlen", Menu = Menu, Category = Cat, Name = "최소 암호 길이", Current = d.MinLength + "자", Standard = "8자 이상", Secure = d.MinLengthSecure });
			if (cfg.IsOptionOn("MaxAge", false))
				list.Add(new Check { Id = "pwd.maxage", Menu = Menu, Category = Cat, Name = "최대 암호 사용 기간", Current = d.MaxAge == 0 ? "만료 없음" : d.MaxAge + "일", Standard = "1~90일", Secure = d.MaxAgeSecure });
			if (cfg.IsOptionOn("MinAge", false))
				list.Add(new Check { Id = "pwd.minage", Menu = Menu, Category = Cat, Name = "최소 암호 사용 기간", Current = d.MinAge + "일", Standard = "1일 이상", Secure = d.MinAgeSecure });
			if (cfg.IsOptionOn("History", false))
				list.Add(new Check { Id = "pwd.history", Menu = Menu, Category = Cat, Name = "최근 암호 기억", Current = d.History + "개", Standard = "1개 이상", Secure = d.HistorySecure });
			return list;
		}
	}
}
