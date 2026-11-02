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
			this.lblV3Name = new System.Windows.Forms.Label();
			this.lblEPSName = new System.Windows.Forms.Label();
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
			this.m_btnOSInfo = new System.Windows.Forms.Button();
			this.m_btnDeviceMgr = new System.Windows.Forms.Button();
			this.m_btnDevCapture = new System.Windows.Forms.Button();
			this.m_btnInfoCapture = new System.Windows.Forms.Button();
			this.lblCaptureGroup = new System.Windows.Forms.Label();
			this.lblShortcutGroup = new System.Windows.Forms.Label();
			this.lblTitleOS = new System.Windows.Forms.Label();
			this.pnlUpdate = new System.Windows.Forms.Panel();
			this.lblUpdateStatus = new System.Windows.Forms.Label();
			this.lblUpdateAdvanced = new System.Windows.Forms.Label();
			this.m_btnCheckUpdate = new System.Windows.Forms.Button();
			this.lblTitleUpdate = new System.Windows.Forms.Label();
			this.m_pnlRefresh = new System.Windows.Forms.Panel();
			this.label2 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.tlpMain.SuspendLayout();
			this.pnlSecurity.SuspendLayout();
			this.pnlNetwork.SuspendLayout();
			this.pnlOS.SuspendLayout();
			this.pnlUpdate.SuspendLayout();
			this.m_pnlRefresh.SuspendLayout();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.tlpMain.ColumnCount = 2;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tlpMain.Controls.Add(this.pnlSecurity, 0, 2);
			this.tlpMain.Controls.Add(this.pnlNetwork, 1, 2);
			this.tlpMain.Controls.Add(this.pnlOS, 0, 1);
			this.tlpMain.Controls.Add(this.pnlUpdate, 1, 1);
			this.tlpMain.Controls.Add(this.m_pnlRefresh, 1, 0);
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
			this.pnlSecurity.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlSecurity.Controls.Add(this.lblV3Name);
			this.pnlSecurity.Controls.Add(this.lblEPSName);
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
			// lblV3Name
			//
			this.lblV3Name.AutoEllipsis = true;
			this.lblV3Name.Font = new System.Drawing.Font("맑은 고딕", 8F);
			this.lblV3Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblV3Name.Location = new System.Drawing.Point(100, 182);
			this.lblV3Name.Name = "lblV3Name";
			this.lblV3Name.Size = new System.Drawing.Size(215, 18);
			this.lblV3Name.TabIndex = 10;
			//
			// lblEPSName
			//
			this.lblEPSName.AutoEllipsis = true;
			this.lblEPSName.Font = new System.Drawing.Font("맑은 고딕", 8F);
			this.lblEPSName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblEPSName.Location = new System.Drawing.Point(100, 137);
			this.lblEPSName.Name = "lblEPSName";
			this.lblEPSName.Size = new System.Drawing.Size(215, 18);
			this.lblEPSName.TabIndex = 9;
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
			this.pnlNetwork.BackColor = PC_Setting.ColorRGB.Bg_Card;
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
			this.pnlOS.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlOS.Controls.Add(this.lblOSVersion);
			this.pnlOS.Controls.Add(this.lblCaptureGroup);
			this.pnlOS.Controls.Add(this.lblShortcutGroup);
			this.pnlOS.Controls.Add(this.m_btnInfoCapture);
			this.pnlOS.Controls.Add(this.m_btnDevCapture);
			this.pnlOS.Controls.Add(this.m_btnDeviceMgr);
			this.pnlOS.Controls.Add(this.m_btnOSInfo);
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
			this.lblOSVersion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.lblOSVersion.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblOSVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblOSVersion.Location = new System.Drawing.Point(20, 52);
			this.lblOSVersion.Name = "lblOSVersion";
			this.lblOSVersion.Size = new System.Drawing.Size(279, 22);
			this.lblOSVersion.TabIndex = 2;
			this.lblOSVersion.Text = "Loading OS Version...";
			// 
			// m_btnCheckSN
			// 
			this.m_btnCheckSN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnCheckSN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnCheckSN.FlatAppearance.BorderSize = 0;
			this.m_btnCheckSN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnCheckSN.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnCheckSN.Location = new System.Drawing.Point(204, 148);
			this.m_btnCheckSN.Name = "m_btnCheckSN";
			this.m_btnCheckSN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnCheckSN.Size = new System.Drawing.Size(98, 30);
			this.m_btnCheckSN.TabIndex = 1;
			this.m_btnCheckSN.Text = "정품 인증 확인";
			this.m_btnCheckSN.UseVisualStyleBackColor = false;
			this.m_btnCheckSN.Click += new System.EventHandler(this.OnCheckWindowSN);
			//
			// m_btnOSInfo
			//
			this.m_btnOSInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnOSInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnOSInfo.FlatAppearance.BorderSize = 0;
			this.m_btnOSInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnOSInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnOSInfo.Location = new System.Drawing.Point(103, 148);
			this.m_btnOSInfo.Name = "m_btnOSInfo";
			this.m_btnOSInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnOSInfo.Size = new System.Drawing.Size(98, 30);
			this.m_btnOSInfo.TabIndex = 3;
			this.m_btnOSInfo.Text = "Windows 정보";
			this.m_btnOSInfo.UseVisualStyleBackColor = false;
			this.m_btnOSInfo.Click += new System.EventHandler(this.OnOpenWindowsAbout);
			//
			// m_btnDeviceMgr
			//
			this.m_btnDeviceMgr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnDeviceMgr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnDeviceMgr.FlatAppearance.BorderSize = 0;
			this.m_btnDeviceMgr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnDeviceMgr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnDeviceMgr.Location = new System.Drawing.Point(20, 148);
			this.m_btnDeviceMgr.Name = "m_btnDeviceMgr";
			this.m_btnDeviceMgr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnDeviceMgr.Size = new System.Drawing.Size(80, 30);
			this.m_btnDeviceMgr.TabIndex = 4;
			this.m_btnDeviceMgr.Text = "장치 관리자";
			this.m_btnDeviceMgr.UseVisualStyleBackColor = false;
			this.m_btnDeviceMgr.Click += new System.EventHandler(this.OnOpenDeviceManager);
			//
			// m_btnDevCapture
			//
			this.m_btnDevCapture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnDevCapture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnDevCapture.FlatAppearance.BorderSize = 0;
			this.m_btnDevCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnDevCapture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnDevCapture.Location = new System.Drawing.Point(20, 97);
			this.m_btnDevCapture.Name = "m_btnDevCapture";
			this.m_btnDevCapture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnDevCapture.Size = new System.Drawing.Size(80, 30);
			this.m_btnDevCapture.TabIndex = 5;
			this.m_btnDevCapture.Text = "장치 캡처";
			this.m_btnDevCapture.UseVisualStyleBackColor = false;
			this.m_btnDevCapture.Click += new System.EventHandler(this.OnCaptureDeviceManager);
			//
			// m_btnInfoCapture
			//
			this.m_btnInfoCapture.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.m_btnInfoCapture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnInfoCapture.FlatAppearance.BorderSize = 0;
			this.m_btnInfoCapture.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnInfoCapture.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnInfoCapture.Location = new System.Drawing.Point(105, 97);
			this.m_btnInfoCapture.Name = "m_btnInfoCapture";
			this.m_btnInfoCapture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnInfoCapture.Size = new System.Drawing.Size(80, 30);
			this.m_btnInfoCapture.TabIndex = 6;
			this.m_btnInfoCapture.Text = "정보 캡처";
			this.m_btnInfoCapture.UseVisualStyleBackColor = false;
			this.m_btnInfoCapture.Click += new System.EventHandler(this.OnCapturePCInfo);
			//
			// lblCaptureGroup
			//
			this.lblCaptureGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.lblCaptureGroup.AutoSize = true;
			this.lblCaptureGroup.Font = new System.Drawing.Font("맑은 고딕", 8F);
			this.lblCaptureGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblCaptureGroup.Location = new System.Drawing.Point(20, 82);
			this.lblCaptureGroup.Name = "lblCaptureGroup";
			this.lblCaptureGroup.Size = new System.Drawing.Size(24, 13);
			this.lblCaptureGroup.TabIndex = 7;
			this.lblCaptureGroup.Text = "캡처";
			//
			// lblShortcutGroup
			//
			this.lblShortcutGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
			this.lblShortcutGroup.AutoSize = true;
			this.lblShortcutGroup.Font = new System.Drawing.Font("맑은 고딕", 8F);
			this.lblShortcutGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblShortcutGroup.Location = new System.Drawing.Point(20, 133);
			this.lblShortcutGroup.Name = "lblShortcutGroup";
			this.lblShortcutGroup.Size = new System.Drawing.Size(48, 13);
			this.lblShortcutGroup.TabIndex = 8;
			this.lblShortcutGroup.Text = "바로가기";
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
			this.pnlUpdate.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlUpdate.Controls.Add(this.lblUpdateAdvanced);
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
			this.lblUpdateStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.lblUpdateStatus.Font = new System.Drawing.Font("맑은 고딕", 10F);
			this.lblUpdateStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblUpdateStatus.Location = new System.Drawing.Point(20, 60);
			this.lblUpdateStatus.Name = "lblUpdateStatus";
			this.lblUpdateStatus.Size = new System.Drawing.Size(279, 44);
			this.lblUpdateStatus.TabIndex = 3;
			this.lblUpdateStatus.Text = "업데이트 확인 필요";
			//
			// lblUpdateAdvanced
			//
			this.lblUpdateAdvanced.Font = new System.Drawing.Font("맑은 고딕", 9F);
			this.lblUpdateAdvanced.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblUpdateAdvanced.Location = new System.Drawing.Point(20, 106);
			this.lblUpdateAdvanced.Name = "lblUpdateAdvanced";
			this.lblUpdateAdvanced.Size = new System.Drawing.Size(279, 38);
			this.lblUpdateAdvanced.TabIndex = 4;
			this.lblUpdateAdvanced.Text = "고급옵션\r\n- Microsoft 제품에 대한 업데이트 확인 중";
			// 
			// m_btnCheckUpdate
			// 
			this.m_btnCheckUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_btnCheckUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.m_btnCheckUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.m_btnCheckUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnCheckUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_btnCheckUpdate.Location = new System.Drawing.Point(199, 148);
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
			// m_pnlRefresh
			// 
			this.m_pnlRefresh.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.m_pnlRefresh.Controls.Add(this.label2);
			this.m_pnlRefresh.Controls.Add(this.button2);
			this.m_pnlRefresh.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pnlRefresh.Location = new System.Drawing.Point(579, 18);
			this.m_pnlRefresh.Name = "m_pnlRefresh";
			this.m_pnlRefresh.Size = new System.Drawing.Size(103, 32);
			this.m_pnlRefresh.TabIndex = 28;
			// 
			// label2
			// 
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Dock = System.Windows.Forms.DockStyle.Left;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label2.Location = new System.Drawing.Point(32, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(69, 32);
			this.label2.TabIndex = 8;
			this.label2.Text = "Refresh";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.Transparent;
			this.button2.BackgroundImage = global::PC_Setting.Properties.Resources.Refresh;
			this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button2.Dock = System.Windows.Forms.DockStyle.Left;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button2.Location = new System.Drawing.Point(0, 0);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(32, 32);
			this.button2.TabIndex = 7;
			this.button2.UseVisualStyleBackColor = false;
			// 
			// UserInfoControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = PC_Setting.ColorRGB.Bg_Base;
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
			this.m_pnlRefresh.ResumeLayout(false);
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
		private System.Windows.Forms.Button m_btnOSInfo;
		private System.Windows.Forms.Button m_btnDeviceMgr;
		private System.Windows.Forms.Button m_btnDevCapture;
		private System.Windows.Forms.Button m_btnInfoCapture;
		private System.Windows.Forms.Label lblCaptureGroup;
		private System.Windows.Forms.Label lblShortcutGroup;
		private System.Windows.Forms.Button m_btnCheckUpdate;
		private System.Windows.Forms.Label lblOSVersion;
		private System.Windows.Forms.Label lblUpdateStatus;
		private System.Windows.Forms.Label lblUpdateAdvanced;
		private System.Windows.Forms.Label lblTitleFDesk;
		private System.Windows.Forms.Label lblFDeskStatus;
		private System.Windows.Forms.Label lblFDeskVer;
		private System.Windows.Forms.Label lblV3Name;
		private System.Windows.Forms.Label lblEPSName;
		private System.Windows.Forms.Label lblV3Status;
		private System.Windows.Forms.Label lblTitleV3;
		private System.Windows.Forms.Label lblEPSStatus;
		private System.Windows.Forms.Label lblTitleEPS;
		private System.Windows.Forms.TextBox m_txtMacAddr;
		private System.Windows.Forms.Panel m_pnlRefresh;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button2;
	}
}