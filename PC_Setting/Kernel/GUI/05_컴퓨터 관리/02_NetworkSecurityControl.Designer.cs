namespace PC_Setting
{
	partial class NetworkSecurityControl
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
			this.m_dgvNetwork = new System.Windows.Forms.DataGridView();
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.m_btnEditorOpen = new System.Windows.Forms.Button();
			this.m_btnRefresh = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			((System.ComponentModel.ISupportInitialize)(this.m_dgvNetwork)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_dgvNetwork
			// 
			this.m_dgvNetwork.BackgroundColor = System.Drawing.SystemColors.Control;
			this.m_dgvNetwork.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.m_dgvNetwork.Location = new System.Drawing.Point(6, 74);
			this.m_dgvNetwork.Name = "m_dgvNetwork";
			this.m_dgvNetwork.RowTemplate.Height = 23;
			this.m_dgvNetwork.Size = new System.Drawing.Size(568, 327);
			this.m_dgvNetwork.TabIndex = 21;
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "컴퓨터 관리 - 공유폴더 설정";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(2, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(700, 600);
			this.userTabPage1.TabIndex = 20;
			// 
			// m_btnEditorOpen
			// 
			this.m_btnEditorOpen.BackColor = System.Drawing.Color.White;
			this.m_btnEditorOpen.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnEditorOpen.Location = new System.Drawing.Point(483, 43);
			this.m_btnEditorOpen.Name = "m_btnEditorOpen";
			this.m_btnEditorOpen.Size = new System.Drawing.Size(100, 30);
			this.m_btnEditorOpen.TabIndex = 27;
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
			this.m_btnRefresh.TabIndex = 26;
			this.m_btnRefresh.Text = "ExcuteRefresh";
			this.m_btnRefresh.UseVisualStyleBackColor = false;
			this.m_btnRefresh.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.m_dgvNetwork);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(8, 81);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 407);
			this.groupBox1.TabIndex = 28;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "사용자 권한 할당";
			// 
			// NetworkSecurityControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.m_btnEditorOpen);
			this.Controls.Add(this.m_btnRefresh);
			this.Controls.Add(this.userTabPage1);
			this.Name = "NetworkSecurityControl";
			this.Size = new System.Drawing.Size(700, 600);
			((System.ComponentModel.ISupportInitialize)(this.m_dgvNetwork)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private UserTabPage userTabPage1;
		private System.Windows.Forms.DataGridView m_dgvNetwork;
		private System.Windows.Forms.Button m_btnEditorOpen;
		private System.Windows.Forms.Button m_btnRefresh;
		private System.Windows.Forms.GroupBox groupBox1;
	}
}
