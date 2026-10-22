# Issue #31: GUI 공통: UserControl AutoScaleMode를 Font → None으로 통일

- 브랜치: fix-issue31 / PR: #33 (머지 커밋 0a6b4d7)
- 날짜: 2026-10-22

## 증상

`MainForm`은 `AutoScaleMode.None`인데 하위 UserControl 14개는 `AutoScaleMode.Font`였다. 그래서 실행 PC의
폰트 환경(예: 영문 Windows에서 디자이너에 쓰인 '맑은 고딕'이나 기본 폰트의 측정값이 달라지는 경우)에 따라
컨트롤 크기가 다시 계산되어 레이아웃이 깨질 수 있었다. 앱에는 DPI 인식 manifest가 없어서 고DPI에서는
Windows가 화면 전체를 확대하므로, `None`으로 바꿔도 DPI 대응에는 문제가 없다.

## 원인

`Font` 모드는 `현재 폰트 측정값 ÷ AutoScaleDimensions` 비율로 컨트롤을 확대/축소한다.

- 자체 `Font`가 없는 11개 UserControl은 디자이너에서 기본 폰트(굴림 9pt, 평균 글자 7x12)로 측정되어
  `AutoScaleDimensions = (7F, 12F)`로 저장되었고, 좌표도 이 기준이다.
- 실행 시 `MainForm`의 `panel3`에 들어가면서 맑은 고딕 9pt(7x15)를 상속받아 폰트가 바뀌고, 이때
  가로 7/7 = 1.0, **세로 15/12 = 1.25배**로 다시 계산되었다. 즉 한글 Windows의 기존 화면도 디자이너 좌표를
  세로 1.25배로 늘린 모습이었다.
- `UserInfoControl`만 자체 Font(맑은 고딕 9pt)가 있어 `(7F, 15F)`였고, 비율이 1.0이라 영향이 없었다.
- 이 배율은 실행 PC의 폰트 측정값에 따라 달라지므로, 영문 Windows 등에서는 화면 비율이 달라진다.

## 수정 내용

- 14개 `*.Designer.cs`: `AutoScaleMode.Font` → `None`, `AutoScaleDimensions` 줄 삭제(`MainForm.Designer.cs`와
  같은 형태). 대상: `00_Basic/01_Basic`, `01_PCInfo/01_UserInfoControl`, `02_계정정책/01_PasswordPolicyControl`,
  `03_로컬정책/01_EventAuditControl`, `03_로컬정책/02_PrivilegeRightsControl`, `04_사용자 계정/LocalAccountControl`,
  `05_컴퓨터 관리/01_EventLogPolicyControl`, `02_NetworkSecurityControl`, `03_NetBIOSsettingControl`,
  `99_Setting/SettingsControl`, `_utility/Component/CircularProgressBar`, `MainMenuControl`,
  `TabPage/UserTabPage`, `_utility/UserControlBase/UserControlBase`.
- 그 결과 기존 화면 대비 세로가 약 20% 줄어든다(디자이너에 보이는 크기로 돌아감). 사용자 결정으로
  1.25배 좌표 보정은 하지 않고 **줄어든 레이아웃을 그대로 수용**했다.
- 세로 확대가 없어지면서 드러난 정렬 어긋남만 보정:
  - `EventAuditControl`: 성공/실패 체크박스 18개를 행(42px) 세로 중앙(y=11)에 두고 `Anchor = Left`
    (Top 제외)로 바꿔, 행 높이가 바뀌어도 중앙을 유지.
  - `PasswordPolicyControl`: NumericUpDown 4개 + 복잡성 체크박스를 행(87/89px) 세로 중앙(y=32/33)에 두고
    `Anchor = Right`(Top 제거)로 변경.
- `_bin/PC_Setting.exe`: 최신 소스 기준 재빌드.

## 검증

- 워크트리에서 `AutoScaleMode.Font` 검색 0건.
- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- 변경 전(master) / 변경 후 바이너리를 같은 조건(96 DPI, DPI 비인식 프로세스)에서 띄우는 하네스로 `MainForm`을
  만들고 메뉴 10개를 차례로 선택해, 컨트롤 트리 Bounds 덤프와 `DrawToBitmap` 캡처를 비교:
  - PC 정보 화면은 변화 없음, 나머지는 세로만 축소(가로 변화 없음).
  - 권한 할당/로컬 계정/네트워크 보안은 행 높이를 런타임에 정해 정렬 문제 없음.
  - 이벤트 감사/암호 정책 행 컨트롤이 보정 후 세로 중앙에 정렬됨.
- 실제 앱 창 육안 확인, 영문 Windows 환경 확인은 PR 체크리스트의 실기기 항목으로 남겨 둠.

## 참고

- **레이아웃 변경 확인 방법 (재사용 가능)**: 화면을 클릭해 다니는 대신, 빌드된 `PC_Setting.exe`를
  `Assembly.LoadFrom`으로 불러 `MainForm`을 화면 밖에서 `Show()`하고, private `UIMenuChanged(int)`를
  리플렉션으로 `eMainMenu` 값마다 호출해 컨트롤 좌표/크기를 덤프하면 변경 전후를 정확히 비교할 수 있다.
  하네스 exe를 `_bin` 복사본 폴더에 함께 두고(설정 파일/의존 DLL 경로를 맞추기 위해) 실행했다.
- 앞으로 UserControl을 디자인할 때는 `AutoScaleMode.None` 기준이므로, VS 디자이너에 보이는 크기가 곧
  실행 화면 크기다. 행 높이가 TableLayout 비율(Percent)로 바뀌는 패널 안의 입력 컨트롤은 `Top` 앵커 대신
  좌/우 앵커만 주고 세로 중앙에 두면 행 높이가 바뀌어도 정렬이 유지된다.
- sed로 Designer.cs를 고치면 Git Bash 환경에서 작업 파일 줄바꿈이 LF로 바뀔 수 있음(저장소는
  `core.autocrlf=true`). 커밋 내용에는 영향이 없지만 작업 파일 CRLF/BOM 유지를 위해 perl 또는
  PowerShell `[IO.File]`(UTF-8 BOM)로 편집했다.
- 이벤트 감사 영문 대응(이슈 B)도 `_bin/PC_Setting.exe`를 갱신하므로, 그쪽 PR은 push 전에 이 머지를
  반영(`git merge origin/master`)하고 재빌드해야 한다.
- push 전 `origin/master` 대비 뒤처짐 점검 결과 뒤처진 커밋이 없어 바이너리 충돌 없이 머지됨.
