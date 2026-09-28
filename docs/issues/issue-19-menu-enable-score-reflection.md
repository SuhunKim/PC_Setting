# Issue #19: 환경설정 메뉴 활성화(Enable)/점수반영(UseScore) 미반영 및 개별 항목 N/A 표시

- 브랜치: fix-issue19 / PR: #20
- 날짜: 2026-09-28

## 증상

환경설정(설정) 화면에서 특정 메뉴를 비활성화하거나 점수 반영을 꺼도 실제 동작에
반영되지 않는 것처럼 보임. 구체적으로:

- 사이드바에서 메뉴를 비활성화해도 해당 메뉴 버튼이 계속 클릭 가능한 상태로 남음.
- 대시보드 점수 집계에서 비활성/점수 미반영 메뉴가 제외되지 않음.
- 암호 정책 화면에서 최대/최소 암호 사용 기간, 최근 암호 기억 등 개별 항목을
  환경설정에서 꺼도 항상 PASS/FAIL로만 표시되고, 저장 시 값이 그대로 반영됨.

## 원인

- `MainForm.Initialize_MenuUI()`의 `BindMenuButton(...)` 호출 문자열과 각 컨트롤의
  `MenuId` 프로퍼티가 `"Policy_Password"`, `"Computer_NetBIOS"` 같은 값을 썼지만,
  `ActiveMenuManager`/`Config.xml`은 `"PasswordPolicy"`, `"NetBIOS"` 같은 다른
  canonical key를 사용하고 있어 `GetConfig(id)`가 항상 매칭 실패 → 기본값
  (`Enable=true`)으로 폴백됨. 영향받은 파일: `MainForm.cs`,
  `PrivilegeRightsControl.cs`, `EventLogPolicyControl.cs`,
  `NetworkSecurityControl.cs`, `NetBIOSsettingControl.cs`, `LocalAccountControl.cs`.
- `PasswordPolicyControl.ApplyConfigOptionEnabling()`은 `cfg.Options`를 읽는 코드가
  주석 처리되고 전부 하드코딩된 `true`로 대체되어 있었음.
- `BasicControl`(대시보드)의 `UpdateSecurityProgress()`는 각 메뉴의
  `Enable`/`UseScore`를 전혀 확인하지 않고 무조건 점수에 합산했음.
- (부수 발견) `LocalAccountControl`은 `RefreshData()`를 `override` 없이 `private`으로
  재선언해 숨기고 있어, 사이드바 이동 시 자동 새로고침(`OnMenuSelected` → 가상
  `RefreshData`)이 `UserControlBase`의 빈 구현을 호출하고 실제 갱신 로직은 Refresh
  버튼을 눌러야만 실행됐음.

## 수정 내용

- `MainForm.cs`의 `BindMenuButton` 호출 문자열과 6개 컨트롤의 `MenuId`를
  `Config.xml`의 canonical key와 일치시킴 → 설정에서 메뉴를 비활성화하면 사이드바
  버튼이 즉시 회색 처리/비활성화되어 해당 화면 자체에 진입할 수 없게 됨.
- `PasswordPolicyControl.ApplyConfigOptionEnabling()`이 `cfg.Options`를 실제로
  읽도록 복구, 상태 라벨 텍스트를 "SKIP"→"N/A"로 변경, `RefreshData`에서 상태
  라벨 계산보다 먼저 호출되도록 순서 수정.
- `OnSaveClick()`에서 비활성 항목은 화면 값 대신 현재 시스템 값을 사용하고,
  `PasswordPolicyManager.SetPasswordPolicy(model, applyMinLen, applyComplexity)`
  오버로드를 추가해 비활성 항목은 시스템 명령(`net accounts`, `secedit`) 자체를
  건너뛰도록 함.
- `BasicControl`에 `IsMenuCountedOnDashboard(menuId)` 헬퍼를 추가해 각 섹션(암호
  정책/로컬 계정/감사 정책/사용자 권한 할당/이벤트 로그 정책/네트워크 보안/NetBIOS)을
  `Enable=false` 또는 `UseScore=false`인 경우 대시보드 집계에서 통째로 제외.
- `LocalAccountControl.RefreshData()`를 `public override`로 수정.
- `EventAuditControl`의 "사용" 체크박스는 `isManaged`(환경설정의 개별 항목 활성
  여부) 기준으로 활성 항목만 클릭 가능하게 두고, 비활성(설정 차단) 항목만 잠가서
  감사 정책 화면에서 다시 켜서 되살릴 수 없도록 함 — 처음에는 모든 항목을 무조건
  잠갔더니 활성/비활성 구분이 안 보이는 문제가 있어(실기기 확인), `isManaged` 값에
  따라 조건부로 잠그는 방식으로 조정함.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(신규 경고/에러 없음).
- 실기기 실행으로 암호 정책 개별 항목(최대/최소 암호 사용 기간, 최근 암호 기억)
  비활성화 시 N/A 정상 표시 확인.
- 실기기 실행으로 감사 정책 화면에서 활성 항목은 체크박스가 정상 클릭 가능하고
  비활성 항목만 잠기는 것을 확인.

## 참고

- PR #20 머지 후, `master`에 남아있던 로컬 전용 커밋(`Menu Font 수정`)과 앞서 머지된
  PR #18(톤 정리) 사이의 병합 충돌(주로 `_bin/PC_Setting.exe` 바이너리)을
  `origin/master` merge + 재빌드로 해소함(이슈 #19와는 무관한 별개 정리 작업).
