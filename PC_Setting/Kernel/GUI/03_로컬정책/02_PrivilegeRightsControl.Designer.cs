
namespace PC_Setting
{
	partial class PrivilegeRightsControl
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.dgvRights = new System.Windows.Forms.DataGridView();
			this.ColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColCurrent = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColStandard = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ColStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvRights)).BeginInit();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.White;
			this.groupBox1.Controls.Add(this.dgvRights);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(8, 81);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 407);
			this.groupBox1.TabIndex = 16;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "사용자 권한 할당";
			// 
			// dgvRights
			// 
			this.dgvRights.AllowUserToResizeRows = false;
			this.dgvRights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvRights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColName,
            this.ColCurrent,
            this.ColStandard,
            this.ColStatus});
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
			dataGridViewCellStyle1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
			dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(5);
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
			this.dgvRights.DefaultCellStyle = dataGridViewCellStyle1;
			this.dgvRights.Location = new System.Drawing.Point(6, 39);
			this.dgvRights.MultiSelect = false;
			this.dgvRights.Name = "dgvRights";
			this.dgvRights.ReadOnly = true;
			this.dgvRights.RowHeadersVisible = false;
			this.dgvRights.RowTemplate.Height = 40;
			this.dgvRights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvRights.Size = new System.Drawing.Size(568, 342);
			this.dgvRights.TabIndex = 3;
			// 
			// ColName
			// 
			this.ColName.HeaderText = "Name";
			this.ColName.Name = "ColName";
			this.ColName.ReadOnly = true;
			this.ColName.Width = 150;
			// 
			// ColCurrent
			// 
			this.ColCurrent.FillWeight = 50F;
			this.ColCurrent.HeaderText = "Current";
			this.ColCurrent.Name = "ColCurrent";
			this.ColCurrent.ReadOnly = true;
			// 
			// ColStandard
			// 
			this.ColStandard.FillWeight = 40F;
			this.ColStandard.HeaderText = "Standard";
			this.ColStandard.Name = "ColStandard";
			this.ColStandard.ReadOnly = true;
			// 
			// ColStatus
			// 
			this.ColStatus.HeaderText = "Status";
			this.ColStatus.Name = "ColStatus";
			this.ColStatus.ReadOnly = true;
			this.ColStatus.Width = 70;
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.White;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button4.Location = new System.Drawing.Point(488, 33);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 30);
			this.button4.TabIndex = 23;
			this.button4.Text = "Edit Open";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.White;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button3.Location = new System.Drawing.Point(382, 33);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 30);
			this.button3.TabIndex = 22;
			this.button3.Text = "Refresh";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "설정";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(0, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 15;
			// 
			// PrivilegeRightsControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.button4);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.userTabPage1);
			this.Name = "PrivilegeRightsControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.groupBox1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dgvRights)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox groupBox1;
		private UserTabPage userTabPage1;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.DataGridView dgvRights;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColName;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColCurrent;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColStandard;
		private System.Windows.Forms.DataGridViewTextBoxColumn ColStatus;
	}
}
