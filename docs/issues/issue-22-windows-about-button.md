# Issue #22: UserInfoControl: OS 카드에 Windows 설정(시스템 > 정보) 열기 버튼 추가

- 브랜치: feature-issue22 / PR: #23
- 날짜: 2026-10-08

## 증상

PC 정보 화면의 "운영체제 (OS)" 카드는 Windows 버전을 텍스트로만 보여주고, Windows
설정 앱의 버전 정보(시스템 > 정보) 화면을 바로 열 방법이 없었음. 에디션/빌드 등
상세 정보를 보려면 사용자가 직접 설정 앱을 찾아 들어가야 했음.

## 원인

기능 미구현. 해당 카드(`pnlOS`)에는 '정품 인증 확인' 버튼(`m_btnCheckSN`)만 있었음.

## 수정 내용

- `01_UserInfoControl.Designer.cs`: `pnlOS`에 `Windows 정보` 버튼(`m_btnOSInfo`)을
  '정품 인증 확인' 버튼 왼쪽에 동일한 스타일/앵커로 추가.
- `01_UserInfoControl.cs`: `OnOpenWindowsAbout` 핸들러 추가.
  `Process.Start(new ProcessStartInfo("ms-settings:about") { UseShellExecute = true })`로
  설정 > 시스템 > 정보 화면을 열고, 실패 시 MessageBox로 사유를 안내. 관리자 권한 불필요.
- `_bin/PC_Setting.exe`: 최신 소스 기준 재빌드.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- 실기기 실행으로 버튼 위치/동작(설정 > 시스템 > 정보 화면 열림) 확인.

## 참고

- "설정창에서 윈도우버전 보여주는 창"을 `ms-settings:about`으로 해석해 구현함. 예전
  `winver` 팝업이 필요하면 `winver.exe` 실행으로 한 줄만 바꾸면 됨.
- push 전 `origin/master` 대비 뒤처짐 점검 결과 뒤처진 커밋이 없어 바이너리 충돌 없이 머지됨.
