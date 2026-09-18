using System.Drawing;

namespace PC_Setting
{
	public class ColorRGB
	{
		// ─── 고급 다크 테마 색상 팔레트 ───────────────────────────────────
		public static readonly Color C_BG_PANEL = Color.FromArgb(30, 30, 30);
		public static readonly Color C_BG_DEEP = Color.FromArgb(25,25,25);
		public static readonly Color C_BG_CARD = Color.FromArgb(35,35,35);
		public static readonly Color C_BORDER = Color.FromArgb(48, 54, 61);

		//RGB
		public static readonly Color C_RED = Color.FromArgb(244,75,86);
		public static readonly Color C_GREEN = Color.FromArgb(154, 230, 154);//57, 211, 83);
		public static readonly Color C_YELLOW = Color.FromArgb(210, 153, 34);
		public static readonly Color C_PROGRESS_GOOD = Color.FromArgb(154,230,154);

		//Focus
		public static readonly Color C_ACCENT = Color.FromArgb(47, 129, 247);
		public static readonly Color C_BG_HOVER = Color.FromArgb(55, 55, 55); //FromArgb(33, 38, 45);
		// 다크 테마 색상 
		public static readonly Color C_BG_SIDEBAR = Color.FromArgb(30, 30, 30);
		public static readonly Color C_BG_ACTIVE = Color.FromArgb(55, 55, 55);
		public static readonly Color C_BG_DISABLED = Color.FromArgb(50, 50, 50);

		//Text 
		public static readonly Color C_TEXT_PRI = Color.FromArgb(230, 237, 243);
		public static readonly Color C_TEXT_SEC = Color.FromArgb(139, 148, 158);
		public static readonly Color C_TEXT_DISABLED = Color.FromArgb(100, 100, 100);


		//Progress Bar

		// ─── 시맨틱 색상 토큰 (docs/design/ui-ux-guidelines.md 기준 별칭) ───────────
		// 값은 위 상수를 그대로 참조한다 — 기존 사용처(C_BG_PANEL 등)는 그대로 두고,
		// 새 코드는 역할이 드러나는 아래 이름을 쓴다.
		public static readonly Color Bg_Base = C_BG_PANEL;            // color.bg.base — 앱 최하단(창) 배경
		public static readonly Color Bg_Panel = C_BG_DEEP;            // color.bg.panel — 사이드바/상단바 등 구조 영역
		public static readonly Color Bg_Card = C_BG_CARD;             // color.bg.card — 카드/리스트/입력 필드 배경
		public static readonly Color Bg_Hover = C_BG_HOVER;           // color.bg.hover — hover 상태 배경
		public static readonly Color Bg_Selected = C_BG_ACTIVE;       // color.bg.selected — 선택/active 배경
		public static readonly Color Border = C_BORDER;               // color.border — 카드/구분선 보더
		public static readonly Color Accent = C_ACCENT;               // color.accent — 주요 액션/포커스
		public static readonly Color Text_Primary = C_TEXT_PRI;       // color.text.primary
		public static readonly Color Text_Secondary = C_TEXT_SEC;     // color.text.secondary
		public static readonly Color Text_Disabled = C_TEXT_DISABLED; // color.text.disabled
		public static readonly Color Status_Success = C_GREEN;        // color.status.success
		public static readonly Color Status_Warning = C_YELLOW;       // color.status.warning
		public static readonly Color Status_Danger = C_RED;           // color.status.danger

	}
}
