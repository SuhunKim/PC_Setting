# Issue #28: UserInfoControl: OS 카드에 Windows 정보(설정 > 시스템 > 정보) 캡처 버튼 추가

- 브랜치: feature-issue28 / PR: #29 (머지 커밋 914bd00)
- 날짜: 2026-10-20

## 증상

여러 PC의 사양 정보(장치 이름/프로세서/RAM/장치 ID/시스템 종류, Windows 에디션/버전/OS 빌드 등)를
기록하려면 'Windows 정보' 버튼(#22)으로 설정 > 시스템 > 정보 화면을 열고 PC마다 직접 캡처해야 했음
(장치 관리자는 #26에서 자동 캡처가 생김). 추가로:

- OS 카드 하단 버튼이 종류 구분 없이 붙어 있고, 글자 길이가 달라 중앙 정렬이 정돈되어 보이지 않음.
- 캡처 저장 경로를 설정하지 않으면 실행 파일 옆 `captures`(개발 중에는 `...\_bin\captures`)에 저장되어
  결과 파일을 찾기 어려움.

## 원인

기능 미구현. 설정 앱은 UWP(`ApplicationFrameWindow`)이고, Windows 11의 정보 화면은 장치/Windows 사양
아래에 '관련', '관련 지원' 섹션이 이어지는 긴 화면이라 한 번에 찍으면 잘리거나 불필요한 영역이 포함됨.

## 수정 내용

- `_utility/WindowsInfoCapture.cs` (신규): `ms-settings:about`으로 설정 창을 열어 `PrintWindow
  (PW_RENDERFULLCONTENT)`로 캡처하고 DWM 보이는 프레임 영역만 잘라 사용. 렌더링이 비어 있으면(blank)
  창을 앞으로 가져와 화면 캡처로 재시도. 우리가 연 설정 창은 캡처 후 `WM_CLOSE`로 닫고, 이미 열려 있던
  창은 크기/최소화 상태를 되돌림. 캡처 스레드만 Per-Monitor DPI로 전환(#26과 동일).
  - **긴 화면 스크롤 + 이어 붙이기**: UI Automation `ScrollPattern`으로 보이는 영역의 약 75%씩 스크롤하며
    찍고, 인접 캡처의 겹침을 픽셀 비교로 찾아 한 장으로 합침. 첫 페이지는 창 전체, 이어지는 조각은 스크롤되는
    본문 열만 복사(사이드바 반복 방지, 본문 시작 열은 두 캡처에서 실제 바뀐 열로 감지). 이음매 선이 생기지 않게
    각 페이지 맨 아래 행(창 테두리)은 제외. 한 화면에 다 들어가면(Windows 10 등) 한 장만 찍음.
  - **'관련' 이하 제외**: `관련`/`Related` 제목(UI Automation `Text`, 이름이 정확히 같을 때만)이 스크롤 영역에
    온전히 보이는 지점까지만 찍고 그 위(여백 20px)에서 자름. 제목까지 찍으면 더 스크롤하지 않음. 제목이 없는
    레이아웃(Windows 10의 오른쪽 'Related settings' 등)은 자르지 않음.
- `01_UserInfoControl(.Designer).cs`: `정보 캡처` 버튼(`m_btnInfoCapture`, 80x30) + `OnCapturePCInfo`
  (`Task.Run`, 진행 중 버튼 비활성화, 완료 시 경로 안내 + 탐색기 선택, 실패 시 MessageBox).
  하단 버튼 5개를 **캡처**(장치 캡처, 정보 캡처) / **바로가기**(장치 관리자, Windows 정보, 정품 인증 확인)
  두 묶음으로 나누고 제목 라벨(`lblCaptureGroup`, `lblShortcutGroup`) 추가. 버튼 글자는 `MiddleLeft`,
  앵커는 모두 Bottom|Left. OS 버전 라벨은 한 줄이라 높이를 줄이고 Top|Left|Right 앵커로 변경(카드 높이가
  달라져도 글자가 잘리지 않게).
- `ActiveMenuManager.ResolveDirectory`: 캡처 저장 경로 설정이 비어 있으면 **바탕화면**
  (`SpecialFolder.DesktopDirectory`, OneDrive로 옮겨진 바탕화면도 실제 경로)에 저장. 못 얻는 환경에서만 기존
  `captures`로 대체. 절대/상대(실행 파일 기준) 경로 해석은 그대로. 설정 화면 안내 문구 갱신(장치 관리자
  캡처도 같은 기본 위치 사용).
- `PC_Setting.csproj`: 새 파일 등록, `UIAutomationClient` / `UIAutomationTypes` / `WindowsBase` 참조 추가.
- `_bin/PC_Setting.exe`: 최신 소스 기준 재빌드.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- 설정 창 높이 560/640/700/800/900/1000/화면 높이(`Capture(outDir, windowHeight)` 오버로드로 지정)에서 모두
  같은 위치(Windows 사양 카드 끝)에서 잘려 986x1240~1241(1px 오차)로 저장되고 '관련' 이하가 없음을 확인.
  이미 열려 있던(최대화) 창 경로도 확인.
- 빌드된 어셈블리의 `UserInfoControl`을 비트맵으로 렌더링해 버튼 묶음/좌측 정렬/라벨 잘림 없음 확인.
- 저장 경로 해석: 빈 값/공백 → 바탕화면, 절대 경로 그대로, 상대 경로 → 실행 파일 기준(임시 폴더 기준으로
  돌려 실제 `Config.xml`은 건드리지 않음).
- 앱 화면에서 '정보 캡처' 클릭 → 저장, Windows 10(한 장에 들어가는 레이아웃, 영문 UI) 결과, 실제 앱 화면에서의
  버튼 글자 줄바꿈은 PR 체크리스트의 실기기 항목으로 남겨 둠(이 PC는 Windows 11이라 Claude가 확인하지 못함).

## 참고

- **이어 붙이기에서 부딪힌 점 (재발 방지)**
  - Windows 11 카드/배경은 반투명(Mica)이라 같은 내용도 화면상 위치가 바뀌면 배경 픽셀값이 미세하게 달라짐 →
    완전 일치 비교가 안 되고 **허용 오차(세 채널 차이 합 60)로 비교**해야 함. 판정 기준은 배경색에 의존하지
    않는 글자 가장자리 개수에 비례시킴(왼쪽 위 픽셀을 배경으로 가정하면 어두운 띠에서 기준이 부풀려짐).
  - 스크롤 이동량이 크면 이전 페이지 아래쪽 띠가 새 페이지의 **고정 헤더(시스템 > 정보) 밑으로 가려짐** →
    새 페이지에서 비교 대상 행은 스크롤 영역(헤더 아래)에 온전히 보이는 것만 사용. UI Automation
    스크롤 위치(%)로 계산한 예상 이동량 근처(±8px)를 먼저 좁게 찾고 실패하면 전체 범위를 찾음.
  - `LargeIncrement`는 정확히 한 화면만큼 스크롤해 겹침이 없음 → `SetScrollPercent`로 약 75%만 이동.
  - 스크롤 중 설정 페이지가 다시 그려져 UIA 요소가 사라질 수 있음(`ElementNotAvailableException`) → 요소를
    다시 찾고 **마지막으로 캡처한 위치 기준**으로 목표를 계산해 재시도(건너뛰는 구간이 생기지 않게).
  - 설정 앱은 마지막 창 크기/최대화 상태를 기억함 → 테스트 때 `Capture(outDir, windowHeight)`로 높이를 지정해
    스크롤/이어 붙이기 경로를 강제로 확인할 수 있음.
- 개발 환경: `csc`로 단독 컴파일할 때 UIAutomation 어셈블리는 이름만으로 참조되지 않아 `Reference Assemblies\
  Microsoft\Framework\.NETFramework\v4.8\`의 전체 경로를 지정해야 함(MSBuild 빌드는 영향 없음).
- 설정 앱 첫 카드에 키보드 포커스 테두리가 간헐적으로 찍힐 수 있음(창 활성화 시 포커스 표시). 기능에는 영향 없음.
- 앱을 `_bin`에서 실행하면 `_bin/captures/` 등이 `git status`에 untracked로 잡힐 수 있음(커밋하지 않음). 기본
  저장 위치가 바탕화면으로 바뀌어 이후에는 새로 생기지 않음.
- push 전 `origin/master` 대비 뒤처짐 점검 결과 뒤처진 커밋이 없어 바이너리 충돌 없이 머지됨.
