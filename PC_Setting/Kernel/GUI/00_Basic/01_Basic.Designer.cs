// 01_Basic.Designer.cs
namespace PC_Setting
{
	partial class BasicControl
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
			this.pnlHeader = new System.Windows.Forms.Panel();
			this.btnRefresh = new System.Windows.Forms.Button();
			this.lblHeaderSub = new System.Windows.Forms.Label();
			this.lblHeaderTitle = new System.Windows.Forms.Label();
			this.pnlTopCard = new System.Windows.Forms.Panel();
			this.lblScoreDetail = new System.Windows.Forms.Label();
			this.pnlGridContainer = new System.Windows.Forms.Panel();
			this.dgvSecurityDetails = new System.Windows.Forms.DataGridView();
			this.ColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColPolicyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.m_circularChart = new PC_Setting.CircularProgressBar();
			this.pnlHeader.SuspendLayout();
			this.pnlTopCard.SuspendLayout();
			this.pnlGridContainer.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvSecurityDetails)).BeginInit();
			this.SuspendLayout();
			// 
			// pnlHeader
			// 
			this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.pnlHeader.Controls.Add(this.btnRefresh);
			this.pnlHeader.Controls.Add(this.lblHeaderSub);
			this.pnlHeader.Controls.Add(this.lblHeaderTitle);
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new System.Drawing.Point(0, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(592, 60);
			this.pnlHeader.TabIndex = 0;
			// 
			// btnRefresh
			// 
			this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(38)))), ((int)(((byte)(45)))));
			this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.btnRefresh.Location = new System.Drawing.Point(497, 15);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new System.Drawing.Size(80, 30);
			this.btnRefresh.TabIndex = 2;
			this.btnRefresh.Text = "Refresh";
			this.btnRefresh.UseVisualStyleBackColor = false;
			this.btnRefresh.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// lblHeaderSub
			// 
			this.lblHeaderSub.AutoSize = true;
			this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8F);
			this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblHeaderSub.Location = new System.Drawing.Point(16, 32);
			this.lblHeaderSub.Name = "lblHeaderSub";
			this.lblHeaderSub.Size = new System.Drawing.Size(186, 13);
			this.lblHeaderSub.TabIndex = 1;
			this.lblHeaderSub.Text = "OVERALL SECURITY RATIO && STATUS";
			// 
			// lblHeaderTitle
			// 
			this.lblHeaderTitle.AutoSize = true;
			this.lblHeaderTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
			this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblHeaderTitle.Location = new System.Drawing.Point(15, 10);
			this.lblHeaderTitle.Name = "lblHeaderTitle";
			this.lblHeaderTitle.Size = new System.Drawing.Size(150, 21);
			this.lblHeaderTitle.TabIndex = 0;
			this.lblHeaderTitle.Text = "보안 설정 대시보드";
			// 
			// pnlTopCard
			// 
			this.pnlTopCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(35)))), ((int)(((byte)(48)))));
			this.pnlTopCard.Controls.Add(this.m_circularChart);
			this.pnlTopCard.Controls.Add(this.lblScoreDetail);
			this.pnlTopCard.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlTopCard.Location = new System.Drawing.Point(0, 60);
			this.pnlTopCard.Name = "pnlTopCard";
			this.pnlTopCard.Padding = new System.Windows.Forms.Padding(15);
			this.pnlTopCard.Size = new System.Drawing.Size(592, 160);
			this.pnlTopCard.TabIndex = 1;
			// 
			// lblScoreDetail
			// 
			this.lblScoreDetail.AutoSize = true;
			this.lblScoreDetail.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblScoreDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.lblScoreDetail.Location = new System.Drawing.Point(190, 65);
			this.lblScoreDetail.Name = "lblScoreDetail";
			this.lblScoreDetail.Size = new System.Drawing.Size(166, 20);
			this.lblScoreDetail.TabIndex = 1;
			this.lblScoreDetail.Text = "데이터를 불러오는 중...";
			// 
			// pnlGridContainer
			// 
			this.pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.pnlGridContainer.Controls.Add(this.dgvSecurityDetails);
			this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlGridContainer.Location = new System.Drawing.Point(0, 220);
			this.pnlGridContainer.Name = "pnlGridContainer";
			this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(15);
			this.pnlGridContainer.Size = new System.Drawing.Size(592, 280);
			this.pnlGridContainer.TabIndex = 2;
			// 
			// dgvSecurityDetails
			// 
			this.dgvSecurityDetails.AllowUserToAddRows = false;
			this.dgvSecurityDetails.AllowUserToDeleteRows = false;
			this.dgvSecurityDetails.AllowUserToResizeRows = false;
			this.dgvSecurityDetails.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.dgvSecurityDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.dgvSecurityDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
			dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			dataGridViewCellStyle11.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
			dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvSecurityDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
			this.dgvSecurityDetails.ColumnHeadersHeight = 32;
			this.dgvSecurityDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dgvSecurityDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColStatus,
            this.ColCategory,
            this.ColPolicyName});
			dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			dataGridViewCellStyle12.Font = new System.Drawing.Font("맑은 고딕", 9F);
			dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(38)))), ((int)(((byte)(45)))));
			dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgvSecurityDetails.DefaultCellStyle = dataGridViewCellStyle12;
			this.dgvSecurityDetails.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dgvSecurityDetails.EnableHeadersVisualStyles = false;
			this.dgvSecurityDetails.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.dgvSecurityDetails.Location = new System.Drawing.Point(15, 15);
			this.dgvSecurityDetails.MultiSelect = false;
			this.dgvSecurityDetails.Name = "dgvSecurityDetails";
			this.dgvSecurityDetails.ReadOnly = true;
			this.dgvSecurityDetails.RowHeadersVisible = false;
			this.dgvSecurityDetails.RowTemplate.Height = 28;
			this.dgvSecurityDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvSecurityDetails.Size = new System.Drawing.Size(562, 250);
			this.dgvSecurityDetails.TabIndex = 0;
			this.dgvSecurityDetails.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.OnDGVCellFormatting);
			// 
			// ColStatus
			// 
			this.ColStatus.DataPropertyName = "Status";
			this.ColStatus.FillWeight = 15F;
			this.ColStatus.HeaderText = "상태";
			this.ColStatus.Name = "ColStatus";
			this.ColStatus.ReadOnly = true;
			this.ColStatus.Width = 80;
			// 
			// ColCategory
			// 
			this.ColCategory.DataPropertyName = "Category";
			this.ColCategory.FillWeight = 30F;
			this.ColCategory.HeaderText = "점검 분류";
			this.ColCategory.Name = "ColCategory";
			this.ColCategory.ReadOnly = true;
			this.ColCategory.Width = 150;
			// 
			// ColPolicyName
			// 
			this.ColPolicyName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.ColPolicyName.DataPropertyName = "PolicyName";
			this.ColPolicyName.FillWeight = 55F;
			this.ColPolicyName.HeaderText = "보안 점검 항목";
			this.ColPolicyName.Name = "ColPolicyName";
			this.ColPolicyName.ReadOnly = true;
			// 
			// m_circularChart
			// 
			this.m_circularChart.BackColor = System.Drawing.Color.Transparent;
			this.m_circularChart.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.m_circularChart.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
			this.m_circularChart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_circularChart.Location = new System.Drawing.Point(19, 22);
			this.m_circularChart.Name = "m_circularChart";
			this.m_circularChart.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(211)))), ((int)(((byte)(83)))));
			this.m_circularChart.Size = new System.Drawing.Size(120, 120);
			this.m_circularChart.TabIndex = 2;
			this.m_circularChart.Thickness = 15;
			this.m_circularChart.Value = 0;
			// 
			// BasicControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.Controls.Add(this.pnlGridContainer);
			this.Controls.Add(this.pnlTopCard);
			this.Controls.Add(this.pnlHeader);
			this.Name = "BasicControl";
			this.Size = new System.Drawing.Size(592, 500);
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			this.pnlTopCard.ResumeLayout(false);
			this.pnlTopCard.PerformLayout();
			this.pnlGridContainer.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvSecurityDetails)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Panel pnlHeader;
		private System.Windows.Forms.Button btnRefresh;
		private System.Windows.Forms.Label lblHeaderSub;
		private System.Windows.Forms.Label lblHeaderTitle;
		private System.Windows.Forms.Panel pnlTopCard;
		private System.Windows.Forms.Label lblScoreDetail;
		private System.Windows.Forms.Panel pnlGridContainer;
		private System.Windows.Forms.DataGridView dgvSecurityDetails;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColStatus;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColCategory;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColPolicyName;
		private CircularProgressBar m_circularChart;
	}
}