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
			this.pnlSidebarFooter = new System.Windows.Forms.Panel();
			this.lblVersion = new System.Windows.Forms.Label();
			this.badgePrivilege = new PC_Setting.SidebarBadge();
			this.m_MenuSettings = new PC_Setting.SidebarButton();
			this.secSystem = new PC_Setting.SidebarSection();
			this.m_SubMenuNetBIOS = new PC_Setting.SidebarButton();
			this.m_SubMenuNetwork = new PC_Setting.SidebarButton();
			this.m_SubMenuEventLog = new PC_Setting.SidebarButton();
			this.secComputer = new PC_Setting.SidebarSection();
			this.m_SubMenuPrivilege = new PC_Setting.SidebarButton();
			this.m_SubMenuAudit = new PC_Setting.SidebarButton();
			this.secPolicy = new PC_Setting.SidebarSection();
			this.m_SubMenuLocalAccount = new PC_Setting.SidebarButton();
			this.m_SubMenuPassword = new PC_Setting.SidebarButton();
			this.secAccount = new PC_Setting.SidebarSection();
			this.m_MenuInfo = new PC_Setting.SidebarButton();
			this.m_MenuDashboard = new PC_Setting.SidebarButton();
			this.secOverview = new PC_Setting.SidebarSection();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel2.SuspendLayout();
			this.pnlSidebarFooter.SuspendLayout();
			this.SuspendLayout();
			//
			// panel2
			//
			this.panel2.BackColor = PC_Setting.ColorRGB.C_BG_SIDEBAR;
			this.panel2.Controls.Add(this.pnlSidebarFooter);
			this.panel2.Controls.Add(this.m_MenuSettings);
			this.panel2.Controls.Add(this.secSystem);
			this.panel2.Controls.Add(this.m_SubMenuNetBIOS);
			this.panel2.Controls.Add(this.m_SubMenuNetwork);
			this.panel2.Controls.Add(this.m_SubMenuEventLog);
			this.panel2.Controls.Add(this.secComputer);
			this.panel2.Controls.Add(this.m_SubMenuPrivilege);
			this.panel2.Controls.Add(this.m_SubMenuAudit);
			this.panel2.Controls.Add(this.secPolicy);
			this.panel2.Controls.Add(this.m_SubMenuLocalAccount);
			this.panel2.Controls.Add(this.m_SubMenuPassword);
			this.panel2.Controls.Add(this.secAccount);
			this.panel2.Controls.Add(this.m_MenuInfo);
			this.panel2.Controls.Add(this.m_MenuDashboard);
			this.panel2.Controls.Add(this.secOverview);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
			this.panel2.Size = new System.Drawing.Size(220, 600);
			this.panel2.TabIndex = 6;
			//
			// pnlSidebarFooter
			//
			this.pnlSidebarFooter.Controls.Add(this.lblVersion);
			this.pnlSidebarFooter.Controls.Add(this.badgePrivilege);
			this.pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlSidebarFooter.Location = new System.Drawing.Point(8, 530);
			this.pnlSidebarFooter.Name = "pnlSidebarFooter";
			this.pnlSidebarFooter.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
			this.pnlSidebarFooter.Size = new System.Drawing.Size(204, 70);
			this.pnlSidebarFooter.TabIndex = 100;
			//
			// lblVersion
			//
			this.lblVersion.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.lblVersion.Font = new System.Drawing.Font("맑은 고딕", 8.25F);
			this.lblVersion.ForeColor = PC_Setting.ColorRGB.Text_Secondary;
			this.lblVersion.Location = new System.Drawing.Point(0, 44);
			this.lblVersion.Name = "lblVersion";
			this.lblVersion.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.lblVersion.Size = new System.Drawing.Size(204, 20);
			this.lblVersion.TabIndex = 1;
			this.lblVersion.Text = "v2.0.0";
			this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			//
			// badgePrivilege
			//
			this.badgePrivilege.Dock = System.Windows.Forms.DockStyle.Top;
			this.badgePrivilege.Location = new System.Drawing.Point(0, 8);
			this.badgePrivilege.Name = "badgePrivilege";
			this.badgePrivilege.Size = new System.Drawing.Size(204, 30);
			this.badgePrivilege.TabIndex = 0;
			this.badgePrivilege.Text = "관리자 권한";
			//
			// m_MenuSettings
			//
			this.m_MenuSettings.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuSettings.Icon = PC_Setting.SidebarIcon.Gear;
			this.m_MenuSettings.Location = new System.Drawing.Point(8, 474);
			this.m_MenuSettings.Name = "m_MenuSettings";
			this.m_MenuSettings.Size = new System.Drawing.Size(204, 36);
			this.m_MenuSettings.TabIndex = 99;
			this.m_MenuSettings.Tag = "99";
			this.m_MenuSettings.Text = "환경 설정";
			this.m_MenuSettings.UseVisualStyleBackColor = true;
			this.m_MenuSettings.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// secSystem
			//
			this.secSystem.Dock = System.Windows.Forms.DockStyle.Top;
			this.secSystem.Location = new System.Drawing.Point(8, 444);
			this.secSystem.Name = "secSystem";
			this.secSystem.Size = new System.Drawing.Size(204, 30);
			this.secSystem.TabIndex = 98;
			this.secSystem.Text = "시스템";
			//
			// m_SubMenuNetBIOS
			//
			this.m_SubMenuNetBIOS.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuNetBIOS.Icon = PC_Setting.SidebarIcon.Monitor;
			this.m_SubMenuNetBIOS.Location = new System.Drawing.Point(8, 408);
			this.m_SubMenuNetBIOS.Name = "m_SubMenuNetBIOS";
			this.m_SubMenuNetBIOS.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuNetBIOS.TabIndex = 32;
			this.m_SubMenuNetBIOS.Tag = "33";
			this.m_SubMenuNetBIOS.Text = "NetBIOS 설정";
			this.m_SubMenuNetBIOS.UseVisualStyleBackColor = true;
			this.m_SubMenuNetBIOS.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// m_SubMenuNetwork
			//
			this.m_SubMenuNetwork.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuNetwork.Icon = PC_Setting.SidebarIcon.Globe;
			this.m_SubMenuNetwork.Location = new System.Drawing.Point(8, 372);
			this.m_SubMenuNetwork.Name = "m_SubMenuNetwork";
			this.m_SubMenuNetwork.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuNetwork.TabIndex = 31;
			this.m_SubMenuNetwork.Tag = "32";
			this.m_SubMenuNetwork.Text = "네트워크 보안";
			this.m_SubMenuNetwork.UseVisualStyleBackColor = true;
			this.m_SubMenuNetwork.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// m_SubMenuEventLog
			//
			this.m_SubMenuEventLog.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuEventLog.Icon = PC_Setting.SidebarIcon.File;
			this.m_SubMenuEventLog.Location = new System.Drawing.Point(8, 336);
			this.m_SubMenuEventLog.Name = "m_SubMenuEventLog";
			this.m_SubMenuEventLog.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuEventLog.TabIndex = 30;
			this.m_SubMenuEventLog.Tag = "31";
			this.m_SubMenuEventLog.Text = "이벤트 로그 정책";
			this.m_SubMenuEventLog.UseVisualStyleBackColor = true;
			this.m_SubMenuEventLog.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// secComputer
			//
			this.secComputer.Dock = System.Windows.Forms.DockStyle.Top;
			this.secComputer.Location = new System.Drawing.Point(8, 306);
			this.secComputer.Name = "secComputer";
			this.secComputer.Size = new System.Drawing.Size(204, 30);
			this.secComputer.TabIndex = 29;
			this.secComputer.Text = "컴퓨터 관리";
			//
			// m_SubMenuPrivilege
			//
			this.m_SubMenuPrivilege.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuPrivilege.Icon = PC_Setting.SidebarIcon.Key;
			this.m_SubMenuPrivilege.Location = new System.Drawing.Point(8, 270);
			this.m_SubMenuPrivilege.Name = "m_SubMenuPrivilege";
			this.m_SubMenuPrivilege.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuPrivilege.TabIndex = 22;
			this.m_SubMenuPrivilege.Tag = "23";
			this.m_SubMenuPrivilege.Text = "사용자 권한 할당";
			this.m_SubMenuPrivilege.UseVisualStyleBackColor = true;
			this.m_SubMenuPrivilege.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// m_SubMenuAudit
			//
			this.m_SubMenuAudit.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuAudit.Icon = PC_Setting.SidebarIcon.Eye;
			this.m_SubMenuAudit.Location = new System.Drawing.Point(8, 234);
			this.m_SubMenuAudit.Name = "m_SubMenuAudit";
			this.m_SubMenuAudit.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuAudit.TabIndex = 21;
			this.m_SubMenuAudit.Tag = "22";
			this.m_SubMenuAudit.Text = "감사 정책";
			this.m_SubMenuAudit.UseVisualStyleBackColor = true;
			this.m_SubMenuAudit.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// secPolicy
			//
			this.secPolicy.Dock = System.Windows.Forms.DockStyle.Top;
			this.secPolicy.Location = new System.Drawing.Point(8, 204);
			this.secPolicy.Name = "secPolicy";
			this.secPolicy.Size = new System.Drawing.Size(204, 30);
			this.secPolicy.TabIndex = 20;
			this.secPolicy.Text = "로컬 정책";
			//
			// m_SubMenuLocalAccount
			//
			this.m_SubMenuLocalAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuLocalAccount.Icon = PC_Setting.SidebarIcon.User;
			this.m_SubMenuLocalAccount.Location = new System.Drawing.Point(8, 168);
			this.m_SubMenuLocalAccount.Name = "m_SubMenuLocalAccount";
			this.m_SubMenuLocalAccount.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuLocalAccount.TabIndex = 23;
			this.m_SubMenuLocalAccount.Tag = "24";
			this.m_SubMenuLocalAccount.Text = "로컬 계정";
			this.m_SubMenuLocalAccount.UseVisualStyleBackColor = true;
			this.m_SubMenuLocalAccount.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// m_SubMenuPassword
			//
			this.m_SubMenuPassword.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_SubMenuPassword.Icon = PC_Setting.SidebarIcon.Lock;
			this.m_SubMenuPassword.Location = new System.Drawing.Point(8, 132);
			this.m_SubMenuPassword.Name = "m_SubMenuPassword";
			this.m_SubMenuPassword.Size = new System.Drawing.Size(204, 36);
			this.m_SubMenuPassword.TabIndex = 20;
			this.m_SubMenuPassword.Tag = "21";
			this.m_SubMenuPassword.Text = "암호 정책";
			this.m_SubMenuPassword.UseVisualStyleBackColor = true;
			this.m_SubMenuPassword.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// secAccount
			//
			this.secAccount.Dock = System.Windows.Forms.DockStyle.Top;
			this.secAccount.Location = new System.Drawing.Point(8, 102);
			this.secAccount.Name = "secAccount";
			this.secAccount.Size = new System.Drawing.Size(204, 30);
			this.secAccount.TabIndex = 11;
			this.secAccount.Text = "계정 정책";
			//
			// m_MenuInfo
			//
			this.m_MenuInfo.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuInfo.Icon = PC_Setting.SidebarIcon.Laptop;
			this.m_MenuInfo.Location = new System.Drawing.Point(8, 66);
			this.m_MenuInfo.Name = "m_MenuInfo";
			this.m_MenuInfo.Size = new System.Drawing.Size(204, 36);
			this.m_MenuInfo.TabIndex = 10;
			this.m_MenuInfo.Tag = "10";
			this.m_MenuInfo.Text = "PC 정보";
			this.m_MenuInfo.UseVisualStyleBackColor = true;
			this.m_MenuInfo.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// m_MenuDashboard
			//
			this.m_MenuDashboard.Dock = System.Windows.Forms.DockStyle.Top;
			this.m_MenuDashboard.Icon = PC_Setting.SidebarIcon.Home;
			this.m_MenuDashboard.Location = new System.Drawing.Point(8, 30);
			this.m_MenuDashboard.Name = "m_MenuDashboard";
			this.m_MenuDashboard.Size = new System.Drawing.Size(204, 36);
			this.m_MenuDashboard.TabIndex = 0;
			this.m_MenuDashboard.Tag = "0";
			this.m_MenuDashboard.Text = "대시보드";
			this.m_MenuDashboard.UseVisualStyleBackColor = true;
			this.m_MenuDashboard.Click += new System.EventHandler(this.OnMainMenuClicked);
			//
			// secOverview
			//
			this.secOverview.Dock = System.Windows.Forms.DockStyle.Top;
			this.secOverview.Location = new System.Drawing.Point(8, 4);
			this.secOverview.Name = "secOverview";
			this.secOverview.Size = new System.Drawing.Size(204, 26);
			this.secOverview.TabIndex = 1000;
			this.secOverview.Text = "종합 점검";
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
			this.pnlSidebarFooter.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Panel pnlSidebarFooter;
		private System.Windows.Forms.Label lblVersion;
		private PC_Setting.SidebarBadge badgePrivilege;
		private PC_Setting.SidebarSection secOverview;
		private PC_Setting.SidebarSection secAccount;
		private PC_Setting.SidebarSection secPolicy;
		private PC_Setting.SidebarSection secComputer;
		private PC_Setting.SidebarSection secSystem;
		private PC_Setting.SidebarButton m_MenuDashboard;
		private PC_Setting.SidebarButton m_MenuInfo;
		private PC_Setting.SidebarButton m_SubMenuPassword;
		private PC_Setting.SidebarButton m_SubMenuLocalAccount;
		private PC_Setting.SidebarButton m_SubMenuAudit;
		private PC_Setting.SidebarButton m_SubMenuPrivilege;
		private PC_Setting.SidebarButton m_SubMenuEventLog;
		private PC_Setting.SidebarButton m_SubMenuNetwork;
		private PC_Setting.SidebarButton m_SubMenuNetBIOS;
		private PC_Setting.SidebarButton m_MenuSettings;
	}
}
