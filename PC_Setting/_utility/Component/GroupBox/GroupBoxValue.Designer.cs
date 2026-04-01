
namespace PC_Setting
{
	partial class GroupBoxValue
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
			this.m_numericUD = new System.Windows.Forms.NumericUpDown();
			this.m_lbValue = new System.Windows.Forms.Label();
			this.m_checkbox1 = new System.Windows.Forms.CheckBox();
			this.m_gbSetting1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_numericUD)).BeginInit();
			this.SuspendLayout();
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.Controls.Add(this.m_numericUD);
			this.m_gbSetting1.Controls.Add(this.m_lbValue);
			this.m_gbSetting1.Controls.Add(this.m_checkbox1);
			this.m_gbSetting1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(0, 0);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.TabIndex = 11;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "groupBox1";
			// 
			// m_numericUD
			// 
			this.m_numericUD.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_numericUD.Location = new System.Drawing.Point(134, 49);
			this.m_numericUD.Name = "m_numericUD";
			this.m_numericUD.Size = new System.Drawing.Size(116, 22);
			this.m_numericUD.TabIndex = 2;
			this.m_numericUD.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
			// 
			// m_lbValue
			// 
			this.m_lbValue.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_lbValue.Location = new System.Drawing.Point(24, 50);
			this.m_lbValue.Name = "m_lbValue";
			this.m_lbValue.Size = new System.Drawing.Size(100, 15);
			this.m_lbValue.TabIndex = 1;
			this.m_lbValue.Text = "label1 : ";
			// 
			// m_checkbox1
			// 
			this.m_checkbox1.AutoSize = true;
			this.m_checkbox1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_checkbox1.Location = new System.Drawing.Point(6, 20);
			this.m_checkbox1.Name = "m_checkbox1";
			this.m_checkbox1.Size = new System.Drawing.Size(100, 19);
			this.m_checkbox1.TabIndex = 0;
			this.m_checkbox1.Text = "Item Include";
			this.m_checkbox1.UseVisualStyleBackColor = true;
			// 
			// GroupBoxValue
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.WhiteSmoke;
			this.Controls.Add(this.m_gbSetting1);
			this.Name = "GroupBoxValue";
			this.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.m_numericUD)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.CheckBox m_checkbox1;
		private System.Windows.Forms.NumericUpDown m_numericUD;
		private System.Windows.Forms.Label m_lbValue;
	}
}
