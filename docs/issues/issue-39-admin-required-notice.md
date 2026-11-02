# Issue #39: 관리자 권한: 비관리자 실행 시 조회 실패가 0/FAIL로 표시됨

- 브랜치: fix-issue39 / PR: #47
- 날짜: 2026-11-02

## 증상

관리자 권한 없이 실행하면 암호 최소 길이 0 / 복잡성 꺼짐, 사용자 권한 할당 목록 비어 있음, 감사 정책 전부
0으로 표시됐다. 실제 설정은 정상(10자, 복잡성 켜짐)인데 FAIL로 나오고, 사용자는 조회 실패인지 실제 값인지
구분할 수 없었다. 설정 변경 시에는 호출마다 UAC가 떴다(암호 정책 3회, 감사 정책 최대 9회).

## 원인

- `app.manifest`가 `asInvoker`이고 관리자 여부를 검사하는 코드가 없었다.
- `secedit /export`와 `AuditQuerySystemPolicy`는 관리자 권한이 필요한데, `PasswordPolicyManager`,
  `PrivilegeRightsManager`, `EventAuditManager`가 실패해도 오류 없이 기본값(0)을 반환했다.

## 수정 내용

- `_utility/AdminHelper.cs` 추가(`IsAdministrator`), csproj에 등록.
- `UserControlBase.ShowAdminRequiredBanner()` 추가: 화면 상단(Dock Top)에
  "※ 관리자 권한이 필요합니다. 관리자 권한으로 다시 실행해 주세요. (조회 불가)" 표시.
- 암호 정책 / 감사 정책 / 사용자 권한 할당 화면: 비관리자면 안내를 표시하고 0/FAIL 대신 N/A 또는 빈 표를
  보여주며, 조회하지 못한 값이 적용되지 않도록 Apply를 막는다.
- 대시보드: 해당 메뉴를 집계에서 제외하고 제외 사유를 표시한다.
- 강제 승격(requireAdministrator 매니페스트)은 도입하지 않았다. 관리자로 실행하면 호출별 UAC는 뜨지 않는다.

## 검증

- `runas /trustlevel:0x20000`(비관리자)으로 실행해 오프스크린 렌더링: 세 화면 상단에 안내 표시, 암호 정책
  N/A, 권한 표 비어 있음, 대시보드 25 → 11개 항목 + 제외 문구.
- 관리자 실행 시 안내 없이 정상 조회.

## 참고

- 처음에는 라벨을 일반 배치(Location)로 올렸으나 `DrawToBitmap` 캡처에서 가려져 Dock Top으로 바꿨다.
- 이 이슈 작업 중 요청: "관리자 권한이 없어 조회할 수 없는 메뉴 상단에 안내 문구를 적는다."
