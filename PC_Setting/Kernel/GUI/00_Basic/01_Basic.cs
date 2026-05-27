using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class BasicControl : UserControl, IMenuPage
	{
		#region class member

		/// <summary>
		/// 
		/// </summary>
		private MainForm m_mainControl;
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
		/// <summary>
		/// 
		/// </summary>
		public InfoManager InfoManager
		{
			get
			{
				return MainForm.InfoManager;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		public PasswordPolicyManager SystemAccessManager
		{
			get
			{
				return MainForm.PasswordPolicyManager;
			}

		}
		public EventAuditManager EventAuditManager
		{
			get
			{
				return MainForm.EventAuditManager;
			}
		}
		public PrivilegeRightsManager PrivilegeRightsManager
		{
			get
			{
				return MainForm.PrivilegeRightsManager;
			}
		}
		public LocalAccountManager LocalAccountManager
		{
			get
			{
				return MainForm.LocalAccountManager;
			}
		}
		public EventLogPolicyManager EventLogPolicyManager
		{
			get
			{
				return MainForm.EventLogPolicyManager;
			}
		}
		public NetworkSecurityManager NetworkSecurityManager
		{
			get
			{
				return MainForm.NetworkSecurityManager;
			}
		}
		public NetbiosPolicyManager NetbiosPolicyManager
		{
			get
			{
				return MainForm.NetbiosPolicyManager;
			}
		}

		#endregion

		#region class initialize
		/// <summary>
		/// 
		/// </summary>
		public BasicControl()
		{
			InitializeComponent();
		}


		public bool Initialize()
		{
			try
			{


				//InfoManager.InfoDataChanged += OnInfoChangeEvent;

				return true;
			}
			catch (Exception)
			{
				return false;
			}


		}
		#endregion

		#region class private
		private void Refresh()
		{
			UpdateSecurityProgress();

			//InfoManager.Refresh();
			//SystemAccessManager.Refresh();
			//EventAuditManager.Refresh();
			//PrivilegeRightsManager.Refresh();
		}

		private void UpdateSecurityProgress()
		{
			int totalItems = 0;
			int secureItems = 0;

			try
			{
				// 1. 사용자 권한 할당 (Privilege Rights)
				var privData = PrivilegeRightsManager.GetCurrentRights();
				foreach (var item in privData.RightsMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }

				// 2. 로컬 계정 보안 (Local Account)
				var accountData = LocalAccountManager.GetCurrentStatus();
				foreach (var item in accountData.PolicyMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }

				// 3. 이벤트 로그 정책 (Event Log Policy)
				var eventLogData = EventLogPolicyManager.GetCurrentStatus();
				foreach (var item in eventLogData.PolicyMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }

				// 4. 네트워크 보안 (Network Security)
				var netSecData = NetworkSecurityManager.GetCurrentStatus();
				foreach (var item in netSecData.PolicyMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }

				/* * ⚠️ 주의: PasswordPolicyManager와 EventAuditManager의 
				 * 데이터 가져오는 메서드명(GetCurrentStatus 등)과 반환 타입이 
				 * 대리님이 작성하신 코드와 다를 수 있으니 이름만 맞춰서 주석을 해제해 주세요!
				 *
				 * var pwdData = SystemAccessManager.GetCurrentStatus();
				 * foreach (var item in pwdData.PolicyMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }
				 * * var auditData = EventAuditManager.GetCurrentAuditPolicy();
				 * foreach (var item in auditData.AuditMap.Values) { totalItems++; if (item.IsSecure) secureItems++; }
				 */

				// -------------------------------------------------------------
				// 💡 진행률 퍼센트 계산 및 UI 반영
				// -------------------------------------------------------------
				int percentage = totalItems == 0 ? 0 : (int)Math.Round((double)secureItems / totalItems * 100);

				// 디자이너에 추가된 UI 컨트롤들 업데이트
				if (lblPercentage != null)
				{
					lblPercentage.Text = $"{percentage}%";
					// 100%면 초록색, 아니면 주황/빨강으로 색상 변경 (포인트!)
					lblPercentage.ForeColor = percentage == 100 ? Color.LimeGreen : (percentage >= 70 ? Color.Orange : Color.Red);
				}

				if (lblScoreDetail != null)
				{
					lblScoreDetail.Text = $"{totalItems}개 항목 중 {secureItems}개 완료";
				}

				if (progressBarSecurity != null)
				{
					progressBarSecurity.Maximum = totalItems;
					progressBarSecurity.Value = secureItems;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"진행률 계산 중 오류: {ex.Message}");
			}
		}
		#endregion

		#region class public
		public void OnMenuSelected()
		{
			Refresh();
		}
		#endregion

		#region class event
		private void OnRefreshClick(object sender, EventArgs e)
		{
			Refresh();
		}

		#endregion

	}
}
