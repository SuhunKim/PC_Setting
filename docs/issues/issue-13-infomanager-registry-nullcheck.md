# Issue #13: InfoManager: isInstalled() 레지스트리 조회시 null 체크 누락

- 브랜치: fix-issue13 / PR: #15
- 날짜: 2026-09-18

## 증상

PC 정보 화면(GetPCInfo() 호출) 진입 시, 레지스트리 키 접근이 실패하는 환경
(권한 문제, 손상된 하이브 등)에서 NullReferenceException으로 앱이 크래시할 수 있었음.

## 원인

`PC_Setting/Kernel/Configuration/LocalSecurityModel/00_PCInfo/InfoManager.cs`의
`isInstalled(string fileName)` 메서드가 `Registry.LocalMachine.OpenSubKey(...)`
반환값(null 가능)과 하위 subkey에 대한 null 체크 없이 바로 `GetSubKeyNames()`/
`GetValue()`를 호출했음. 또한 `RegistryKey` 객체들이 `using`으로 감싸지지 않아
핸들이 해제되지 않았음. 같은 파일의 `GetVersion()`은 이미 `using` + null 체크
패턴을 쓰고 있어 일관성이 없었음.

## 수정 내용

`isInstalled()`를 `GetVersion()`과 동일한 패턴으로 재작성:
- `key`/`subkey`를 `using`으로 감싸 `Dispose` 되도록 변경
- `key`가 null이면 즉시 `false` 반환
- `subkey`는 null 조건부 연산자(`?.`)로 안전하게 접근

## 검증

- MSBuild.exe로 Debug 빌드 성공 확인 (기존 경고 외 신규 오류 없음)
- `GetPCInfo()`에서 호출하는 `isInstalled("fDesk")`/`("EPS")`/`("V3")` 로직이
  기존과 동일하게 동작함을 코드 리뷰로 확인

## 참고

- 취약점 분석 과정에서 발견 (2026-09-14 보안 취약점 분석 결과 항목 #7)
- 참고 패턴: `InfoManager.cs`의 `GetVersion()` 메서드 (99-128줄)
