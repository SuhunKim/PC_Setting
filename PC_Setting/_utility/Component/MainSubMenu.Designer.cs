
namespace PC_Setting._utility.Component
{
	partial class MainSubMenu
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
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.m_btnMain1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// button8
			// 
			this.button8.BackColor = System.Drawing.Color.Gainsboro;
			this.button8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button8.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button8.Location = new System.Drawing.Point(0, 61);
			this.button8.Margin = new System.Windows.Forms.Padding(0);
			this.button8.Name = "button8";
			this.button8.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button8.Size = new System.Drawing.Size(175, 28);
			this.button8.TabIndex = 1;
			this.button8.Text = "Sub Menu 2";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.OnSub2btnClick);
			// 
			// button7
			// 
			this.button7.BackColor = System.Drawing.Color.Gainsboro;
			this.button7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button7.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button7.Location = new System.Drawing.Point(0, 34);
			this.button7.Margin = new System.Windows.Forms.Padding(0);
			this.button7.Name = "button7";
			this.button7.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button7.Size = new System.Drawing.Size(175, 28);
			this.button7.TabIndex = 2;
			this.button7.Text = "Sub Menu 1";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.OnSub1btnClick);
			// 
			// m_btnMain1
			// 
			this.m_btnMain1.BackColor = System.Drawing.Color.Gainsboro;
			this.m_btnMain1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_btnMain1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_btnMain1.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_btnMain1.Location = new System.Drawing.Point(0, 0);
			this.m_btnMain1.Margin = new System.Windows.Forms.Padding(0);
			this.m_btnMain1.Name = "m_btnMain1";
			this.m_btnMain1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_btnMain1.Size = new System.Drawing.Size(175, 35);
			this.m_btnMain1.TabIndex = 3;
			this.m_btnMain1.Text = "Main Menu";
			this.m_btnMain1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnMain1.UseVisualStyleBackColor = false;
			this.m_btnMain1.Click += new System.EventHandler(this.OnMainbtnClick);
			// 
			// MainSubMenu
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size(175, 207);
			this.Controls.Add(this.button8);
			this.Controls.Add(this.button7);
			this.Controls.Add(this.m_btnMain1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "MainSubMenu";
			this.Text = "MainSubMenu";
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button button8;
		private System.Windows.Forms.Button button7;
		private System.Windows.Forms.Button m_btnMain1;
	}
}