# PC_Setting_AI 진행 상황 (이어서 작업용 핸드오프 문서)

> 세션이 끊겨도 이 파일만 읽으면 이어서 작업할 수 있게 계속 갱신한다.

## 목표
기존 `D:\Server\Git_PCSetting\PC_Setting` (WinForms, .NET 4.8) 의 모든 기능을 제공하는 **네이티브 exe**
(WPF, net48, 웹서버 없음). UI 디자인만 웹앱 스타일(다크/라이트, 카드, 사이드바, 토스트)을 참고.
원본 저장소는 수정하지 않는다. 결과물은 이 폴더(`PC_Setting_AI`)에만 둔다.

## 빌드 / 실행
```
dotnet build PC_Setting_AI.csproj -c Release      # 결과: _bin\PC_Setting_AI.exe
_bin\PC_Setting_AI.exe                            # 일반 실행
_bin\PC_Setting_AI.exe --menu Audit               # 시작 화면 지정
_bin\PC_Setting_AI.exe --shot <폴더>              # 모든 화면을 PNG 로 저장하고 종료 (UI 검증용)
```

## 구조
- `Core/`        UI 와 무관한 로직 (정책 조회/적용, 점수 계산, 이력, 리포트)
- `Core/Modules` 모듈별 서비스 (암호/감사/권한/계정/이벤트로그/네트워크/NetBIOS/PC정보)
- `Core/Capture` 원본에서 가져온 장치관리자/Windows정보 캡처 (UI Automation / Win32)
- `Themes/`      WPF 리소스 (색 토큰, 컨트롤 스타일)
- `Ui/`          MainWindow, 공용 컨트롤, 페이지들
- `ConfigFile/Config.xml` 원본과 동일한 형식(그대로 호환)

## 원본 대비 추가한 고도화 기능
자동 조치(Guest/NullSession/이벤트로그/NetBIOS/관리 공유/Admin 이름 변경), 변경 이력 + 되돌리기,
점검 이력/추이 + 이전 대비 변화, 리포트 내보내기(HTML/CSV/JSON), 일괄 조치, 라이트/다크 테마,
PC 정보에 하드웨어 요약, 키보드 단축키(F5/Ctrl+S).

## 체크리스트 (완료 시 [x])
- [x] 원본 분석
- [x] 프로젝트 골격 (csproj, manifest, 폴더)
- [ ] Core: Util / Models / Config
- [ ] Core: Modules 8종
- [ ] Core: Fixes / Journal / History / Scanner / Report
- [ ] Themes/Theme.xaml + 컨트롤 스타일
- [ ] Ui: MainWindow + 공용 컨트롤(Gauge, Sparkline, Toast, Dialog)
- [ ] Ui: 페이지 11종
- [ ] 빌드 성공
- [ ] `--shot` 으로 화면 확인 및 디자인 수정
- [ ] 내부 테스트 (조회 API 전부 실행, 값 원본과 비교)
- [ ] README.md 작성
- [ ] 최종 보고

## 메모
- 이 PC 셸은 관리자 권한이라 조회 테스트 가능. **시스템 설정 변경 테스트는 하지 않는다**
  (필요 시 "현재 값과 동일한 값" 적용만).
- 감사 정책 "정책 변경/시스템 이벤트" 판정: 원본은 성공만(==2)일 때만 PASS, 여기서는 "성공 포함"이면 PASS.

## 진행 로그
- [x] Core 전부 + Themes + Ui(MainWindow, 공용 컨트롤) + 페이지 11종 작성, 빌드 성공(오류 0)
- [x] `--selftest` 로 모든 조회 경로 실행 → RESULT: OK (이 PC: 26개 항목, 46%)
- [ ] 다음: auditpol 값과 대조, `--shot` 으로 화면 확인/디자인 수정, README, 최종 보고

- [x] 쓰기 경로 테스트(--selftest-write) 22개 PASS, 캡처 테스트 PASS, 화면 렌더링(--shot) 확인·디자인 수정 완료
- [x] README.md 작성
- [x] 최종 보고 단계만 남음 (작업 완료)

## 2026-12-17 보완 (Opus 리뷰 반영)
백업: `PC_Setting_AI_backup_20261217` (수정 전 상태)
- [x] 숫자 입력 검증: 빈 값/비숫자/범위 밖은 빨간 테두리 + 적용 거부(이전엔 최솟값으로 바뀌어 적용됨)
- [x] 암호 정책 적용 전 변경 요약 확인창, 바뀐 항목만 적용, 적용 후 다시 읽어 검증(GPO 덮어쓰기/거부 시 실패 처리), 최소<최대 기간 검증
- [x] Edit=false 우회 차단: 대시보드 [조치] 버튼 항목별 숨김, Fixes.Apply 진입 검사, NetBIOS [모두 사용 안 함] 숨김
- [x] 빈 NetBIOS GUID → '전체 어댑터'로 해석하던 문제 수정(거부)
- [x] 손상된 Config.xml 을 기본값으로 덮어쓰지 않음(.bak 보존 + 경고 토스트)
- [x] Guest/이벤트 로그/감사 정책 조회 실패 시 조치 거부(잘못된 '이전 값' 기록 방지)
- [x] 되돌리기 이력 검증(허용 레지스트리 항목/GUID/감사 키/계정 이름 확인), journal.json 원자적 쓰기 + 손상 시 .corrupt 보관
- [x] `--selftest-write` 는 환경 변수 허용 시에만 동작, `--selftest-guard` 추가(25개 PASS)
- [x] 기타: F5 가 Refresh=false 를 따름, 대시보드 꺼짐 시 첫 사용 가능 메뉴로 시작, 리포트 저장 Busy 고착 방지, CSV 수식 주입 방지
- [ ] 미반영(보류): journal 을 %ProgramData% 로 이동+ACL, 감사 하위 범주 백업, 도메인/GPO 배너, 단일 인스턴스, 로그 파일, DPI 매니페스트, 코드 서명
