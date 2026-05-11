using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class EventAuditControl : UserControl, IMenuPage
	{
		#region class member

		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainControl;
		/// <summary>
		/// 
		/// </summary>
		private Dictionary<eEventAudit, AuditRow> m_AuditRows;

		private clEventAudit m_OriginPolicy;
		#endregion

		#region class properties

		/// <summary>
		/// 
		/// </summary>
		public MainForm MainForm
		{
			get
			{
				return m_mainControl;
			}
			set
			{
				m_mainControl = value;
			}
		}
		public EventAuditManager EventAuditManager
		{
			get
			{
				return MainForm.EventAuditManager;
			}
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
				//InfoManager.InfoDataChanged += OnInfoChangeEvent;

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

			//AddAuditRow(eEventAudit.AuditObjectAccess			,				m_cbAccessEnable, m_cbAccessFailure, m_cbAccessSuccess);
			//AddAuditRow(eEventAudit.AuditAccountManage		,				m_cbMgrEnable, m_cbMgrFailure, m_cbMgrSuccess);
			//AddAuditRow(eEventAudit.AuditAccountLogon			,				m_cbAccountLogonEnable, m_cbAccountLogonFailure, m_cbAccountLogonSuccess);
			//AddAuditRow(eEventAudit.AuditPrivilegeUse			,				m_cbPrivilegeUseEnable, m_cbPrivilegeUseFailure, m_cbPrivilegeUseSuccess);
			//AddAuditRow(eEventAudit.AuditDSAccess					,						m_cbDSAccessEnable, m_cbDSAccessFailure, m_cbDSAccessSuccess);
			//AddAuditRow(eEventAudit.AuditSystemEvents			,				m_cbSystemEventEnable, m_cbSystemEventFailure, m_cbSystemEventSuccess);
			//AddAuditRow(eEventAudit.AuditLogonEvents			,					m_cbLogonEnable, m_cbLogonFailure, m_cbLogonSuccess);
			//AddAuditRow(eEventAudit.AuditPolicyChange			,				m_cbPolicyChangeEnable, m_cbPolicyChangeFailure, m_cbPolicyChangeSuccess);
			//AddAuditRow(eEventAudit.AuditProcessTracking	,			m_cbProcessTrackingEnable, m_cbProcessTrackingFailure, m_cbProcessTrackingSuccess);



			AddAuditRow(eEventAudit.AuditObjectAccess, m_cbAccessEnable, m_cbAccessFailure, m_cbAccessSuccess);
			AddAuditRow(eEventAudit.AuditAccountManage, m_cbMgrEnable, m_cbMgrFailure, m_cbMgrSuccess);
			AddAuditRow(eEventAudit.AuditAccountLogon, m_cbAccountLogonEnable, m_cbAccountLogonFailure, m_cbAccountLogonSuccess);
			AddAuditRow(eEventAudit.AuditPrivilegeUse, m_cbPrivilegeUseEnable, m_cbPrivilegeUseFailure, m_cbPrivilegeUseSuccess);
			AddAuditRow(eEventAudit.AuditDSAccess, m_cbDSAccessEnable, m_cbDSAccessFailure, m_cbDSAccessSuccess);
			AddAuditRow(eEventAudit.AuditSystemEvents, m_cbSystemEventEnable, m_cbSystemEventFailure, m_cbSystemEventSuccess);
			AddAuditRow(eEventAudit.AuditLogonEvents, m_cbLogonEnable, m_cbLogonFailure, m_cbLogonSuccess);
			AddAuditRow(eEventAudit.AuditPolicyChange, m_cbPolicyChangeEnable, m_cbPolicyChangeFailure, m_cbPolicyChangeSuccess);
			AddAuditRow(eEventAudit.AuditProcessTracking, m_cbProcessTrackingEnable, m_cbProcessTrackingFailure, m_cbProcessTrackingSuccess);

		}

		#endregion

		#region class private
		/// <summary>
		/// 
		/// </summary>
		private void AddAuditRow(eEventAudit eKey, CheckBox cbEnable, CheckBox cbSuccess, CheckBox cbFailure)
		{
			AuditRow row = new AuditRow();

			row.Key = eKey;
			row.EnableCheckBox = cbEnable;
			row.SuccessCheckBox = cbSuccess;
			row.FailureCheckBox = cbFailure;

			m_AuditRows.Add(eKey, row);
		}
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private bool IsSecurityPolicyEditorRunning()
		{
			Process[] list =
					Process.GetProcessesByName("mmc");

			foreach (Process p in list)
			{
				try
				{
					string title =
							p.MainWindowTitle.ToLower();

					if (title.Contains("로컬 보안 정책") ||
							title.Contains("local security policy"))
					{
						return true;
					}
				}
				catch
				{

				}
			}

			return false;
		}
		private bool IsChanged(clEventAudit current)
		{
			if (m_OriginPolicy == null)
				return true;

			HashSet<eEventAudit> keys = new HashSet<eEventAudit>();

			foreach (eEventAudit key in m_OriginPolicy.AuditItems.Keys)
			{
				keys.Add(key);
			}

			foreach (eEventAudit key in current.AuditItems.Keys)
			{
				keys.Add(key);
			}

			foreach (eEventAudit key in keys)
			{
				int originValue = 0;
				int currentValue = 0;

				if (m_OriginPolicy.AuditItems.ContainsKey(key))
				{
					originValue = m_OriginPolicy.AuditItems[key];
				}

				if (current.AuditItems.ContainsKey(key))
				{
					currentValue = current.AuditItems[key];
				}

				if (originValue != currentValue)
				{
					return true;
				}
			}

			return false;
		}
		private void RefreshData()
		{
			try
			{
				clEventAudit model = EventAuditManager.GetAuditPolicy();

				m_OriginPolicy = model;

				foreach (KeyValuePair<eEventAudit, AuditRow> pair in m_AuditRows)
				{
					eEventAudit key = pair.Key;

					AuditRow row = pair.Value;

					int value = 0;

					if (model.AuditItems.ContainsKey(key))
					{
						value = model.AuditItems[key];
					}

					//row.EnableCheckBox.Checked = (value != 0);
					row.SuccessCheckBox.Checked = (value == 1 || value == 3);

					row.FailureCheckBox.Checked = (value == 2 || value == 3);
				}
				MessageBox.Show("새로고침 완료");
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}

		}

		#endregion

		#region class public
		/// <summary>
		/// Menu Selected
		/// </summary>
		public void OnMenuSelected()
		{
			RefreshData();
		}
		#endregion

		#region event
		/// <summary>
		/// 
		/// </summary>
		private void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}
		private void OnApplyClick(object sender, EventArgs e)
		{
			try
			{

				if (IsSecurityPolicyEditorRunning())
				{
					MessageBox.Show("로컬 보안 정책 창을 닫은 후 다시 시도해주세요.");

					return;
				}

				clEventAudit Applymodel = new clEventAudit();

				List<eEventAudit> enabledList = new List<eEventAudit>();

				foreach (KeyValuePair<eEventAudit, AuditRow> pair in m_AuditRows)
				{
					eEventAudit key = pair.Key;

					AuditRow row = pair.Value;

					// ⭐ Apply 대상만 포함
					if (!row.EnableCheckBox.Checked)
						continue;

					enabledList.Add(key);

					bool success = row.SuccessCheckBox.Checked;

					bool failure = row.FailureCheckBox.Checked;

					int value = 0;

					if (success && failure)
					{
						value = 3;
					}
					else if (success)
					{
						value = 1;
					}
					else if (failure)
					{
						value = 2;
					}

					Applymodel.AuditItems[key] = value;
				}

				// ⭐ 변경 여부 확인
				if (!IsChanged(Applymodel))
				{
					MessageBox.Show("변경된 항목이 없습니다.");

					return;
				}

				bool result = EventAuditManager.SetAuditPolicy(Applymodel, enabledList);

				if (!result)
				{
					MessageBox.Show("적용 실패\n관리자 권한 또는 정책 충돌을 확인하세요.");

					return;
				}

				MessageBox.Show("적용 완료");

				OnRefreshClick(null, null);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
		#endregion
	}
}
