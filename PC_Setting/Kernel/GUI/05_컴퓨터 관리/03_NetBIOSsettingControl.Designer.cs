namespace PC_Setting
{
	partial class NetBIOSsettingControl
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
			this.pnlList = new System.Windows.Forms.Panel();
			this.labelTitleList = new System.Windows.Forms.Label();
			this.lstAdapters = new System.Windows.Forms.ListBox();
			this.pnlConfig = new System.Windows.Forms.Panel();
			this.labelTitleConfig = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.m_lbSelected = new System.Windows.Forms.Label();
			this.rbDefault = new System.Windows.Forms.RadioButton();
			this.rbEnable = new System.Windows.Forms.RadioButton();
			this.rbDisable = new System.Windows.Forms.RadioButton();
			this.m_lbGlobalStatus = new System.Windows.Forms.Label();
			this.m_pnTopRight = new System.Windows.Forms.Panel();
			this.m_pnlRefresh = new System.Windows.Forms.Panel();
			this.label2 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.m_pnlApply = new System.Windows.Forms.Panel();
			this.label4 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.tlpMain.SuspendLayout();
			this.pnlList.SuspendLayout();
			this.pnlConfig.SuspendLayout();
			this.m_pnTopRight.SuspendLayout();
			this.m_pnlRefresh.SuspendLayout();
			this.m_pnlApply.SuspendLayout();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.tlpMain.ColumnCount = 2;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
			this.tlpMain.Controls.Add(this.pnlList, 0, 1);
			this.tlpMain.Controls.Add(this.pnlConfig, 1, 1);
			this.tlpMain.Controls.Add(this.m_pnTopRight, 1, 0);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 70, 15, 15);
			this.tlpMain.RowCount = 2;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.TabIndex = 0;
			// 
			// pnlList
			// 
			this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlList.Controls.Add(this.labelTitleList);
			this.pnlList.Controls.Add(this.lstAdapters);
			this.pnlList.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlList.Location = new System.Drawing.Point(18, 111);
			this.pnlList.Margin = new System.Windows.Forms.Padding(3, 3, 5, 3);
			this.pnlList.Name = "pnlList";
			this.pnlList.Size = new System.Drawing.Size(260, 471);
			this.pnlList.TabIndex = 0;
			// 
			// labelTitleList
			// 
			this.labelTitleList.AutoSize = true;
			this.labelTitleList.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.labelTitleList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.labelTitleList.Location = new System.Drawing.Point(15, 15);
			this.labelTitleList.Name = "labelTitleList";
			this.labelTitleList.Size = new System.Drawing.Size(119, 20);
			this.labelTitleList.TabIndex = 0;
			this.labelTitleList.Text = "네트워크 어댑터";
			// 
			// lstAdapters
			// 
			this.lstAdapters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.lstAdapters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.lstAdapters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lstAdapters.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.lstAdapters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lstAdapters.FormattingEnabled = true;
			this.lstAdapters.ItemHeight = 17;
			this.lstAdapters.Location = new System.Drawing.Point(19, 50);
			this.lstAdapters.Name = "lstAdapters";
			this.lstAdapters.Size = new System.Drawing.Size(222, 342);
			this.lstAdapters.TabIndex = 1;
			this.lstAdapters.Click += new System.EventHandler(this.OnSelectedIndexChanged);
			this.lstAdapters.SelectedIndexChanged += new System.EventHandler(this.OnSelectedIndexChanged);
			// 
			// pnlConfig
			// 
			this.pnlConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.pnlConfig.Controls.Add(this.labelTitleConfig);
			this.pnlConfig.Controls.Add(this.label1);
			this.pnlConfig.Controls.Add(this.m_lbSelected);
			this.pnlConfig.Controls.Add(this.rbDefault);
			this.pnlConfig.Controls.Add(this.rbEnable);
			this.pnlConfig.Controls.Add(this.rbDisable);
			this.pnlConfig.Controls.Add(this.m_lbGlobalStatus);
			this.pnlConfig.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlConfig.Location = new System.Drawing.Point(288, 111);
			this.pnlConfig.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
			this.pnlConfig.Name = "pnlConfig";
			this.pnlConfig.Size = new System.Drawing.Size(394, 471);
			this.pnlConfig.TabIndex = 1;
			// 
			// labelTitleConfig
			// 
			this.labelTitleConfig.AutoSize = true;
			this.labelTitleConfig.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.labelTitleConfig.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.labelTitleConfig.Location = new System.Drawing.Point(15, 15);
			this.labelTitleConfig.Name = "labelTitleConfig";
			this.labelTitleConfig.Size = new System.Drawing.Size(105, 20);
			this.labelTitleConfig.TabIndex = 0;
			this.labelTitleConfig.Text = "NetBIOS 설정";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.label1.Location = new System.Drawing.Point(25, 60);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(73, 17);
			this.label1.TabIndex = 1;
			this.label1.Text = "선택 항목 :";
			// 
			// m_lbSelected
			// 
			this.m_lbSelected.AutoSize = true;
			this.m_lbSelected.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.m_lbSelected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_lbSelected.Location = new System.Drawing.Point(100, 60);
			this.m_lbSelected.Name = "m_lbSelected";
			this.m_lbSelected.Size = new System.Drawing.Size(56, 17);
			this.m_lbSelected.TabIndex = 2;
			this.m_lbSelected.Text = "selected";
			// 
			// rbDefault
			// 
			this.rbDefault.AutoSize = true;
			this.rbDefault.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.rbDefault.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.rbDefault.Location = new System.Drawing.Point(30, 110);
			this.rbDefault.Name = "rbDefault";
			this.rbDefault.Size = new System.Drawing.Size(165, 21);
			this.rbDefault.TabIndex = 3;
			this.rbDefault.TabStop = true;
			this.rbDefault.Text = "DHCP 서버의 설정 사용";
			this.rbDefault.UseVisualStyleBackColor = true;
			// 
			// rbEnable
			// 
			this.rbEnable.AutoSize = true;
			this.rbEnable.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.rbEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.rbEnable.Location = new System.Drawing.Point(30, 145);
			this.rbEnable.Name = "rbEnable";
			this.rbEnable.Size = new System.Drawing.Size(181, 21);
			this.rbEnable.TabIndex = 4;
			this.rbEnable.TabStop = true;
			this.rbEnable.Text = "NetBIOS over TCP/IP 사용";
			this.rbEnable.UseVisualStyleBackColor = true;
			// 
			// rbDisable
			// 
			this.rbDisable.AutoSize = true;
			this.rbDisable.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
			this.rbDisable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.rbDisable.Location = new System.Drawing.Point(30, 180);
			this.rbDisable.Name = "rbDisable";
			this.rbDisable.Size = new System.Drawing.Size(217, 21);
			this.rbDisable.TabIndex = 5;
			this.rbDisable.TabStop = true;
			this.rbDisable.Text = "NetBIOS over TCP/IP 사용 안 함";
			this.rbDisable.UseVisualStyleBackColor = true;
			// 
			// m_lbGlobalStatus
			// 
			this.m_lbGlobalStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.m_lbGlobalStatus.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
			this.m_lbGlobalStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(81)))), ((int)(((byte)(73)))));
			this.m_lbGlobalStatus.Location = new System.Drawing.Point(264, 401);
			this.m_lbGlobalStatus.Name = "m_lbGlobalStatus";
			this.m_lbGlobalStatus.Size = new System.Drawing.Size(100, 40);
			this.m_lbGlobalStatus.TabIndex = 6;
			this.m_lbGlobalStatus.Text = "FAIL";
			this.m_lbGlobalStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// m_pnTopRight
			// 
			this.m_pnTopRight.Controls.Add(this.m_pnlRefresh);
			this.m_pnTopRight.Controls.Add(this.m_pnlApply);
			this.m_pnTopRight.Location = new System.Drawing.Point(286, 73);
			this.m_pnTopRight.Name = "m_pnTopRight";
			this.m_pnTopRight.Size = new System.Drawing.Size(396, 32);
			this.m_pnTopRight.TabIndex = 16;
			// 
			// m_pnlRefresh
			// 
			this.m_pnlRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.m_pnlRefresh.Controls.Add(this.label2);
			this.m_pnlRefresh.Controls.Add(this.button1);
			this.m_pnlRefresh.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pnlRefresh.Location = new System.Drawing.Point(143, 0);
			this.m_pnlRefresh.Name = "m_pnlRefresh";
			this.m_pnlRefresh.Size = new System.Drawing.Size(103, 32);
			this.m_pnlRefresh.TabIndex = 14;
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
			this.label2.Click += new System.EventHandler(this.OnRefreshClick);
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
			// m_pnlApply
			// 
			this.m_pnlApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.m_pnlApply.Controls.Add(this.label4);
			this.m_pnlApply.Controls.Add(this.button3);
			this.m_pnlApply.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pnlApply.Location = new System.Drawing.Point(246, 0);
			this.m_pnlApply.Name = "m_pnlApply";
			this.m_pnlApply.Size = new System.Drawing.Size(150, 32);
			this.m_pnlApply.TabIndex = 15;
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Dock = System.Windows.Forms.DockStyle.Left;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label4.Location = new System.Drawing.Point(32, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(69, 32);
			this.label4.TabIndex = 21;
			this.label4.Text = "Apply";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.Transparent;
			this.button3.BackgroundImage = global::PC_Setting.Properties.Resources.Apply;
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
			this.button3.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// NetBIOSsettingControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.Controls.Add(this.tlpMain);
			this.Name = "NetBIOSsettingControl";
			this.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.ResumeLayout(false);
			this.pnlList.ResumeLayout(false);
			this.pnlList.PerformLayout();
			this.pnlConfig.ResumeLayout(false);
			this.pnlConfig.PerformLayout();
			this.m_pnTopRight.ResumeLayout(false);
			this.m_pnlRefresh.ResumeLayout(false);
			this.m_pnlApply.ResumeLayout(false);
			this.ResumeLayout(false);

		}
		private System.Windows.Forms.Panel pnlList;
		private System.Windows.Forms.Label labelTitleList;
		private System.Windows.Forms.ListBox lstAdapters;
		private System.Windows.Forms.Panel pnlConfig;
		private System.Windows.Forms.Label labelTitleConfig;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label m_lbSelected;
		private System.Windows.Forms.RadioButton rbDefault;
		private System.Windows.Forms.RadioButton rbEnable;
		private System.Windows.Forms.RadioButton rbDisable;
		private System.Windows.Forms.Label m_lbGlobalStatus;
		private System.Windows.Forms.Panel m_pnTopRight;
		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel m_pnlRefresh;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Panel m_pnlApply;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button button3;
	}
}