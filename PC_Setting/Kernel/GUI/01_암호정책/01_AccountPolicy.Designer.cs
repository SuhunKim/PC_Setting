
namespace PC_Setting
{
	partial class AccountPolicy
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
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
			this.m_gbSetting1.TabIndex = 12;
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
			this.userTabPage2.TabIndex = 13;
			// 
			// AccountPolicy
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(600, 500);
			this.Controls.Add(this.m_gbSetting1);
			this.Controls.Add(this.userTabPage2);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "AccountPolicy";
			this.Text = "AccountPolicy";
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_numericUD)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.NumericUpDown m_numericUD;
		private System.Windows.Forms.CheckBox m_checkbox1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.RadioButton radioButton2;
		private System.Windows.Forms.RadioButton radioButton1;
		private System.Windows.Forms.CheckBox checkBox1;
		private UserTabPage userTabPage2;
	}
}