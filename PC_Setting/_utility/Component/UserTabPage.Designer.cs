
namespace PC_Setting
{
	partial class UserTabPage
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
			this.m_lbSubTitle = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.m_gbSetting1 = new System.Windows.Forms.GroupBox();
			this.m_gbSetting2 = new System.Windows.Forms.GroupBox();
			this.m_gbSetting3 = new System.Windows.Forms.GroupBox();
			this.m_checkbox1 = new System.Windows.Forms.CheckBox();
			this.m_checkbox2 = new System.Windows.Forms.CheckBox();
			this.m_checkbox3 = new System.Windows.Forms.CheckBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.m_gbSetting1.SuspendLayout();
			this.m_gbSetting2.SuspendLayout();
			this.m_gbSetting3.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_lbSubTitle
			// 
			this.m_lbSubTitle.AutoSize = true;
			this.m_lbSubTitle.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_lbSubTitle.Location = new System.Drawing.Point(3, 0);
			this.m_lbSubTitle.Name = "m_lbSubTitle";
			this.m_lbSubTitle.Size = new System.Drawing.Size(36, 17);
			this.m_lbSubTitle.TabIndex = 12;
			this.m_lbSubTitle.Text = "설정";
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
			this.pictureBox1.Location = new System.Drawing.Point(6, 21);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(580, 1);
			this.pictureBox1.TabIndex = 11;
			this.pictureBox1.TabStop = false;
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.Controls.Add(this.m_checkbox1);
			this.m_gbSetting1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(6, 35);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.TabIndex = 10;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "groupBox1";
			// 
			// m_gbSetting2
			// 
			this.m_gbSetting2.Controls.Add(this.m_checkbox2);
			this.m_gbSetting2.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting2.Location = new System.Drawing.Point(6, 140);
			this.m_gbSetting2.Name = "m_gbSetting2";
			this.m_gbSetting2.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting2.TabIndex = 10;
			this.m_gbSetting2.TabStop = false;
			this.m_gbSetting2.Text = "groupBox2";
			// 
			// m_gbSetting3
			// 
			this.m_gbSetting3.Controls.Add(this.m_checkbox3);
			this.m_gbSetting3.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting3.Location = new System.Drawing.Point(6, 255);
			this.m_gbSetting3.Name = "m_gbSetting3";
			this.m_gbSetting3.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting3.TabIndex = 10;
			this.m_gbSetting3.TabStop = false;
			this.m_gbSetting3.Text = "groupBox3";
			// 
			// m_checkbox1
			// 
			this.m_checkbox1.AutoSize = true;
			this.m_checkbox1.Location = new System.Drawing.Point(6, 20);
			this.m_checkbox1.Name = "m_checkbox1";
			this.m_checkbox1.Size = new System.Drawing.Size(100, 19);
			this.m_checkbox1.TabIndex = 0;
			this.m_checkbox1.Text = "Item Include";
			this.m_checkbox1.UseVisualStyleBackColor = true;
			// 
			// m_checkbox2
			// 
			this.m_checkbox2.AutoSize = true;
			this.m_checkbox2.Location = new System.Drawing.Point(6, 20);
			this.m_checkbox2.Name = "m_checkbox2";
			this.m_checkbox2.Size = new System.Drawing.Size(100, 19);
			this.m_checkbox2.TabIndex = 0;
			this.m_checkbox2.Text = "Item Include";
			this.m_checkbox2.UseVisualStyleBackColor = true;
			// 
			// m_checkbox3
			// 
			this.m_checkbox3.AutoSize = true;
			this.m_checkbox3.Location = new System.Drawing.Point(6, 20);
			this.m_checkbox3.Name = "m_checkbox3";
			this.m_checkbox3.Size = new System.Drawing.Size(100, 19);
			this.m_checkbox3.TabIndex = 1;
			this.m_checkbox3.Text = "Item Include";
			this.m_checkbox3.UseVisualStyleBackColor = true;
			// 
			// UserTabPage
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.WhiteSmoke;
			this.Controls.Add(this.m_lbSubTitle);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.m_gbSetting3);
			this.Controls.Add(this.m_gbSetting2);
			this.Controls.Add(this.m_gbSetting1);
			this.Name = "UserTabPage";
			this.Size = new System.Drawing.Size(592, 500);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			this.m_gbSetting2.ResumeLayout(false);
			this.m_gbSetting2.PerformLayout();
			this.m_gbSetting3.ResumeLayout(false);
			this.m_gbSetting3.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label m_lbSubTitle;
		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.CheckBox m_checkbox1;
		private System.Windows.Forms.GroupBox m_gbSetting2;
		private System.Windows.Forms.CheckBox m_checkbox2;
		private System.Windows.Forms.GroupBox m_gbSetting3;
		private System.Windows.Forms.CheckBox m_checkbox3;
	}
}
