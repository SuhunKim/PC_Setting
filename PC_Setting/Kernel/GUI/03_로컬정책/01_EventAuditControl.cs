using System;
using System.Collections.Generic;
using System.Diagnostics;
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

			// 디자이너에 배치된 수동 컨트롤들 매핑 (원본 소스 복구)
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

			// 사용/미사용 체크박스 변경 시 성공/실패 체크박스 잠금 상태 동기화 이벤트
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

			foreach (eEventAudit key in current.AuditItems.Keys)
			{
				int originValue = 0;
				int currentValue = current.AuditItems[key];

				if (m_OriginPolicy.AuditItems.ContainsKey(key))
				{
					originValue = m_OriginPolicy.AuditItems[key];
				}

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
			if (cfg == null || cfg.Options == null) return;

			foreach (var kvp in m_AuditRows)
			{
				string optionKey = kvp.Key.ToString();
				bool isManaged = true; // 기본값

				if (cfg.Options.ContainsKey(optionKey))
				{
					isManaged = cfg.Options[optionKey];
				}

				var row = kvp.Value;
				if (row.EnableCheckBox != null)
				{
					row.EnableCheckBox.Checked = isManaged;

					// 활성(isManaged=true) 항목은 그대로 클릭 가능하게 두어 체크 상태가
					// 눈에 띄도록 하고, 환경설정에서 막아둔(isManaged=false) 항목만 잠가서
					// 이 화면에서 다시 켜서 되살릴 수 없게 한다.
					row.EnableCheckBox.Enabled = isManaged;

					if (row.SuccessCheckBox != null) row.SuccessCheckBox.Enabled = isManaged;
					if (row.FailureCheckBox != null) row.FailureCheckBox.Enabled = isManaged;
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

				// 관리자 권한이 없으면 AuditQuerySystemPolicy가 실패해 전부 감사 안 함(0)으로 보이므로, 안내만 하고 값을 갱신하지 않는다
				ShowAdminRequiredBanner(!AdminHelper.IsAdministrator);
				if (!AdminHelper.IsAdministrator)
				{
					ApplyConfigOptionEnabling();
					foreach (AuditRow row in m_AuditRows.Values)
					{
						if (row.SuccessCheckBox != null) row.SuccessCheckBox.Checked = false;
						if (row.FailureCheckBox != null) row.FailureCheckBox.Checked = false;
					}
					return;
				}

				clEventAudit model = EventAuditManager.GetAuditPolicy();
				if (model == null) return;

				m_OriginPolicy = model;

				// 1. Config에 저장된 좌측 관리 여부(Enable) 체크 갱신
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


					bool isManaged = row.EnableCheckBox != null && row.EnableCheckBox.Checked;

					if (isManaged)
					{
						if (row.SuccessCheckBox != null) row.SuccessCheckBox.Checked = (value == 2 || value == 3);
						if (row.FailureCheckBox != null) row.FailureCheckBox.Checked = (value == 1 || value == 3);
					}
					else
					{
						if (row.SuccessCheckBox != null) row.SuccessCheckBox.Checked = false;
						if (row.FailureCheckBox != null) row.FailureCheckBox.Checked = false;
					}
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
				// 조회하지 못한 값이 그대로 적용되지 않도록 관리자 권한이 없으면 적용하지 않는다
				if (!AdminHelper.IsAdministrator)
				{
					MessageBox.Show("관리자 권한으로 실행해야 감사 정책을 적용할 수 있습니다.", "관리자 권한 필요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (IsSecurityPolicyEditorRunning())
				{
					MessageBox.Show("로컬 보안 정책 창을 닫은 후 다시 시도해주세요.", "적용 불가", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				clEventAudit Applymodel = new clEventAudit();
				List<eEventAudit> enabledList = new List<eEventAudit>();

				MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(MenuId);
				if (cfg == null || cfg.Options == null) return;

				foreach (KeyValuePair<eEventAudit, AuditRow> pair in m_AuditRows)
				{
					eEventAudit key = pair.Key;
					AuditRow row = pair.Value;

					// 1. 좌측 체크박스 상태를 Config에 저장
					bool isEnabled = row.EnableCheckBox != null && row.EnableCheckBox.Checked;
					cfg.Options[key.ToString()] = isEnabled;

					// 2. 체크 해제된 항목은 윈도우 시스템 정책 적용(SetAuditPolicy) 대상에서 제외!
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

				// Config.xml 즉시 덮어쓰기 저장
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