# Issue #40: BasicControl: 대시보드가 시작/메뉴 진입 시 자동 갱신되지 않음

- 브랜치: fix-issue40 / PR: #45
- 날짜: 2026-11-02

## 증상

앱 시작 후, 그리고 다른 메뉴에서 대시보드로 돌아와도 "0% 데이터를 불러오는 중..."에서 멈췄다.
대시보드의 Refresh를 직접 눌러야 점검 결과가 채워졌다.

## 원인

- `BasicControl.OnMenuSelected()`가 `UserControlBase.OnMenuSelected()`를 `new`/`override` 없이 가렸다(CS0108).
  MainForm이 `IMenuPage` 인터페이스로 호출하면 base 구현이 실행되고, base 구현은 `RefreshData()`만 호출한다.
- `BasicControl.RefreshData()`는 `ExcuteRefresh()` 호출이 주석 처리되어 있었다.

## 수정 내용

- `BasicControl.RefreshData()`에서 `ExcuteRefresh()` 호출, 가리던 `OnMenuSelected` 제거,
  `OnRefreshClick`을 base의 virtual을 override하도록 변경.
- NetBIOS 화면(`NetBIOSsettingControl`)의 동일한 `OnMenuSelected` 가림도 제거(동작 동일).

## 검증

- 오프스크린 렌더링: PC 정보로 이동했다가 대시보드로 복귀하면 점검 결과(25개 항목)가 자동으로 채워짐.

## 참고

- 다른 화면은 base의 `OnMenuSelected → RefreshData()`로 이미 정상 동작해 영향이 없었다.
- 남아 있는 CS0108(`MainForm` 숨김) 경고는 이번 범위가 아니다.
