# PC Setting AI

> **버전 1.2.0** — 기존 WinForms 1.0(PC_Setting)은 git 태그 `v1.0` 으로 보존되어 있다. (`git checkout v1.0`)

Windows 로컬 보안 설정 점검·조치 도구 (PC_Setting 의 기능 동등 + 확장판).
**네이티브 WPF 실행 파일(.NET Framework 4.8)** 이며 웹 서버/브라우저 의존성이 없다. 디자인만 웹앱(다크/라이트, 카드, 배지, 토스트)을 참고했다.

## 실행
- `_bin\PC_Setting_AI.exe` (관리자 권한으로 실행 권장 — 암호/감사/권한 점검과 조치는 관리자 필요)
- 헤더/사이드바의 "관리자 권한으로 다시 실행" 버튼으로 재시작 가능 (UAC 꺼진 PC 대응 포함)
- 인자: `--menu <MenuId>` 시작 메뉴, `--pos x,y` 창 위치

## 기능 (원본 PC_Setting 동등)
대시보드(점수) · PC 정보(OS/업데이트/보안 SW/MAC·IP, 장치관리자·Windows 정보·정품인증 캡처) · 암호 정책 · 로컬 계정 ·
감사 정책 · 사용자 권한 할당 · 이벤트 로그 · 네트워크 보안 · NetBIOS · 환경 설정(Config.xml 호환: 메뉴 활성/점수/새로고침/편집, 항목 옵션, 캡처 폴더)

## 추가 기능
- 항목별 **자동 조치**(Guest 비활성, Null Session, 로그 보관, NetBIOS, 관리 공유, Administrator 이름 변경, 감사 정책) + **일괄 조치**
- **변경 이력 + 되돌리기**, 점검 이력/추이 그래프/직전 대비 개선·악화
- 리포트 내보내기(HTML/CSV/JSON), 라이트/다크 테마, 하드웨어 요약, 단축키(F5 새로고침, Ctrl+S 적용)

## 빌드
`dotnet build PC_Setting_AI.csproj -c Release` → `_bin\PC_Setting_AI.exe`

## 검증용 CLI (헤더리스)
- `--selftest <파일>` 읽기 전용 전체 점검 리포트
- `--selftest-write <파일>` 시스템 값을 실제로 바꿨다가 되돌리는 점검. **환경 변수 `PCSETTING_AI_ALLOW_WRITE_TEST=1` 이 있을 때만 동작** (배포본에서 실수 방지)
- `--selftest-guard <파일>` 시스템을 바꾸지 않고 안전장치(Edit 차단, 빈 GUID 거부, 이력 변조 거부, 입력 검증, 손상된 Config 보존, CSV 수식 방지)를 점검
- `--selftest-capture <폴더>` 캡처 기능 검증
- `--shot <폴더>` 모든 화면 PNG 렌더링

## 원본과의 차이
- 감사 정책 판정: 원본은 값이 정확히 일치해야 PASS, 여기서는 "필요한 플래그를 포함"하면 PASS
- 암호 정책 적용은 변경 항목만 담은 최소 inf 로 secedit 적용
- 데이터 위치: `%LOCALAPPDATA%\PC_Setting_AI` (이력, 변경 이력, 설정)
