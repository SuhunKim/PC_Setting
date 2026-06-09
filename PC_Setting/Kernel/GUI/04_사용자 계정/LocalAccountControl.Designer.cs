namespace PC_Setting
{
	partial class LocalAccountControl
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
			this.m_dgvAccounts = new System.Windows.Forms.DataGridView();
			this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panel1 = new System.Windows.Forms.Panel();
			this.m_btnEditorOpen = new System.Windows.Forms.Button();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)(this.m_dgvAccounts)).BeginInit();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_dgvAccounts
			// 
			this.m_dgvAccounts.BackgroundColor = System.Drawing.SystemColors.Control;
			this.m_dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.m_dgvAccounts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
			this.m_dgvAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_dgvAccounts.GridColor = System.Drawing.Color.White;
			this.m_dgvAccounts.Location = new System.Drawing.Point(0, 0);
			this.m_dgvAccounts.Name = "m_dgvAccounts";
			this.m_dgvAccounts.RowHeadersVisible = false;
			this.m_dgvAccounts.RowTemplate.Height = 23;
			this.m_dgvAccounts.Size = new System.Drawing.Size(576, 362);
			this.m_dgvAccounts.TabIndex = 17;
			// 
			// Column1
			// 
			this.Column1.HeaderText = "항목";
			this.Column1.Name = "Column1";
			this.Column1.Width = 150;
			// 
			// Column2
			// 
			this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Column2.FillWeight = 50F;
			this.Column2.HeaderText = "현재 설정";
			this.Column2.Name = "Column2";
			// 
			// Column3
			// 
			this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.Column3.FillWeight = 50F;
			this.Column3.HeaderText = "권장 기준";
			this.Column3.Name = "Column3";
			// 
			// Column4
			// 
			this.Column4.HeaderText = "상태";
			this.Column4.Name = "Column4";
			this.Column4.Width = 70;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.m_dgvAccounts);
			this.panel1.Location = new System.Drawing.Point(6, 39);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(576, 362);
			this.panel1.TabIndex = 18;
			// 
			// m_btnEditorOpen
			// 
			this.m_btnEditorOpen.BackColor = System.Drawing.Color.White;
			this.m_btnEditorOpen.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnEditorOpen.Location = new System.Drawing.Point(483, 43);
			this.m_btnEditorOpen.Name = "m_btnEditorOpen";
			this.m_btnEditorOpen.Size = new System.Drawing.Size(100, 30);
			this.m_btnEditorOpen.TabIndex = 25;
			this.m_btnEditorOpen.Text = "Editor Open";
			this.m_btnEditorOpen.UseVisualStyleBackColor = false;
			this.m_btnEditorOpen.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// m_btnRefresh
			// 
			this.m_btnRefresh.BackColor = System.Drawing.Color.White;
			this.m_btnRefresh.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnRefresh.Location = new System.Drawing.Point(377, 43);
			this.m_btnRefresh.Name = "m_btnRefresh";
			this.m_btnRefresh.Size = new System.Drawing.Size(100, 30);
			this.m_btnRefresh.TabIndex = 24;
			this.m_btnRefresh.Text = "ExcuteRefresh";
			this.m_btnRefresh.UseVisualStyleBackColor = false;
			this.m_btnRefresh.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "사용자 계정 설정";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(0, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 16;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.panel1);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(8, 81);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 407);
			this.groupBox1.TabIndex = 26;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "사용자 권한 할당";
			// 
			// LocalAccountControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.m_btnEditorOpen);
			this.Controls.Add(this.m_btnRefresh);
			this.Controls.Add(this.userTabPage1);
			this.Name = "LocalAccountControl";
			this.Size = new System.Drawing.Size(600, 500);
			((System.ComponentModel.ISupportInitialize)(this.m_dgvAccounts)).EndInit();
			this.panel1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private UserTabPage userTabPage1;
		private System.Windows.Forms.DataGridView m_dgvAccounts;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button m_btnEditorOpen;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
		private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
		private System.Windows.Forms.GroupBox groupBox1;
	}
}
