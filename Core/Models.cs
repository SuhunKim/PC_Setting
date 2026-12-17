using System;
using System.Collections.Generic;

namespace PC_Setting_AI
{
	/// <summary>보안 점검 항목 한 줄. 모든 모듈이 같은 모양으로 결과를 돌려준다.</summary>
	public class Check
	{
		public string Id;          // 안정적인 식별자 (이력 비교용) 예: "pwd.minlen"
		public string Menu;        // Config.xml 의 Menu ID (예: PasswordPolicy)
		public string Category;    // 화면에 보이는 분류명 (예: 암호 정책)
		public string Name;        // 항목 이름
		public string Current;     // 현재 설정
		public string Standard;    // 권장 기준
		public bool? Secure;       // true=PASS / false=FAIL / null=N/A(판정 불가)
		public string FixId;       // 자동 조치 ID (없으면 수동 조치만 가능)
		public string Note;        // 보조 설명

		public string StatusText { get { return Secure == null ? "N/A" : (Secure.Value ? "PASS" : "FAIL"); } }
	}

	public class ScanResult
	{
		public DateTime Time = DateTime.Now;
		public List<Check> Checks = new List<Check>();
		public List<string> SkippedNoAdmin = new List<string>();   // 관리자 권한이 없어 제외한 메뉴
		public int Total { get { return Checks.Count; } }
		public int Secure { get { int n = 0; foreach (Check c in Checks) if (c.Secure == true) n++; return n; } }
		public int Weak { get { return Total - Secure; } }
		public int Percent { get { return Total == 0 ? 0 : (int)Math.Round((double)Secure / Total * 100); } }
	}

	public class FixResult
	{
		public bool Ok;
		public string Message;
		public static FixResult Success(string m) { return new FixResult { Ok = true, Message = m }; }
		public static FixResult Fail(string m) { return new FixResult { Ok = false, Message = m }; }
	}
}
