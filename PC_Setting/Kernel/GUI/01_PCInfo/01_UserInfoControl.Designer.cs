namespace PC_Setting
{
	partial class UserInfoControl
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

		#region 구성 요소 디자이너에서 생성한 코드

		private void InitializeComponent()
		{
			this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
			this.pnlSecurity = new System.Windows.Forms.Panel();
			this.lblV3Status = new System.Windows.Forms.Label();
			this.lblTitleV3 = new System.Windows.Forms.Label();
			this.lblEPSStatus = new System.Windows.Forms.Label();
			this.lblTitleEPS = new System.Windows.Forms.Label();
			this.lblFDeskVer = new System.Windows.Forms.Label();
			this.lblFDeskStatus = new System.Windows.Forms.Label();
			this.lblTitleFDesk = new System.Windows.Forms.Label();
			this.lblTitleSecurity = new System.Windows.Forms.Label();
			this.pnlNetwork = new System.Windows.Forms.Panel();
			this.m_txtMacAddr = new System.Windows.Forms.TextBox();
			this.lblTitleNetwork = new System.Windows.Forms.Label();
			this.pnlOS = new System.Windows.Forms.Panel();
			this.lblOSVersion = new System.Windows.Forms.Label();
			this.m_btnCheckSN = new System.Windows.Forms.Button();
			this.lblTitleOS = new System.Windows.Forms.Label();
			this.pnlUpdate = new System.Windows.Forms.Panel();
			this.lblUpdateStatus = new System.Windows.Forms.Label();
			this.m_btnCheckUpdate = new System.Windows.Forms.Button();
			this.lblTitleUpdate = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.tlpMain.SuspendLayout();
			this.pnlSecurity.SuspendLayout();
			this.pnlNetwork.SuspendLayout();
			this.pnlOS.SuspendLayout();
			this.pnlUpdate.SuspendLayout();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.tlpMain.ColumnCount = 2;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tlpMain.Controls.Add(this.pnlSecurity, 0, 2);
			this.tlpMain.Controls.Add(this.pnlNetwork, 1, 2);
			this.tlpMain.Controls.Add(this.pnlOS, 0, 1);
			this.tlpMain.Controls.Add(this.pnlUpdate, 1, 1);
			this.tlpMain.Controls.Add(this.panel1, 1, 0);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15);
			this.tlpMain.RowCount = 4;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			this.tlpMain.Size = new System.Drawing.Size(700, 540);
			this.tlpMain.TabIndex = 0;
			// 
			// pnlSecurity
			// 
			this.pnlSecurity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlSecurity.Controls.Add(this.lblV3Status);
			this.pnlSecurity.Controls.Add(this.lblTitleV3);
			this.pnlSecurity.Controls.Add(this.lblEPSStatus);
			this.pnlSecurity.Controls.Add(this.lblTitleEPS);
			this.pnlSecurity.Controls.Add(this.lblFDeskVer);
			this.pnlSecurity.Controls.Add(this.lblFDeskStatus);
			this.pnlSecurity.Controls.Add(this.lblTitleFDesk);
			this.pnlSecurity.Controls.Add(this.lblTitleSecurity);
			this.pnlSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlSecurity.Location = new System.Drawing.Point(23, 264);
			this.pnlSecurity.Margin = new System.Windows.Forms.Padding(8);
			this.pnlSecurity.Name = "pnlSecurity";
			this.pnlSecurity.Size = new System.Drawing.Size(319, 232);
			this.pnlSecurity.TabIndex = 2;
			// 
			// lblV3Status
			// 
			this.lblV3Status.AutoSize = true;
			this.lblV3Status.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblV3Status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblV3Status.Location = new System.Drawing.Point(100, 160);
			this.lblV3Status.Name = "lblV3Status";
			this.lblV3Status.Size = new System.Drawing.Size(51, 19);
			this.lblV3Status.TabIndex = 8;
			this.lblV3Status.Text = "미설치";
			// 
			// lblTitleV3
			// 
			this.lblTitleV3.AutoSize = true;
			this.lblTitleV3.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblTitleV3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleV3.Location = new System.Drawing.Point(20, 160);
			this.lblTitleV3.Name = "lblTitleV3";
			this.lblTitleV3.Size = new System.Drawing.Size(26, 19);
			this.lblTitleV3.TabIndex = 7;
			this.lblTitleV3.Text = "V3";
			// 
			// lblEPSStatus
			// 
			this.lblEPSStatus.AutoSize = true;
			this.lblEPSStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblEPSStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblEPSStatus.Location = new System.Drawing.Point(100, 115);
			this.lblEPSStatus.Name = "lblEPSStatus";
			this.lblEPSStatus.Size = new System.Drawing.Size(51, 19);
			this.lblEPSStatus.TabIndex = 6;
			this.lblEPSStatus.Text = "미설치";
			// 
			// lblTitleEPS
			// 
			this.lblTitleEPS.AutoSize = true;
			this.lblTitleEPS.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblTitleEPS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleEPS.Location = new System.Drawing.Point(20, 115);
			this.lblTitleEPS.Name = "lblTitleEPS";
			this.lblTitleEPS.Size = new System.Drawing.Size(32, 19);
			this.lblTitleEPS.TabIndex = 5;
			this.lblTitleEPS.Text = "EPS";
			// 
			// lblFDeskVer
			// 
			this.lblFDeskVer.AutoSize = true;
			this.lblFDeskVer.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblFDeskVer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblFDeskVer.Location = new System.Drawing.Point(170, 70);
			this.lblFDeskVer.Name = "lblFDeskVer";
			this.lblFDeskVer.Size = new System.Drawing.Size(43, 19);
			this.lblFDeskVer.TabIndex = 4;
			this.lblFDeskVer.Text = "(v0.0)";
			// 
			// lblFDeskStatus
			// 
			this.lblFDeskStatus.AutoSize = true;
			this.lblFDeskStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblFDeskStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblFDeskStatus.Location = new System.Drawing.Point(100, 70);
			this.lblFDeskStatus.Name = "lblFDeskStatus";
			this.lblFDeskStatus.Size = new System.Drawing.Size(51, 19);
			this.lblFDeskStatus.TabIndex = 3;
			this.lblFDeskStatus.Text = "미설치";
			// 
			// lblTitleFDesk
			// 
			this.lblTitleFDesk.AutoSize = true;
			this.lblTitleFDesk.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblTitleFDesk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleFDesk.Location = new System.Drawing.Point(20, 70);
			this.lblTitleFDesk.Name = "lblTitleFDesk";
			this.lblTitleFDesk.Size = new System.Drawing.Size(43, 19);
			this.lblTitleFDesk.TabIndex = 2;
			this.lblTitleFDesk.Text = "fDesk";
			// 
			// lblTitleSecurity
			// 
			this.lblTitleSecurity.AutoSize = true;
			this.lblTitleSecurity.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblTitleSecurity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleSecurity.Location = new System.Drawing.Point(15, 15);
			this.lblTitleSecurity.Name = "lblTitleSecurity";
			this.lblTitleSecurity.Size = new System.Drawing.Size(164, 20);
			this.lblTitleSecurity.TabIndex = 1;
			this.lblTitleSecurity.Text = "보안 프로그램 (SW/CI)";
			// 
			// pnlNetwork
			// 
			this.pnlNetwork.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlNetwork.Controls.Add(this.m_txtMacAddr);
			this.pnlNetwork.Controls.Add(this.lblTitleNetwork);
			this.pnlNetwork.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlNetwork.Location = new System.Drawing.Point(358, 264);
			this.pnlNetwork.Margin = new System.Windows.Forms.Padding(8);
			this.pnlNetwork.Name = "pnlNetwork";
			this.pnlNetwork.Size = new System.Drawing.Size(319, 232);
			this.pnlNetwork.TabIndex = 3;
			// 
			// m_txtMacAddr
			// 
			this.m_txtMacAddr.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.m_txtMacAddr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(12)))), ((int)(((byte)(12)))));
			this.m_txtMacAddr.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.m_txtMacAddr.Font = new System.Drawing.Font("Consolas", 10F);
			this.m_txtMacAddr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_txtMacAddr.Location = new System.Drawing.Point(20, 50);
			this.m_txtMacAddr.Multiline = true;
			this.m_txtMacAddr.Name = "m_txtMacAddr";
			this.m_txtMacAddr.ReadOnly = true;
			this.m_txtMacAddr.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.m_txtMacAddr.Size = new System.Drawing.Size(279, 166);
			this.m_txtMacAddr.TabIndex = 2;
			this.m_txtMacAddr.Text = "Loading MAC Address...";
			// 
			// lblTitleNetwork
			// 
			this.lblTitleNetwork.AutoSize = true;
			this.lblTitleNetwork.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblTitleNetwork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleNetwork.Location = new System.Drawing.Point(15, 15);
			this.lblTitleNetwork.Name = "lblTitleNetwork";
			this.lblTitleNetwork.Size = new System.Drawing.Size(119, 20);
			this.lblTitleNetwork.TabIndex = 1;
			this.lblTitleNetwork.Text = "네트워크 (MAC)";
			// 
			// pnlOS
			// 
			this.pnlOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlOS.Controls.Add(this.lblOSVersion);
			this.pnlOS.Controls.Add(this.m_btnCheckSN);
			this.pnlOS.Controls.Add(this.lblTitleOS);
			this.pnlOS.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlOS.Location = new System.Drawing.Point(23, 61);
			this.pnlOS.Margin = new System.Windows.Forms.Padding(8);
			this.pnlOS.Name = "pnlOS";
			this.pnlOS.Size = new System.Drawing.Size(319, 187);
			this.pnlOS.TabIndex = 0;
			// 
			// lblOSVersion
			// 
			this.lblOSVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lblOSVersion.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblOSVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblOSVersion.Location = new System.Drawing.Point(20, 60);
			this.lblOSVersion.Name = "lblOSVersion";
			this.lblOSVersion.Size = new System.Drawing.Size(279, 61);
			this.lblOSVersion.TabIndex = 2;
			this.lblOSVersion.Text = "Loading OS Version...";
			// 
			// m_btnCheckSN
			// 
			this.m_btnCheckSN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnCheckSN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnCheckSN.FlatAppearance.BorderSize = 0;
			this.m_btnCheckSN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnCheckSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnCheckSN.Location = new System.Drawing.Point(199, 137);
			this.m_btnCheckSN.Name = "m_btnCheckSN";
			this.m_btnCheckSN.Size = new System.Drawing.Size(100, 30);
			this.m_btnCheckSN.TabIndex = 1;
			this.m_btnCheckSN.Text = "정품 인증 확인";
			this.m_btnCheckSN.UseVisualStyleBackColor = false;
			this.m_btnCheckSN.Click += new System.EventHandler(this.OnCheckWindowSN);
			// 
			// lblTitleOS
			// 
			this.lblTitleOS.AutoSize = true;
			this.lblTitleOS.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblTitleOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleOS.Location = new System.Drawing.Point(15, 15);
			this.lblTitleOS.Name = "lblTitleOS";
			this.lblTitleOS.Size = new System.Drawing.Size(104, 20);
			this.lblTitleOS.TabIndex = 0;
			this.lblTitleOS.Text = "운영체제 (OS)";
			// 
			// pnlUpdate
			// 
			this.pnlUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlUpdate.Controls.Add(this.lblUpdateStatus);
			this.pnlUpdate.Controls.Add(this.m_btnCheckUpdate);
			this.pnlUpdate.Controls.Add(this.lblTitleUpdate);
			this.pnlUpdate.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlUpdate.Location = new System.Drawing.Point(358, 61);
			this.pnlUpdate.Margin = new System.Windows.Forms.Padding(8);
			this.pnlUpdate.Name = "pnlUpdate";
			this.pnlUpdate.Size = new System.Drawing.Size(319, 187);
			this.pnlUpdate.TabIndex = 1;
			// 
			// lblUpdateStatus
			// 
			this.lblUpdateStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lblUpdateStatus.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblUpdateStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblUpdateStatus.Location = new System.Drawing.Point(20, 60);
			this.lblUpdateStatus.Name = "lblUpdateStatus";
			this.lblUpdateStatus.Size = new System.Drawing.Size(279, 61);
			this.lblUpdateStatus.TabIndex = 3;
			this.lblUpdateStatus.Text = "업데이트 확인 필요";
			// 
			// m_btnCheckUpdate
			// 
			this.m_btnCheckUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnCheckUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnCheckUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.m_btnCheckUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnCheckUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnCheckUpdate.Location = new System.Drawing.Point(199, 137);
			this.m_btnCheckUpdate.Name = "m_btnCheckUpdate";
			this.m_btnCheckUpdate.Size = new System.Drawing.Size(100, 30);
			this.m_btnCheckUpdate.TabIndex = 2;
			this.m_btnCheckUpdate.Text = "업데이트 확인";
			this.m_btnCheckUpdate.UseVisualStyleBackColor = false;
			this.m_btnCheckUpdate.Click += new System.EventHandler(this.OnCheckUpdateClick);
			// 
			// lblTitleUpdate
			// 
			this.lblTitleUpdate.AutoSize = true;
			this.lblTitleUpdate.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblTitleUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleUpdate.Location = new System.Drawing.Point(15, 15);
			this.lblTitleUpdate.Name = "lblTitleUpdate";
			this.lblTitleUpdate.Size = new System.Drawing.Size(130, 20);
			this.lblTitleUpdate.TabIndex = 1;
			this.lblTitleUpdate.Text = "Windows Update";
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.button1.BackgroundImage = global::PC_Setting.Properties.Resources.Refresh32;
			this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button1.Dock = System.Windows.Forms.DockStyle.Left;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(32, 32);
			this.button1.TabIndex = 4;
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.OnRefreshClicked);
			// 
			// label1
			// 
			this.label1.Dock = System.Windows.Forms.DockStyle.Right;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label1.Location = new System.Drawing.Point(31, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 32);
			this.label1.TabIndex = 5;
			this.label1.Text = "Refresh";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.Click += new System.EventHandler(this.OnRefreshClicked);
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(582, 18);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(100, 32);
			this.panel1.TabIndex = 6;
			// 
			// UserInfoControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.Controls.Add(this.tlpMain);
			this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.Name = "UserInfoControl";
			this.Size = new System.Drawing.Size(700, 540);
			this.tlpMain.ResumeLayout(false);
			this.pnlSecurity.ResumeLayout(false);
			this.pnlSecurity.PerformLayout();
			this.pnlNetwork.ResumeLayout(false);
			this.pnlNetwork.PerformLayout();
			this.pnlOS.ResumeLayout(false);
			this.pnlOS.PerformLayout();
			this.pnlUpdate.ResumeLayout(false);
			this.pnlUpdate.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel pnlOS;
		private System.Windows.Forms.Panel pnlUpdate;
		private System.Windows.Forms.Panel pnlSecurity;
		private System.Windows.Forms.Panel pnlNetwork;
		private System.Windows.Forms.Label lblTitleOS;
		private System.Windows.Forms.Label lblTitleUpdate;
		private System.Windows.Forms.Label lblTitleSecurity;
		private System.Windows.Forms.Label lblTitleNetwork;
		private System.Windows.Forms.Button m_btnCheckSN;
		private System.Windows.Forms.Button m_btnCheckUpdate;
		private System.Windows.Forms.Label lblOSVersion;
		private System.Windows.Forms.Label lblUpdateStatus;
		private System.Windows.Forms.Label lblTitleFDesk;
		private System.Windows.Forms.Label lblFDeskStatus;
		private System.Windows.Forms.Label lblFDeskVer;
		private System.Windows.Forms.Label lblV3Status;
		private System.Windows.Forms.Label lblTitleV3;
		private System.Windows.Forms.Label lblEPSStatus;
		private System.Windows.Forms.Label lblTitleEPS;
		private System.Windows.Forms.TextBox m_txtMacAddr;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label1;
	}
}