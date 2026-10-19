# Issue #26: UserInfoControl: OS 카드에 장치 관리자 캡처(주요 카테고리 펼침 → PNG 저장) 버튼 추가

- 브랜치: feature-issue26 / PR: #27
- 날짜: 2026-10-19

## 증상

여러 PC의 하드웨어 구성(네트워크 어댑터/디스크 드라이브/디스플레이 어댑터/컴퓨터/프로세서)을
기록하려면 장치 관리자(#24 버튼)를 열고 카테고리를 손으로 펼친 뒤 직접 캡처해야 했음.
프로세서처럼 항목이 많으면 한 화면에 안 들어가 스크롤하며 여러 번 찍어야 해서 PC마다
반복 작업이 번거로웠음. 또한 캡처 이미지를 원하는 위치(공유 폴더 등)로 모을 방법이 없었음.

## 원인

기능 미구현. 장치 관리자 트리(`SysTreeView32`, mmc 호스팅)는 UI Automation으로 항목이
노출되지 않아 일반적인 UI 자동화로는 카테고리를 펼칠 수 없음.

## 수정 내용

- `_utility/DeviceManagerCapture.cs` (신규): `devmgmt.msc`를 실행하고 트리뷰 Win32 메시지
  (`TVM_GETNEXTITEM` / `TVM_GETITEMW` / `TVM_EXPAND`)로 지정 카테고리(한글/영문 이름)를 펼친 뒤
  `PrintWindow`로 창을 캡처. 항목 이름은 mmc 프로세스 메모리(`VirtualAllocEx` /
  `ReadProcessMemory`)로 읽음. 화면보다 긴 트리는 스크롤하며 찍어 PNG 한 장으로 이어 붙임
  (제목/메뉴 영역 포함). 캡처 스레드만 Per-Monitor DPI로 전환해 DPI 비인식 앱에서도 좌표가
  어긋나지 않게 함. 시작한 `Process` 객체 대신 **실행 전후 mmc PID를 비교해 새로 생긴 mmc의
  장치 트리 창**을 찾아 사용하고, 캡처 후 그 mmc를 종료.
- `01_UserInfoControl(.Designer).cs`: OS 카드에 `장치 캡처` 버튼(`m_btnDevCapture`) 추가.
  하단 '장치 관리자' 버튼과 같은 80x30, 같은 x(20)로 한 줄 위에 배치(우측에 버튼 추가 예정).
  OS 버전 라벨 높이 61→36(한 줄 텍스트). `OnCaptureDeviceManager`는 `Task.Run`으로 UI
  스레드를 막지 않고 실행, 진행 중 버튼 비활성화, 완료 시 경로 안내 + 탐색기에서 파일 선택,
  실패 시 MessageBox.
- 환경설정 캡처 저장 경로: `ActiveMenuManager`에 `CaptureDir` 추가, `Config.xml`의
  `<Capture Dir="..."/>` 노드로 저장/로드(`SaveConfig`가 파일을 통째로 다시 쓰므로 새 노드도
  함께 기록, 값이 비면 노드 생략). `GetCaptureDirectory`/`ResolveDirectory`: 빈 값은 실행
  파일 옆 `captures`, 상대 경로는 실행 파일 기준. `SettingsControl`(.Designer) 하단에
  '캡처 이미지 저장 경로' 입력창 + '찾아보기'(`FolderBrowserDialog`) 추가, Apply 시 폴더를
  만들어 보며 유효성을 검증하고 실패하면 저장하지 않음.
- **64비트로 실행하도록 변경**: `PC_Setting.csproj` Debug/Release에 `Prefer32Bit=false`.
  (아래 참고)
- `InfoManager.isInstalled`: 64비트 프로세스는 기본 레지스트리 뷰에서 32비트 프로그램이
  보이지 않으므로 `WOW6432Node` Uninstall 경로도 함께 확인(`GetVersion`과 동일 방식).
- `_bin/PC_Setting.exe`: 최신 소스 기준 재빌드.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- `DeviceManagerCapture`를 콘솔 호스트(메인 스레드 / `Task.Run` 스레드)에서 직접 호출 →
  5개 카테고리가 펼쳐진 67행 트리가 PNG 한 장으로 저장되고 mmc가 남지 않음.
- 빌드된 exe의 PE 플래그에서 Preferred32Bit 제거, 실행 시 `IsWow64Process=False`(64비트) 확인.
- 저장 경로 설정: (임시 폴더 기준) 기본 경로, `Config.xml` 저장/재로드, 기존 메뉴 10개 보존,
  상대 경로 해석을 하니스로 확인. `UserInfoControl`/`SettingsControl`을 비트맵으로 렌더링해
  배치 확인.
- 앱 화면에서 '장치 캡처' 클릭 → PNG 저장, 환경설정 Apply/찾아보기 후 지정 폴더 저장, 64비트
  전환 후 SW/CI 카드(fDesk/EPS/V3) 표시는 PR 체크리스트의 실기기 항목으로 남겨 둠(작업
  시점에 Claude가 앱 화면에서 직접 확인하지는 못함. 앱의 대시보드 로딩이 끝나지 않아 메뉴 전환
  자체가 재현되지 않았음).

## 참고

- **앱이 64비트 OS에서 32비트로 실행되고 있었음.** csproj가 `AnyCPU`여도 .NET 4.x 기본값
  (`Prefer32Bit`) 때문에 PE 플래그가 `Preferred32Bit`였음. 32비트 프로세스가 실행한 `mmc.exe`는
  `SysWOW64`의 32비트 mmc라서 64비트 장치 관리자를 별도 64비트 mmc로 다시 띄우고 자기는 바로
  종료함(32비트 PowerShell에서 `mmc.exe devmgmt.msc` 실행 시 시작한 프로세스가 바로 종료되는
  것을 재현). 또 32비트 프로세스는 64비트 mmc의 메모리를 읽을 수 없음. 처음엔 csproj의
  `AnyCPU`만 보고 64비트로 실행된다고 가정했고, 테스트 하니스도 64비트라 문제가 가려졌음 →
  **실행 비트수는 csproj가 아니라 빌드된 exe의 PE 플래그/`IsWow64Process`로 확인**할 것.
- 64비트 전환 영향 점검: 참조 DLL(Antlr3, APS.*, DotNetZip, LocalSecurityEditor, unvell.*)은
  모두 AnyCPU(IL only). `EventAuditManager`는 `Sysnative` 부재 시 `System32`로 가는 구조라
  문제 없음. NetBIOS/NetworkSecurity는 `SYSTEM` 레지스트리 키라 리디렉션 대상 아님.
  `Registry.LocalMachine`의 기본 뷰를 쓰는 코드를 추가할 때는 32/64비트 뷰 차이를 고려할 것.
- 앱의 `Config.xml`은 `AppDomain.CurrentDomain.BaseDirectory` 기준이라, 하니스에서 설정 로직을
  테스트할 때는 기준 폴더를 임시 폴더로 돌린 것을 확인한 뒤 실행해야 실제 설정/시스템 폴더를
  건드리지 않음.
- 앱을 `_bin`에서 실행하면 캡처 결과가 `_bin/captures/`에 생겨 `git status`에 untracked로
  잡힘(커밋하지 않음). 필요하면 `.gitignore` 추가를 별도 이슈로 다룸.
- 이 작업부터는 `gh` CLI가 설치/로그인되어 있어 이슈/PR을 직접 생성함(`CLAUDE.md`의 "gh CLI가
  없다"는 문구와 현재 상태가 다름).
- push 전 `origin/master` 대비 뒤처짐 점검 결과 뒤처진 커밋이 없어 바이너리 충돌 없이 머지됨.
