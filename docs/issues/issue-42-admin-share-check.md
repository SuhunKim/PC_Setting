# Issue #42: NetworkSecurity: 기본 공유 폴더 검사를 모든 관리 공유(IPC$ 제외) 기준으로 확장

- 브랜치: fix-issue42 / PR: #48
- 날짜: 2026-11-02

## 증상

기본 공유 검사가 `C$`, `D$`, `ADMIN$`만 확인했다. `S$`, `E$`, `F$` 같은 다른 드라이브 공유가 남아 있어도
C$/D$만 지우면 "제거됨(안전)"으로 오판할 수 있었고, 현재 값 문구가 고정이라 실제 공유 목록을 알 수 없었다.

## 원인

`NetworkSecurityManager.GetCurrentStatus()`의 WQL이
`Name='C$' OR Name='D$' OR Name='ADMIN$'`로 고정되어 있었다.

## 수정 내용

- `Win32_Share WHERE Type = 2147483648`(관리용 디스크 공유: `ADMIN$`와 모든 드라이브 `X$`)을 전부 조회한다.
  하나라도 있으면 FAIL, 발견된 공유 이름을 현재 값에 표시한다.
- 권장 기준 문구: "ADMIN$, C$, D$ 등 미 존재 (IPC$ 허용)".
- `IPC$`(2147483651), 사용자가 만든 공유(Log, Users 등), `print$`는 판정에서 제외한다.
- 같은 화면의 Null Session(RestrictAnonymous)과 NetBIOS 검사도 검토했으며 이 PC에서 OS 값과 일치했다.

## 검증

- 오프스크린 렌더링: 수정 당시 "ADMIN$, C$, D$, E$, F$, S$ 공유 감지" FAIL.
- 통합 테스트 시점에는 이 PC에 `S$`만 남아 "S$ 공유 감지" FAIL로 표시됨(드라이브 공유 하나만 있어도 감지).
- 관리 공유가 전혀 없는 PASS 경로는 공유를 지울 수 없어 실행 검증하지 못했다(코드상 목록이 비면 PASS).

## 참고

- NetBIOS 요약(`Win32_NetworkAdapterConfiguration`, IP 활성 어댑터만, WMI 값)과 NetBIOS 화면
  (모든 어댑터, 레지스트리 값)은 판정 소스가 다르다. 값을 적용한 직후 두 화면이 어긋날 수 있다는 점은
  추정이며 별도 이슈 후보다.
