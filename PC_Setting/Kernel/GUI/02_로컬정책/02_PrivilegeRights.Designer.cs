
namespace PC_Setting
{
	partial class PrivilegeRights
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
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label2 = new System.Windows.Forms.Label();
			this.checkBox20 = new System.Windows.Forms.CheckBox();
			this.checkBox17 = new System.Windows.Forms.CheckBox();
			this.checkBox14 = new System.Windows.Forms.CheckBox();
			this.checkBox11 = new System.Windows.Forms.CheckBox();
			this.checkBox8 = new System.Windows.Forms.CheckBox();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			this.checkBox3 = new System.Windows.Forms.CheckBox();
			this.listBox1 = new System.Windows.Forms.ListBox();
			this.listBox2 = new System.Windows.Forms.ListBox();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "설정";
			this.userTabPage1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.userTabPage1.Location = new System.Drawing.Point(0, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 0;
			// 
			// groupBox1
			// 
			this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
			this.groupBox1.Controls.Add(this.listBox2);
			this.groupBox1.Controls.Add(this.listBox1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.checkBox20);
			this.groupBox1.Controls.Add(this.checkBox17);
			this.groupBox1.Controls.Add(this.checkBox14);
			this.groupBox1.Controls.Add(this.checkBox11);
			this.groupBox1.Controls.Add(this.checkBox8);
			this.groupBox1.Controls.Add(this.checkBox2);
			this.groupBox1.Controls.Add(this.checkBox3);
			this.groupBox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.groupBox1.Location = new System.Drawing.Point(8, 45);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(580, 443);
			this.groupBox1.TabIndex = 14;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "사용자 권한 할당";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(49, 37);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(31, 15);
			this.label2.TabIndex = 1;
			this.label2.Text = "정책";
			// 
			// checkBox20
			// 
			this.checkBox20.Checked = true;
			this.checkBox20.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox20.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox20.Location = new System.Drawing.Point(16, 205);
			this.checkBox20.Name = "checkBox20";
			this.checkBox20.Size = new System.Drawing.Size(210, 20);
			this.checkBox20.TabIndex = 0;
			this.checkBox20.Tag = "Privilege_07";
			this.checkBox20.Text = "  보안 감사 생성";
			this.checkBox20.UseVisualStyleBackColor = true;
			// 
			// checkBox17
			// 
			this.checkBox17.Checked = true;
			this.checkBox17.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox17.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox17.Location = new System.Drawing.Point(16, 180);
			this.checkBox17.Name = "checkBox17";
			this.checkBox17.Size = new System.Drawing.Size(210, 20);
			this.checkBox17.TabIndex = 0;
			this.checkBox17.Tag = "Privilege_06";
			this.checkBox17.Text = "  파일 또는 다른 개체의 소유권 가져오기";
			this.checkBox17.UseVisualStyleBackColor = true;
			// 
			// checkBox14
			// 
			this.checkBox14.Checked = true;
			this.checkBox14.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox14.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox14.Location = new System.Drawing.Point(16, 155);
			this.checkBox14.Name = "checkBox14";
			this.checkBox14.Size = new System.Drawing.Size(210, 20);
			this.checkBox14.TabIndex = 0;
			this.checkBox14.Tag = "Privilege_05";
			this.checkBox14.Text = "  원격 시스템에서 강제 종료";
			this.checkBox14.UseVisualStyleBackColor = true;
			// 
			// checkBox11
			// 
			this.checkBox11.Checked = true;
			this.checkBox11.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox11.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox11.Location = new System.Drawing.Point(16, 130);
			this.checkBox11.Name = "checkBox11";
			this.checkBox11.Size = new System.Drawing.Size(210, 20);
			this.checkBox11.TabIndex = 0;
			this.checkBox11.Tag = "Privilege_04";
			this.checkBox11.Text = "  시스템 종료";
			this.checkBox11.UseVisualStyleBackColor = true;
			// 
			// checkBox8
			// 
			this.checkBox8.Checked = true;
			this.checkBox8.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox8.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox8.Location = new System.Drawing.Point(16, 105);
			this.checkBox8.Name = "checkBox8";
			this.checkBox8.Size = new System.Drawing.Size(210, 20);
			this.checkBox8.TabIndex = 0;
			this.checkBox8.Tag = "Privilege_03";
			this.checkBox8.Text = "  로컬 로그온 허용";
			this.checkBox8.UseVisualStyleBackColor = true;
			// 
			// checkBox2
			// 
			this.checkBox2.Checked = true;
			this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox2.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox2.Location = new System.Drawing.Point(16, 80);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(210, 20);
			this.checkBox2.TabIndex = 0;
			this.checkBox2.Tag = "Privilege_02";
			this.checkBox2.Text = "  네트워크에서 이 컴퓨터 액세스";
			this.checkBox2.UseVisualStyleBackColor = true;
			// 
			// checkBox3
			// 
			this.checkBox3.Checked = true;
			this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
			this.checkBox3.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.checkBox3.Location = new System.Drawing.Point(16, 55);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new System.Drawing.Size(210, 20);
			this.checkBox3.TabIndex = 0;
			this.checkBox3.Tag = "Privilege_01";
			this.checkBox3.Text = "  감사 및 보안 로그 관리";
			this.checkBox3.UseVisualStyleBackColor = true;
			// 
			// listBox1
			// 
			this.listBox1.FormattingEnabled = true;
			this.listBox1.ItemHeight = 15;
			this.listBox1.Location = new System.Drawing.Point(307, 55);
			this.listBox1.Name = "listBox1";
			this.listBox1.Size = new System.Drawing.Size(267, 94);
			this.listBox1.TabIndex = 2;
			// 
			// listBox2
			// 
			this.listBox2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.listBox2.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.listBox2.FormattingEnabled = true;
			this.listBox2.ItemHeight = 16;
			this.listBox2.Items.AddRange(new object[] {
            "감사 및 보안 로그 관리",
            "네트워크에서 이 컴퓨터 액세스",
            "로컬 로그온 허용",
            "시스템 종료",
            "원격 시스템에서 강제 종료",
            "파일 또는 다른 개체의 소유권 가져오기",
            "보안 감사 생성"});
			this.listBox2.Location = new System.Drawing.Point(36, 231);
			this.listBox2.Name = "listBox2";
			this.listBox2.Size = new System.Drawing.Size(267, 148);
			this.listBox2.TabIndex = 2;
			// 
			// PrivilegeRights
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(600, 500);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.userTabPage1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "PrivilegeRights";
			this.Text = "PrivilegeRights";
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private UserTabPage userTabPage1;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox checkBox20;
		private System.Windows.Forms.CheckBox checkBox17;
		private System.Windows.Forms.CheckBox checkBox14;
		private System.Windows.Forms.CheckBox checkBox11;
		private System.Windows.Forms.CheckBox checkBox8;
		private System.Windows.Forms.CheckBox checkBox2;
		private System.Windows.Forms.CheckBox checkBox3;
		private System.Windows.Forms.ListBox listBox2;
		private System.Windows.Forms.ListBox listBox1;
	}
}