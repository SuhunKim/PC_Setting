
using System.Drawing;

namespace PC_Setting
{
	partial class PasswordPolicyControl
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
			this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button1 = new System.Windows.Forms.Button();
			this.pnlHistory = new System.Windows.Forms.Panel();
			this.numHistory = new System.Windows.Forms.NumericUpDown();
			this.lblHistoryStatus = new System.Windows.Forms.Label();
			this.lblTitleHistory = new System.Windows.Forms.Label();
			this.pnlMinAge = new System.Windows.Forms.Panel();
			this.numMinAge = new System.Windows.Forms.NumericUpDown();
			this.lblMinAgeStatus = new System.Windows.Forms.Label();
			this.lblTitleMinAge = new System.Windows.Forms.Label();
			this.pnlMaxAge = new System.Windows.Forms.Panel();
			this.numMaxAge = new System.Windows.Forms.NumericUpDown();
			this.lblMaxAgeStatus = new System.Windows.Forms.Label();
			this.lblTitleMaxAge = new System.Windows.Forms.Label();
			this.pnlComplexity = new System.Windows.Forms.Panel();
			this.chkComplexity = new System.Windows.Forms.CheckBox();
			this.lblComplexityStatus = new System.Windows.Forms.Label();
			this.lblTitleComplexity = new System.Windows.Forms.Label();
			this.pnlMinLen = new System.Windows.Forms.Panel();
			this.numMinLen = new System.Windows.Forms.NumericUpDown();
			this.lblMinLenStatus = new System.Windows.Forms.Label();
			this.lblTitleMinLen = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.tlpMain.SuspendLayout();
			this.panel1.SuspendLayout();
			this.pnlHistory.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numHistory)).BeginInit();
			this.pnlMinAge.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numMinAge)).BeginInit();
			this.pnlMaxAge.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numMaxAge)).BeginInit();
			this.pnlComplexity.SuspendLayout();
			this.pnlMinLen.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numMinLen)).BeginInit();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.ColumnCount = 1;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Controls.Add(this.panel1, 0, 0);
			this.tlpMain.Controls.Add(this.pnlHistory, 0, 5);
			this.tlpMain.Controls.Add(this.pnlMinAge, 0, 4);
			this.tlpMain.Controls.Add(this.pnlMaxAge, 0, 3);
			this.tlpMain.Controls.Add(this.pnlComplexity, 0, 2);
			this.tlpMain.Controls.Add(this.pnlMinLen, 0, 1);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 70, 15, 15);
			this.tlpMain.RowCount = 6;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			this.tlpMain.Size = new System.Drawing.Size(600, 500);
			this.tlpMain.TabIndex = 0;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(382, 73);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(200, 32);
			this.panel1.TabIndex = 7;
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.button1.BackgroundImage = global::PC_Setting.Properties.Resources.Refresh32;
			this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button1.Dock = System.Windows.Forms.DockStyle.Left;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(32, 32);
			this.button1.TabIndex = 6;
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.OnRefreshClicked);
			// 
			// pnlHistory
			// 
			this.pnlHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.pnlHistory.Controls.Add(this.numHistory);
			this.pnlHistory.Controls.Add(this.lblHistoryStatus);
			this.pnlHistory.Controls.Add(this.lblTitleHistory);
			this.pnlHistory.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlHistory.Location = new System.Drawing.Point(18, 411);
			this.pnlHistory.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlHistory.Name = "pnlHistory";
			this.pnlHistory.Size = new System.Drawing.Size(564, 69);
			this.pnlHistory.TabIndex = 4;
			// 
			// numHistory
			// 
			this.numHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.numHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.numHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numHistory.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
			this.numHistory.ForeColor = System.Drawing.Color.White;
			this.numHistory.Location = new System.Drawing.Point(340, 21);
			this.numHistory.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
			this.numHistory.Name = "numHistory";
			this.numHistory.Size = new System.Drawing.Size(100, 23);
			this.numHistory.TabIndex = 3;
			this.numHistory.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			// 
			// lblHistoryStatus
			// 
			this.lblHistoryStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblHistoryStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblHistoryStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(75)))), ((int)(((byte)(86)))));
			this.lblHistoryStatus.Location = new System.Drawing.Point(470, 0);
			this.lblHistoryStatus.Name = "lblHistoryStatus";
			this.lblHistoryStatus.Size = new System.Drawing.Size(80, 66);
			this.lblHistoryStatus.TabIndex = 2;
			this.lblHistoryStatus.Text = "FAIL";
			this.lblHistoryStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTitleHistory
			// 
			this.lblTitleHistory.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblTitleHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleHistory.Location = new System.Drawing.Point(20, 0);
			this.lblTitleHistory.Name = "lblTitleHistory";
			this.lblTitleHistory.Size = new System.Drawing.Size(250, 66);
			this.lblTitleHistory.TabIndex = 0;
			this.lblTitleHistory.Text = "최근 암호 기억 (개수)";
			this.lblTitleHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// pnlMinAge
			// 
			this.pnlMinAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.pnlMinAge.Controls.Add(this.numMinAge);
			this.pnlMinAge.Controls.Add(this.lblMinAgeStatus);
			this.pnlMinAge.Controls.Add(this.lblTitleMinAge);
			this.pnlMinAge.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlMinAge.Location = new System.Drawing.Point(18, 336);
			this.pnlMinAge.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlMinAge.Name = "pnlMinAge";
			this.pnlMinAge.Size = new System.Drawing.Size(564, 67);
			this.pnlMinAge.TabIndex = 2;
			// 
			// numMinAge
			// 
			this.numMinAge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.numMinAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.numMinAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numMinAge.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
			this.numMinAge.ForeColor = System.Drawing.Color.White;
			this.numMinAge.Location = new System.Drawing.Point(340, 26);
			this.numMinAge.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
			this.numMinAge.Name = "numMinAge";
			this.numMinAge.Size = new System.Drawing.Size(100, 23);
			this.numMinAge.TabIndex = 4;
			this.numMinAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			// 
			// lblMinAgeStatus
			// 
			this.lblMinAgeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblMinAgeStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblMinAgeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(75)))), ((int)(((byte)(86)))));
			this.lblMinAgeStatus.Location = new System.Drawing.Point(470, 0);
			this.lblMinAgeStatus.Name = "lblMinAgeStatus";
			this.lblMinAgeStatus.Size = new System.Drawing.Size(80, 77);
			this.lblMinAgeStatus.TabIndex = 2;
			this.lblMinAgeStatus.Text = "FAIL";
			this.lblMinAgeStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTitleMinAge
			// 
			this.lblTitleMinAge.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblTitleMinAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleMinAge.Location = new System.Drawing.Point(20, 0);
			this.lblTitleMinAge.Name = "lblTitleMinAge";
			this.lblTitleMinAge.Size = new System.Drawing.Size(250, 77);
			this.lblTitleMinAge.TabIndex = 0;
			this.lblTitleMinAge.Text = "최소 암호 사용 기간 (일)";
			this.lblTitleMinAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// pnlMaxAge
			// 
			this.pnlMaxAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.pnlMaxAge.Controls.Add(this.numMaxAge);
			this.pnlMaxAge.Controls.Add(this.lblMaxAgeStatus);
			this.pnlMaxAge.Controls.Add(this.lblTitleMaxAge);
			this.pnlMaxAge.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlMaxAge.Location = new System.Drawing.Point(18, 261);
			this.pnlMaxAge.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlMaxAge.Name = "pnlMaxAge";
			this.pnlMaxAge.Size = new System.Drawing.Size(564, 67);
			this.pnlMaxAge.TabIndex = 1;
			// 
			// numMaxAge
			// 
			this.numMaxAge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.numMaxAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.numMaxAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numMaxAge.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
			this.numMaxAge.ForeColor = System.Drawing.Color.White;
			this.numMaxAge.Location = new System.Drawing.Point(340, 26);
			this.numMaxAge.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
			this.numMaxAge.Name = "numMaxAge";
			this.numMaxAge.Size = new System.Drawing.Size(100, 23);
			this.numMaxAge.TabIndex = 4;
			this.numMaxAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			// 
			// lblMaxAgeStatus
			// 
			this.lblMaxAgeStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblMaxAgeStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblMaxAgeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(75)))), ((int)(((byte)(86)))));
			this.lblMaxAgeStatus.Location = new System.Drawing.Point(470, 0);
			this.lblMaxAgeStatus.Name = "lblMaxAgeStatus";
			this.lblMaxAgeStatus.Size = new System.Drawing.Size(80, 77);
			this.lblMaxAgeStatus.TabIndex = 2;
			this.lblMaxAgeStatus.Text = "FAIL";
			this.lblMaxAgeStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTitleMaxAge
			// 
			this.lblTitleMaxAge.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblTitleMaxAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleMaxAge.Location = new System.Drawing.Point(20, 0);
			this.lblTitleMaxAge.Name = "lblTitleMaxAge";
			this.lblTitleMaxAge.Size = new System.Drawing.Size(250, 77);
			this.lblTitleMaxAge.TabIndex = 0;
			this.lblTitleMaxAge.Text = "최대 암호 사용 기간 (일)";
			this.lblTitleMaxAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// pnlComplexity
			// 
			this.pnlComplexity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.pnlComplexity.Controls.Add(this.chkComplexity);
			this.pnlComplexity.Controls.Add(this.lblComplexityStatus);
			this.pnlComplexity.Controls.Add(this.lblTitleComplexity);
			this.pnlComplexity.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlComplexity.Location = new System.Drawing.Point(18, 186);
			this.pnlComplexity.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlComplexity.Name = "pnlComplexity";
			this.pnlComplexity.Size = new System.Drawing.Size(564, 67);
			this.pnlComplexity.TabIndex = 3;
			// 
			// chkComplexity
			// 
			this.chkComplexity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.chkComplexity.AutoSize = true;
			this.chkComplexity.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.chkComplexity.ForeColor = System.Drawing.Color.White;
			this.chkComplexity.Location = new System.Drawing.Point(343, 26);
			this.chkComplexity.Name = "chkComplexity";
			this.chkComplexity.Size = new System.Drawing.Size(97, 23);
			this.chkComplexity.TabIndex = 4;
			this.chkComplexity.Text = "복잡성 ON";
			this.chkComplexity.UseVisualStyleBackColor = true;
			// 
			// lblComplexityStatus
			// 
			this.lblComplexityStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblComplexityStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblComplexityStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(75)))), ((int)(((byte)(86)))));
			this.lblComplexityStatus.Location = new System.Drawing.Point(470, 0);
			this.lblComplexityStatus.Name = "lblComplexityStatus";
			this.lblComplexityStatus.Size = new System.Drawing.Size(80, 77);
			this.lblComplexityStatus.TabIndex = 2;
			this.lblComplexityStatus.Text = "FAIL";
			this.lblComplexityStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTitleComplexity
			// 
			this.lblTitleComplexity.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblTitleComplexity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleComplexity.Location = new System.Drawing.Point(20, 0);
			this.lblTitleComplexity.Name = "lblTitleComplexity";
			this.lblTitleComplexity.Size = new System.Drawing.Size(250, 77);
			this.lblTitleComplexity.TabIndex = 0;
			this.lblTitleComplexity.Text = "암호 복잡성 요건 만족 여부";
			this.lblTitleComplexity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// pnlMinLen
			// 
			this.pnlMinLen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.pnlMinLen.Controls.Add(this.numMinLen);
			this.pnlMinLen.Controls.Add(this.lblMinLenStatus);
			this.pnlMinLen.Controls.Add(this.lblTitleMinLen);
			this.pnlMinLen.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlMinLen.Location = new System.Drawing.Point(18, 111);
			this.pnlMinLen.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlMinLen.Name = "pnlMinLen";
			this.pnlMinLen.Size = new System.Drawing.Size(564, 67);
			this.pnlMinLen.TabIndex = 0;
			// 
			// numMinLen
			// 
			this.numMinLen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.numMinLen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(17)))), ((int)(((byte)(23)))));
			this.numMinLen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.numMinLen.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
			this.numMinLen.ForeColor = System.Drawing.Color.White;
			this.numMinLen.Location = new System.Drawing.Point(340, 26);
			this.numMinLen.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
			this.numMinLen.Name = "numMinLen";
			this.numMinLen.Size = new System.Drawing.Size(100, 23);
			this.numMinLen.TabIndex = 3;
			this.numMinLen.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			// 
			// lblMinLenStatus
			// 
			this.lblMinLenStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblMinLenStatus.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblMinLenStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(75)))), ((int)(((byte)(86)))));
			this.lblMinLenStatus.Location = new System.Drawing.Point(470, 0);
			this.lblMinLenStatus.Name = "lblMinLenStatus";
			this.lblMinLenStatus.Size = new System.Drawing.Size(80, 77);
			this.lblMinLenStatus.TabIndex = 2;
			this.lblMinLenStatus.Text = "FAIL";
			this.lblMinLenStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblTitleMinLen
			// 
			this.lblTitleMinLen.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.lblTitleMinLen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleMinLen.Location = new System.Drawing.Point(20, 0);
			this.lblTitleMinLen.Name = "lblTitleMinLen";
			this.lblTitleMinLen.Size = new System.Drawing.Size(250, 77);
			this.lblTitleMinLen.TabIndex = 0;
			this.lblTitleMinLen.Text = "최소 암호 길이 (자리)";
			this.lblTitleMinLen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// label1
			// 
			this.label1.Dock = System.Windows.Forms.DockStyle.Left;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label1.Location = new System.Drawing.Point(32, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 32);
			this.label1.TabIndex = 7;
			this.label1.Text = "Refresh";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
			this.button2.BackgroundImage = global::PC_Setting.Properties.Resources.Apply32;
			this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button2.Dock = System.Windows.Forms.DockStyle.Left;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button2.Location = new System.Drawing.Point(101, 0);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(32, 32);
			this.button2.TabIndex = 8;
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.OnApplyClicked);
			// 
			// label2
			// 
			this.label2.Dock = System.Windows.Forms.DockStyle.Left;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label2.Location = new System.Drawing.Point(133, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(69, 32);
			this.label2.TabIndex = 9;
			this.label2.Text = "Apply";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.Click += new System.EventHandler(this.OnApplyClicked);
			// 
			// PasswordPolicyControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
			this.Controls.Add(this.tlpMain);
			this.Name = "PasswordPolicyControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.tlpMain.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.pnlHistory.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numHistory)).EndInit();
			this.pnlMinAge.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numMinAge)).EndInit();
			this.pnlMaxAge.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numMaxAge)).EndInit();
			this.pnlComplexity.ResumeLayout(false);
			this.pnlComplexity.PerformLayout();
			this.pnlMinLen.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numMinLen)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel pnlMinLen;
		private System.Windows.Forms.Panel pnlHistory;
		private System.Windows.Forms.Panel pnlComplexity;
		private System.Windows.Forms.Panel pnlMinAge;
		private System.Windows.Forms.Panel pnlMaxAge;
		private System.Windows.Forms.Label lblTitleMinLen;
		private System.Windows.Forms.Label lblMinLenStatus;
		private System.Windows.Forms.NumericUpDown numMinLen;
		private System.Windows.Forms.Label lblHistoryStatus;
		private System.Windows.Forms.Label lblTitleHistory;
		private System.Windows.Forms.Label lblComplexityStatus;
		private System.Windows.Forms.Label lblTitleComplexity;
		private System.Windows.Forms.Label lblMinAgeStatus;
		private System.Windows.Forms.Label lblTitleMinAge;
		private System.Windows.Forms.Label lblMaxAgeStatus;
		private System.Windows.Forms.Label lblTitleMaxAge;
		private System.Windows.Forms.NumericUpDown numHistory;
		private System.Windows.Forms.CheckBox chkComplexity;
		private System.Windows.Forms.NumericUpDown numMinAge;
		private System.Windows.Forms.NumericUpDown numMaxAge;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Label label1;
	}
}
