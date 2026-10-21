# Issue #24: UserInfoControl: OS 카드에 장치 관리자(devmgmt.msc) 열기 버튼 추가

- 브랜치: feature-issue24 / PR: #25
- 날짜: 2026-10-16

## 증상

PC 정보 화면의 "운영체제 (OS)" 카드에서 장치 관리자를 바로 열 방법이 없었음. 사용자가
시작 메뉴/실행 창에서 직접 찾아 들어가야 했음.

## 원인

기능 미구현. 해당 카드(`pnlOS`)에는 '정품 인증 확인'(`m_btnCheckSN`), 'Windows 정보'
(`m_btnOSInfo`, 이슈 #22) 버튼만 있었음.

## 수정 내용

- `01_UserInfoControl.Designer.cs`: `pnlOS`에 `장치 관리자` 버튼(`m_btnDeviceMgr`)을
  기존 버튼과 동일한 스타일/앵커로 추가. 카드 안쪽 폭(279px, 좌우 여백 20px)에 버튼 3개가
  들어가도록 글자 폭(맑은 고딕 9pt 측정값: 87/84/71px) 기준으로 폭을 조정함.

  | 버튼 | x | 폭 |
  |---|---|---|
  | 장치 관리자 | 20 | 80 |
  | Windows 정보 | 105 | 92 (기존 100) |
  | 정품 인증 확인 | 202 | 97 (기존 100) |

  버튼 간격 5px, 오른쪽 끝 x=299. 균등 폭(87px)은 '정품 인증 확인'이 잘릴 수 있어 채택하지 않음.
- `01_UserInfoControl.cs`: `OnOpenDeviceManager` 핸들러 추가.
  `Process.Start(new ProcessStartInfo("devmgmt.msc") { UseShellExecute = true })`로 실행하고,
  실패 시 MessageBox로 사유를 안내. 관리자 권한 불필요(장치 변경 시점에만 Windows가 UAC 요청).
- `_bin/PC_Setting.exe`: 최신 소스 기준 재빌드.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- `%windir%\System32\devmgmt.msc` 존재 확인.
- 버튼 3개 배치(글자 잘림 여부)와 클릭 시 장치 관리자 창 열림은 PR 체크리스트의 실기기 항목으로
  남겨 둠(작업 시점에 Claude가 직접 실행해 확인하지는 않음).

## 참고

- 처음 워크트리를 만들 때 메인 폴더가 `master`가 아니라 미머지 문서 브랜치
  (`docs-worktree-path-rule`)에 있어, 그 커밋이 #24 브랜치에 섞였음. 워크트리를 지우고
  `master` 기준으로 다시 만들어 이슈/브랜치/PR 1:1을 유지함. 워크트리는 항상
  `git worktree add ../PC_Setting-issue<번호> -b <브랜치> master`처럼 시작점을 `master`로 명시하는 게 안전함.
- push 전 `origin/master` 대비 뒤처짐 점검 결과 뒤처진 커밋이 없어 바이너리 충돌 없이 머지됨.
