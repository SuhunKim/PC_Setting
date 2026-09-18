# Issue #11: 테마 통일 (색상 토큰화)

- 브랜치: feature-issue11 / PR: #12
- 날짜: 2026-09-18

## 증상

`docs/design/ui-ux-guidelines.md`에 다크 테마 색상 시스템이 정의되어 있음에도, 화면
곳곳에 라이트 테마 시절의 `Color.FromArgb(...)` / `Color.White` / `Gainsboro` /
`WhiteSmoke` 등이 하드코딩된 채 남아 있어 다크 테마 화면들 사이에서 톤이 어긋나
보였다.

## 원인

- `BasicControl_Redesigned.cs`의 대시보드(배경/그리드/진행률 원)가 라이트 톤 팔레트
  (`245,247,249` / `White` / `230,230,230` 등)로 하드코딩되어 있었음.
- `LocalAccountControl.cs`의 행 상태 강조가 `Color.White`/`MistyRose`를 사용해 다크
  그리드 위에서 밝게 튀었고, `LocalAccountControl.Designer.cs`에도 죽은 코드로
  `GridColor = Color.White`가 남아있었음.
- `_utility/Component/MainMenuControl.Designer.cs`(Gainsboro 버튼),
  `_utility/Component/TabPage/UserTabPage.Designer.cs`(WhiteSmoke 배경) 등 일부
  컴포넌트가 다크 테마로 마이그레이션되지 않은 상태였음.
- `MainForm.Designer.cs` 곳곳의 메뉴 `ForeColor`가 순수 `Color.White`였고,
  `MainForm.Designer.cs:325` 등 창 배경이 `ColorRGB` 상수를 참조하지 않고
  `FromArgb(30,30,30)` 리터럴로 중복 정의되어 있었음.
- `01_PasswordPolicyControl.Designer.cs`의 일부 컨트롤도 순수 `Color.White` 텍스트를
  사용.

## 수정 내용

- `_utility/ColorRGB.cs`: 기존 상수(`C_BG_PANEL`, `C_BG_DEEP`, `C_BG_CARD`,
  `C_BORDER`, `C_ACCENT`, `C_TEXT_*`, `C_GREEN`, `C_YELLOW`, `C_RED` 등) 값은 그대로
  유지하고, 역할이 드러나는 시맨틱 별칭(`Bg_Base`/`Bg_Panel`/`Bg_Card`/`Bg_Hover`/
  `Bg_Selected`/`Border`/`Accent`/`Text_Primary`/`Text_Secondary`/`Text_Disabled`/
  `Status_Success`/`Status_Warning`/`Status_Danger`)을 추가.
- `UserControlBase.CreateStyledGrid()` / `CreatePageHeader()` / 생성자를 새 시맨틱
  토큰 참조로 교체 (값은 동일, 다크 그리드/헤더 스타일 유지).
- `BasicControl_Redesigned.cs`의 대시보드 배경, `DataGridView` 헤더/셀/선택/그리드선/
  얼터네이팅 행, 퍼센트 라벨, 원형 진행률 링·아크 색상을 모두 다크 토큰으로 교체.
- `LocalAccountControl.cs`의 행 상태 강조를 `Status_Success`/`Status_Danger`(반투명)
  토큰으로 교체하고, `LocalAccountControl.Designer.cs`의 죽은 코드(`GridColor = White`
  등)도 함께 정리.
- `MainMenuControl.Designer.cs`, `UserTabPage.Designer.cs`의 라이트 톤 리터럴을 다크
  토큰으로 교체.
- `MainForm.Designer.cs`의 순수 `Color.White` `ForeColor` 전량 및
  `FromArgb(30,30,30)` 리터럴 2곳(`m_MenuInfo`, 폼 배경)을 각각 `Text_Primary`/
  `Bg_Base` 토큰 참조로 교체.
- `01_PasswordPolicyControl.Designer.cs`의 순수 `Color.White` `ForeColor` 5곳도
  `Text_Primary`로 교체.
- 기능 동작은 변경하지 않고 색상 값/참조만 교체함. 이미 다크 테마로 일관되어 있던
  나머지 화면(01_Basic, UserInfoControl, EventAuditControl, PrivilegeRightsControl,
  EventLogPolicyControl, NetworkSecurityControl, NetBIOSsettingControl,
  SettingsControl 그리드)은 라이트 톤 리터럴이 없어 손대지 않았음.

## 검증

- VS2022 MSBuild(`MSBuild.exe PC_Setting.sln /p:Configuration=Debug`)로 빌드 성공
  (기존에 있던 경고만 남고 에러 없음).
- 실행 화면 육안 확인(사이드바/본문 톤 일관성)은 WinForms 데스크톱 앱 특성상 이
  세션에서 직접 렌더링을 확인할 수 없어 리뷰어가 `_bin/PC_Setting.exe` 실행 후 각
  정책 화면에서 확인함.

## 참고

- 색상 시스템 기준: [docs/design/ui-ux-guidelines.md](../design/ui-ux-guidelines.md)
- PR: [#12](https://github.com/SuhunKim/PC_Setting/pull/12)
