
namespace PC_Setting
{
	partial class MainForm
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

		#region Windows Form 디자이너에서 생성한 코드

		/// <summary>
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
		/// </summary>
		private void InitializeComponent()
		{
			this.panel1 = new System.Windows.Forms.Panel();
			this.m_lbTitle = new System.Windows.Forms.Label();
			this.button6 = new System.Windows.Forms.Button();
			this.menu_TabControl1 = new PC_Setting.Menu_TabControl();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
			this.panel1.Controls.Add(this.m_lbTitle);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(802, 30);
			this.panel1.TabIndex = 0;
			// 
			// m_lbTitle
			// 
			this.m_lbTitle.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_lbTitle.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
			this.m_lbTitle.Location = new System.Drawing.Point(200, 1);
			this.m_lbTitle.Name = "m_lbTitle";
			this.m_lbTitle.Size = new System.Drawing.Size(158, 28);
			this.m_lbTitle.TabIndex = 0;
			this.m_lbTitle.Text = "PC Setting";
			this.m_lbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// button6
			// 
			this.button6.Location = new System.Drawing.Point(12, 402);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(109, 36);
			this.button6.TabIndex = 1;
			this.button6.Text = "Test Click";
			this.button6.UseVisualStyleBackColor = true;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			// 
			// menu_TabControl1
			// 
			this.menu_TabControl1.Location = new System.Drawing.Point(0, 30);
			this.menu_TabControl1.Name = "menu_TabControl1";
			this.menu_TabControl1.Size = new System.Drawing.Size(800, 420);
			this.menu_TabControl1.TabIndex = 2;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(224, 78);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(38, 12);
			this.label1.TabIndex = 3;
			this.label1.Text = "label1";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.button6);
			this.Controls.Add(this.menu_TabControl1);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "MainForm";
			this.Text = "Form1";
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label m_lbTitle;
		private System.Windows.Forms.Button button6;
		private Menu_TabControl menu_TabControl1;
		private System.Windows.Forms.Label label1;
	}
}

