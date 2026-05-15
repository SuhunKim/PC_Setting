namespace PC_Setting
{
	partial class LocalAccountControl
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
			this.userTabPage1 = new PC_Setting.UserTabPage();
			this.SuspendLayout();
			// 
			// userTabPage1
			// 
			this.userTabPage1._subTitle = "설정";
			this.userTabPage1.BackColor = System.Drawing.Color.White;
			this.userTabPage1.Location = new System.Drawing.Point(0, 0);
			this.userTabPage1.Name = "userTabPage1";
			this.userTabPage1.Size = new System.Drawing.Size(597, 500);
			this.userTabPage1.TabIndex = 16;
			// 
			// LocalAccountControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.White;
			this.Controls.Add(this.userTabPage1);
			this.Name = "LocalAccountControl";
			this.Size = new System.Drawing.Size(600, 500);
			this.ResumeLayout(false);

		}

		#endregion

		private UserTabPage userTabPage1;
	}
}
