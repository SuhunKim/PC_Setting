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
			this.m_MenuSettings = new System.Windows.Forms.Button();
			this.pnlSubComputer = new System.Windows.Forms.Panel();
			this.m_SubMenuNetBIOS = new System.Windows.Forms.Button();
			this.m_SubMenuNetwork = new System.Windows.Forms.Button();
			this.m_SubMenuEventLog = new System.Windows.Forms.Button();
			this.m_MenuComputerMgr = new System.Windows.Forms.Button();
			this.pnlSubPolicy = new System.Windows.Forms.Panel();
			this.m_SubMenuPrivilege = new System.Windows.Forms.Button();
			this.m_SubMenuAudit = new System.Windows.Forms.Button();
			this.m_MenuLocalPolicy = new System.Windows.Forms.Button();
			this.pnlSubAccount = new System.Windows.Forms.Panel();
			this.m_SubMenuLocalAccount = new System.Windows.Forms.Button();
			this.m_SubMenuPassword = new System.Windows.Forms.Button();
			this.m_MenuPolicy = new System.Windows.Forms.Button();
			this.m_MenuInfo = new System.Windows.Forms.Button();
			this.m_MenuDashboard = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel2.SuspendLayout();
			this.pnlSubComputer.SuspendLayout();
			this.pnlSubPolicy.SuspendLayout();
			this.pnlSubAccount.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.Transparent;
			this.panel2.Controls.Add(this.m_MenuSettings);
			this.panel2.Controls.Add(this.pnlSubComputer);
			this.panel2.Controls.Add(this.m_MenuComputerMgr);
			this.panel2.Controls.Add(this.pnlSubPolicy);
			this.panel2.Controls.Add(this.m_MenuLocalPolicy);
			this.panel2.Controls.Add(this.pnlSubAccount);
			this.panel2.Controls.Add(this.m_MenuPolicy);
			this.panel2.Controls.Add(this.m_MenuInfo);
			this.panel2.Controls.Add(this.m_MenuDashboard);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(220, 600);
			this.panel2.TabIndex = 6;
			// 
			// m_MenuSettings
			// 
			this.m_MenuSettings.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuSettings.FlatAppearance.BorderSize = 0;
			this.m_MenuSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuSettings.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_MenuSettings.Location = new System.Drawing.Point(0, 555);
			this.m_MenuSettings.Name = "m_MenuSettings";
			this.m_MenuSettings.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuSettings.Size = new System.Drawing.Size(220, 45);
			this.m_MenuSettings.TabIndex = 99;
			this.m_MenuSettings.Tag = "99";
			this.m_MenuSettings.Text = "환경 설정";
			this.m_MenuSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuSettings.UseVisualStyleBackColor = true;
			this.m_MenuSettings.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// pnlSubComputer
			// 
			this.pnlSubComputer.Controls.Add(this.m_SubMenuNetBIOS);
			this.pnlSubComputer.Controls.Add(this.m_SubMenuNetwork);
			this.pnlSubComputer.Controls.Add(this.m_SubMenuEventLog);
			this.pnlSubComputer.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSubComputer.Location = new System.Drawing.Point(0, 420);
			this.pnlSubComputer.Name = "pnlSubComputer";
			this.pnlSubComputer.Size = new System.Drawing.Size(220, 135);
			this.pnlSubComputer.TabIndex = 31;
			// 
			// m_SubMenuNetBIOS
			// 
			this.m_SubMenuNetBIOS.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuNetBIOS.FlatAppearance.BorderSize = 0;
			this.m_SubMenuNetBIOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuNetBIOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuNetBIOS.Location = new System.Drawing.Point(0, 90);
			this.m_SubMenuNetBIOS.Name = "m_SubMenuNetBIOS";
			this.m_SubMenuNetBIOS.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuNetBIOS.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuNetBIOS.TabIndex = 32;
			this.m_SubMenuNetBIOS.Tag = "33";
			this.m_SubMenuNetBIOS.Text = "NetBIOS 설정";
			this.m_SubMenuNetBIOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuNetBIOS.UseVisualStyleBackColor = true;
			this.m_SubMenuNetBIOS.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuNetwork
			// 
			this.m_SubMenuNetwork.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuNetwork.FlatAppearance.BorderSize = 0;
			this.m_SubMenuNetwork.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuNetwork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuNetwork.Location = new System.Drawing.Point(0, 45);
			this.m_SubMenuNetwork.Name = "m_SubMenuNetwork";
			this.m_SubMenuNetwork.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuNetwork.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuNetwork.TabIndex = 31;
			this.m_SubMenuNetwork.Tag = "32";
			this.m_SubMenuNetwork.Text = "네트워크 보안";
			this.m_SubMenuNetwork.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuNetwork.UseVisualStyleBackColor = true;
			this.m_SubMenuNetwork.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuEventLog
			// 
			this.m_SubMenuEventLog.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuEventLog.FlatAppearance.BorderSize = 0;
			this.m_SubMenuEventLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuEventLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuEventLog.Location = new System.Drawing.Point(0, 0);
			this.m_SubMenuEventLog.Name = "m_SubMenuEventLog";
			this.m_SubMenuEventLog.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuEventLog.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuEventLog.TabIndex = 30;
			this.m_SubMenuEventLog.Tag = "31";
			this.m_SubMenuEventLog.Text = "이벤트 로그 정책";
			this.m_SubMenuEventLog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuEventLog.UseVisualStyleBackColor = true;
			this.m_SubMenuEventLog.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuComputerMgr
			// 
			this.m_MenuComputerMgr.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuComputerMgr.FlatAppearance.BorderSize = 0;
			this.m_MenuComputerMgr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuComputerMgr.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuComputerMgr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_MenuComputerMgr.Location = new System.Drawing.Point(0, 370);
			this.m_MenuComputerMgr.Name = "m_MenuComputerMgr";
			this.m_MenuComputerMgr.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuComputerMgr.Size = new System.Drawing.Size(220, 50);
			this.m_MenuComputerMgr.TabIndex = 30;
			this.m_MenuComputerMgr.Tag = "30";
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
			this.m_SubMenuPrivilege.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuPrivilege.Location = new System.Drawing.Point(0, 45);
			this.m_SubMenuPrivilege.Name = "m_SubMenuPrivilege";
			this.m_SubMenuPrivilege.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuPrivilege.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuPrivilege.TabIndex = 22;
			this.m_SubMenuPrivilege.Tag = "23";
			this.m_SubMenuPrivilege.Text = "사용자 권한 할당";
			this.m_SubMenuPrivilege.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPrivilege.UseVisualStyleBackColor = true;
			this.m_SubMenuPrivilege.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuAudit
			// 
			this.m_SubMenuAudit.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuAudit.FlatAppearance.BorderSize = 0;
			this.m_SubMenuAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuAudit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuAudit.Location = new System.Drawing.Point(0, 0);
			this.m_SubMenuAudit.Name = "m_SubMenuAudit";
			this.m_SubMenuAudit.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuAudit.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuAudit.TabIndex = 21;
			this.m_SubMenuAudit.Tag = "22";
			this.m_SubMenuAudit.Text = "감사 정책";
			this.m_SubMenuAudit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuAudit.UseVisualStyleBackColor = true;
			this.m_SubMenuAudit.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuLocalPolicy
			// 
			this.m_MenuLocalPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuLocalPolicy.FlatAppearance.BorderSize = 0;
			this.m_MenuLocalPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuLocalPolicy.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuLocalPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_MenuLocalPolicy.Location = new System.Drawing.Point(0, 230);
			this.m_MenuLocalPolicy.Name = "m_MenuLocalPolicy";
			this.m_MenuLocalPolicy.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuLocalPolicy.Size = new System.Drawing.Size(220, 50);
			this.m_MenuLocalPolicy.TabIndex = 20;
			this.m_MenuLocalPolicy.Text = "로컬 정책 ▾";
			this.m_MenuLocalPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuLocalPolicy.UseVisualStyleBackColor = true;
			// 
			// pnlSubAccount
			// 
			this.pnlSubAccount.Controls.Add(this.m_SubMenuLocalAccount);
			this.pnlSubAccount.Controls.Add(this.m_SubMenuPassword);
			this.pnlSubAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlSubAccount.Location = new System.Drawing.Point(0, 140);
			this.pnlSubAccount.Name = "pnlSubAccount";
			this.pnlSubAccount.Size = new System.Drawing.Size(220, 90);
			this.pnlSubAccount.TabIndex = 11;
			// 
			// m_SubMenuLocalAccount
			// 
			this.m_SubMenuLocalAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuLocalAccount.FlatAppearance.BorderSize = 0;
			this.m_SubMenuLocalAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuLocalAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuLocalAccount.Location = new System.Drawing.Point(0, 45);
			this.m_SubMenuLocalAccount.Name = "m_SubMenuLocalAccount";
			this.m_SubMenuLocalAccount.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuLocalAccount.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuLocalAccount.TabIndex = 23;
			this.m_SubMenuLocalAccount.Tag = "24";
			this.m_SubMenuLocalAccount.Text = "로컬 계정";
			this.m_SubMenuLocalAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuLocalAccount.UseVisualStyleBackColor = true;
			this.m_SubMenuLocalAccount.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuPassword
			// 
			this.m_SubMenuPassword.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuPassword.FlatAppearance.BorderSize = 0;
			this.m_SubMenuPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_SubMenuPassword.Location = new System.Drawing.Point(0, 0);
			this.m_SubMenuPassword.Name = "m_SubMenuPassword";
			this.m_SubMenuPassword.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
			this.m_SubMenuPassword.Size = new System.Drawing.Size(220, 45);
			this.m_SubMenuPassword.TabIndex = 20;
			this.m_SubMenuPassword.Tag = "21";
			this.m_SubMenuPassword.Text = "암호 정책";
			this.m_SubMenuPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPassword.UseVisualStyleBackColor = true;
			this.m_SubMenuPassword.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuPolicy
			// 
			this.m_MenuPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuPolicy.FlatAppearance.BorderSize = 0;
			this.m_MenuPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuPolicy.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuPolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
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
			this.m_MenuInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.m_MenuInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuInfo.FlatAppearance.BorderSize = 0;
			this.m_MenuInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuInfo.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_MenuInfo.Location = new System.Drawing.Point(0, 45);
			this.m_MenuInfo.Name = "m_MenuInfo";
			this.m_MenuInfo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuInfo.Size = new System.Drawing.Size(220, 45);
			this.m_MenuInfo.TabIndex = 10;
			this.m_MenuInfo.Tag = "10";
			this.m_MenuInfo.Text = "PC 정보";
			this.m_MenuInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuInfo.UseVisualStyleBackColor = false;
			this.m_MenuInfo.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuDashboard
			// 
			this.m_MenuDashboard.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuDashboard.FlatAppearance.BorderSize = 0;
			this.m_MenuDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuDashboard.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.m_MenuDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_MenuDashboard.Location = new System.Drawing.Point(0, 0);
			this.m_MenuDashboard.Name = "m_MenuDashboard";
			this.m_MenuDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_MenuDashboard.Size = new System.Drawing.Size(220, 45);
			this.m_MenuDashboard.TabIndex = 0;
			this.m_MenuDashboard.Tag = "0";
			this.m_MenuDashboard.Text = "대시보드";
			this.m_MenuDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuDashboard.UseVisualStyleBackColor = true;
			this.m_MenuDashboard.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.Transparent;
			this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new System.Drawing.Point(220, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(702, 600);
			this.panel3.TabIndex = 7;
			// 
			// MainForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.ClientSize = new System.Drawing.Size(922, 600);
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
		private System.Windows.Forms.Button m_SubMenuNetwork;
		private System.Windows.Forms.Button m_SubMenuEventLog;
		private System.Windows.Forms.Button m_SubMenuPrivilege;
		private System.Windows.Forms.Button m_SubMenuAudit;
		private System.Windows.Forms.Button m_MenuComputerMgr;
		private System.Windows.Forms.Button m_SubMenuPassword;
		private System.Windows.Forms.Button m_MenuPolicy;
		private System.Windows.Forms.Button m_MenuInfo;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Button m_SubMenuLocalAccount;
		private System.Windows.Forms.Button m_MenuDashboard;
		private System.Windows.Forms.Panel pnlSubPolicy;
		private System.Windows.Forms.Panel pnlSubComputer;
		private System.Windows.Forms.Panel pnlSubAccount;
		private System.Windows.Forms.Button m_SubMenuNetBIOS;
		private System.Windows.Forms.Button m_MenuLocalPolicy;
		private System.Windows.Forms.Button m_MenuSettings;
	}
}