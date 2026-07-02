namespace PC_Setting
{
	partial class LocalAccountControl
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.m_dgvAccounts = new System.Windows.Forms.DataGridView();
			this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
			this.pnlTop = new System.Windows.Forms.Panel();
			this.btnEditorOpen = new System.Windows.Forms.Button();
			this.pnlGridContainer = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)(this.m_dgvAccounts)).BeginInit();
			this.tlpMain.SuspendLayout();
			this.pnlTop.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_dgvAccounts
			// 
			this.m_dgvAccounts.BackgroundColor = System.Drawing.SystemColors.Control;
			this.m_dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.m_dgvAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
			this.m_dgvAccounts.GridColor = System.Drawing.Color.White;
			this.m_dgvAccounts.Location = new System.Drawing.Point(0, 0);
			this.m_dgvAccounts.Name = "m_dgvAccounts";
			this.m_dgvAccounts.RowHeadersVisible = false;
			this.m_dgvAccounts.RowTemplate.Height = 23;
			this.m_dgvAccounts.Size = new System.Drawing.Size(576, 362);
			this.m_dgvAccounts.TabIndex = 17;
			// 
			// tlpMain
			// 
			this.tlpMain.ColumnCount = 1;
			this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Controls.Add(this.pnlTop, 0, 0);
			this.tlpMain.Controls.Add(this.pnlGridContainer, 0, 1);
			this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tlpMain.Location = new System.Drawing.Point(0, 0);
			this.tlpMain.Name = "tlpMain";
			this.tlpMain.Padding = new System.Windows.Forms.Padding(15, 70, 15, 15);
			this.tlpMain.RowCount = 2;
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
			this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
			this.tlpMain.Size = new System.Drawing.Size(700, 600);
			this.tlpMain.TabIndex = 0;
			// 
			// pnlTop
			// 
			this.pnlTop.Controls.Add(this.btnEditorOpen);
			this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlTop.Location = new System.Drawing.Point(18, 73);
			this.pnlTop.Name = "pnlTop";
			this.pnlTop.Size = new System.Drawing.Size(664, 44);
			this.pnlTop.TabIndex = 0;
			// 
			// btnEditorOpen
			// 
			this.btnEditorOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.btnEditorOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(38)))), ((int)(((byte)(45)))));
			this.btnEditorOpen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(54)))), ((int)(((byte)(61)))));
			this.btnEditorOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnEditorOpen.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
			this.btnEditorOpen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(237)))), ((int)(((byte)(243)))));
			this.btnEditorOpen.Location = new System.Drawing.Point(544, 7);
			this.btnEditorOpen.Name = "btnEditorOpen";
			this.btnEditorOpen.Size = new System.Drawing.Size(120, 30);
			this.btnEditorOpen.TabIndex = 0;
			this.btnEditorOpen.Text = "Editor Open";
			this.btnEditorOpen.UseVisualStyleBackColor = false;
			this.btnEditorOpen.Click += new System.EventHandler(this.OnEditOpenClick);
			// 
			// pnlGridContainer
			// 
			this.pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(35)))), ((int)(((byte)(48)))));
			this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlGridContainer.Location = new System.Drawing.Point(18, 123);
			this.pnlGridContainer.Name = "pnlGridContainer";
			this.pnlGridContainer.Padding = new System.Windows.Forms.Padding(1);
			this.pnlGridContainer.Size = new System.Drawing.Size(664, 459);
			this.pnlGridContainer.TabIndex = 1;
			// 
			// LocalAccountControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
			this.Controls.Add(this.tlpMain);
			this.Name = "LocalAccountControl";
			this.Size = new System.Drawing.Size(700, 600);
			((System.ComponentModel.ISupportInitialize)(this.m_dgvAccounts)).EndInit();
			this.tlpMain.ResumeLayout(false);
			this.pnlTop.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		private System.Windows.Forms.TableLayoutPanel tlpMain;
		private System.Windows.Forms.Panel pnlTop;
		private System.Windows.Forms.Button btnEditorOpen;
		private System.Windows.Forms.Panel pnlGridContainer;
	}
}