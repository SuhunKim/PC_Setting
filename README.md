# PC Setting

Windows PC의 로컬 보안 설정을 점검하고 조치하는 도구입니다.
설치 없이 실행 파일 하나로 동작하는 네이티브 WPF 프로그램이며, 웹 서버나 브라우저가 필요 없습니다.

## 내려받기

**[PC_Setting.exe 내려받기 (최신 버전)](https://github.com/SuhunKim/PC_Setting/releases/latest/download/PC_Setting.exe)** · [릴리즈 목록](https://github.com/SuhunKim/PC_Setting/releases)

- 64비트 Windows, .NET Framework 4.8이 필요합니다.
- 설정 파일(`Config.xml`)은 처음 실행할 때 exe 옆에 자동으로 만들어집니다. 쓰기가 가능한 폴더에 두세요.
- 점검 일부와 설정을 바꾸는 조치에는 **관리자 권한**이 필요합니다. 프로그램 안의 "관리자 권한으로 다시 실행" 버튼으로 다시 시작할 수 있습니다.
- 코드 서명이 없어 Windows SmartScreen 경고가 표시될 수 있습니다.

> **주의:** 조치 기능은 PC의 실제 보안 설정을 바꿉니다. 회사 PC라면 도메인/그룹 정책과 사내 보안 지침을 먼저 확인하세요.

## 기능

| 메뉴 | 내용 |
|---|---|
| 대시보드 | 보안 점수, 항목별 점검 결과, 일괄 조치, 점검 추이 |
| PC 정보 | OS, 업데이트, 보안 프로그램, MAC·IP, 하드웨어 요약, 화면 캡처 |
| 암호 정책 | 길이, 복잡성, 사용 기간, 최근 암호 기억 |
| 로컬 계정 | Guest, Administrator 계정 |
| 감사 정책 | 감사 항목별 성공/실패 설정 |
| 사용자 권한 할당 | 권한별 할당 계정 점검 |
| 이벤트 로그 | 보안 로그 보관 설정 |
| 네트워크 보안 | 관리 공유, Null Session |
| NetBIOS 설정 | 어댑터별 NetBIOS over TCP/IP |
| 이력 / 되돌리기 | 변경 이력 확인과 되돌리기 |
| 환경 설정 | 테마, 캡처 폴더, 메뉴별 점수 반영·활성·새로고침·편집 |

- 점검 결과는 HTML, CSV, JSON 리포트로 저장할 수 있습니다.
- 다크/라이트 테마, 단축키(F5 새로고침, Ctrl+S 적용)를 지원합니다.
- 이력과 화면 설정은 `%LOCALAPPDATA%\PC_Setting_AI`에 저장됩니다.

## 직접 빌드

```powershell
dotnet build PC_Setting_AI.csproj -c Release   # 결과: _bin\PC_Setting.exe
```

## 명령줄 옵션

| 옵션 | 설명 |
|---|---|
| `--menu <MenuId>` | 시작 메뉴 지정 |
| `--pos x,y` | 창 위치 지정 |
| `--shot <폴더>` | 모든 화면을 PNG로 저장하고 종료 |
| `--selftest <파일>` | 읽기 전용 전체 점검 리포트 |
| `--selftest-guard <파일>` | 시스템을 바꾸지 않는 안전장치 점검 |
| `--selftest-capture <폴더>` | 캡처 기능 점검 |
| `--selftest-write <파일>` | 시스템 값을 실제로 바꿨다가 되돌리는 점검. 환경 변수 `PCSETTING_AI_ALLOW_WRITE_TEST=1`일 때만 동작 |

## 이전 버전(1.0, WinForms)과의 차이

- 기존 WinForms 1.0은 git 태그 `v1.0`에 보존되어 있습니다.
- 감사 정책 판정: 1.0은 값이 정확히 일치해야 PASS였고, 지금은 필요한 설정을 포함하면 PASS입니다.
- 추가된 기능: 자동 조치, 변경 이력과 되돌리기, 점검 추이, 리포트 내보내기, 라이트 테마.
