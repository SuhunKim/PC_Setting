using System.Drawing;

namespace PC_Setting
{
	public class ColorRGB
	{
		// ─── 고급 다크 테마 색상 팔레트 ───────────────────────────────────
		// docs/design/ui-ux-guidelines.md 1장 순서(bg.base < bg.panel < bg.card)를 그대로 따르되,
		// 문서 자체가 "새 프로젝트에 적용할 때는 토큰 값(hex)만 교체하고 구조·규칙은 유지한다"고
		// 명시하는 대로, 문서의 예시 hex(#17181B 등, 미세하게 파란기가 도는 톤)를 그대로 가져오지
		// 않고 이 프로젝트가 원래 쓰던 무채색(R=G=B) 회색만 재사용한다.
		// 과거에는 C_BG_PANEL(구조 영역용 이름)에 가장 어두운 값이, C_BG_DEEP에 그보다 밝은
		// 값이 들어있어 이름과 명도 순서가 뒤바뀌어 있었다 — 화면마다 배경이 미묘하게
		// 달라 보이던 원인 중 하나였음. 아래 세 값을 명도 오름차순으로 재정렬한다(값 자체는 그대로).
		public static readonly Color C_BG_DEEP = Color.FromArgb(25, 25, 25);   // bg.base  — 창/페이지 최하단 배경
		public static readonly Color C_BG_PANEL = Color.FromArgb(30, 30, 30); // bg.panel — 사이드바/헤더 등 구조 영역
		public static readonly Color C_BG_CARD = Color.FromArgb(35, 35, 35);  // bg.card  — 카드/리스트/그리드 배경 (기존 값 그대로)
		public static readonly Color C_BORDER = Color.FromArgb(48, 54, 61);

		//RGB
		// 상태색은 시안(이슈 #64) 기준으로 맞춘다. 파스텔 연두(154,230,154)는 어두운 배경에서 떠 보여
		// 가이드의 status.success(#3FB950)로, 빨강은 카드(35,35,35) 위 텍스트 대비 4.5:1을 넘기도록 조금 밝게 조정.
		public static readonly Color C_RED = Color.FromArgb(247, 112, 122);
		public static readonly Color C_GREEN = Color.FromArgb(63, 185, 80);
		public static readonly Color C_YELLOW = Color.FromArgb(210, 153, 34);
		public static readonly Color C_PROGRESS_GOOD = Color.FromArgb(154,230,154);

		//Focus
		public static readonly Color C_ACCENT = Color.FromArgb(47, 129, 247);
		// hover와 active가 둘 다 (55,55,55)로 동일해 마우스를 올렸을 때와 실제 선택된
		// 메뉴를 구분할 수 없었다. 새 색을 만들지 않고 기존 무채색 계열에서 서로 다른
		// 명도로 분리한다.
		public static readonly Color C_BG_HOVER = Color.FromArgb(42, 44, 49);
		// 사이드바는 "구조 영역"이므로 bg.panel과 같은 값을 쓴다(기존 값 그대로).
		public static readonly Color C_BG_SIDEBAR = Color.FromArgb(30, 30, 30);
		public static readonly Color C_BG_ACTIVE = Color.FromArgb(38, 52, 77); // bg.selected — 액센트를 옅게 얹은 톤(#26344D). hover(무채색)와 확실히 구분되고 좌측 액센트 바와 함께 이중 지표로 사용
		public static readonly Color C_BG_DISABLED = Color.FromArgb(50, 50, 50);

		//Text 
		public static readonly Color C_TEXT_PRI = Color.FromArgb(230, 237, 243);
		public static readonly Color C_TEXT_SEC = Color.FromArgb(139, 148, 158);
		public static readonly Color C_TEXT_DISABLED = Color.FromArgb(100, 100, 100);


		//Progress Bar

		// ─── 시맨틱 색상 토큰 (docs/design/ui-ux-guidelines.md 기준 별칭) ───────────
		// 값은 위 상수를 그대로 참조한다 — 기존 사용처(C_BG_PANEL 등)는 그대로 두고,
		// 새 코드는 역할이 드러나는 아래 이름을 쓴다.
		public static readonly Color Bg_Base = C_BG_DEEP;            // color.bg.base — 앱 최하단(창) 배경
		public static readonly Color Bg_Panel = C_BG_PANEL;            // color.bg.panel — 사이드바/상단바 등 구조 영역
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
