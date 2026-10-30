using System;
using System.Drawing;
using System.Windows.Forms;

namespace PC_Setting
{
	public partial class PasswordPolicyControl : UserControlBase
	{
		#region class member
		public override string MenuId => "PasswordPolicy";
		public override string PageTitle => "계정 정책 > 암호 정책";
		#endregion

		#region class properties
		public PasswordPolicyManager PasswordPolicyManager
		{
			get { return MainForm.PasswordPolicyManager; }
		}
		#endregion

		#region class initialize
		public PasswordPolicyControl()
		{
			InitializeComponent();
		}
		public bool Initialize()
		{
			try
			{

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		#endregion

		#region class private
		private void SetStatusLabel(Label lbl, bool isSecure, bool isEnabled)
		{
			if (!isEnabled)
			{
				lbl.Text = "N/A";
				lbl.ForeColor = ColorRGB.C_TEXT_SEC;
				return;
			}

			lbl.Text = isSecure ? "PASS" : "FAIL";
			lbl.ForeColor = isSecure ? ColorRGB.C_GREEN : ColorRGB.C_RED;
		}

		private void ApplyConfigOptionEnabling()
		{
			MenuConfig cfg = ActiveMenuManager.Instance.GetConfig(MenuId);

			// XML 파일의 하위 옵션 설정 상태에 따른 입력 컨트롤 활성/비활성화 통제
			bool useMinLen			= cfg.Options.ContainsKey("MinLen") ? cfg.Options["MinLen"] : true;
			bool useComplexity	= cfg.Options.ContainsKey("Complexity") ? cfg.Options["Complexity"] : true;
			bool useMaxAge			= cfg.Options.ContainsKey("MaxAge") ? cfg.Options["MaxAge"] : false;
			bool useMinAge			= cfg.Options.ContainsKey("MinAge") ? cfg.Options["MinAge"] : false;
			bool useHistory			= cfg.Options.ContainsKey("History") ? cfg.Options["History"] : false;

			pnlMinLen.Enabled = useMinLen;
			pnlComplexity.Enabled = useComplexity;
			pnlMaxAge.Enabled = useMaxAge;
			pnlMinAge.Enabled = useMinAge;
			pnlHistory.Enabled = useHistory;
		}

		private void OnSaveClick()
		{
			try
			{
				if (PasswordPolicyManager == null) return;

				// 조회하지 못한 값(0/꺼짐)이 그대로 적용되지 않도록 관리자 권한이 없으면 적용하지 않는다
				if (!AdminHelper.IsAdministrator)
				{
					MessageBox.Show("관리자 권한으로 실행해야 암호 정책을 적용할 수 있습니다.", "관리자 권한 필요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// 설정에서 막아둔(비활성) 항목은 화면 값 대신 현재 시스템 값을 그대로 사용해
				// SetPasswordPolicy가 해당 항목을 실질적으로 변경하지 않도록 한다.
				clPasswordPolicy current = PasswordPolicyManager.GetPasswordPolicy();

				clPasswordPolicy updatePolicy = new clPasswordPolicy
				{
					MinPasswordLength = pnlMinLen.Enabled ? Convert.ToInt32(numMinLen.Value) : current.MinPasswordLength,
					PasswordComplexityEnabled = pnlComplexity.Enabled ? chkComplexity.Checked : current.PasswordComplexityEnabled,
					MaxPasswordAge = Convert.ToInt32(numMaxAge.Value),
					MinPasswordAge = Convert.ToInt32(numMinAge.Value),
					PasswordHistoryCount = Convert.ToInt32(numHistory.Value)
				};

				// Manager 클래스를 통하여 인프라 값 수정 반영 명령 처리 요구 수행
				// 비활성 항목은 applyMinLen/applyComplexity를 false로 넘겨 시스템 명령 자체를 건너뛴다
				bool bApplied = PasswordPolicyManager.SetPasswordPolicy(updatePolicy, pnlMinLen.Enabled, pnlComplexity.Enabled);

				if (bApplied)
				{
					MessageBox.Show("수정된 암호 정책이 성공적으로 적용되었습니다.", "적용 성공", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				else
				{
					MessageBox.Show("암호 정책 적용에 실패했습니다.", "적용 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}

				RefreshData();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"[PasswordPolicy Save Error] {ex.Message}");
			}
		}
		#endregion

		#region class public
		public override void RefreshData()
		{
			try
			{
				if (PasswordPolicyManager == null) return;

				// 관리자 권한이 없으면 secedit 조회가 실패해 0/꺼짐으로 보이므로, 안내만 하고 판정하지 않는다
				ShowAdminRequiredBanner(!AdminHelper.IsAdministrator);
				if (!AdminHelper.IsAdministrator)
				{
					SetStatusLabel(lblMinLenStatus, false, false);
					SetStatusLabel(lblComplexityStatus, false, false);
					SetStatusLabel(lblMaxAgeStatus, false, false);
					SetStatusLabel(lblMinAgeStatus, false, false);
					SetStatusLabel(lblHistoryStatus, false, false);
					return;
				}

				clPasswordPolicy pwdData = PasswordPolicyManager.GetPasswordPolicy();
				if (pwdData == null) return;

				// 시스템 데이터 정보 컨트롤 매핑 바인딩
				numMinLen.Value = pwdData.MinPasswordLength;
				chkComplexity.Checked = pwdData.PasswordComplexityEnabled;
				numMaxAge.Value = pwdData.MaxPasswordAge;
				numMinAge.Value = pwdData.MinPasswordAge;
				numHistory.Value = pwdData.PasswordHistoryCount;


				// Config 통제 플래그 반영 활성화 상태 동기화 (상태 라벨 계산보다 먼저 수행해야
				// pnlXxx.Enabled가 이번 새로고침의 최신 설정값을 반영한 상태로 아래에서 쓰인다)
				ApplyConfigOptionEnabling();

				// 활성 유무 상태를 고려한 상용 규격 보안 합격 조건 검증 처리 후 하이라이트 매핑
				SetStatusLabel(lblMinLenStatus, pwdData.MinPasswordLength == 8, pnlMinLen.Enabled);
				SetStatusLabel(lblComplexityStatus, pwdData.PasswordComplexityEnabled, pnlComplexity.Enabled);
				SetStatusLabel(lblMaxAgeStatus, pwdData.MaxPasswordAge > 0 && pwdData.MaxPasswordAge <= 90, pnlMaxAge.Enabled);
				SetStatusLabel(lblMinAgeStatus, pwdData.MinPasswordAge >= 1, pnlMinAge.Enabled);
				SetStatusLabel(lblHistoryStatus, pwdData.PasswordHistoryCount >= 1, pnlHistory.Enabled);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"[PasswordPolicy UI Refresh Error] {ex.Message}");
			}
		}
		#endregion

		#region class event
		protected override void OnRefreshClick(object sender, EventArgs e)
		{
			RefreshData();
		}

		protected override void OnApplyClick(object sender, EventArgs e)
		{
			OnSaveClick();
		}
		#endregion


	}
}