
namespace PC_Setting
{
	partial class BasicControl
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
			this.userTabPage = new PC_Setting.UserTabPage();
			this.lblPercentage = new System.Windows.Forms.Label();
			this.lblScoreDetail = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.dgvSecurityDetails = new System.Windows.Forms.DataGridView();
			((System.ComponentModel.ISupportInitialize)(this.dgvSecurityDetails)).BeginInit();
			this.SuspendLayout();
			// 
			// userTabPage
			// 
			this.userTabPage._subTitle = "DashBoard";
			this.userTabPage.BackColor = System.Drawing.Color.White;
			this.userTabPage.Location = new System.Drawing.Point(0, 0);
			this.userTabPage.Name = "userTabPage";
			this.userTabPage.Size = new System.Drawing.Size(600, 500);
			this.userTabPage.TabIndex = 15;
			this.userTabPage.Visible = false;
			// 
			// lblPercentage
			// 
			this.lblPercentage.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
			this.lblPercentage.Location = new System.Drawing.Point(73, 72);
			this.lblPercentage.Name = "lblPercentage";
			this.lblPercentage.Size = new System.Drawing.Size(53, 32);
			this.lblPercentage.TabIndex = 17;
			this.lblPercentage.Text = "0%";
			this.lblPercentage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblScoreDetail
			// 
			this.lblScoreDetail.AutoSize = true;
			this.lblScoreDetail.Location = new System.Drawing.Point(181, 46);
			this.lblScoreDetail.Name = "lblScoreDetail";
			this.lblScoreDetail.Size = new System.Drawing.Size(38, 12);
			this.lblScoreDetail.TabIndex = 18;
			this.lblScoreDetail.Text = "Score";
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.White;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button2.Location = new System.Drawing.Point(483, 46);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 30);
			this.button2.TabIndex = 19;
			this.button2.Text = "Refresh";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// dgvSecurityDetails
			// 
			this.dgvSecurityDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvSecurityDetails.Location = new System.Drawing.Point(16, 170);
			this.dgvSecurityDetails.Name = "dgvSecurityDetails";
			this.dgvSecurityDetails.RowTemplate.Height = 23;
			this.dgvSecurityDetails.Size = new System.Drawing.Size(565, 316);
			this.dgvSecurityDetails.TabIndex = 20;
			this.dgvSecurityDetails.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.OnDGVCellFormatting);
			// 
			// BasicControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.dgvSecurityDetails);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.lblScoreDetail);
			this.Controls.Add(this.lblPercentage);
			this.Controls.Add(this.userTabPage);
			this.Name = "BasicControl";
			this.Size = new System.Drawing.Size(600, 500);
			((System.ComponentModel.ISupportInitialize)(this.dgvSecurityDetails)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private UserTabPage userTabPage;
		private System.Windows.Forms.Label lblPercentage;
		private System.Windows.Forms.Label lblScoreDetail;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.DataGridView dgvSecurityDetails;
	}
}
