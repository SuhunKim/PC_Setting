
namespace PC_Setting
{
	partial class GroupBoxRadio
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
			this.m_lbValue = new System.Windows.Forms.Label();
			this.m_checkbox1 = new System.Windows.Forms.CheckBox();
			this.m_radioBtn1 = new System.Windows.Forms.RadioButton();
			this.m_radioBtn2 = new System.Windows.Forms.RadioButton();
			this.m_gbSetting1.SuspendLayout();
			this.SuspendLayout();
			// 
			// m_gbSetting1
			// 
			this.m_gbSetting1.Controls.Add(this.m_radioBtn2);
			this.m_gbSetting1.Controls.Add(this.m_radioBtn1);
			this.m_gbSetting1.Controls.Add(this.m_lbValue);
			this.m_gbSetting1.Controls.Add(this.m_checkbox1);
			this.m_gbSetting1.Font = new System.Drawing.Font("나눔고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
			this.m_gbSetting1.Location = new System.Drawing.Point(0, 0);
			this.m_gbSetting1.Name = "m_gbSetting1";
			this.m_gbSetting1.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.TabIndex = 12;
			this.m_gbSetting1.TabStop = false;
			this.m_gbSetting1.Text = "groupBox1";
			// 
			// m_lbValue
			// 
			this.m_lbValue.Location = new System.Drawing.Point(24, 50);
			this.m_lbValue.Name = "m_lbValue";
			this.m_lbValue.Size = new System.Drawing.Size(100, 15);
			this.m_lbValue.TabIndex = 1;
			this.m_lbValue.Text = "label1 : ";
			// 
			// m_checkbox1
			// 
			this.m_checkbox1.AutoSize = true;
			this.m_checkbox1.Location = new System.Drawing.Point(6, 20);
			this.m_checkbox1.Name = "m_checkbox1";
			this.m_checkbox1.Size = new System.Drawing.Size(100, 19);
			this.m_checkbox1.TabIndex = 0;
			this.m_checkbox1.Text = "Item Include";
			this.m_checkbox1.UseVisualStyleBackColor = true;
			// 
			// m_radioBtn1
			// 
			this.m_radioBtn1.AutoSize = true;
			this.m_radioBtn1.Location = new System.Drawing.Point(130, 46);
			this.m_radioBtn1.Name = "m_radioBtn1";
			this.m_radioBtn1.Size = new System.Drawing.Size(96, 19);
			this.m_radioBtn1.TabIndex = 2;
			this.m_radioBtn1.TabStop = true;
			this.m_radioBtn1.Text = "m_radioBtn";
			this.m_radioBtn1.UseVisualStyleBackColor = true;
			// 
			// m_radioBtn2
			// 
			this.m_radioBtn2.AutoSize = true;
			this.m_radioBtn2.Location = new System.Drawing.Point(242, 46);
			this.m_radioBtn2.Name = "m_radioBtn2";
			this.m_radioBtn2.Size = new System.Drawing.Size(96, 19);
			this.m_radioBtn2.TabIndex = 2;
			this.m_radioBtn2.TabStop = true;
			this.m_radioBtn2.Text = "m_radioBtn";
			this.m_radioBtn2.UseVisualStyleBackColor = true;
			// 
			// GroupBoxRadio
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.WhiteSmoke;
			this.Controls.Add(this.m_gbSetting1);
			this.Name = "GroupBoxRadio";
			this.Size = new System.Drawing.Size(580, 100);
			this.m_gbSetting1.ResumeLayout(false);
			this.m_gbSetting1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox m_gbSetting1;
		private System.Windows.Forms.Label m_lbValue;
		private System.Windows.Forms.CheckBox m_checkbox1;
		private System.Windows.Forms.RadioButton m_radioBtn2;
		private System.Windows.Forms.RadioButton m_radioBtn1;
	}
}
