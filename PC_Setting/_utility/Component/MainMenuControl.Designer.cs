
namespace PC_Setting
{
	partial class MainMenuControl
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
			this.button8.TabIndex = 4;
			this.button8.Text = "Sub Menu 2";
			this.button8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button8.UseVisualStyleBackColor = false;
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
			this.button7.TabIndex = 5;
			this.button7.Text = "Sub Menu 1";
			this.button7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button7.UseVisualStyleBackColor = false;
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
			this.m_btnMain1.TabIndex = 6;
			this.m_btnMain1.Text = "Main Menu";
			this.m_btnMain1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.m_btnMain1.UseVisualStyleBackColor = false;
			// 
			// MainMenuControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.button8);
			this.Controls.Add(this.button7);
			this.Controls.Add(this.m_btnMain1);
			this.Name = "MainMenuControl";
			this.Size = new System.Drawing.Size(175, 200);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button button8;
		private System.Windows.Forms.Button button7;
		private System.Windows.Forms.Button m_btnMain1;
	}
}
