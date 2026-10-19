namespace PC_Setting
{
	partial class SettingsControl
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
			this.pnlGridContainer = new System.Windows.Forms.Panel();
			this.dgvMenuSettings = new System.Windows.Forms.DataGridView();
			this.colMenuId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMenuName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colUseScore = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colEnable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colAllowRefresh = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colAllowEdit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblGuide = new System.Windows.Forms.Label();
			this.panel2 = new System.Windows.Forms.Panel();
			this.label2 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label4 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.pnlCapturePath = new System.Windows.Forms.Panel();
			this.lblCapturePath = new System.Windows.Forms.Label();
			this.txtCapturePath = new System.Windows.Forms.TextBox();
			this.btnBrowseCapturePath = new System.Windows.Forms.Button();
			this.lblCaptureHint = new System.Windows.Forms.Label();
			this.pnlGridContainer.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvMenuSettings)).BeginInit();
			this.tlpMain.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.pnlCapturePath.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlGridContainer
			// 
			this.pnlGridContainer.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlGridContainer.Controls.Add(this.dgvMenuSettings);
			this.pnlGridContainer.Location = new System.Drawing.Point(18, 76);
			this.pnlGridContainer.Name = "pnlGridContainer";
			this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(15);
			this.pnlGridContainer.Size = new System.Drawing.Size(664, 486);
			this.pnlGridContainer.TabIndex = 0;
			// 
			// dgvMenuSettings
			// 
			this.dgvMenuSettings.AllowUserToAddRows = false;
			this.dgvMenuSettings.AllowUserToDeleteRows = false;
			this.dgvMenuSettings.AllowUserToResizeRows = false;
			this.dgvMenuSettings.BackgroundColor = PC_Setting.ColorRGB.Bg_Card;
			this.dgvMenuSettings.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvMenuSettings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle9.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			dataGridViewCellStyle9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
			dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMenuSettings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
			this.dgvMenuSettings.ColumnHeadersHeight = 35;
			this.dgvMenuSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvMenuSettings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMenuId,
            this.colMenuName,
            this.colUseScore,
            this.colEnable,
            this.colAllowRefresh,
            this.colAllowEdit});
			dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle10.BackColor = PC_Setting.ColorRGB.Bg_Card;
			dataGridViewCellStyle10.Font = new System.Drawing.Font("맑은 고딕", 9F);
			dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(38)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMenuSettings.DefaultCellStyle = dataGridViewCellStyle10;
			this.dgvMenuSettings.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMenuSettings.EnableHeadersVisualStyles = false;
			this.dgvMenuSettings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.dgvMenuSettings.Location = new System.Drawing.Point(15, 15);
			this.dgvMenuSettings.MultiSelect = false;
			this.dgvMenuSettings.Name = "dgvMenuSettings";
			this.dgvMenuSettings.RowHeadersVisible = false;
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.ForeColor = PC_Setting.ColorRGB.Text_Primary;
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.SelectionForeColor = PC_Setting.ColorRGB.Text_Primary;
			this.dgvMenuSettings.RowTemplate.Height = 32;
			this.dgvMenuSettings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvMenuSettings.Size = new System.Drawing.Size(634, 456);
			this.dgvMenuSettings.TabIndex = 0;
			// 
			// colMenuId
			// 
			this.colMenuId.HeaderText = "메뉴 ID";
			this.colMenuId.Name = "colMenuId";
			this.colMenuId.ReadOnly = true;
			// 
			// colMenuName
			// 
			this.colMenuName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.colMenuName.HeaderText = "메뉴 명칭";
			this.colMenuName.Name = "colMenuName";
			this.colMenuName.ReadOnly = true;
			// 
			// colUseScore
			// 
			this.colUseScore.HeaderText = "점수 반영";
			this.colUseScore.Name = "colUseScore";
			this.colUseScore.Width = 80;
			// 
			// colEnable
			// 
			this.colEnable.HeaderText = "활성화";
			this.colEnable.Name = "colEnable";
			// 
			// colAllowRefresh
			// 
			this.colAllowRefresh.HeaderText = "Refresh";
			this.colAllowRefresh.Name = "colAllowRefresh";
			this.colAllowRefresh.Width = 70;
			// 
			// colAllowEdit
			// 
			this.colAllowEdit.HeaderText = "Edit";
			this.colAllowEdit.Name = "colAllowEdit";
			this.colAllowEdit.Width = 110;
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.tlpMain.ColumnCount = 1;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Controls.Add(this.pnlGridContainer, 0, 1);
			this.tlpMain.Controls.Add(this.panel1, 0, 0);
			this.tlpMain.Controls.Add(this.pnlCapturePath, 0, 2);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 35, 15, 15);
			this.tlpMain.RowCount = 3;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
			this.tlpMain.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.TabIndex = 1;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.lblGuide);
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Controls.Add(this.panel3);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(18, 38);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(664, 32);
			this.panel1.TabIndex = 1;
			// 
			// lblGuide
			// 
			this.lblGuide.AutoSize = true;
			this.lblGuide.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblGuide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
			this.lblGuide.Location = new System.Drawing.Point(12, 9);
			this.lblGuide.Name = "lblGuide";
			this.lblGuide.Size = new System.Drawing.Size(113, 15);
			this.lblGuide.TabIndex = 28;
			this.lblGuide.Text = "※ 설정할 항목 선택";
			// 
			// panel2
			// 
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.button2);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel2.Location = new System.Drawing.Point(411, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(103, 32);
			this.panel2.TabIndex = 27;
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
			this.label2.TabIndex = 9;
			this.label2.Text = "Refresh";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.Click += new System.EventHandler(this.OnRefreshClick);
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
			this.button2.TabIndex = 8;
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// panel3
			// 
			this.panel3.Controls.Add(this.label4);
			this.panel3.Controls.Add(this.button3);
			this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel3.Location = new System.Drawing.Point(514, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(150, 32);
			this.panel3.TabIndex = 26;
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
			this.label4.TabIndex = 24;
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
			this.button3.TabIndex = 23;
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// pnlCapturePath
			// 
			this.pnlCapturePath.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlCapturePath.Controls.Add(this.lblCaptureHint);
			this.pnlCapturePath.Controls.Add(this.btnBrowseCapturePath);
			this.pnlCapturePath.Controls.Add(this.txtCapturePath);
			this.pnlCapturePath.Controls.Add(this.lblCapturePath);
			this.pnlCapturePath.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlCapturePath.Location = new System.Drawing.Point(18, 568);
			this.pnlCapturePath.Name = "pnlCapturePath";
			this.pnlCapturePath.Size = new System.Drawing.Size(664, 76);
			this.pnlCapturePath.TabIndex = 2;
			// 
			// lblCapturePath
			// 
			this.lblCapturePath.AutoSize = true;
			this.lblCapturePath.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
			this.lblCapturePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblCapturePath.Location = new System.Drawing.Point(15, 9);
			this.lblCapturePath.Name = "lblCapturePath";
			this.lblCapturePath.Size = new System.Drawing.Size(112, 15);
			this.lblCapturePath.TabIndex = 0;
			this.lblCapturePath.Text = "캡처 이미지 저장 경로";
			// 
			// txtCapturePath
			// 
			this.txtCapturePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.txtCapturePath.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.txtCapturePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCapturePath.ForeColor = PC_Setting.ColorRGB.Text_Primary;
			this.txtCapturePath.Location = new System.Drawing.Point(15, 29);
			this.txtCapturePath.Name = "txtCapturePath";
			this.txtCapturePath.Size = new System.Drawing.Size(540, 23);
			this.txtCapturePath.TabIndex = 1;
			// 
			// btnBrowseCapturePath
			// 
			this.btnBrowseCapturePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnBrowseCapturePath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			this.btnBrowseCapturePath.FlatAppearance.BorderSize = 0;
			this.btnBrowseCapturePath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBrowseCapturePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.btnBrowseCapturePath.Location = new System.Drawing.Point(562, 28);
			this.btnBrowseCapturePath.Name = "btnBrowseCapturePath";
			this.btnBrowseCapturePath.Size = new System.Drawing.Size(87, 25);
			this.btnBrowseCapturePath.TabIndex = 2;
			this.btnBrowseCapturePath.Text = "찾아보기";
			this.btnBrowseCapturePath.UseVisualStyleBackColor = false;
			this.btnBrowseCapturePath.Click += new System.EventHandler(this.OnBrowseCapturePath);
			// 
			// lblCaptureHint
			// 
			this.lblCaptureHint.AutoSize = true;
			this.lblCaptureHint.Font = new System.Drawing.Font("맑은 고딕", 8F);
			this.lblCaptureHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblCaptureHint.Location = new System.Drawing.Point(15, 55);
			this.lblCaptureHint.Name = "lblCaptureHint";
			this.lblCaptureHint.Size = new System.Drawing.Size(300, 13);
			this.lblCaptureHint.TabIndex = 3;
			this.lblCaptureHint.Text = "※ 비워두면 실행 파일 옆 captures 폴더에 저장 (Apply 시 적용)";
			// 
			// SettingsControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = PC_Setting.ColorRGB.Bg_Base;
			this.Controls.Add(this.tlpMain);
			this.Name = "SettingsControl";
			this.Size = new System.Drawing.Size(700, 600);
			this.pnlGridContainer.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvMenuSettings)).EndInit();
			this.tlpMain.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.pnlCapturePath.ResumeLayout(false);
			this.pnlCapturePath.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel pnlGridContainer;
		private System.Windows.Forms.DataGridView dgvMenuSettings;
		private System.Windows.Forms.DataGridViewTextBoxColumn colMenuId;
		private System.Windows.Forms.DataGridViewTextBoxColumn colMenuName;
		private System.Windows.Forms.DataGridViewCheckBoxColumn colUseScore;
		private System.Windows.Forms.DataGridViewCheckBoxColumn colEnable;
		private System.Windows.Forms.DataGridViewCheckBoxColumn colAllowRefresh;
		private System.Windows.Forms.DataGridViewCheckBoxColumn colAllowEdit;
		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Label lblGuide;
		private System.Windows.Forms.Panel pnlCapturePath;
		private System.Windows.Forms.Label lblCapturePath;
		private System.Windows.Forms.TextBox txtCapturePath;
		private System.Windows.Forms.Button btnBrowseCapturePath;
		private System.Windows.Forms.Label lblCaptureHint;
	}
}
