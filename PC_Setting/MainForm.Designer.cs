namespace PC_Setting
{
	partial class MainForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form 디자이너에서 생성한 코드

		private void InitializeComponent()
		{
			this.panel2 = new System.Windows.Forms.Panel();
			this.btnMenuSettings = new System.Windows.Forms.Button();
			this.pnlSubComputer = new System.Windows.Forms.Panel();
			this.button1 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.m_MenuComputerMgr = new System.Windows.Forms.Button();
			this.pnlSubPolicy = new System.Windows.Forms.Panel();
			this.m_SubMenuPrivilege = new System.Windows.Forms.Button();
			this.m_SubMenuAudit = new System.Windows.Forms.Button();
			this.btnCatLocalPolicy = new System.Windows.Forms.Button();
			this.pnlSubAccount = new System.Windows.Forms.Panel();
			this.btnMenuLocalAccount = new System.Windows.Forms.Button();
			this.m_SubMenuPassword = new System.Windows.Forms.Button();
			this.m_MenuPolicy = new System.Windows.Forms.Button();
			this.m_MenuInfo = new System.Windows.Forms.Button();
			this.btnMenuDashboard = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel2.SuspendLayout();
			this.pnlSubComputer.SuspendLayout();
			this.pnlSubPolicy.SuspendLayout();
			this.pnlSubAccount.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.panel2.Controls.Add(this.btnMenuSettings);
			this.panel2.Controls.Add(this.pnlSubComputer);
			this.panel2.Controls.Add(this.m_MenuComputerMgr);
			this.panel2.Controls.Add(this.pnlSubPolicy);
			this.panel2.Controls.Add(this.btnCatLocalPolicy);
			this.panel2.Controls.Add(this.pnlSubAccount);
			this.panel2.Controls.Add(this.m_MenuPolicy);
			this.panel2.Controls.Add(this.m_MenuInfo);
			this.panel2.Controls.Add(this.btnMenuDashboard);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(220, 600);
			this.panel2.TabIndex = 6;
			// 
			// btnMenuSettings
			// 
			this.btnMenuSettings.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnMenuSettings.FlatAppearance.BorderSize = 0;
			this.btnMenuSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnMenuSettings.ForeColor = System.Drawing.Color.White;
			this.btnMenuSettings.Location = new System.Drawing.Point(0, 555);
			this.btnMenuSettings.Name = "btnMenuSettings";
			this.btnMenuSettings.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.btnMenuSettings.Size = new System.Drawing.Size(220, 45);
			this.btnMenuSettings.TabIndex = 99;
			this.btnMenuSettings.Tag = "99";
			this.btnMenuSettings.Text = "환경 설정";
			this.btnMenuSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnMenuSettings.UseVisualStyleBackColor = true;
			// 
			// pnlSubComputer
			// 
			this.pnlSubComputer.Controls.Add(this.button1);
			this.pnlSubComputer.Controls.Add(this.button3);
			this.pnlSubComputer.Controls.Add(this.button2);
			this.pnlSubComputer.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSubComputer.Location = new System.Drawing.Point(0, 420);
			this.pnlSubComputer.Name = "pnlSubComputer";
			this.pnlSubComputer.Size = new System.Drawing.Size(220, 135);
			this.pnlSubComputer.TabIndex = 31;
			// 
			// button1
			// 
			this.button1.Dock = System.Windows.Forms.DockStyle.Top;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(0, 90);
			this.button1.Name = "button1";
			this.button1.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.button1.Size = new System.Drawing.Size(220, 45);
			this.button1.TabIndex = 32;
			this.button1.Tag = "32";
			this.button1.Text = "NetBIOS 설정";
			this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button1.UseVisualStyleBackColor = true;
			// 
			// button3
			// 
			this.button3.Dock = System.Windows.Forms.DockStyle.Top;
			this.button3.FlatAppearance.BorderSize = 0;
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.ForeColor = System.Drawing.Color.White;
			this.button3.Location = new System.Drawing.Point(0, 45);
			this.button3.Name = "button3";
			this.button3.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.button3.Size = new System.Drawing.Size(220, 45);
			this.button3.TabIndex = 31;
			this.button3.Tag = "31";
			this.button3.Text = "네트워크 보안";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = true;
			// 
			// button2
			// 
			this.button2.Dock = System.Windows.Forms.DockStyle.Top;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.ForeColor = System.Drawing.Color.White;
			this.button2.Location = new System.Drawing.Point(0, 0);
			this.button2.Name = "button2";
			this.button2.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.button2.Size = new System.Drawing.Size(220, 45);
			this.button2.TabIndex = 30;
			this.button2.Tag = "30";
			this.button2.Text = "이벤트 로그 정책";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = true;
			// 
			// m_MenuComputerMgr
			// 
			this.m_MenuComputerMgr.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuComputerMgr.FlatAppearance.BorderSize = 0;
			this.m_MenuComputerMgr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuComputerMgr.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuComputerMgr.ForeColor = System.Drawing.Color.White;
			this.m_MenuComputerMgr.Location = new System.Drawing.Point(0, 370);
			this.m_MenuComputerMgr.Name = "m_MenuComputerMgr";
			this.m_MenuComputerMgr.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuComputerMgr.Size = new System.Drawing.Size(220, 50);
			this.m_MenuComputerMgr.TabIndex = 30;
			this.m_MenuComputerMgr.Text = "컴퓨터 관리 ▾";
			this.m_MenuComputerMgr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuComputerMgr.UseVisualStyleBackColor = true;
			// 
			// pnlSubPolicy
			// 
			this.pnlSubPolicy.Controls.Add(this.m_SubMenuPrivilege);
			this.pnlSubPolicy.Controls.Add(this.m_SubMenuAudit);
			this.pnlSubPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSubPolicy.Location = new System.Drawing.Point(0, 280);
			this.pnlSubPolicy.Name = "pnlSubPolicy";
			this.pnlSubPolicy.Size = new System.Drawing.Size(220, 90);
			this.pnlSubPolicy.TabIndex = 21;
			// 
			// m_SubMenuPrivilege
			// 
			this.m_SubMenuPrivilege.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuPrivilege.FlatAppearance.BorderSize = 0;
			this.m_SubMenuPrivilege.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuPrivilege.ForeColor = System.Drawing.Color.White;
			this.m_SubMenuPrivilege.Location = new System.Drawing.Point(0, 45);
			this.m_SubMenuPrivilege.Name = "m_SubMenuPrivilege";
			this.m_SubMenuPrivilege.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuPrivilege.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuPrivilege.TabIndex = 22;
			this.m_SubMenuPrivilege.Tag = "22";
			this.m_SubMenuPrivilege.Text = "사용자 권한 할당";
			this.m_SubMenuPrivilege.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPrivilege.UseVisualStyleBackColor = true;
			// 
			// m_SubMenuAudit
			// 
			this.m_SubMenuAudit.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuAudit.FlatAppearance.BorderSize = 0;
			this.m_SubMenuAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuAudit.ForeColor = System.Drawing.Color.White;
			this.m_SubMenuAudit.Location = new System.Drawing.Point(0, 0);
			this.m_SubMenuAudit.Name = "m_SubMenuAudit";
			this.m_SubMenuAudit.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuAudit.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuAudit.TabIndex = 21;
			this.m_SubMenuAudit.Tag = "21";
			this.m_SubMenuAudit.Text = "감사 정책";
			this.m_SubMenuAudit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuAudit.UseVisualStyleBackColor = true;
			// 
			// btnCatLocalPolicy
			// 
			this.btnCatLocalPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnCatLocalPolicy.FlatAppearance.BorderSize = 0;
			this.btnCatLocalPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCatLocalPolicy.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.btnCatLocalPolicy.ForeColor = System.Drawing.Color.White;
			this.btnCatLocalPolicy.Location = new System.Drawing.Point(0, 230);
			this.btnCatLocalPolicy.Name = "btnCatLocalPolicy";
			this.btnCatLocalPolicy.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.btnCatLocalPolicy.Size = new System.Drawing.Size(220, 50);
			this.btnCatLocalPolicy.TabIndex = 20;
			this.btnCatLocalPolicy.Text = "로컬 정책 ▾";
			this.btnCatLocalPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnCatLocalPolicy.UseVisualStyleBackColor = true;
			// 
			// pnlSubAccount
			// 
			this.pnlSubAccount.Controls.Add(this.btnMenuLocalAccount);
			this.pnlSubAccount.Controls.Add(this.m_SubMenuPassword);
			this.pnlSubAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSubAccount.Location = new System.Drawing.Point(0, 140);
			this.pnlSubAccount.Name = "pnlSubAccount";
			this.pnlSubAccount.Size = new System.Drawing.Size(220, 90);
			this.pnlSubAccount.TabIndex = 11;
			// 
			// btnMenuLocalAccount
			// 
			this.btnMenuLocalAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnMenuLocalAccount.FlatAppearance.BorderSize = 0;
			this.btnMenuLocalAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnMenuLocalAccount.ForeColor = System.Drawing.Color.White;
			this.btnMenuLocalAccount.Location = new System.Drawing.Point(0, 45);
			this.btnMenuLocalAccount.Name = "btnMenuLocalAccount";
			this.btnMenuLocalAccount.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.btnMenuLocalAccount.Size = new System.Drawing.Size(220, 45);
			this.btnMenuLocalAccount.TabIndex = 23;
			this.btnMenuLocalAccount.Tag = "23";
			this.btnMenuLocalAccount.Text = "로컬 계정";
			this.btnMenuLocalAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnMenuLocalAccount.UseVisualStyleBackColor = true;
			// 
			// m_SubMenuPassword
			// 
			this.m_SubMenuPassword.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuPassword.FlatAppearance.BorderSize = 0;
			this.m_SubMenuPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuPassword.ForeColor = System.Drawing.Color.White;
			this.m_SubMenuPassword.Location = new System.Drawing.Point(0, 0);
			this.m_SubMenuPassword.Name = "m_SubMenuPassword";
			this.m_SubMenuPassword.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuPassword.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuPassword.TabIndex = 20;
			this.m_SubMenuPassword.Tag = "20";
			this.m_SubMenuPassword.Text = "암호 정책";
			this.m_SubMenuPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPassword.UseVisualStyleBackColor = true;
			// 
			// m_MenuPolicy
			// 
			this.m_MenuPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuPolicy.FlatAppearance.BorderSize = 0;
			this.m_MenuPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuPolicy.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuPolicy.ForeColor = System.Drawing.Color.White;
			this.m_MenuPolicy.Location = new System.Drawing.Point(0, 90);
			this.m_MenuPolicy.Name = "m_MenuPolicy";
			this.m_MenuPolicy.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuPolicy.Size = new System.Drawing.Size(220, 50);
			this.m_MenuPolicy.TabIndex = 10;
			this.m_MenuPolicy.Text = "계정 정책 ▾";
			this.m_MenuPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuPolicy.UseVisualStyleBackColor = true;
			// 
			// m_MenuInfo
			// 
			this.m_MenuInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuInfo.FlatAppearance.BorderSize = 0;
			this.m_MenuInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuInfo.ForeColor = System.Drawing.Color.White;
			this.m_MenuInfo.Location = new System.Drawing.Point(0, 45);
			this.m_MenuInfo.Name = "m_MenuInfo";
			this.m_MenuInfo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuInfo.Size = new System.Drawing.Size(220, 45);
			this.m_MenuInfo.TabIndex = 10;
			this.m_MenuInfo.Tag = "10";
			this.m_MenuInfo.Text = "PC 정보";
			this.m_MenuInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuInfo.UseVisualStyleBackColor = true;
			// 
			// btnMenuDashboard
			// 
			this.btnMenuDashboard.Dock = System.Windows.Forms.DockStyle.Top;
			this.btnMenuDashboard.FlatAppearance.BorderSize = 0;
			this.btnMenuDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnMenuDashboard.ForeColor = System.Drawing.Color.White;
			this.btnMenuDashboard.Location = new System.Drawing.Point(0, 0);
			this.btnMenuDashboard.Name = "btnMenuDashboard";
			this.btnMenuDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.btnMenuDashboard.Size = new System.Drawing.Size(220, 45);
			this.btnMenuDashboard.TabIndex = 0;
			this.btnMenuDashboard.Tag = "0";
			this.btnMenuDashboard.Text = "대시보드";
			this.btnMenuDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnMenuDashboard.UseVisualStyleBackColor = true;
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.Transparent;
			this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new System.Drawing.Point(220, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(700, 600);
			this.panel3.TabIndex = 7;
			// 
			// MainForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.ClientSize = new System.Drawing.Size(920, 600);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panel2);
			this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PC SETTINGS";
			this.panel2.ResumeLayout(false);
			this.pnlSubComputer.ResumeLayout(false);
			this.pnlSubPolicy.ResumeLayout(false);
			this.pnlSubAccount.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button m_SubMenuPrivilege;
		private System.Windows.Forms.Button m_SubMenuAudit;
		private System.Windows.Forms.Button m_MenuComputerMgr;
		private System.Windows.Forms.Button m_SubMenuPassword;
		private System.Windows.Forms.Button m_MenuPolicy;
		private System.Windows.Forms.Button m_MenuInfo;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Button btnMenuLocalAccount;
		private System.Windows.Forms.Button btnMenuDashboard;
		private System.Windows.Forms.Panel pnlSubPolicy;
		private System.Windows.Forms.Panel pnlSubComputer;
		private System.Windows.Forms.Panel pnlSubAccount;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button btnCatLocalPolicy;
		private System.Windows.Forms.Button btnMenuSettings;
	}
}