namespace PC_Setting
{
	partial class EventLogPolicyControl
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

		private void InitializeComponent()
		{
			this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
			this.pnlTop = new System.Windows.Forms.Panel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.label6 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.panel2 = new System.Windows.Forms.Panel();
			this.label3 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.pnlDetail = new System.Windows.Forms.Panel();
			this.labelTitleDetail = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lblLogName = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.lblLogPath = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.lblMaxSize = new System.Windows.Forms.Label();
			this.pnlPolicy = new System.Windows.Forms.Panel();
			this.labelTitlePolicy = new System.Windows.Forms.Label();
			this.labelPolicyName = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.lblStandard = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblCurrent = new System.Windows.Forms.Label();
			this.lblStatus = new System.Windows.Forms.Label();
			this.tlpMain.SuspendLayout();
			this.pnlTop.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.pnlDetail.SuspendLayout();
			this.pnlPolicy.SuspendLayout();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.tlpMain.ColumnCount = 1;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Controls.Add(this.pnlTop, 0, 0);
			this.tlpMain.Controls.Add(this.pnlDetail, 0, 1);
			this.tlpMain.Controls.Add(this.pnlPolicy, 0, 2);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 70, 15, 15);
			this.tlpMain.RowCount = 4;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.TabIndex = 0;
			// 
			// pnlTop
			// 
			this.pnlTop.Controls.Add(this.panel1);
			this.pnlTop.Controls.Add(this.panel2);
			this.pnlTop.Controls.Add(this.label1);
			this.pnlTop.Location = new System.Drawing.Point(18, 73);
			this.pnlTop.Name = "pnlTop";
			this.pnlTop.Size = new System.Drawing.Size(664, 32);
			this.pnlTop.TabIndex = 0;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(411, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(103, 32);
			this.panel1.TabIndex = 13;
			// 
			// label6
			// 
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Dock = System.Windows.Forms.DockStyle.Left;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label6.Location = new System.Drawing.Point(32, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(69, 32);
			this.label6.TabIndex = 8;
			this.label6.Text = "Refresh";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label6.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.Transparent;
			this.button1.BackgroundImage = global::PC_Setting.Properties.Resources.Refresh;
			this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button1.Dock = System.Windows.Forms.DockStyle.Left;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(32, 32);
			this.button1.TabIndex = 7;
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.button3);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new System.Drawing.Point(514, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(150, 32);
			this.panel2.TabIndex = 14;
			// 
			// label3
			// 
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Dock = System.Windows.Forms.DockStyle.Left;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label3.Location = new System.Drawing.Point(32, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(113, 32);
			this.label3.TabIndex = 10;
			this.label3.Text = "Editor Open";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.Transparent;
			this.button3.BackgroundImage = global::PC_Setting.Properties.Resources.Open;
			this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button3.Dock = System.Windows.Forms.DockStyle.Left;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button3.Location = new System.Drawing.Point(0, 0);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(32, 32);
			this.button3.TabIndex = 9;
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label1.Location = new System.Drawing.Point(0, 15);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(301, 15);
			this.label1.TabIndex = 1;
			this.label1.Text = "이벤트 뷰어 경로 : [Windows 로그] -> [보안] -> [속성]";
			// 
			// pnlDetail
			// 
			this.pnlDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlDetail.Controls.Add(this.labelTitleDetail);
			this.pnlDetail.Controls.Add(this.label4);
			this.pnlDetail.Controls.Add(this.lblLogName);
			this.pnlDetail.Controls.Add(this.label5);
			this.pnlDetail.Controls.Add(this.lblLogPath);
			this.pnlDetail.Controls.Add(this.label7);
			this.pnlDetail.Controls.Add(this.lblMaxSize);
			this.pnlDetail.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlDetail.Location = new System.Drawing.Point(18, 113);
			this.pnlDetail.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
			this.pnlDetail.Name = "pnlDetail";
			this.pnlDetail.Size = new System.Drawing.Size(664, 150);
			this.pnlDetail.TabIndex = 1;
			// 
			// labelTitleDetail
			// 
			this.labelTitleDetail.AutoSize = true;
			this.labelTitleDetail.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.labelTitleDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.labelTitleDetail.Location = new System.Drawing.Point(15, 15);
			this.labelTitleDetail.Name = "labelTitleDetail";
			this.labelTitleDetail.Size = new System.Drawing.Size(144, 20);
			this.labelTitleDetail.TabIndex = 0;
			this.labelTitleDetail.Text = "보안 로그 상세 정보";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label4.Location = new System.Drawing.Point(30, 55);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(73, 17);
			this.label4.TabIndex = 1;
			this.label4.Text = "전체 이름 :";
			// 
			// lblLogName
			// 
			this.lblLogName.AutoSize = true;
			this.lblLogName.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lblLogName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblLogName.Location = new System.Drawing.Point(115, 55);
			this.lblLogName.Name = "lblLogName";
			this.lblLogName.Size = new System.Drawing.Size(34, 17);
			this.lblLogName.TabIndex = 2;
			this.lblLogName.Text = "이름";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label5.Location = new System.Drawing.Point(30, 85);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(73, 17);
			this.label5.TabIndex = 3;
			this.label5.Text = "로그 경로 :";
			// 
			// lblLogPath
			// 
			this.lblLogPath.AutoSize = true;
			this.lblLogPath.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lblLogPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblLogPath.Location = new System.Drawing.Point(115, 85);
			this.lblLogPath.Name = "lblLogPath";
			this.lblLogPath.Size = new System.Drawing.Size(34, 17);
			this.lblLogPath.TabIndex = 4;
			this.lblLogPath.Text = "경로";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label7.Location = new System.Drawing.Point(30, 115);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(73, 17);
			this.label7.TabIndex = 5;
			this.label7.Text = "로그 크기 :";
			// 
			// lblMaxSize
			// 
			this.lblMaxSize.AutoSize = true;
			this.lblMaxSize.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lblMaxSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblMaxSize.Location = new System.Drawing.Point(115, 115);
			this.lblMaxSize.Name = "lblMaxSize";
			this.lblMaxSize.Size = new System.Drawing.Size(40, 17);
			this.lblMaxSize.TabIndex = 6;
			this.lblMaxSize.Text = "0 MB";
			// 
			// pnlPolicy
			// 
			this.pnlPolicy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlPolicy.Controls.Add(this.labelTitlePolicy);
			this.pnlPolicy.Controls.Add(this.labelPolicyName);
			this.pnlPolicy.Controls.Add(this.label9);
			this.pnlPolicy.Controls.Add(this.lblStandard);
			this.pnlPolicy.Controls.Add(this.label2);
			this.pnlPolicy.Controls.Add(this.lblCurrent);
			this.pnlPolicy.Controls.Add(this.lblStatus);
			this.pnlPolicy.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlPolicy.Location = new System.Drawing.Point(18, 273);
			this.pnlPolicy.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
			this.pnlPolicy.Name = "pnlPolicy";
			this.pnlPolicy.Size = new System.Drawing.Size(664, 150);
			this.pnlPolicy.TabIndex = 2;
			// 
			// labelTitlePolicy
			// 
			this.labelTitlePolicy.AutoSize = true;
			this.labelTitlePolicy.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.labelTitlePolicy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.labelTitlePolicy.Location = new System.Drawing.Point(15, 15);
			this.labelTitlePolicy.Name = "labelTitlePolicy";
			this.labelTitlePolicy.Size = new System.Drawing.Size(109, 20);
			this.labelTitlePolicy.TabIndex = 0;
			this.labelTitlePolicy.Text = "정책 상태 평가";
			// 
			// labelPolicyName
			// 
			this.labelPolicyName.AutoSize = true;
			this.labelPolicyName.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.labelPolicyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.labelPolicyName.Location = new System.Drawing.Point(16, 50);
			this.labelPolicyName.Name = "labelPolicyName";
			this.labelPolicyName.Size = new System.Drawing.Size(341, 17);
			this.labelPolicyName.TabIndex = 1;
			this.labelPolicyName.Text = "▶ 보안 로그 최대 크기 도달 시 (SecurityLogRetention)";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label9.Location = new System.Drawing.Point(40, 85);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(73, 17);
			this.label9.TabIndex = 2;
			this.label9.Text = "권장 기준 :";
			// 
			// lblStandard
			// 
			this.lblStandard.AutoSize = true;
			this.lblStandard.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lblStandard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblStandard.Location = new System.Drawing.Point(115, 85);
			this.lblStandard.Name = "lblStandard";
			this.lblStandard.Size = new System.Drawing.Size(91, 17);
			this.lblStandard.TabIndex = 3;
			this.lblStandard.Text = "로그가 꽉차면";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label2.Location = new System.Drawing.Point(40, 115);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(73, 17);
			this.label2.TabIndex = 4;
			this.label2.Text = "현재 설정 :";
			// 
			// lblCurrent
			// 
			this.lblCurrent.AutoSize = true;
			this.lblCurrent.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lblCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblCurrent.Location = new System.Drawing.Point(115, 115);
			this.lblCurrent.Name = "lblCurrent";
			this.lblCurrent.Size = new System.Drawing.Size(78, 17);
			this.lblCurrent.TabIndex = 5;
			this.lblCurrent.Text = "필요한 경우";
			// 
			// lblStatus
			// 
			this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblStatus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
			this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(81)))), ((int)(((byte)(73)))));
			this.lblStatus.Location = new System.Drawing.Point(540, 85);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(100, 47);
			this.lblStatus.TabIndex = 6;
			this.lblStatus.Text = "FAIL";
			this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// EventLogPolicyControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.Controls.Add(this.tlpMain);
			this.Name = "EventLogPolicyControl";
			this.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.ResumeLayout(false);
			this.pnlTop.ResumeLayout(false);
			this.pnlTop.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.pnlDetail.ResumeLayout(false);
			this.pnlDetail.PerformLayout();
			this.pnlPolicy.ResumeLayout(false);
			this.pnlPolicy.PerformLayout();
			this.ResumeLayout(false);

		}

		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel pnlTop;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel pnlDetail;
		private System.Windows.Forms.Label labelTitleDetail;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lblLogName;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label lblLogPath;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label lblMaxSize;
		private System.Windows.Forms.Panel pnlPolicy;
		private System.Windows.Forms.Label labelTitlePolicy;
		private System.Windows.Forms.Label labelPolicyName;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label lblStandard;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblCurrent;
		private System.Windows.Forms.Label lblStatus;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Button button3;
	}
}