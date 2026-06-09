namespace PC_Setting
{
	partial class EventLogPolicyControl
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
			this.m_gbSetting1 = new System.Windows.Forms.GroupBox();
			this.label7 = new System.Windows.Forms.Label();
			this.lblMaxSize = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.lblLogPath = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lblLogName = new System.Windows.Forms.Label();
			this.checkBox4 = new System.Windows.Forms.CheckBox();
			this.label2 = new System.Windows.Forms.Label();
			this.lblCurrent = new System.Windows.Forms.Label();
			this.lblStatus = new System.Windows.Forms.Label();
			this.m_btnEditorOpen = new System.Windows.Forms.Button();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.label9 = new System.Windows.Forms.Label();
			this.lblStandard = new System.Windows.Forms.Label();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.label1 = new System.Windows.Forms.Label();
			this.m_gbSetting1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.BackColor = System.Drawing.Color.White;
			this.m_gbSetting1.Controls.Add(this.label7);
			this.m_gbSetting1.Controls.Add(this.lblMaxSize);
			this.m_gbSetting1.Controls.Add(this.label5);
			this.m_gbSetting1.Controls.Add(this.lblLogPath);
			this.m_gbSetting1.Controls.Add(this.label4);
			this.m_gbSetting1.Controls.Add(this.lblLogName);
			this.m_gbSetting1.Controls.Add(this.checkBox4);
			this.m_gbSetting1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(3, 104);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(580, 178);
			this.m_gbSetting1.TabIndex = 18;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "보안 로그 상세 정보";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(40, 117);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(73, 17);
			this.label7.TabIndex = 5;
			this.label7.Text = "로그 크기 :";
			// 
			// lblMaxSize
			// 
			this.lblMaxSize.AutoSize = true;
			this.lblMaxSize.Location = new System.Drawing.Point(119, 117);
			this.lblMaxSize.Name = "lblMaxSize";
			this.lblMaxSize.Size = new System.Drawing.Size(42, 17);
			this.lblMaxSize.TabIndex = 5;
			this.lblMaxSize.Text = "0 MB";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(39, 84);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(73, 17);
			this.label5.TabIndex = 5;
			this.label5.Text = "로그 경로 :";
			// 
			// lblLogPath
			// 
			this.lblLogPath.AutoSize = true;
			this.lblLogPath.Location = new System.Drawing.Point(118, 84);
			this.lblLogPath.Name = "lblLogPath";
			this.lblLogPath.Size = new System.Drawing.Size(34, 17);
			this.lblLogPath.TabIndex = 5;
			this.lblLogPath.Text = "경로";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(39, 54);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 17);
			this.label4.TabIndex = 5;
			this.label4.Text = "전체 이름 :";
			// 
			// lblLogName
			// 
			this.lblLogName.AutoSize = true;
			this.lblLogName.Location = new System.Drawing.Point(118, 54);
			this.lblLogName.Name = "lblLogName";
			this.lblLogName.Size = new System.Drawing.Size(34, 17);
			this.lblLogName.TabIndex = 5;
			this.lblLogName.Text = "이름";
			// 
			// checkBox4
			// 
			this.checkBox4.Checked = true;
			this.checkBox4.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox4.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox4.Location = new System.Drawing.Point(16, 31);
			this.checkBox4.Name = "checkBox4";
			this.checkBox4.Size = new System.Drawing.Size(401, 20);
			this.checkBox4.TabIndex = 0;
			this.checkBox4.Text = "보안 로그 최대 크기 도달 시 (SecurityLogRetention)";
			this.checkBox4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.checkBox4.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(40, 102);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(59, 15);
			this.label2.TabIndex = 5;
			this.label2.Text = "현재 설정";
			// 
			// lblCurrent
			// 
			this.lblCurrent.AutoSize = true;
			this.lblCurrent.Location = new System.Drawing.Point(105, 102);
			this.lblCurrent.Name = "lblCurrent";
			this.lblCurrent.Size = new System.Drawing.Size(71, 15);
			this.lblCurrent.TabIndex = 5;
			this.lblCurrent.Text = "필요한 경우";
			// 
			// lblStatus
			// 
			this.lblStatus.AutoSize = true;
			this.lblStatus.Location = new System.Drawing.Point(415, 102);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(32, 15);
			this.lblStatus.TabIndex = 5;
			this.lblStatus.Text = "FAIL";
			// 
			// m_btnEditorOpen
			// 
			this.m_btnEditorOpen.BackColor = System.Drawing.Color.White;
			this.m_btnEditorOpen.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnEditorOpen.Location = new System.Drawing.Point(483, 43);
			this.m_btnEditorOpen.Name = "m_btnEditorOpen";
			this.m_btnEditorOpen.Size = new System.Drawing.Size(100, 30);
			this.m_btnEditorOpen.TabIndex = 27;
			this.m_btnEditorOpen.Text = "Editor Open";
			this.m_btnEditorOpen.UseVisualStyleBackColor = false;
			this.m_btnEditorOpen.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// m_btnRefresh
			// 
			this.m_btnRefresh.BackColor = System.Drawing.Color.White;
			this.m_btnRefresh.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnRefresh.Location = new System.Drawing.Point(377, 43);
			this.m_btnRefresh.Name = "m_btnRefresh";
			this.m_btnRefresh.Size = new System.Drawing.Size(100, 30);
			this.m_btnRefresh.TabIndex = 26;
			this.m_btnRefresh.Text = "ExcuteRefresh";
			this.m_btnRefresh.UseVisualStyleBackColor = false;
			this.m_btnRefresh.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(40, 65);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(59, 15);
			this.label9.TabIndex = 5;
			this.label9.Text = "권장 기준";
			// 
			// lblStandard
			// 
			this.lblStandard.AutoSize = true;
			this.lblStandard.Location = new System.Drawing.Point(105, 65);
			this.lblStandard.Name = "lblStandard";
			this.lblStandard.Size = new System.Drawing.Size(83, 15);
			this.lblStandard.TabIndex = 5;
			this.lblStandard.Text = "로그가 꽉차면";
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.label9);
			this.groupBox1.Controls.Add(this.lblStandard);
			this.groupBox1.Controls.Add(this.checkBox1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.lblStatus);
			this.groupBox1.Controls.Add(this.lblCurrent);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(3, 288);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 178);
			this.groupBox1.TabIndex = 18;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "정책 상태 평가";
			// 
			// checkBox1
			// 
			this.checkBox1.Checked = true;
			this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox1.Location = new System.Drawing.Point(16, 31);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(401, 20);
			this.checkBox1.TabIndex = 0;
			this.checkBox1.Text = "보안 로그 최대 크기 도달 시 (SecurityLogRetention)";
			this.checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.checkBox1.UseVisualStyleBackColor = true;
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "컴퓨터 관리 - 이벤트뷰어";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(2, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 17;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.White;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.label1.Location = new System.Drawing.Point(16, 51);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(301, 15);
			this.label1.TabIndex = 5;
			this.label1.Text = "이벤트 뷰어 경로 : [Windows 로그] -> [보안] -> [속성]";
			// 
			// EventLogPolicyControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.Controls.Add(this.m_btnEditorOpen);
			this.Controls.Add(this.m_btnRefresh);
			this.Controls.Add(this.m_gbSetting1);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.userTabPage1);
			this.Name = "EventLogPolicyControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private UserTabPage userTabPage1;
		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.CheckBox checkBox4;
		private System.Windows.Forms.Label lblStatus;
		private System.Windows.Forms.Label lblCurrent;
		private System.Windows.Forms.Button m_btnEditorOpen;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblMaxSize;
		private System.Windows.Forms.Label lblLogPath;
		private System.Windows.Forms.Label lblLogName;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label lblStandard;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.CheckBox checkBox1;
		private System.Windows.Forms.Label label1;
	}
}
