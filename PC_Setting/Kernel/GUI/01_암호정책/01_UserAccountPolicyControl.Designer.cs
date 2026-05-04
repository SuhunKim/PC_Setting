
namespace PC_Setting
{
	partial class UserAccountPolicyControl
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
			this.m_gbSetting1 = new System.Windows.Forms.GroupBox();
			this.label1 = new System.Windows.Forms.Label();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.m_numericUD = new System.Windows.Forms.NumericUpDown();
			this.m_checkbox1 = new System.Windows.Forms.CheckBox();
			this.userTabPage2 = new PC_Setting.UserTabPage();
			this.m_gbSetting1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_numericUD)).BeginInit();
			this.SuspendLayout();
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
			this.m_gbSetting1.Controls.Add(this.label1);
			this.m_gbSetting1.Controls.Add(this.radioButton2);
			this.m_gbSetting1.Controls.Add(this.radioButton1);
			this.m_gbSetting1.Controls.Add(this.checkBox1);
			this.m_gbSetting1.Controls.Add(this.m_numericUD);
			this.m_gbSetting1.Controls.Add(this.m_checkbox1);
			this.m_gbSetting1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(8, 45);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.TabIndex = 14;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "암호 정책";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(354, 67);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(63, 15);
			this.label1.TabIndex = 5;
			this.label1.Text = "character";
			// 
			// radioButton2
			// 
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new System.Drawing.Point(344, 35);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(81, 19);
			this.radioButton2.TabIndex = 4;
			this.radioButton2.Text = "사용 안 함";
			this.radioButton2.UseVisualStyleBackColor = true;
			// 
			// radioButton1
			// 
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new System.Drawing.Point(232, 35);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(49, 19);
			this.radioButton1.TabIndex = 4;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "사용";
			this.radioButton1.UseVisualStyleBackColor = true;
			// 
			// checkBox1
			// 
			this.checkBox1.Checked = true;
			this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox1.Location = new System.Drawing.Point(16, 65);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(210, 20);
			this.checkBox1.TabIndex = 3;
			this.checkBox1.Text = "최소 암호 길이  :  ";
			this.checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.checkBox1.UseVisualStyleBackColor = true;
			// 
			// m_numericUD
			// 
			this.m_numericUD.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_numericUD.Location = new System.Drawing.Point(232, 63);
			this.m_numericUD.Name = "m_numericUD";
			this.m_numericUD.Size = new System.Drawing.Size(116, 22);
			this.m_numericUD.TabIndex = 2;
			this.m_numericUD.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
			// 
			// m_checkbox1
			// 
			this.m_checkbox1.Checked = true;
			this.m_checkbox1.CheckState = System.Windows.Forms.CheckState.Checked;
			this.m_checkbox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_checkbox1.Location = new System.Drawing.Point(16, 35);
			this.m_checkbox1.Name = "m_checkbox1";
			this.m_checkbox1.Size = new System.Drawing.Size(210, 20);
			this.m_checkbox1.TabIndex = 0;
			this.m_checkbox1.Text = "암호는 복잡성을 만족해야 함  :  ";
			this.m_checkbox1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.m_checkbox1.UseVisualStyleBackColor = true;
			// 
			// userTabPage2
			// 
			this.userTabPage2._subTitle = "보안 설정";
			this.userTabPage2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.userTabPage2.Location = new System.Drawing.Point(0, 0);
			this.userTabPage2.Name = "userTabPage2";
			this.userTabPage2.Size = new System.Drawing.Size(592, 500);
			this.userTabPage2.TabIndex = 15;
			// 
			// UserAccountPolicyControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.m_gbSetting1);
			this.Controls.Add(this.userTabPage2);
			this.Name = "UserAccountPolicyControl";
			this.Size = new System.Drawing.Size(592, 500);
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_numericUD)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.RadioButton radioButton1;
		private System.Windows.Forms.CheckBox checkBox1;
		private System.Windows.Forms.NumericUpDown m_numericUD;
		private System.Windows.Forms.CheckBox m_checkbox1;
		private UserTabPage userTabPage2;
	}
}
