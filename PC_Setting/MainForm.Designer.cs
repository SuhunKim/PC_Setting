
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
			this.panel2 = new System.Windows.Forms.Panel();
			this.button5 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.m_SubMenuPrivilege = new System.Windows.Forms.Button();
			this.m_SubMenuAudit = new System.Windows.Forms.Button();
			this.m_MenuSetting = new System.Windows.Forms.Button();
			this.m_MenuComputerMgr = new System.Windows.Forms.Button();
			this.m_SubMenuInfo = new System.Windows.Forms.Button();
			this.m_SubMenuPassword = new System.Windows.Forms.Button();
			this.m_MenuMain = new System.Windows.Forms.Button();
			this.m_MenuInfo = new System.Windows.Forms.Button();
			this.m_MenuPolicy = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.m_SubMenuAccount = new System.Windows.Forms.Button();
			this.panel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
			this.panel2.Controls.Add(this.button5);
			this.panel2.Controls.Add(this.button3);
			this.panel2.Controls.Add(this.button4);
			this.panel2.Controls.Add(this.button2);
			this.panel2.Controls.Add(this.m_SubMenuAccount);
			this.panel2.Controls.Add(this.m_SubMenuPrivilege);
			this.panel2.Controls.Add(this.m_SubMenuAudit);
			this.panel2.Controls.Add(this.m_MenuSetting);
			this.panel2.Controls.Add(this.m_MenuComputerMgr);
			this.panel2.Controls.Add(this.m_SubMenuInfo);
			this.panel2.Controls.Add(this.m_SubMenuPassword);
			this.panel2.Controls.Add(this.m_MenuMain);
			this.panel2.Controls.Add(this.m_MenuInfo);
			this.panel2.Controls.Add(this.m_MenuPolicy);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(200, 525);
			this.panel2.TabIndex = 6;
			// 
			// button5
			// 
			this.button5.BackColor = System.Drawing.Color.Gainsboro;
			this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button5.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button5.Location = new System.Drawing.Point(9, 421);
			this.button5.Margin = new System.Windows.Forms.Padding(0);
			this.button5.Name = "button5";
			this.button5.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button5.Size = new System.Drawing.Size(172, 28);
			this.button5.TabIndex = 0;
			this.button5.Tag = "92";
			this.button5.Text = "NetBIOS over TCP/IP";
			this.button5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.Gainsboro;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button3.Location = new System.Drawing.Point(9, 328);
			this.button3.Margin = new System.Windows.Forms.Padding(0);
			this.button3.Name = "button3";
			this.button3.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button3.Size = new System.Drawing.Size(172, 28);
			this.button3.TabIndex = 0;
			this.button3.Tag = "42";
			this.button3.Text = "NetBIOS over TCP/IP";
			this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.Gainsboro;
			this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button4.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button4.Location = new System.Drawing.Point(9, 394);
			this.button4.Margin = new System.Windows.Forms.Padding(0);
			this.button4.Name = "button4";
			this.button4.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button4.Size = new System.Drawing.Size(172, 28);
			this.button4.TabIndex = 0;
			this.button4.Tag = "91";
			this.button4.Text = "Windows Update";
			this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.Gainsboro;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.button2.Location = new System.Drawing.Point(9, 301);
			this.button2.Margin = new System.Windows.Forms.Padding(0);
			this.button2.Name = "button2";
			this.button2.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.button2.Size = new System.Drawing.Size(172, 28);
			this.button2.TabIndex = 0;
			this.button2.Tag = "41";
			this.button2.Text = "이벤트 뷰어 - 보안";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuPrivilege
			// 
			this.m_SubMenuPrivilege.BackColor = System.Drawing.Color.Gainsboro;
			this.m_SubMenuPrivilege.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_SubMenuPrivilege.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuPrivilege.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_SubMenuPrivilege.Location = new System.Drawing.Point(9, 201);
			this.m_SubMenuPrivilege.Margin = new System.Windows.Forms.Padding(0);
			this.m_SubMenuPrivilege.Name = "m_SubMenuPrivilege";
			this.m_SubMenuPrivilege.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_SubMenuPrivilege.Size = new System.Drawing.Size(172, 28);
			this.m_SubMenuPrivilege.TabIndex = 0;
			this.m_SubMenuPrivilege.Tag = "23";
			this.m_SubMenuPrivilege.Text = "사용자 권한 할당";
			this.m_SubMenuPrivilege.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPrivilege.UseVisualStyleBackColor = false;
			this.m_SubMenuPrivilege.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuAudit
			// 
			this.m_SubMenuAudit.BackColor = System.Drawing.Color.Gainsboro;
			this.m_SubMenuAudit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_SubMenuAudit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuAudit.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_SubMenuAudit.Location = new System.Drawing.Point(9, 174);
			this.m_SubMenuAudit.Margin = new System.Windows.Forms.Padding(0);
			this.m_SubMenuAudit.Name = "m_SubMenuAudit";
			this.m_SubMenuAudit.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_SubMenuAudit.Size = new System.Drawing.Size(172, 28);
			this.m_SubMenuAudit.TabIndex = 0;
			this.m_SubMenuAudit.Tag = "22";
			this.m_SubMenuAudit.Text = "감사 정책";
			this.m_SubMenuAudit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuAudit.UseVisualStyleBackColor = false;
			this.m_SubMenuAudit.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuSetting
			// 
			this.m_MenuSetting.BackColor = System.Drawing.Color.Gainsboro;
			this.m_MenuSetting.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_MenuSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuSetting.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_MenuSetting.Location = new System.Drawing.Point(9, 367);
			this.m_MenuSetting.Margin = new System.Windows.Forms.Padding(0);
			this.m_MenuSetting.Name = "m_MenuSetting";
			this.m_MenuSetting.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_MenuSetting.Size = new System.Drawing.Size(172, 28);
			this.m_MenuSetting.TabIndex = 0;
			this.m_MenuSetting.Tag = "90";
			this.m_MenuSetting.Text = "설정";
			this.m_MenuSetting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuSetting.UseVisualStyleBackColor = false;
			this.m_MenuSetting.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuComputerMgr
			// 
			this.m_MenuComputerMgr.BackColor = System.Drawing.Color.Gainsboro;
			this.m_MenuComputerMgr.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_MenuComputerMgr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuComputerMgr.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_MenuComputerMgr.Location = new System.Drawing.Point(9, 274);
			this.m_MenuComputerMgr.Margin = new System.Windows.Forms.Padding(0);
			this.m_MenuComputerMgr.Name = "m_MenuComputerMgr";
			this.m_MenuComputerMgr.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_MenuComputerMgr.Size = new System.Drawing.Size(172, 28);
			this.m_MenuComputerMgr.TabIndex = 0;
			this.m_MenuComputerMgr.Tag = "40";
			this.m_MenuComputerMgr.Text = "컴퓨터 관리";
			this.m_MenuComputerMgr.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuComputerMgr.UseVisualStyleBackColor = false;
			this.m_MenuComputerMgr.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuInfo
			// 
			this.m_SubMenuInfo.BackColor = System.Drawing.Color.Gainsboro;
			this.m_SubMenuInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_SubMenuInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuInfo.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_SubMenuInfo.Location = new System.Drawing.Point(9, 77);
			this.m_SubMenuInfo.Margin = new System.Windows.Forms.Padding(0);
			this.m_SubMenuInfo.Name = "m_SubMenuInfo";
			this.m_SubMenuInfo.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_SubMenuInfo.Size = new System.Drawing.Size(172, 28);
			this.m_SubMenuInfo.TabIndex = 0;
			this.m_SubMenuInfo.Tag = "11";
			this.m_SubMenuInfo.Text = "Information";
			this.m_SubMenuInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuInfo.UseVisualStyleBackColor = false;
			this.m_SubMenuInfo.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_SubMenuPassword
			// 
			this.m_SubMenuPassword.BackColor = System.Drawing.Color.Gainsboro;
			this.m_SubMenuPassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_SubMenuPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuPassword.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_SubMenuPassword.Location = new System.Drawing.Point(9, 147);
			this.m_SubMenuPassword.Margin = new System.Windows.Forms.Padding(0);
			this.m_SubMenuPassword.Name = "m_SubMenuPassword";
			this.m_SubMenuPassword.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_SubMenuPassword.Size = new System.Drawing.Size(172, 28);
			this.m_SubMenuPassword.TabIndex = 0;
			this.m_SubMenuPassword.Tag = "21";
			this.m_SubMenuPassword.Text = "암호 정책";
			this.m_SubMenuPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuPassword.UseVisualStyleBackColor = false;
			this.m_SubMenuPassword.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuMain
			// 
			this.m_MenuMain.BackColor = System.Drawing.Color.Gainsboro;
			this.m_MenuMain.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_MenuMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuMain.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_MenuMain.Location = new System.Drawing.Point(9, 12);
			this.m_MenuMain.Margin = new System.Windows.Forms.Padding(0);
			this.m_MenuMain.Name = "m_MenuMain";
			this.m_MenuMain.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_MenuMain.Size = new System.Drawing.Size(172, 28);
			this.m_MenuMain.TabIndex = 0;
			this.m_MenuMain.Tag = "0";
			this.m_MenuMain.Text = "Main";
			this.m_MenuMain.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuMain.UseVisualStyleBackColor = false;
			this.m_MenuMain.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuInfo
			// 
			this.m_MenuInfo.BackColor = System.Drawing.Color.Gainsboro;
			this.m_MenuInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_MenuInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuInfo.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_MenuInfo.Location = new System.Drawing.Point(9, 50);
			this.m_MenuInfo.Margin = new System.Windows.Forms.Padding(0);
			this.m_MenuInfo.Name = "m_MenuInfo";
			this.m_MenuInfo.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_MenuInfo.Size = new System.Drawing.Size(172, 28);
			this.m_MenuInfo.TabIndex = 0;
			this.m_MenuInfo.Tag = "10";
			this.m_MenuInfo.Text = "PC 정보";
			this.m_MenuInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuInfo.UseVisualStyleBackColor = false;
			this.m_MenuInfo.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// m_MenuPolicy
			// 
			this.m_MenuPolicy.BackColor = System.Drawing.Color.Gainsboro;
			this.m_MenuPolicy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_MenuPolicy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_MenuPolicy.Font = new System.Drawing.Font("나눔고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_MenuPolicy.Location = new System.Drawing.Point(9, 120);
			this.m_MenuPolicy.Margin = new System.Windows.Forms.Padding(0);
			this.m_MenuPolicy.Name = "m_MenuPolicy";
			this.m_MenuPolicy.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_MenuPolicy.Size = new System.Drawing.Size(172, 28);
			this.m_MenuPolicy.TabIndex = 0;
			this.m_MenuPolicy.Tag = "20";
			this.m_MenuPolicy.Text = "계정 정책";
			this.m_MenuPolicy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_MenuPolicy.UseVisualStyleBackColor = false;
			this.m_MenuPolicy.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.Transparent;
			this.panel3.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel3.Location = new System.Drawing.Point(200, 0);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(600, 525);
			this.panel3.TabIndex = 7;
			// 
			// m_SubMenuAccount
			// 
			this.m_SubMenuAccount.BackColor = System.Drawing.Color.Gainsboro;
			this.m_SubMenuAccount.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
			this.m_SubMenuAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.m_SubMenuAccount.Font = new System.Drawing.Font("나눔고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_SubMenuAccount.Location = new System.Drawing.Point(9, 229);
			this.m_SubMenuAccount.Margin = new System.Windows.Forms.Padding(0);
			this.m_SubMenuAccount.Name = "m_SubMenuAccount";
			this.m_SubMenuAccount.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
			this.m_SubMenuAccount.Size = new System.Drawing.Size(172, 28);
			this.m_SubMenuAccount.TabIndex = 0;
			this.m_SubMenuAccount.Tag = "24";
			this.m_SubMenuAccount.Text = "사용자 계정 이름";
			this.m_SubMenuAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_SubMenuAccount.UseVisualStyleBackColor = false;
			this.m_SubMenuAccount.Click += new System.EventHandler(this.OnMainMenuClicked);
			// 
			// MainForm
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.White;
			this.ClientSize = new System.Drawing.Size(800, 525);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panel2);
			this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "PC SETTINGS";
			this.panel2.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button m_SubMenuPrivilege;
		private System.Windows.Forms.Button m_SubMenuAudit;
		private System.Windows.Forms.Button m_MenuSetting;
		private System.Windows.Forms.Button m_MenuComputerMgr;
		private System.Windows.Forms.Button m_SubMenuPassword;
		private System.Windows.Forms.Button m_MenuPolicy;
		private System.Windows.Forms.Button m_MenuInfo;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Button m_SubMenuInfo;
		private System.Windows.Forms.Button m_MenuMain;
		private System.Windows.Forms.Button m_SubMenuAccount;
	}
}

