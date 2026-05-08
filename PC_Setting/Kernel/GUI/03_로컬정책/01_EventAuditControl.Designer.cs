
namespace PC_Setting
{
	partial class EventAuditControl
	{
		/// <summary> 
		/// 필수 디자이너 변수입니다.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// 사용 중인 모든 리소스를 정리합니다.
		/// </summary>
		/// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region 구성 요소 디자이너에서 생성한 코드

		/// <summary> 
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label2 = new System.Windows.Forms.Label();
			this.m_cbProcessTrackingFailure = new System.Windows.Forms.CheckBox();
			this.m_cbProcessTrackingSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbPolicyChangeFailure = new System.Windows.Forms.CheckBox();
			this.m_cbPolicyChangeSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbSystemEventFailure = new System.Windows.Forms.CheckBox();
			this.m_cbSystemEventSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbLogonFailure = new System.Windows.Forms.CheckBox();
			this.m_cbLogonSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbDSAccessFailure = new System.Windows.Forms.CheckBox();
			this.m_cbDSAccessSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbProcessTrackingEnable = new System.Windows.Forms.CheckBox();
			this.m_cbPrivilegeUseFailure = new System.Windows.Forms.CheckBox();
			this.m_cbPolicyChangeEnable = new System.Windows.Forms.CheckBox();
			this.m_cbPrivilegeUseSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbSystemEventEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccountLogonFailure = new System.Windows.Forms.CheckBox();
			this.m_cbLogonEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccountLogonSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbDSAccessEnable = new System.Windows.Forms.CheckBox();
			this.m_cbMgrFailure = new System.Windows.Forms.CheckBox();
			this.m_cbPrivilegeUseEnable = new System.Windows.Forms.CheckBox();
			this.m_cbMgrSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbAccountLogonEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccessFailure = new System.Windows.Forms.CheckBox();
			this.m_cbMgrEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccessSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbAccessEnable = new System.Windows.Forms.CheckBox();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "설정";
			this.userTabPage1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.userTabPage1.Location = new System.Drawing.Point(0, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(592, 462);
			this.userTabPage1.TabIndex = 1;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.m_cbProcessTrackingFailure);
			this.groupBox1.Controls.Add(this.m_cbProcessTrackingSuccess);
			this.groupBox1.Controls.Add(this.m_cbPolicyChangeFailure);
			this.groupBox1.Controls.Add(this.m_cbPolicyChangeSuccess);
			this.groupBox1.Controls.Add(this.m_cbSystemEventFailure);
			this.groupBox1.Controls.Add(this.m_cbSystemEventSuccess);
			this.groupBox1.Controls.Add(this.m_cbLogonFailure);
			this.groupBox1.Controls.Add(this.m_cbLogonSuccess);
			this.groupBox1.Controls.Add(this.m_cbDSAccessFailure);
			this.groupBox1.Controls.Add(this.m_cbDSAccessSuccess);
			this.groupBox1.Controls.Add(this.m_cbProcessTrackingEnable);
			this.groupBox1.Controls.Add(this.m_cbPrivilegeUseFailure);
			this.groupBox1.Controls.Add(this.m_cbPolicyChangeEnable);
			this.groupBox1.Controls.Add(this.m_cbPrivilegeUseSuccess);
			this.groupBox1.Controls.Add(this.m_cbSystemEventEnable);
			this.groupBox1.Controls.Add(this.m_cbAccountLogonFailure);
			this.groupBox1.Controls.Add(this.m_cbLogonEnable);
			this.groupBox1.Controls.Add(this.m_cbAccountLogonSuccess);
			this.groupBox1.Controls.Add(this.m_cbDSAccessEnable);
			this.groupBox1.Controls.Add(this.m_cbMgrFailure);
			this.groupBox1.Controls.Add(this.m_cbPrivilegeUseEnable);
			this.groupBox1.Controls.Add(this.m_cbMgrSuccess);
			this.groupBox1.Controls.Add(this.m_cbAccountLogonEnable);
			this.groupBox1.Controls.Add(this.m_cbAccessFailure);
			this.groupBox1.Controls.Add(this.m_cbMgrEnable);
			this.groupBox1.Controls.Add(this.m_cbAccessSuccess);
			this.groupBox1.Controls.Add(this.m_cbAccessEnable);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(10, 99);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 303);
			this.groupBox1.TabIndex = 15;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "감사 정책";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(229, 18);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(59, 15);
			this.label2.TabIndex = 1;
			this.label2.Text = "보안 설정";
			// 
			// m_cbProcessTrackingFailure
			// 
			this.m_cbProcessTrackingFailure.Location = new System.Drawing.Point(400, 255);
			this.m_cbProcessTrackingFailure.Name = "m_cbProcessTrackingFailure";
			this.m_cbProcessTrackingFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbProcessTrackingFailure.TabIndex = 0;
			this.m_cbProcessTrackingFailure.Tag = "Audit_09";
			this.m_cbProcessTrackingFailure.Text = "실패";
			this.m_cbProcessTrackingFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbProcessTrackingSuccess
			// 
			this.m_cbProcessTrackingSuccess.Location = new System.Drawing.Point(324, 255);
			this.m_cbProcessTrackingSuccess.Name = "m_cbProcessTrackingSuccess";
			this.m_cbProcessTrackingSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbProcessTrackingSuccess.TabIndex = 0;
			this.m_cbProcessTrackingSuccess.Tag = "Audit_09";
			this.m_cbProcessTrackingSuccess.Text = "성공";
			this.m_cbProcessTrackingSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbPolicyChangeFailure
			// 
			this.m_cbPolicyChangeFailure.Location = new System.Drawing.Point(400, 230);
			this.m_cbPolicyChangeFailure.Name = "m_cbPolicyChangeFailure";
			this.m_cbPolicyChangeFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbPolicyChangeFailure.TabIndex = 0;
			this.m_cbPolicyChangeFailure.Tag = "Audit_08";
			this.m_cbPolicyChangeFailure.Text = "실패";
			this.m_cbPolicyChangeFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbPolicyChangeSuccess
			// 
			this.m_cbPolicyChangeSuccess.Location = new System.Drawing.Point(324, 230);
			this.m_cbPolicyChangeSuccess.Name = "m_cbPolicyChangeSuccess";
			this.m_cbPolicyChangeSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbPolicyChangeSuccess.TabIndex = 0;
			this.m_cbPolicyChangeSuccess.Tag = "Audit_08";
			this.m_cbPolicyChangeSuccess.Text = "성공";
			this.m_cbPolicyChangeSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbSystemEventFailure
			// 
			this.m_cbSystemEventFailure.Location = new System.Drawing.Point(400, 205);
			this.m_cbSystemEventFailure.Name = "m_cbSystemEventFailure";
			this.m_cbSystemEventFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbSystemEventFailure.TabIndex = 0;
			this.m_cbSystemEventFailure.Tag = "Audit_07";
			this.m_cbSystemEventFailure.Text = "실패";
			this.m_cbSystemEventFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbSystemEventSuccess
			// 
			this.m_cbSystemEventSuccess.Location = new System.Drawing.Point(324, 205);
			this.m_cbSystemEventSuccess.Name = "m_cbSystemEventSuccess";
			this.m_cbSystemEventSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbSystemEventSuccess.TabIndex = 0;
			this.m_cbSystemEventSuccess.Tag = "Audit_07";
			this.m_cbSystemEventSuccess.Text = "성공";
			this.m_cbSystemEventSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbLogonFailure
			// 
			this.m_cbLogonFailure.Location = new System.Drawing.Point(400, 180);
			this.m_cbLogonFailure.Name = "m_cbLogonFailure";
			this.m_cbLogonFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbLogonFailure.TabIndex = 0;
			this.m_cbLogonFailure.Tag = "Audit_06";
			this.m_cbLogonFailure.Text = "실패";
			this.m_cbLogonFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbLogonSuccess
			// 
			this.m_cbLogonSuccess.Location = new System.Drawing.Point(324, 180);
			this.m_cbLogonSuccess.Name = "m_cbLogonSuccess";
			this.m_cbLogonSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbLogonSuccess.TabIndex = 0;
			this.m_cbLogonSuccess.Tag = "Audit_06";
			this.m_cbLogonSuccess.Text = "성공";
			this.m_cbLogonSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbDSAccessFailure
			// 
			this.m_cbDSAccessFailure.Location = new System.Drawing.Point(400, 155);
			this.m_cbDSAccessFailure.Name = "m_cbDSAccessFailure";
			this.m_cbDSAccessFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbDSAccessFailure.TabIndex = 0;
			this.m_cbDSAccessFailure.Tag = "Audit_05";
			this.m_cbDSAccessFailure.Text = "실패";
			this.m_cbDSAccessFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbDSAccessSuccess
			// 
			this.m_cbDSAccessSuccess.Location = new System.Drawing.Point(324, 155);
			this.m_cbDSAccessSuccess.Name = "m_cbDSAccessSuccess";
			this.m_cbDSAccessSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbDSAccessSuccess.TabIndex = 0;
			this.m_cbDSAccessSuccess.Tag = "Audit_05";
			this.m_cbDSAccessSuccess.Text = "성공";
			this.m_cbDSAccessSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbProcessTrackingEnable
			// 
			this.m_cbProcessTrackingEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbProcessTrackingEnable.Location = new System.Drawing.Point(16, 255);
			this.m_cbProcessTrackingEnable.Name = "m_cbProcessTrackingEnable";
			this.m_cbProcessTrackingEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbProcessTrackingEnable.TabIndex = 0;
			this.m_cbProcessTrackingEnable.Tag = "Audit_09";
			this.m_cbProcessTrackingEnable.Text = "프로세스 추적 감사";
			this.m_cbProcessTrackingEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbProcessTrackingEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbPrivilegeUseFailure
			// 
			this.m_cbPrivilegeUseFailure.Location = new System.Drawing.Point(400, 130);
			this.m_cbPrivilegeUseFailure.Name = "m_cbPrivilegeUseFailure";
			this.m_cbPrivilegeUseFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbPrivilegeUseFailure.TabIndex = 0;
			this.m_cbPrivilegeUseFailure.Tag = "Audit_04";
			this.m_cbPrivilegeUseFailure.Text = "실패";
			this.m_cbPrivilegeUseFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbPolicyChangeEnable
			// 
			this.m_cbPolicyChangeEnable.Checked = true;
			this.m_cbPolicyChangeEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_cbPolicyChangeEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPolicyChangeEnable.Location = new System.Drawing.Point(16, 230);
			this.m_cbPolicyChangeEnable.Name = "m_cbPolicyChangeEnable";
			this.m_cbPolicyChangeEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbPolicyChangeEnable.TabIndex = 0;
			this.m_cbPolicyChangeEnable.Tag = "Audit_08";
			this.m_cbPolicyChangeEnable.Text = "정책 변경 감사";
			this.m_cbPolicyChangeEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbPolicyChangeEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbPrivilegeUseSuccess
			// 
			this.m_cbPrivilegeUseSuccess.Location = new System.Drawing.Point(324, 130);
			this.m_cbPrivilegeUseSuccess.Name = "m_cbPrivilegeUseSuccess";
			this.m_cbPrivilegeUseSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbPrivilegeUseSuccess.TabIndex = 0;
			this.m_cbPrivilegeUseSuccess.Tag = "Audit_04";
			this.m_cbPrivilegeUseSuccess.Text = "성공";
			this.m_cbPrivilegeUseSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbSystemEventEnable
			// 
			this.m_cbSystemEventEnable.Checked = true;
			this.m_cbSystemEventEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_cbSystemEventEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbSystemEventEnable.Location = new System.Drawing.Point(16, 205);
			this.m_cbSystemEventEnable.Name = "m_cbSystemEventEnable";
			this.m_cbSystemEventEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbSystemEventEnable.TabIndex = 0;
			this.m_cbSystemEventEnable.Tag = "Audit_07";
			this.m_cbSystemEventEnable.Text = "시스템 이벤트 감사";
			this.m_cbSystemEventEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbSystemEventEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccountLogonFailure
			// 
			this.m_cbAccountLogonFailure.Location = new System.Drawing.Point(400, 105);
			this.m_cbAccountLogonFailure.Name = "m_cbAccountLogonFailure";
			this.m_cbAccountLogonFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbAccountLogonFailure.TabIndex = 0;
			this.m_cbAccountLogonFailure.Tag = "Audit_03";
			this.m_cbAccountLogonFailure.Text = "실패";
			this.m_cbAccountLogonFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbLogonEnable
			// 
			this.m_cbLogonEnable.Checked = true;
			this.m_cbLogonEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_cbLogonEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbLogonEnable.Location = new System.Drawing.Point(16, 180);
			this.m_cbLogonEnable.Name = "m_cbLogonEnable";
			this.m_cbLogonEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbLogonEnable.TabIndex = 0;
			this.m_cbLogonEnable.Tag = "Audit_06";
			this.m_cbLogonEnable.Text = "로그온 이벤트 감사";
			this.m_cbLogonEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbLogonEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccountLogonSuccess
			// 
			this.m_cbAccountLogonSuccess.Location = new System.Drawing.Point(324, 105);
			this.m_cbAccountLogonSuccess.Name = "m_cbAccountLogonSuccess";
			this.m_cbAccountLogonSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbAccountLogonSuccess.TabIndex = 0;
			this.m_cbAccountLogonSuccess.Tag = "Audit_03";
			this.m_cbAccountLogonSuccess.Text = "성공";
			this.m_cbAccountLogonSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbDSAccessEnable
			// 
			this.m_cbDSAccessEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbDSAccessEnable.Location = new System.Drawing.Point(16, 155);
			this.m_cbDSAccessEnable.Name = "m_cbDSAccessEnable";
			this.m_cbDSAccessEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbDSAccessEnable.TabIndex = 0;
			this.m_cbDSAccessEnable.Tag = "Audit_05";
			this.m_cbDSAccessEnable.Text = "디렉터리 서비스 엑세스 감사";
			this.m_cbDSAccessEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbDSAccessEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbMgrFailure
			// 
			this.m_cbMgrFailure.Location = new System.Drawing.Point(400, 80);
			this.m_cbMgrFailure.Name = "m_cbMgrFailure";
			this.m_cbMgrFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbMgrFailure.TabIndex = 0;
			this.m_cbMgrFailure.Tag = "Audit_02";
			this.m_cbMgrFailure.Text = "실패";
			this.m_cbMgrFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbPrivilegeUseEnable
			// 
			this.m_cbPrivilegeUseEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPrivilegeUseEnable.Location = new System.Drawing.Point(16, 130);
			this.m_cbPrivilegeUseEnable.Name = "m_cbPrivilegeUseEnable";
			this.m_cbPrivilegeUseEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbPrivilegeUseEnable.TabIndex = 0;
			this.m_cbPrivilegeUseEnable.Tag = "Audit_04";
			this.m_cbPrivilegeUseEnable.Text = "권한 사용 감사";
			this.m_cbPrivilegeUseEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbPrivilegeUseEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbMgrSuccess
			// 
			this.m_cbMgrSuccess.Location = new System.Drawing.Point(324, 80);
			this.m_cbMgrSuccess.Name = "m_cbMgrSuccess";
			this.m_cbMgrSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbMgrSuccess.TabIndex = 0;
			this.m_cbMgrSuccess.Tag = "Audit_02";
			this.m_cbMgrSuccess.Text = "성공";
			this.m_cbMgrSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbAccountLogonEnable
			// 
			this.m_cbAccountLogonEnable.Checked = true;
			this.m_cbAccountLogonEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_cbAccountLogonEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccountLogonEnable.Location = new System.Drawing.Point(16, 105);
			this.m_cbAccountLogonEnable.Name = "m_cbAccountLogonEnable";
			this.m_cbAccountLogonEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbAccountLogonEnable.TabIndex = 0;
			this.m_cbAccountLogonEnable.Tag = "Audit_03";
			this.m_cbAccountLogonEnable.Text = "계정 로그온 이벤트 감사";
			this.m_cbAccountLogonEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbAccountLogonEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccessFailure
			// 
			this.m_cbAccessFailure.Location = new System.Drawing.Point(400, 55);
			this.m_cbAccessFailure.Name = "m_cbAccessFailure";
			this.m_cbAccessFailure.Size = new System.Drawing.Size(70, 19);
			this.m_cbAccessFailure.TabIndex = 0;
			this.m_cbAccessFailure.Tag = "Audit_01";
			this.m_cbAccessFailure.Text = "실패";
			this.m_cbAccessFailure.UseVisualStyleBackColor = true;
			// 
			// m_cbMgrEnable
			// 
			this.m_cbMgrEnable.Checked = true;
			this.m_cbMgrEnable.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_cbMgrEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbMgrEnable.Location = new System.Drawing.Point(16, 80);
			this.m_cbMgrEnable.Name = "m_cbMgrEnable";
			this.m_cbMgrEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbMgrEnable.TabIndex = 0;
			this.m_cbMgrEnable.Tag = "Audit_02";
			this.m_cbMgrEnable.Text = "계정 관리 감사";
			this.m_cbMgrEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbMgrEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccessSuccess
			// 
			this.m_cbAccessSuccess.Location = new System.Drawing.Point(324, 55);
			this.m_cbAccessSuccess.Name = "m_cbAccessSuccess";
			this.m_cbAccessSuccess.Size = new System.Drawing.Size(70, 19);
			this.m_cbAccessSuccess.TabIndex = 0;
			this.m_cbAccessSuccess.Tag = "Audit_01";
			this.m_cbAccessSuccess.Text = "성공";
			this.m_cbAccessSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbAccessEnable
			// 
			this.m_cbAccessEnable.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccessEnable.Location = new System.Drawing.Point(16, 55);
			this.m_cbAccessEnable.Name = "m_cbAccessEnable";
			this.m_cbAccessEnable.Size = new System.Drawing.Size(210, 20);
			this.m_cbAccessEnable.TabIndex = 0;
			this.m_cbAccessEnable.Tag = "Audit_01";
			this.m_cbAccessEnable.Text = "개체 엑세스 감사";
			this.m_cbAccessEnable.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_cbAccessEnable.UseVisualStyleBackColor = true;
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.White;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button3.Location = new System.Drawing.Point(374, 35);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 30);
			this.button3.TabIndex = 20;
			this.button3.Text = "Refresh";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.White;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button4.Location = new System.Drawing.Point(480, 35);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 30);
			this.button4.TabIndex = 21;
			this.button4.Text = "Apply";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// EventAuditControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.userTabPage1);
			this.Name = "EventAuditControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private UserTabPage userTabPage1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingFailure;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingSuccess;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeFailure;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeSuccess;
		private System.Windows.Forms.CheckBox m_cbSystemEventFailure;
		private System.Windows.Forms.CheckBox m_cbSystemEventSuccess;
		private System.Windows.Forms.CheckBox m_cbLogonFailure;
		private System.Windows.Forms.CheckBox m_cbLogonSuccess;
		private System.Windows.Forms.CheckBox m_cbDSAccessFailure;
		private System.Windows.Forms.CheckBox m_cbDSAccessSuccess;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingEnable;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseFailure;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeEnable;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseSuccess;
		private System.Windows.Forms.CheckBox m_cbSystemEventEnable;
		private System.Windows.Forms.CheckBox m_cbAccountLogonFailure;
		private System.Windows.Forms.CheckBox m_cbLogonEnable;
		private System.Windows.Forms.CheckBox m_cbAccountLogonSuccess;
		private System.Windows.Forms.CheckBox m_cbDSAccessEnable;
		private System.Windows.Forms.CheckBox m_cbMgrFailure;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseEnable;
		private System.Windows.Forms.CheckBox m_cbMgrSuccess;
		private System.Windows.Forms.CheckBox m_cbAccountLogonEnable;
		private System.Windows.Forms.CheckBox m_cbAccessFailure;
		private System.Windows.Forms.CheckBox m_cbMgrEnable;
		private System.Windows.Forms.CheckBox m_cbAccessSuccess;
		private System.Windows.Forms.CheckBox m_cbAccessEnable;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
	}
}
