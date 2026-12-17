using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace PC_Setting_AI
{
	/// <summary>대시보드 종합 점검: Config.xml 의 Enable/Score 를 반영해 모든 모듈을 점검한다.</summary>
	public static class Scanner
	{
		private static bool Counted(string menuId)
		{
			MenuConfig c = ConfigManager.Instance.GetConfig(menuId);
			return c.Enable && c.UseScore;
		}

		/// <summary>관리자 권한이 필요한 메뉴는 권한이 없으면 0/FAIL 로 오판정되므로 집계에서 제외한다</summary>
		private static bool CanQuery(string menuId, string displayName, ScanResult r)
		{
			if (!Counted(menuId)) return false;
			if (AdminHelper.IsAdministrator) return true;
			r.SkippedNoAdmin.Add(displayName);
			return false;
		}

		public static ScanResult Run()
		{
			ScanResult r = new ScanResult();

			try { if (CanQuery("PasswordPolicy", "암호 정책", r)) r.Checks.AddRange(PasswordPolicyService.GetChecks(PasswordPolicyService.Get())); } catch { }
			try { if (Counted("UserAccount")) r.Checks.AddRange(LocalAccountService.GetChecks()); } catch { }
			try { if (CanQuery("EventAudit", "감사 정책", r)) r.Checks.AddRange(EventAuditService.GetChecks(EventAuditService.Get())); } catch { }
			try { if (CanQuery("PrivilegeRight", "사용자 권한 할당", r)) r.Checks.AddRange(PrivilegeRightsService.GetChecks(PrivilegeRightsService.Get())); } catch { }
			try { if (Counted("EventLogPolicy")) r.Checks.AddRange(EventLogService.GetChecks(EventLogService.Get())); } catch { }
			try { if (Counted("NetworkSecurity")) r.Checks.AddRange(NetworkSecurityService.GetChecks()); } catch { }
			try { if (Counted("NetBIOS")) r.Checks.AddRange(NetbiosService.GetChecks(NetbiosService.GetAdapters())); } catch { }

			r.Time = DateTime.Now;
			return r;
		}
	}

	public class HistoryEntry
	{
		public string Time;
		public int Percent;
		public int Total;
		public int Secure;
		public Dictionary<string, bool> Items = new Dictionary<string, bool>();   // check.Id → PASS 여부
		public Dictionary<string, string> Names = new Dictionary<string, string>();  // check.Id → "분류 > 이름"
	}

	public class ScanDiff
	{
		public List<string> Improved = new List<string>();
		public List<string> Worsened = new List<string>();
		public List<string> Added = new List<string>();
		public List<string> Removed = new List<string>();
		public bool Any { get { return Improved.Count + Worsened.Count + Added.Count + Removed.Count > 0; } }
	}

	/// <summary>점검 결과 이력(추이 그래프, 이전 대비 변화)</summary>
	public static class History
	{
		private static readonly object Lock = new object();
		private static string FilePath { get { return Path.Combine(AppPaths.DataDir, "history.json"); } }

		public static List<HistoryEntry> Load()
		{
			lock (Lock)
			{
				try { if (File.Exists(FilePath)) return Json.Deserialize<List<HistoryEntry>>(File.ReadAllText(FilePath)) ?? new List<HistoryEntry>(); }
				catch { }
				return new List<HistoryEntry>();
			}
		}

		/// <summary>이전 기록과 결과가 다르거나 1시간 이상 지났을 때만 새 기록을 남긴다 (대시보드를 열 때마다 쌓이지 않도록)</summary>
		public static HistoryEntry Record(ScanResult r)
		{
			if (r.Total == 0) return null;
			lock (Lock)
			{
				List<HistoryEntry> list = Load();
				HistoryEntry e = new HistoryEntry
				{
					Time = r.Time.ToString("yyyy-MM-dd HH:mm:ss"),
					Percent = r.Percent, Total = r.Total, Secure = r.Secure
				};
				foreach (Check c in r.Checks)
				{
					e.Items[c.Id] = c.Secure == true;
					e.Names[c.Id] = c.Category + " > " + c.Name;
				}

				HistoryEntry last = list.Count > 0 ? list[list.Count - 1] : null;
				bool same = last != null && SameItems(last, e);
				DateTime lt;
				bool recent = last != null && DateTime.TryParse(last.Time, out lt) && (r.Time - lt).TotalHours < 1;
				if (same && recent) return last;

				list.Add(e);
				if (list.Count > 200) list.RemoveRange(0, list.Count - 200);
				try { File.WriteAllText(FilePath, Json.Serialize(list)); } catch { }
				return e;
			}
		}

		private static bool SameItems(HistoryEntry a, HistoryEntry b)
		{
			if (a.Items.Count != b.Items.Count) return false;
			foreach (KeyValuePair<string, bool> kv in a.Items)
			{
				bool v;
				if (!b.Items.TryGetValue(kv.Key, out v) || v != kv.Value) return false;
			}
			return true;
		}

		public static ScanDiff Diff(HistoryEntry prev, ScanResult now)
		{
			ScanDiff d = new ScanDiff();
			if (prev == null) return d;
			HashSet<string> seen = new HashSet<string>();
			foreach (Check c in now.Checks)
			{
				seen.Add(c.Id);
				bool ok = c.Secure == true, was;
				string label = c.Category + " > " + c.Name;
				if (!prev.Items.TryGetValue(c.Id, out was)) d.Added.Add(label);
				else if (ok && !was) d.Improved.Add(label);
				else if (!ok && was) d.Worsened.Add(label);
			}
			foreach (KeyValuePair<string, bool> kv in prev.Items)
				if (!seen.Contains(kv.Key)) d.Removed.Add(prev.Names.ContainsKey(kv.Key) ? prev.Names[kv.Key] : kv.Key);
			return d;
		}

		public static void Clear()
		{
			lock (Lock) { try { if (File.Exists(FilePath)) File.Delete(FilePath); } catch { } }
		}
	}

	/// <summary>점검 결과 리포트 (HTML / CSV / JSON)</summary>
	public static class Report
	{
		public static string ToHtml(ScanResult r, PcInfo pc)
		{
			Func<string, string> e = s => WebUtility.HtmlEncode(s ?? "").Replace("\n", "<br>");
			StringBuilder sb = new StringBuilder();
			sb.Append("<!DOCTYPE html><html lang=\"ko\"><head><meta charset=\"utf-8\"><title>PC 보안 점검 리포트 - " + e(pc.ComputerName) + "</title><style>");
			sb.Append("body{font-family:'Malgun Gothic','Segoe UI',sans-serif;margin:32px auto;max-width:980px;color:#1f2328;background:#fff}");
			sb.Append("h1{font-size:22px;margin:0 0 4px}h2{font-size:16px;margin:28px 0 8px;border-bottom:1px solid #d0d7de;padding-bottom:6px}");
			sb.Append(".sub{color:#656d76;font-size:13px}.score{display:flex;gap:16px;margin:18px 0}.box{border:1px solid #d0d7de;border-radius:8px;padding:14px 20px}");
			sb.Append(".box b{display:block;font-size:26px}table{border-collapse:collapse;width:100%;font-size:13px}th,td{border:1px solid #d0d7de;padding:7px 10px;text-align:left;vertical-align:top}");
			sb.Append("th{background:#f6f8fa}.pass{color:#1a7f37;font-weight:700}.fail{color:#cf222e;font-weight:700}.na{color:#656d76;font-weight:700}");
			sb.Append("@media print{body{margin:0}}</style></head><body>");
			sb.Append("<h1>PC 보안 점검 리포트</h1><div class=\"sub\">" + e(pc.ComputerName) + " · " + e(pc.UserName) + " · " + r.Time.ToString("yyyy-MM-dd HH:mm:ss") + "</div>");
			sb.Append("<div class=\"score\"><div class=\"box\"><b>" + r.Percent + "%</b>보안 점수</div><div class=\"box\"><b>" + r.Total + "</b>점검 항목</div>");
			sb.Append("<div class=\"box\"><b class=\"pass\">" + r.Secure + "</b>정상</div><div class=\"box\"><b class=\"fail\">" + r.Weak + "</b>취약</div></div>");
			if (r.SkippedNoAdmin.Count > 0)
				sb.Append("<p class=\"sub\">※ 관리자 권한이 없어 집계에서 제외: " + e(string.Join(", ", r.SkippedNoAdmin)) + "</p>");

			sb.Append("<h2>시스템 정보</h2><table>");
			Action<string, string> row = (k, v) => sb.Append("<tr><th style=\"width:180px\">" + e(k) + "</th><td>" + e(v) + "</td></tr>");
			row("운영체제", pc.OSVersion); row("컴퓨터 이름", pc.ComputerName); row("MAC 주소", string.Join(", ", pc.MacAddresses));
			row("fDesk", pc.FDeskInstalled ? "설치됨 (" + pc.FDeskVersion + ")" : "미설치");
			row("EPS", pc.EpsInstalled ? string.Join(", ", pc.EpsPrograms) : "미설치");
			row("V3", pc.V3Installed ? string.Join(", ", pc.V3Programs) : "미설치");
			row("Windows Update 마지막 검색", PcInfoService.FormatLastCheck(pc.LastSearchSuccess));
			sb.Append("</table>");

			sb.Append("<h2>점검 결과</h2><table><tr><th>분류</th><th>항목</th><th>현재 설정</th><th>권장 기준</th><th style=\"width:60px\">상태</th></tr>");
			foreach (Check c in r.Checks)
				sb.Append("<tr><td>" + e(c.Category) + "</td><td>" + e(c.Name) + "</td><td>" + e(c.Current) + "</td><td>" + e(c.Standard) + "</td><td class=\""
					+ (c.Secure == true ? "pass" : c.Secure == false ? "fail" : "na") + "\">" + c.StatusText + "</td></tr>");
			sb.Append("</table></body></html>");
			return sb.ToString();
		}

		public static string ToCsv(ScanResult r)
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("분류,항목,현재 설정,권장 기준,상태");
			// 엑셀에서 열 때 '=', '+', '-', '@' 로 시작하는 값이 수식으로 실행되지 않도록 앞에 ' 를 붙인다
			Func<string, string> q = s =>
			{
				s = s ?? "";
				if (s.Length > 0 && "=+-@\t".IndexOf(s[0]) >= 0) s = "'" + s;
				return "\"" + s.Replace("\"", "\"\"").Replace("\r", "").Replace("\n", " / ") + "\"";
			};
			foreach (Check c in r.Checks)
				sb.AppendLine(string.Join(",", new[] { q(c.Category), q(c.Name), q(c.Current), q(c.Standard), q(c.StatusText) }));
			return sb.ToString();
		}

		public static string ToJson(ScanResult r, PcInfo pc)
		{
			return Json.Serialize(new
			{
				time = r.Time.ToString("yyyy-MM-dd HH:mm:ss"),
				computer = pc.ComputerName,
				os = pc.OSVersion,
				percent = r.Percent, total = r.Total, secure = r.Secure,
				items = r.Checks.Select(c => new { category = c.Category, name = c.Name, current = c.Current, standard = c.Standard, status = c.StatusText }).ToList()
			});
		}
	}
}
