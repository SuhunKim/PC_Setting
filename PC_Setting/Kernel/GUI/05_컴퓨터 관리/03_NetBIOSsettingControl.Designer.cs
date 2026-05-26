namespace PC_Setting {

	partial class NetBIOSsettingControl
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
			this.lstAdapters = new System.Windows.Forms.ListBox();
			this.m_gbSetting1 = new System.Windows.Forms.GroupBox();
			this.rbDisable = new System.Windows.Forms.RadioButton();
			this.rbEnable = new System.Windows.Forms.RadioButton();
			this.rbDefault = new System.Windows.Forms.RadioButton();
			this.label7 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.m_lbSelected = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.m_btnEditorOpen = new System.Windows.Forms.Button();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.m_lbGlobalStatus = new System.Windows.Forms.Label();
			this.m_gbSetting1.SuspendLayout();
			this.SuspendLayout();
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "컴퓨터 관리 - NetBIOS";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(2, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 21;
			// 
			// lstAdapters
			// 
			this.lstAdapters.FormattingEnabled = true;
			this.lstAdapters.ItemHeight = 17;
			this.lstAdapters.Location = new System.Drawing.Point(17, 37);
			this.lstAdapters.Name = "lstAdapters";
			this.lstAdapters.Size = new System.Drawing.Size(162, 72);
			this.lstAdapters.TabIndex = 22;
			this.lstAdapters.SelectedIndexChanged += new System.EventHandler(this.LstAdapters_SelectedIndexChanged);
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.BackColor = System.Drawing.Color.White;
			this.m_gbSetting1.Controls.Add(this.m_lbGlobalStatus);
			this.m_gbSetting1.Controls.Add(this.rbDisable);
			this.m_gbSetting1.Controls.Add(this.rbEnable);
			this.m_gbSetting1.Controls.Add(this.rbDefault);
			this.m_gbSetting1.Controls.Add(this.lstAdapters);
			this.m_gbSetting1.Controls.Add(this.label7);
			this.m_gbSetting1.Controls.Add(this.label5);
			this.m_gbSetting1.Controls.Add(this.label1);
			this.m_gbSetting1.Controls.Add(this.m_lbSelected);
			this.m_gbSetting1.Controls.Add(this.label4);
			this.m_gbSetting1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(21, 130);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(565, 226);
			this.m_gbSetting1.TabIndex = 23;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "NetBIOS 설정";
			// 
			// rbDisable
			// 
			this.rbDisable.AutoSize = true;
			this.rbDisable.Location = new System.Drawing.Point(329, 139);
			this.rbDisable.Name = "rbDisable";
			this.rbDisable.Size = new System.Drawing.Size(223, 21);
			this.rbDisable.TabIndex = 6;
			this.rbDisable.TabStop = true;
			this.rbDisable.Text = "NetBIOS over TCP/IP 사용 안 함";
			this.rbDisable.UseVisualStyleBackColor = true;
			// 
			// rbEnable
			// 
			this.rbEnable.AutoSize = true;
			this.rbEnable.Location = new System.Drawing.Point(329, 109);
			this.rbEnable.Name = "rbEnable";
			this.rbEnable.Size = new System.Drawing.Size(187, 21);
			this.rbEnable.TabIndex = 6;
			this.rbEnable.TabStop = true;
			this.rbEnable.Text = "NetBIOS over TCP/IP 사용";
			this.rbEnable.UseVisualStyleBackColor = true;
			// 
			// rbDefault
			// 
			this.rbDefault.AutoSize = true;
			this.rbDefault.Location = new System.Drawing.Point(329, 82);
			this.rbDefault.Name = "rbDefault";
			this.rbDefault.Size = new System.Drawing.Size(168, 21);
			this.rbDefault.TabIndex = 6;
			this.rbDefault.TabStop = true;
			this.rbDefault.Text = "DHCP 서버의 설정 사용";
			this.rbDefault.UseVisualStyleBackColor = true;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(227, 141);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(73, 17);
			this.label7.TabIndex = 5;
			this.label7.Text = "로그 크기 :";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(226, 108);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(73, 17);
			this.label5.TabIndex = 5;
			this.label5.Text = "로그 경로 :";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(227, 37);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(75, 17);
			this.label1.TabIndex = 5;
			this.label1.Text = "선택 Item :";
			// 
			// m_lbSelected
			// 
			this.m_lbSelected.AutoSize = true;
			this.m_lbSelected.Location = new System.Drawing.Point(326, 37);
			this.m_lbSelected.Name = "m_lbSelected";
			this.m_lbSelected.Size = new System.Drawing.Size(58, 17);
			this.m_lbSelected.TabIndex = 5;
			this.m_lbSelected.Text = "selected";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(226, 78);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 17);
			this.label4.TabIndex = 5;
			this.label4.Text = "전체 이름 :";
			// 
			// m_btnEditorOpen
			// 
			this.m_btnEditorOpen.BackColor = System.Drawing.Color.White;
			this.m_btnEditorOpen.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnEditorOpen.Location = new System.Drawing.Point(486, 40);
			this.m_btnEditorOpen.Name = "m_btnEditorOpen";
			this.m_btnEditorOpen.Size = new System.Drawing.Size(100, 30);
			this.m_btnEditorOpen.TabIndex = 29;
			this.m_btnEditorOpen.Text = "Apply";
			this.m_btnEditorOpen.UseVisualStyleBackColor = false;
			this.m_btnEditorOpen.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// m_btnRefresh
			// 
			this.m_btnRefresh.BackColor = System.Drawing.Color.White;
			this.m_btnRefresh.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnRefresh.Location = new System.Drawing.Point(380, 40);
			this.m_btnRefresh.Name = "m_btnRefresh";
			this.m_btnRefresh.Size = new System.Drawing.Size(100, 30);
			this.m_btnRefresh.TabIndex = 28;
			this.m_btnRefresh.Text = "Refresh";
			this.m_btnRefresh.UseVisualStyleBackColor = false;
			this.m_btnRefresh.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// m_lbGlobalStatus
			// 
			this.m_lbGlobalStatus.AutoSize = true;
			this.m_lbGlobalStatus.Location = new System.Drawing.Point(517, 197);
			this.m_lbGlobalStatus.Name = "m_lbGlobalStatus";
			this.m_lbGlobalStatus.Size = new System.Drawing.Size(35, 17);
			this.m_lbGlobalStatus.TabIndex = 30;
			this.m_lbGlobalStatus.Text = "FAIL";
			// 
			// NetBIOSsettingControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.m_btnEditorOpen);
			this.Controls.Add(this.m_btnRefresh);
			this.Controls.Add(this.m_gbSetting1);
			this.Controls.Add(this.userTabPage1);
			this.Name = "NetBIOSsettingControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private UserTabPage userTabPage1;
		private System.Windows.Forms.ListBox lstAdapters;
		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button m_btnEditorOpen;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.RadioButton rbDisable;
		private System.Windows.Forms.RadioButton rbEnable;
		private System.Windows.Forms.RadioButton rbDefault;
		private System.Windows.Forms.Label m_lbSelected;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label m_lbGlobalStatus;
	}
}
