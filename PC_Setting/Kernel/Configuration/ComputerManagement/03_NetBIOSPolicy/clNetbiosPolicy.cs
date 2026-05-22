using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PC_Setting
{
	public class clNetbiosPolicy
	{
		public uint Index { get; set; }          // 어댑터 고유 번호 (적용할 때 필요)
		public string Description { get; set; }    // 어댑터 이름 (예: 이더넷, Realtek PCIe...)
		public uint NetbiosOptions { get; set; }   // 0: 기본값, 1: 사용, 2: 사용 안 함

		// 리스트박스에 텍스트로 보여주기 위해 ToString()을 오버라이드 합니다.
		public override string ToString()
		{
			return Description;
		}
	}
}
