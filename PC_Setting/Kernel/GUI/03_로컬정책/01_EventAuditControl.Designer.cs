
namespace PC_Setting
{
	partial class EventAuditControl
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
			this.pnlObjectAccess = new System.Windows.Forms.Panel();
			this.lblTitleObjectAccess = new System.Windows.Forms.Label();
			this.m_cbAccessEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccessSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbAccessFailure = new System.Windows.Forms.CheckBox();
			this.pnlAccountManage = new System.Windows.Forms.Panel();
			this.lblTitleAccountManage = new System.Windows.Forms.Label();
			this.m_cbMgrEnable = new System.Windows.Forms.CheckBox();
			this.m_cbMgrSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbMgrFailure = new System.Windows.Forms.CheckBox();
			this.pnlAccountLogon = new System.Windows.Forms.Panel();
			this.lblTitleAccountLogon = new System.Windows.Forms.Label();
			this.m_cbAccountLogonEnable = new System.Windows.Forms.CheckBox();
			this.m_cbAccountLogonSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbAccountLogonFailure = new System.Windows.Forms.CheckBox();
			this.pnlPrivilegeUse = new System.Windows.Forms.Panel();
			this.lblTitlePrivilegeUse = new System.Windows.Forms.Label();
			this.m_cbPrivilegeUseEnable = new System.Windows.Forms.CheckBox();
			this.m_cbPrivilegeUseSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbPrivilegeUseFailure = new System.Windows.Forms.CheckBox();
			this.pnlDSAccess = new System.Windows.Forms.Panel();
			this.lblTitleDSAccess = new System.Windows.Forms.Label();
			this.m_cbDSAccessEnable = new System.Windows.Forms.CheckBox();
			this.m_cbDSAccessSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbDSAccessFailure = new System.Windows.Forms.CheckBox();
			this.pnlLogonEvents = new System.Windows.Forms.Panel();
			this.lblTitleLogonEvents = new System.Windows.Forms.Label();
			this.m_cbLogonEnable = new System.Windows.Forms.CheckBox();
			this.m_cbLogonSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbLogonFailure = new System.Windows.Forms.CheckBox();
			this.pnlSystemEvents = new System.Windows.Forms.Panel();
			this.lblTitleSystemEvents = new System.Windows.Forms.Label();
			this.m_cbSystemEventEnable = new System.Windows.Forms.CheckBox();
			this.m_cbSystemEventSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbSystemEventFailure = new System.Windows.Forms.CheckBox();
			this.pnlPolicyChange = new System.Windows.Forms.Panel();
			this.lblTitlePolicyChange = new System.Windows.Forms.Label();
			this.m_cbPolicyChangeEnable = new System.Windows.Forms.CheckBox();
			this.m_cbPolicyChangeSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbPolicyChangeFailure = new System.Windows.Forms.CheckBox();
			this.pnlProcessTracking = new System.Windows.Forms.Panel();
			this.lblTitleProcessTracking = new System.Windows.Forms.Label();
			this.m_cbProcessTrackingEnable = new System.Windows.Forms.CheckBox();
			this.m_cbProcessTrackingSuccess = new System.Windows.Forms.CheckBox();
			this.m_cbProcessTrackingFailure = new System.Windows.Forms.CheckBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.m_pnlRefresh = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.m_pnlApply = new System.Windows.Forms.Panel();
			this.label4 = new System.Windows.Forms.Label();
			this.button3 = new System.Windows.Forms.Button();
			this.tlpMain.SuspendLayout();
			this.pnlObjectAccess.SuspendLayout();
			this.pnlAccountManage.SuspendLayout();
			this.pnlAccountLogon.SuspendLayout();
			this.pnlPrivilegeUse.SuspendLayout();
			this.pnlDSAccess.SuspendLayout();
			this.pnlLogonEvents.SuspendLayout();
			this.pnlSystemEvents.SuspendLayout();
			this.pnlPolicyChange.SuspendLayout();
			this.pnlProcessTracking.SuspendLayout();
			this.panel1.SuspendLayout();
			this.m_pnlRefresh.SuspendLayout();
			this.m_pnlApply.SuspendLayout();
			this.SuspendLayout();
			// 
			// tlpMain
			// 
			this.tlpMain.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.tlpMain.ColumnCount = 1;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Controls.Add(this.pnlObjectAccess, 0, 1);
			this.tlpMain.Controls.Add(this.pnlAccountManage, 0, 2);
			this.tlpMain.Controls.Add(this.pnlAccountLogon, 0, 3);
			this.tlpMain.Controls.Add(this.pnlPrivilegeUse, 0, 4);
			this.tlpMain.Controls.Add(this.pnlDSAccess, 0, 5);
			this.tlpMain.Controls.Add(this.pnlLogonEvents, 0, 6);
			this.tlpMain.Controls.Add(this.pnlSystemEvents, 0, 7);
			this.tlpMain.Controls.Add(this.pnlPolicyChange, 0, 8);
			this.tlpMain.Controls.Add(this.pnlProcessTracking, 0, 9);
			this.tlpMain.Controls.Add(this.panel1, 0, 0);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 70, 15, 15);
			this.tlpMain.RowCount = 11;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
			this.tlpMain.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.TabIndex = 0;
			// 
			// pnlObjectAccess
			// 
			this.pnlObjectAccess.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlObjectAccess.Controls.Add(this.lblTitleObjectAccess);
			this.pnlObjectAccess.Controls.Add(this.m_cbAccessEnable);
			this.pnlObjectAccess.Controls.Add(this.m_cbAccessSuccess);
			this.pnlObjectAccess.Controls.Add(this.m_cbAccessFailure);
			this.pnlObjectAccess.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlObjectAccess.Location = new System.Drawing.Point(18, 111);
			this.pnlObjectAccess.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlObjectAccess.Name = "pnlObjectAccess";
			this.pnlObjectAccess.Size = new System.Drawing.Size(664, 42);
			this.pnlObjectAccess.TabIndex = 0;
			// 
			// lblTitleObjectAccess
			// 
			this.lblTitleObjectAccess.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleObjectAccess.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleObjectAccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleObjectAccess.Location = new System.Drawing.Point(75, 0);
			this.lblTitleObjectAccess.Name = "lblTitleObjectAccess";
			this.lblTitleObjectAccess.Size = new System.Drawing.Size(200, 42);
			this.lblTitleObjectAccess.TabIndex = 0;
			this.lblTitleObjectAccess.Text = "개체 액세스 감사";
			this.lblTitleObjectAccess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbAccessEnable
			// 
			this.m_cbAccessEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbAccessEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccessEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccessEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbAccessEnable.Name = "m_cbAccessEnable";
			this.m_cbAccessEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbAccessEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbAccessEnable.TabIndex = 1;
			this.m_cbAccessEnable.Text = "사용";
			this.m_cbAccessEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbAccessEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccessSuccess
			// 
			this.m_cbAccessSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbAccessSuccess.AutoSize = true;
			this.m_cbAccessSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccessSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccessSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbAccessSuccess.Name = "m_cbAccessSuccess";
			this.m_cbAccessSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbAccessSuccess.TabIndex = 2;
			this.m_cbAccessSuccess.Text = "성공";
			this.m_cbAccessSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbAccessFailure
			// 
			this.m_cbAccessFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbAccessFailure.AutoSize = true;
			this.m_cbAccessFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccessFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccessFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbAccessFailure.Name = "m_cbAccessFailure";
			this.m_cbAccessFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbAccessFailure.TabIndex = 3;
			this.m_cbAccessFailure.Text = "실패";
			this.m_cbAccessFailure.UseVisualStyleBackColor = true;
			// 
			// pnlAccountManage
			// 
			this.pnlAccountManage.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlAccountManage.Controls.Add(this.lblTitleAccountManage);
			this.pnlAccountManage.Controls.Add(this.m_cbMgrEnable);
			this.pnlAccountManage.Controls.Add(this.m_cbMgrSuccess);
			this.pnlAccountManage.Controls.Add(this.m_cbMgrFailure);
			this.pnlAccountManage.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlAccountManage.Location = new System.Drawing.Point(18, 161);
			this.pnlAccountManage.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlAccountManage.Name = "pnlAccountManage";
			this.pnlAccountManage.Size = new System.Drawing.Size(664, 42);
			this.pnlAccountManage.TabIndex = 1;
			// 
			// lblTitleAccountManage
			// 
			this.lblTitleAccountManage.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleAccountManage.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleAccountManage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleAccountManage.Location = new System.Drawing.Point(75, 0);
			this.lblTitleAccountManage.Name = "lblTitleAccountManage";
			this.lblTitleAccountManage.Size = new System.Drawing.Size(200, 42);
			this.lblTitleAccountManage.TabIndex = 0;
			this.lblTitleAccountManage.Text = "계정 관리 감사";
			this.lblTitleAccountManage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbMgrEnable
			// 
			this.m_cbMgrEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbMgrEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbMgrEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbMgrEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbMgrEnable.Name = "m_cbMgrEnable";
			this.m_cbMgrEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbMgrEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbMgrEnable.TabIndex = 1;
			this.m_cbMgrEnable.Text = "사용";
			this.m_cbMgrEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbMgrEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbMgrSuccess
			// 
			this.m_cbMgrSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbMgrSuccess.AutoSize = true;
			this.m_cbMgrSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbMgrSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbMgrSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbMgrSuccess.Name = "m_cbMgrSuccess";
			this.m_cbMgrSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbMgrSuccess.TabIndex = 2;
			this.m_cbMgrSuccess.Text = "성공";
			this.m_cbMgrSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbMgrFailure
			// 
			this.m_cbMgrFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbMgrFailure.AutoSize = true;
			this.m_cbMgrFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbMgrFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbMgrFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbMgrFailure.Name = "m_cbMgrFailure";
			this.m_cbMgrFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbMgrFailure.TabIndex = 3;
			this.m_cbMgrFailure.Text = "실패";
			this.m_cbMgrFailure.UseVisualStyleBackColor = true;
			// 
			// pnlAccountLogon
			// 
			this.pnlAccountLogon.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlAccountLogon.Controls.Add(this.lblTitleAccountLogon);
			this.pnlAccountLogon.Controls.Add(this.m_cbAccountLogonEnable);
			this.pnlAccountLogon.Controls.Add(this.m_cbAccountLogonSuccess);
			this.pnlAccountLogon.Controls.Add(this.m_cbAccountLogonFailure);
			this.pnlAccountLogon.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlAccountLogon.Location = new System.Drawing.Point(18, 211);
			this.pnlAccountLogon.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlAccountLogon.Name = "pnlAccountLogon";
			this.pnlAccountLogon.Size = new System.Drawing.Size(664, 42);
			this.pnlAccountLogon.TabIndex = 2;
			// 
			// lblTitleAccountLogon
			// 
			this.lblTitleAccountLogon.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleAccountLogon.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleAccountLogon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleAccountLogon.Location = new System.Drawing.Point(75, 0);
			this.lblTitleAccountLogon.Name = "lblTitleAccountLogon";
			this.lblTitleAccountLogon.Size = new System.Drawing.Size(200, 42);
			this.lblTitleAccountLogon.TabIndex = 0;
			this.lblTitleAccountLogon.Text = "계정 로그온 이벤트 감사";
			this.lblTitleAccountLogon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbAccountLogonEnable
			// 
			this.m_cbAccountLogonEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbAccountLogonEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccountLogonEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccountLogonEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbAccountLogonEnable.Name = "m_cbAccountLogonEnable";
			this.m_cbAccountLogonEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbAccountLogonEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbAccountLogonEnable.TabIndex = 1;
			this.m_cbAccountLogonEnable.Text = "사용";
			this.m_cbAccountLogonEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbAccountLogonEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbAccountLogonSuccess
			// 
			this.m_cbAccountLogonSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbAccountLogonSuccess.AutoSize = true;
			this.m_cbAccountLogonSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccountLogonSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccountLogonSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbAccountLogonSuccess.Name = "m_cbAccountLogonSuccess";
			this.m_cbAccountLogonSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbAccountLogonSuccess.TabIndex = 2;
			this.m_cbAccountLogonSuccess.Text = "성공";
			this.m_cbAccountLogonSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbAccountLogonFailure
			// 
			this.m_cbAccountLogonFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbAccountLogonFailure.AutoSize = true;
			this.m_cbAccountLogonFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbAccountLogonFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbAccountLogonFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbAccountLogonFailure.Name = "m_cbAccountLogonFailure";
			this.m_cbAccountLogonFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbAccountLogonFailure.TabIndex = 3;
			this.m_cbAccountLogonFailure.Text = "실패";
			this.m_cbAccountLogonFailure.UseVisualStyleBackColor = true;
			// 
			// pnlPrivilegeUse
			// 
			this.pnlPrivilegeUse.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlPrivilegeUse.Controls.Add(this.lblTitlePrivilegeUse);
			this.pnlPrivilegeUse.Controls.Add(this.m_cbPrivilegeUseEnable);
			this.pnlPrivilegeUse.Controls.Add(this.m_cbPrivilegeUseSuccess);
			this.pnlPrivilegeUse.Controls.Add(this.m_cbPrivilegeUseFailure);
			this.pnlPrivilegeUse.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlPrivilegeUse.Location = new System.Drawing.Point(18, 261);
			this.pnlPrivilegeUse.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlPrivilegeUse.Name = "pnlPrivilegeUse";
			this.pnlPrivilegeUse.Size = new System.Drawing.Size(664, 42);
			this.pnlPrivilegeUse.TabIndex = 3;
			// 
			// lblTitlePrivilegeUse
			// 
			this.lblTitlePrivilegeUse.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitlePrivilegeUse.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitlePrivilegeUse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitlePrivilegeUse.Location = new System.Drawing.Point(75, 0);
			this.lblTitlePrivilegeUse.Name = "lblTitlePrivilegeUse";
			this.lblTitlePrivilegeUse.Size = new System.Drawing.Size(200, 42);
			this.lblTitlePrivilegeUse.TabIndex = 0;
			this.lblTitlePrivilegeUse.Text = "권한 사용 감사";
			this.lblTitlePrivilegeUse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbPrivilegeUseEnable
			// 
			this.m_cbPrivilegeUseEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbPrivilegeUseEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPrivilegeUseEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPrivilegeUseEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbPrivilegeUseEnable.Name = "m_cbPrivilegeUseEnable";
			this.m_cbPrivilegeUseEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbPrivilegeUseEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbPrivilegeUseEnable.TabIndex = 1;
			this.m_cbPrivilegeUseEnable.Text = "사용";
			this.m_cbPrivilegeUseEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbPrivilegeUseEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbPrivilegeUseSuccess
			// 
			this.m_cbPrivilegeUseSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbPrivilegeUseSuccess.AutoSize = true;
			this.m_cbPrivilegeUseSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPrivilegeUseSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPrivilegeUseSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbPrivilegeUseSuccess.Name = "m_cbPrivilegeUseSuccess";
			this.m_cbPrivilegeUseSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbPrivilegeUseSuccess.TabIndex = 2;
			this.m_cbPrivilegeUseSuccess.Text = "성공";
			this.m_cbPrivilegeUseSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbPrivilegeUseFailure
			// 
			this.m_cbPrivilegeUseFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbPrivilegeUseFailure.AutoSize = true;
			this.m_cbPrivilegeUseFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPrivilegeUseFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPrivilegeUseFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbPrivilegeUseFailure.Name = "m_cbPrivilegeUseFailure";
			this.m_cbPrivilegeUseFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbPrivilegeUseFailure.TabIndex = 3;
			this.m_cbPrivilegeUseFailure.Text = "실패";
			this.m_cbPrivilegeUseFailure.UseVisualStyleBackColor = true;
			// 
			// pnlDSAccess
			// 
			this.pnlDSAccess.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlDSAccess.Controls.Add(this.lblTitleDSAccess);
			this.pnlDSAccess.Controls.Add(this.m_cbDSAccessEnable);
			this.pnlDSAccess.Controls.Add(this.m_cbDSAccessSuccess);
			this.pnlDSAccess.Controls.Add(this.m_cbDSAccessFailure);
			this.pnlDSAccess.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlDSAccess.Location = new System.Drawing.Point(18, 311);
			this.pnlDSAccess.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlDSAccess.Name = "pnlDSAccess";
			this.pnlDSAccess.Size = new System.Drawing.Size(664, 42);
			this.pnlDSAccess.TabIndex = 4;
			// 
			// lblTitleDSAccess
			// 
			this.lblTitleDSAccess.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleDSAccess.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleDSAccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleDSAccess.Location = new System.Drawing.Point(75, 0);
			this.lblTitleDSAccess.Name = "lblTitleDSAccess";
			this.lblTitleDSAccess.Size = new System.Drawing.Size(200, 42);
			this.lblTitleDSAccess.TabIndex = 0;
			this.lblTitleDSAccess.Text = "디렉터리 서비스 액세스 감사";
			this.lblTitleDSAccess.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbDSAccessEnable
			// 
			this.m_cbDSAccessEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbDSAccessEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbDSAccessEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbDSAccessEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbDSAccessEnable.Name = "m_cbDSAccessEnable";
			this.m_cbDSAccessEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbDSAccessEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbDSAccessEnable.TabIndex = 1;
			this.m_cbDSAccessEnable.Text = "사용";
			this.m_cbDSAccessEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbDSAccessEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbDSAccessSuccess
			// 
			this.m_cbDSAccessSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbDSAccessSuccess.AutoSize = true;
			this.m_cbDSAccessSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbDSAccessSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbDSAccessSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbDSAccessSuccess.Name = "m_cbDSAccessSuccess";
			this.m_cbDSAccessSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbDSAccessSuccess.TabIndex = 2;
			this.m_cbDSAccessSuccess.Text = "성공";
			this.m_cbDSAccessSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbDSAccessFailure
			// 
			this.m_cbDSAccessFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbDSAccessFailure.AutoSize = true;
			this.m_cbDSAccessFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbDSAccessFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbDSAccessFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbDSAccessFailure.Name = "m_cbDSAccessFailure";
			this.m_cbDSAccessFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbDSAccessFailure.TabIndex = 3;
			this.m_cbDSAccessFailure.Text = "실패";
			this.m_cbDSAccessFailure.UseVisualStyleBackColor = true;
			// 
			// pnlLogonEvents
			// 
			this.pnlLogonEvents.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlLogonEvents.Controls.Add(this.lblTitleLogonEvents);
			this.pnlLogonEvents.Controls.Add(this.m_cbLogonEnable);
			this.pnlLogonEvents.Controls.Add(this.m_cbLogonSuccess);
			this.pnlLogonEvents.Controls.Add(this.m_cbLogonFailure);
			this.pnlLogonEvents.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlLogonEvents.Location = new System.Drawing.Point(18, 361);
			this.pnlLogonEvents.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlLogonEvents.Name = "pnlLogonEvents";
			this.pnlLogonEvents.Size = new System.Drawing.Size(664, 42);
			this.pnlLogonEvents.TabIndex = 5;
			// 
			// lblTitleLogonEvents
			// 
			this.lblTitleLogonEvents.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleLogonEvents.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleLogonEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleLogonEvents.Location = new System.Drawing.Point(75, 0);
			this.lblTitleLogonEvents.Name = "lblTitleLogonEvents";
			this.lblTitleLogonEvents.Size = new System.Drawing.Size(200, 42);
			this.lblTitleLogonEvents.TabIndex = 0;
			this.lblTitleLogonEvents.Text = "로그온 이벤트 감사";
			this.lblTitleLogonEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbLogonEnable
			// 
			this.m_cbLogonEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbLogonEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbLogonEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbLogonEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbLogonEnable.Name = "m_cbLogonEnable";
			this.m_cbLogonEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbLogonEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbLogonEnable.TabIndex = 1;
			this.m_cbLogonEnable.Text = "사용";
			this.m_cbLogonEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbLogonEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbLogonSuccess
			// 
			this.m_cbLogonSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbLogonSuccess.AutoSize = true;
			this.m_cbLogonSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbLogonSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbLogonSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbLogonSuccess.Name = "m_cbLogonSuccess";
			this.m_cbLogonSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbLogonSuccess.TabIndex = 2;
			this.m_cbLogonSuccess.Text = "성공";
			this.m_cbLogonSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbLogonFailure
			// 
			this.m_cbLogonFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbLogonFailure.AutoSize = true;
			this.m_cbLogonFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbLogonFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbLogonFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbLogonFailure.Name = "m_cbLogonFailure";
			this.m_cbLogonFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbLogonFailure.TabIndex = 3;
			this.m_cbLogonFailure.Text = "실패";
			this.m_cbLogonFailure.UseVisualStyleBackColor = true;
			// 
			// pnlSystemEvents
			// 
			this.pnlSystemEvents.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlSystemEvents.Controls.Add(this.lblTitleSystemEvents);
			this.pnlSystemEvents.Controls.Add(this.m_cbSystemEventEnable);
			this.pnlSystemEvents.Controls.Add(this.m_cbSystemEventSuccess);
			this.pnlSystemEvents.Controls.Add(this.m_cbSystemEventFailure);
			this.pnlSystemEvents.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlSystemEvents.Location = new System.Drawing.Point(18, 411);
			this.pnlSystemEvents.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlSystemEvents.Name = "pnlSystemEvents";
			this.pnlSystemEvents.Size = new System.Drawing.Size(664, 42);
			this.pnlSystemEvents.TabIndex = 6;
			// 
			// lblTitleSystemEvents
			// 
			this.lblTitleSystemEvents.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleSystemEvents.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleSystemEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleSystemEvents.Location = new System.Drawing.Point(75, 0);
			this.lblTitleSystemEvents.Name = "lblTitleSystemEvents";
			this.lblTitleSystemEvents.Size = new System.Drawing.Size(200, 42);
			this.lblTitleSystemEvents.TabIndex = 0;
			this.lblTitleSystemEvents.Text = "시스템 이벤트 감사";
			this.lblTitleSystemEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbSystemEventEnable
			// 
			this.m_cbSystemEventEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbSystemEventEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbSystemEventEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbSystemEventEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbSystemEventEnable.Name = "m_cbSystemEventEnable";
			this.m_cbSystemEventEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbSystemEventEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbSystemEventEnable.TabIndex = 1;
			this.m_cbSystemEventEnable.Text = "사용";
			this.m_cbSystemEventEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbSystemEventEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbSystemEventSuccess
			// 
			this.m_cbSystemEventSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbSystemEventSuccess.AutoSize = true;
			this.m_cbSystemEventSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbSystemEventSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbSystemEventSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbSystemEventSuccess.Name = "m_cbSystemEventSuccess";
			this.m_cbSystemEventSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbSystemEventSuccess.TabIndex = 2;
			this.m_cbSystemEventSuccess.Text = "성공";
			this.m_cbSystemEventSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbSystemEventFailure
			// 
			this.m_cbSystemEventFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbSystemEventFailure.AutoSize = true;
			this.m_cbSystemEventFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbSystemEventFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbSystemEventFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbSystemEventFailure.Name = "m_cbSystemEventFailure";
			this.m_cbSystemEventFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbSystemEventFailure.TabIndex = 3;
			this.m_cbSystemEventFailure.Text = "실패";
			this.m_cbSystemEventFailure.UseVisualStyleBackColor = true;
			// 
			// pnlPolicyChange
			// 
			this.pnlPolicyChange.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlPolicyChange.Controls.Add(this.lblTitlePolicyChange);
			this.pnlPolicyChange.Controls.Add(this.m_cbPolicyChangeEnable);
			this.pnlPolicyChange.Controls.Add(this.m_cbPolicyChangeSuccess);
			this.pnlPolicyChange.Controls.Add(this.m_cbPolicyChangeFailure);
			this.pnlPolicyChange.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlPolicyChange.Location = new System.Drawing.Point(18, 461);
			this.pnlPolicyChange.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlPolicyChange.Name = "pnlPolicyChange";
			this.pnlPolicyChange.Size = new System.Drawing.Size(664, 42);
			this.pnlPolicyChange.TabIndex = 7;
			// 
			// lblTitlePolicyChange
			// 
			this.lblTitlePolicyChange.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitlePolicyChange.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitlePolicyChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitlePolicyChange.Location = new System.Drawing.Point(75, 0);
			this.lblTitlePolicyChange.Name = "lblTitlePolicyChange";
			this.lblTitlePolicyChange.Size = new System.Drawing.Size(200, 42);
			this.lblTitlePolicyChange.TabIndex = 0;
			this.lblTitlePolicyChange.Text = "정책 변경 감사";
			this.lblTitlePolicyChange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbPolicyChangeEnable
			// 
			this.m_cbPolicyChangeEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbPolicyChangeEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPolicyChangeEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPolicyChangeEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbPolicyChangeEnable.Name = "m_cbPolicyChangeEnable";
			this.m_cbPolicyChangeEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbPolicyChangeEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbPolicyChangeEnable.TabIndex = 1;
			this.m_cbPolicyChangeEnable.Text = "사용";
			this.m_cbPolicyChangeEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbPolicyChangeEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbPolicyChangeSuccess
			// 
			this.m_cbPolicyChangeSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbPolicyChangeSuccess.AutoSize = true;
			this.m_cbPolicyChangeSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPolicyChangeSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPolicyChangeSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbPolicyChangeSuccess.Name = "m_cbPolicyChangeSuccess";
			this.m_cbPolicyChangeSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbPolicyChangeSuccess.TabIndex = 2;
			this.m_cbPolicyChangeSuccess.Text = "성공";
			this.m_cbPolicyChangeSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbPolicyChangeFailure
			// 
			this.m_cbPolicyChangeFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbPolicyChangeFailure.AutoSize = true;
			this.m_cbPolicyChangeFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbPolicyChangeFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbPolicyChangeFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbPolicyChangeFailure.Name = "m_cbPolicyChangeFailure";
			this.m_cbPolicyChangeFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbPolicyChangeFailure.TabIndex = 3;
			this.m_cbPolicyChangeFailure.Text = "실패";
			this.m_cbPolicyChangeFailure.UseVisualStyleBackColor = true;
			// 
			// pnlProcessTracking
			// 
			this.pnlProcessTracking.BackColor = PC_Setting.ColorRGB.Bg_Card;
			this.pnlProcessTracking.Controls.Add(this.lblTitleProcessTracking);
			this.pnlProcessTracking.Controls.Add(this.m_cbProcessTrackingEnable);
			this.pnlProcessTracking.Controls.Add(this.m_cbProcessTrackingSuccess);
			this.pnlProcessTracking.Controls.Add(this.m_cbProcessTrackingFailure);
			this.pnlProcessTracking.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlProcessTracking.Location = new System.Drawing.Point(18, 511);
			this.pnlProcessTracking.Margin = new System.Windows.Forms.Padding(3, 3, 3, 5);
			this.pnlProcessTracking.Name = "pnlProcessTracking";
			this.pnlProcessTracking.Size = new System.Drawing.Size(664, 42);
			this.pnlProcessTracking.TabIndex = 8;
			// 
			// lblTitleProcessTracking
			// 
			this.lblTitleProcessTracking.Dock = System.Windows.Forms.DockStyle.Left;
			this.lblTitleProcessTracking.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.lblTitleProcessTracking.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(148)))), ((int)(((byte)(158)))));
			this.lblTitleProcessTracking.Location = new System.Drawing.Point(75, 0);
			this.lblTitleProcessTracking.Name = "lblTitleProcessTracking";
			this.lblTitleProcessTracking.Size = new System.Drawing.Size(200, 42);
			this.lblTitleProcessTracking.TabIndex = 0;
			this.lblTitleProcessTracking.Text = "프로세스 추적 감사";
			this.lblTitleProcessTracking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// m_cbProcessTrackingEnable
			// 
			this.m_cbProcessTrackingEnable.Dock = System.Windows.Forms.DockStyle.Left;
			this.m_cbProcessTrackingEnable.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbProcessTrackingEnable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbProcessTrackingEnable.Location = new System.Drawing.Point(0, 0);
			this.m_cbProcessTrackingEnable.Name = "m_cbProcessTrackingEnable";
			this.m_cbProcessTrackingEnable.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
			this.m_cbProcessTrackingEnable.Size = new System.Drawing.Size(75, 42);
			this.m_cbProcessTrackingEnable.TabIndex = 1;
			this.m_cbProcessTrackingEnable.Text = "사용";
			this.m_cbProcessTrackingEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.m_cbProcessTrackingEnable.UseVisualStyleBackColor = true;
			// 
			// m_cbProcessTrackingSuccess
			// 
			this.m_cbProcessTrackingSuccess.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbProcessTrackingSuccess.AutoSize = true;
			this.m_cbProcessTrackingSuccess.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbProcessTrackingSuccess.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbProcessTrackingSuccess.Location = new System.Drawing.Point(418, 11);
			this.m_cbProcessTrackingSuccess.Name = "m_cbProcessTrackingSuccess";
			this.m_cbProcessTrackingSuccess.Size = new System.Drawing.Size(50, 19);
			this.m_cbProcessTrackingSuccess.TabIndex = 2;
			this.m_cbProcessTrackingSuccess.Text = "성공";
			this.m_cbProcessTrackingSuccess.UseVisualStyleBackColor = true;
			// 
			// m_cbProcessTrackingFailure
			// 
			this.m_cbProcessTrackingFailure.Anchor = System.Windows.Forms.AnchorStyles.Left;
			this.m_cbProcessTrackingFailure.AutoSize = true;
			this.m_cbProcessTrackingFailure.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_cbProcessTrackingFailure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.m_cbProcessTrackingFailure.Location = new System.Drawing.Point(498, 11);
			this.m_cbProcessTrackingFailure.Name = "m_cbProcessTrackingFailure";
			this.m_cbProcessTrackingFailure.Size = new System.Drawing.Size(50, 19);
			this.m_cbProcessTrackingFailure.TabIndex = 3;
			this.m_cbProcessTrackingFailure.Text = "실패";
			this.m_cbProcessTrackingFailure.UseVisualStyleBackColor = true;
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.m_pnlRefresh);
			this.panel1.Controls.Add(this.m_pnlApply);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
			this.panel1.Location = new System.Drawing.Point(321, 73);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(361, 32);
			this.panel1.TabIndex = 9;
			// 
			// m_pnlRefresh
			// 
			this.m_pnlRefresh.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.m_pnlRefresh.Controls.Add(this.label1);
			this.m_pnlRefresh.Controls.Add(this.button1);
			this.m_pnlRefresh.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pnlRefresh.Location = new System.Drawing.Point(108, 0);
			this.m_pnlRefresh.Name = "m_pnlRefresh";
			this.m_pnlRefresh.Size = new System.Drawing.Size(103, 32);
			this.m_pnlRefresh.TabIndex = 3;
			// 
			// label1
			// 
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Dock = System.Windows.Forms.DockStyle.Left;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label1.Location = new System.Drawing.Point(32, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(69, 32);
			this.label1.TabIndex = 8;
			this.label1.Text = "Refresh";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label1.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.Transparent;
			this.button1.BackgroundImage = global::PC_Setting.Properties.Resources.Refresh;
			this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button1.Dock = System.Windows.Forms.DockStyle.Left;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button1.Location = new System.Drawing.Point(0, 0);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(32, 32);
			this.button1.TabIndex = 7;
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.OnRefreshClick);
			// 
			// m_pnlApply
			// 
			this.m_pnlApply.BackColor = PC_Setting.ColorRGB.Bg_Panel;
			this.m_pnlApply.Controls.Add(this.label4);
			this.m_pnlApply.Controls.Add(this.button3);
			this.m_pnlApply.Dock = System.Windows.Forms.DockStyle.Right;
			this.m_pnlApply.Location = new System.Drawing.Point(211, 0);
			this.m_pnlApply.Name = "m_pnlApply";
			this.m_pnlApply.Size = new System.Drawing.Size(150, 32);
			this.m_pnlApply.TabIndex = 13;
			// 
			// label4
			// 
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Dock = System.Windows.Forms.DockStyle.Left;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
			this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.label4.Location = new System.Drawing.Point(32, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(69, 32);
			this.label4.TabIndex = 21;
			this.label4.Text = "Apply";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.Transparent;
			this.button3.BackgroundImage = global::PC_Setting.Properties.Resources.Apply;
			this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.button3.Dock = System.Windows.Forms.DockStyle.Left;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.button3.Location = new System.Drawing.Point(0, 0);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(32, 32);
			this.button3.TabIndex = 9;
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.OnApplyClick);
			// 
			// EventAuditControl
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = PC_Setting.ColorRGB.Bg_Base;
			this.Controls.Add(this.tlpMain);
			this.Name = "EventAuditControl";
			this.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.ResumeLayout(false);
			this.pnlObjectAccess.ResumeLayout(false);
			this.pnlObjectAccess.PerformLayout();
			this.pnlAccountManage.ResumeLayout(false);
			this.pnlAccountManage.PerformLayout();
			this.pnlAccountLogon.ResumeLayout(false);
			this.pnlAccountLogon.PerformLayout();
			this.pnlPrivilegeUse.ResumeLayout(false);
			this.pnlPrivilegeUse.PerformLayout();
			this.pnlDSAccess.ResumeLayout(false);
			this.pnlDSAccess.PerformLayout();
			this.pnlLogonEvents.ResumeLayout(false);
			this.pnlLogonEvents.PerformLayout();
			this.pnlSystemEvents.ResumeLayout(false);
			this.pnlSystemEvents.PerformLayout();
			this.pnlPolicyChange.ResumeLayout(false);
			this.pnlPolicyChange.PerformLayout();
			this.pnlProcessTracking.ResumeLayout(false);
			this.pnlProcessTracking.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.m_pnlRefresh.ResumeLayout(false);
			this.m_pnlApply.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel pnlObjectAccess;
		private System.Windows.Forms.Label lblTitleObjectAccess;
		private System.Windows.Forms.CheckBox m_cbAccessEnable;
		private System.Windows.Forms.CheckBox m_cbAccessSuccess;
		private System.Windows.Forms.CheckBox m_cbAccessFailure;
		private System.Windows.Forms.Panel pnlAccountManage;
		private System.Windows.Forms.Label lblTitleAccountManage;
		private System.Windows.Forms.CheckBox m_cbMgrEnable;
		private System.Windows.Forms.CheckBox m_cbMgrSuccess;
		private System.Windows.Forms.CheckBox m_cbMgrFailure;
		private System.Windows.Forms.Panel pnlAccountLogon;
		private System.Windows.Forms.Label lblTitleAccountLogon;
		private System.Windows.Forms.CheckBox m_cbAccountLogonEnable;
		private System.Windows.Forms.CheckBox m_cbAccountLogonSuccess;
		private System.Windows.Forms.CheckBox m_cbAccountLogonFailure;
		private System.Windows.Forms.Panel pnlPrivilegeUse;
		private System.Windows.Forms.Label lblTitlePrivilegeUse;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseEnable;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseSuccess;
		private System.Windows.Forms.CheckBox m_cbPrivilegeUseFailure;
		private System.Windows.Forms.Panel pnlDSAccess;
		private System.Windows.Forms.Label lblTitleDSAccess;
		private System.Windows.Forms.CheckBox m_cbDSAccessEnable;
		private System.Windows.Forms.CheckBox m_cbDSAccessSuccess;
		private System.Windows.Forms.CheckBox m_cbDSAccessFailure;
		private System.Windows.Forms.Panel pnlLogonEvents;
		private System.Windows.Forms.Label lblTitleLogonEvents;
		private System.Windows.Forms.CheckBox m_cbLogonEnable;
		private System.Windows.Forms.CheckBox m_cbLogonSuccess;
		private System.Windows.Forms.CheckBox m_cbLogonFailure;
		private System.Windows.Forms.Panel pnlSystemEvents;
		private System.Windows.Forms.Label lblTitleSystemEvents;
		private System.Windows.Forms.CheckBox m_cbSystemEventEnable;
		private System.Windows.Forms.CheckBox m_cbSystemEventSuccess;
		private System.Windows.Forms.CheckBox m_cbSystemEventFailure;
		private System.Windows.Forms.Panel pnlPolicyChange;
		private System.Windows.Forms.Label lblTitlePolicyChange;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeEnable;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeSuccess;
		private System.Windows.Forms.CheckBox m_cbPolicyChangeFailure;
		private System.Windows.Forms.Panel pnlProcessTracking;
		private System.Windows.Forms.Label lblTitleProcessTracking;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingEnable;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingSuccess;
		private System.Windows.Forms.CheckBox m_cbProcessTrackingFailure;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Panel m_pnlRefresh;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Panel m_pnlApply;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Label label4;
	}
}