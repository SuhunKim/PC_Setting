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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			this.pnlGridContainer = new System.Windows.Forms.Panel();
			this.dgvMenuSettings = new System.Windows.Forms.DataGridView();
			this.colMenuId = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMenuName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colUseScore = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colEnable = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colAllowRefresh = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.colAllowEdit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.pnlGridContainer.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvMenuSettings)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlGridContainer
			// 
			this.pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.pnlGridContainer.Controls.Add(this.dgvMenuSettings);
			this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlGridContainer.Location = new System.Drawing.Point(0, 0);
			this.pnlGridContainer.Name = "pnlGridContainer";
			this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(15);
			this.pnlGridContainer.Size = new System.Drawing.Size(700, 600);
			this.pnlGridContainer.TabIndex = 0;
			// 
			// dgvMenuSettings
			// 
			this.dgvMenuSettings.AllowUserToAddRows = false;
			this.dgvMenuSettings.AllowUserToDeleteRows = false;
			this.dgvMenuSettings.AllowUserToResizeRows = false;
			this.dgvMenuSettings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.dgvMenuSettings.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvMenuSettings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
			dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(75)))), ((int)(((byte)(75)))));
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMenuSettings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgvMenuSettings.ColumnHeadersHeight = 35;
			this.dgvMenuSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvMenuSettings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMenuId,
            this.colMenuName,
            this.colUseScore,
            this.colEnable,
            this.colAllowRefresh,
            this.colAllowEdit});
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 9F);
			dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(38)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvMenuSettings.DefaultCellStyle = dataGridViewCellStyle2;
			this.dgvMenuSettings.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvMenuSettings.EnableHeadersVisualStyles = false;
			this.dgvMenuSettings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.dgvMenuSettings.Location = new System.Drawing.Point(15, 15);
			this.dgvMenuSettings.MultiSelect = false;
			this.dgvMenuSettings.Name = "dgvMenuSettings";
			this.dgvMenuSettings.RowHeadersVisible = false;
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.WhiteSmoke;
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
			this.dgvMenuSettings.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.WhiteSmoke;
			this.dgvMenuSettings.RowTemplate.Height = 32;
			this.dgvMenuSettings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvMenuSettings.Size = new System.Drawing.Size(670, 570);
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
			// SettingsControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.Controls.Add(this.pnlGridContainer);
			this.Name = "SettingsControl";
			this.Size = new System.Drawing.Size(700, 600);
			this.pnlGridContainer.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvMenuSettings)).EndInit();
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
	}
}
