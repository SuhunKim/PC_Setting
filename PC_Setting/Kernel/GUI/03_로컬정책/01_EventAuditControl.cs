using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class EventAuditControl : UserControlBase
	{
		#region class member
		public override string MenuId => "EventAudit";
		public override string PageTitle => "로컬 정책 > 감사 정책";

		private MainForm m_mainControl;
		private Dictionary<eEventAudit, AuditRow> m_AuditRows;
		private clEventAudit m_OriginPolicy;
		#endregion

		#region class properties
		public MainForm MainForm
		{
			get { return m_mainControl; }
			set { m_mainControl = value; }
		}

		public EventAuditManager EventAuditManager
		{
			get { return MainForm?.EventAuditManager; }
		}
		#endregion

		#region class initialize
		public EventAuditControl()
		{
			InitializeComponent();
			m_AuditRows = new Dictionary<eEventAudit, AuditRow>();
		}

		public bool Initialize()
		{
			try
			{
				Initial_AuditRows();
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		private void Initial_AuditRows()
		{
			m_AuditRows = new Dictionary<eEventAudit, AuditRow>();

			//AddAuditRow(eEventAudit.AuditObjectAccess, m_cbAccessEnable, m_cbAccessFailure, m_cbAccessSuccess);
			//AddAuditRow(eEventAudit.AuditAccountManage, m_cbMgrEnable, m_cbMgrFailure, m_cbMgrSuccess);
			//AddAuditRow(eEventAudit.AuditAccountLogon, m_cbAccountLogonEnable, m_cbAccountLogonFailure, m_cbAccountLogonSuccess);
			//AddAuditRow(eEventAudit.AuditPrivilegeUse, m_cbPrivilegeUseEnable, m_cbPrivilegeUseFailure, m_cbPrivilegeUseSuccess);
			//AddAuditRow(eEventAudit.AuditDSAccess, m_cbDSAccessEnable, m_cbDSAccessFailure, m_cbDSAccessSuccess);
			//AddAuditRow(eEventAudit.AuditSystemEvents, m_cbSystemEventEnable, m_cbSystemEventFailure, m_cbSystemEventSuccess);
			//AddAuditRow(eEventAudit.AuditLogonEvents, m_cbLogonEnable, m_cbLogonFailure, m_cbLogonSuccess);
			//AddAuditRow(eEventAudit.AuditPolicyChange, m_cbPolicyChangeEnable, m_cbPolicyChangeFailure, m_cbPolicyChangeSuccess);
			//AddAuditRow(eEventAudit.AuditProcessTracking, m_cbProcessTrackingEnable, m_cbProcessTrackingFailure, m_cbProcessTrackingSuccess);

			//// 디자이너에 생성된 기존 컨트롤 매핑 (원본 유지)
			AddAuditRow(eEventAudit.AuditObjectAccess, m_cbAccessEnable, m_cbAccessSuccess, m_cbAccessFailure);
			AddAuditRow(eEventAudit.AuditAccountManage, m_cbMgrEnable, m_cbMgrSuccess, m_cbMgrFailure);
			AddAuditRow(eEventAudit.AuditAccountLogon, m_cbAccountLogonEnable, m_cbAccountLogonSuccess, m_cbAccountLogonFailure);
			AddAuditRow(eEventAudit.AuditPrivilegeUse, m_cbPrivilegeUseEnable, m_cbPrivilegeUseSuccess, m_cbPrivilegeUseFailure);
			AddAuditRow(eEventAudit.AuditDSAccess, m_cbDSAccessEnable, m_cbDSAccessSuccess, m_cbDSAccessFailure);
			AddAuditRow(eEventAudit.AuditSystemEvents, m_cbSystemEventEnable, m_cbSystemEventSuccess, m_cbSystemEventFailure);
			AddAuditRow(eEventAudit.AuditLogonEvents, m_cbLogonEnable, m_cbLogonSuccess, m_cbLogonFailure);
			AddAuditRow(eEventAudit.AuditPolicyChange, m_cbPolicyChangeEnable, m_cbPolicyChangeSuccess, m_cbPolicyChangeFailure);
			AddAuditRow(eEventAudit.AuditProcessTracking, m_cbProcessTrackingEnable, m_cbProcessTrackingSuccess, m_cbProcessTrackingFailure);
		}
		#endregion

		#region class private
		private void AddAuditRow(eEventAudit eKey, CheckBox cbEnable, CheckBox cbSuccess, CheckBox cbFailure)
		{
			AuditRow row = new AuditRow();
			row.Key = eKey;
			row.EnableCheckBox = cbEnable;
			row.SuccessCheckBox = cbSuccess;
			row.FailureCheckBox = cbFailure;

			m_AuditRows.Add(eKey, row);

			// 검사 항목 활성화(Enable) 체크박스를 조작할 때, 우측의 성공/실패 체크박스 잠금 상태 연동
			if (cbEnable != null)
			{
				cbEnable.CheckedChanged += (s, e) =>
				{
					if (cbSuccess != null) cbSuccess.Enabled = cbEnable.Checked;
					if (cbFailure != null) cbFailure.Enabled = cbEnable.Checked;
				};
			}
		}

		private bool IsSecurityPolicyEditorRunning()
		{
			Process[] list = Process.GetProcessesByName("mmc");
			foreach (Process p in list)
			{
				try
				{
					string title = p.MainWindowTitle.ToLower();
					if (title.Contains("로컬 보안 정책") || title.Contains("local security policy"))
					{
						return true;
					}
				}
				catch { }
			}
			return false;
		}

		private bool IsChanged(clEventAudit current)
		{
			if (m_OriginPolicy == null) return true;

			HashSet<eEventAudit> keys = new HashSet<eEventAudit>();
			foreach (eEventAudit key in m_OriginPolicy.AuditItems.Keys) keys.Add(key);
			foreach (eEventAudit key in current.AuditItems.Keys) keys.Add(key);

			foreach (eEventAudit key in keys)
			{
				int originValue = 0;
				int currentValue = 0;

				if (m_OriginPolicy.AuditItems.ContainsKey(key)) originValue = m_OriginPolicy.AuditItems[key];
				if (current.AuditItems.ContainsKey(key)) currentValue = current.AuditItems[key];

				if (originValue != currentValue) return true;
			}
			return false;
		}

		/// <summary>
		/// XML Config 데이터를 읽어 좌측 검사 여부(Enable) 체크박스 상태를 강제 동기화
		/// </summary>
		private void ApplyConfigOptionEnabling()
		{
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(MenuId);

			foreach (var kvp in m_AuditRows)
			{
				string keyStr = kvp.Key.ToString();
				bool useOption = cfg.Options.ContainsKey(keyStr) ? cfg.Options[keyStr] : true;

				var row = kvp.Value;
				if (row.EnableCheckBox != null)
				{
					row.EnableCheckBox.Checked = useOption;
				}
			}
		}
		#endregion

		#region class public
		public override void RefreshData()
		{
			try
			{
				if (EventAuditManager == null) return;

				clEventAudit model = EventAuditManager.GetAuditPolicy();
				if (model == null) return;

				m_OriginPolicy = model;

				// 1. Config에 저장된 사용 여부 갱신
				ApplyConfigOptionEnabling();

				// 2. 시스템에 적용된 성공/실패 여부 갱신
				foreach (KeyValuePair<eEventAudit, AuditRow> pair in m_AuditRows)
				{
					eEventAudit key = pair.Key;
					AuditRow row = pair.Value;

					int value = 0;
					if (model.AuditItems.ContainsKey(key))
					{
						value = model.AuditItems[key];
					}

					// value == 1(성공), 2(실패), 3(성공+실패)
					if (row.SuccessCheckBox != null) row.SuccessCheckBox.Checked = (value == 2 || value == 3);
					if (row.FailureCheckBox != null) row.FailureCheckBox.Checked = (value == 1 || value == 3);
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"[EventAudit Refresh Error] {ex.Message}");
			}
		}

		public override void OnPageSelected()
		{
			RefreshData();
		}
		#endregion

		#region event
		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}

		protected override void OnApplyClick(object sender, EventArgs e)
		{
			try
			{
				if (IsSecurityPolicyEditorRunning())
				{
					MessageBox.Show("로컬 보안 정책 창을 닫은 후 다시 시도해주세요.", "적용 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				clEventAudit Applymodel = new clEventAudit();
				List<eEventAudit> enabledList = new List<eEventAudit>();

				MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(MenuId);

				foreach (KeyValuePair<eEventAudit, AuditRow> pair in m_AuditRows)
				{
					eEventAudit key = pair.Key;
					AuditRow row = pair.Value;

					bool isEnabled = row.EnableCheckBox != null && row.EnableCheckBox.Checked;
					cfg.Options[key.ToString()] = isEnabled;

					if (!isEnabled) continue;

					enabledList.Add(key);

					bool success = row.SuccessCheckBox != null && row.SuccessCheckBox.Checked;
					bool failure = row.FailureCheckBox != null && row.FailureCheckBox.Checked;

					int value = 0;
					if (success && failure) value = 3;
					else if (success) value = 2; 
					else if (failure) value = 1; 

					Applymodel.AuditItems[key] = value;
				}

				ActiveMenuManager.Instance.SaveConfig();

				if (!IsChanged(Applymodel))
				{
					MessageBox.Show("감사 정책(Config) 설정이 저장되었습니다.\n(시스템 로컬 보안 정책은 변경된 항목이 없습니다.)", "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
					RefreshData();
					return;
				}

				bool result = EventAuditManager.SetAuditPolicy(Applymodel, enabledList);

				if (!result)
				{
					MessageBox.Show("적용 실패\n관리자 권한 또는 정책 충돌을 확인하세요.", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				MessageBox.Show("시스템 감사 정책 및 설정이 모두 적용되었습니다.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
				RefreshData();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		#endregion
	}
}