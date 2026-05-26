namespace PC_Setting
{
	public class clNetbiosPolicy
	{
		#region class member

		#endregion

		#region class properties
		public uint Index { get; set; }          // 어댑터 고유 번호 (적용할 때 필요)
		public string Description { get; set; }    // 어댑터 이름 (예: 이더넷, Realtek PCIe...)
		public uint NetbiosOptions { get; set; }   // 0: 기본값, 1: 사용, 2: 사용 안 함
		public string SettingGUID { get; set; }
		#endregion

		#region class initialize

		#endregion

		#region class private

		#endregion

		#region class public
		public override string ToString()
		{
			return Description;
		}

		#endregion

	}
}
