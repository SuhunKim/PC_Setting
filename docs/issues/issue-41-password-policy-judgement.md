# Issue #41: PasswordPolicy: 최소 길이 판정을 8 이상으로 변경, 최대/최소/이력은 설정값에 따라 조회·판정

- 브랜치: fix-issue41 / PR: #46
- 날짜: 2026-11-02

## 증상

- 최소 암호 길이가 10인데 FAIL로 표시됐다.
- 최대 사용 기간, 최소 사용 기간, 최근 암호 기억이 항상 0으로 표시됐다(실제 OS 값 90 / 0 / 1).

## 원인

- 판정식이 `MinPasswordLength == 8`이었다(암호 정책 화면, 대시보드 모두).
- `PasswordPolicyManager.GetPasswordPolicy`에서 MaximumPasswordAge / MinimumPasswordAge /
  PasswordHistorySize 읽기가 주석 처리되어 있었다.

## 수정 내용

- 세 값을 secedit 결과에서 다시 읽는다(`-1`=만료 없음은 0으로 보정).
- `clPasswordPolicy`에 `IsMinLengthSecure`(8 이상), `IsMaxAgeSecure`(1~90일), `IsMinAgeSecure`(1일 이상),
  `IsHistorySecure`(1개 이상) 판정 속성을 추가해 암호 정책 화면과 대시보드가 같은 판정을 쓰게 했다.
- `MenuConfig.IsOptionOn(key, default)` 추가. 암호 정책 화면과 대시보드 모두 Config.xml의
  MinLen / Complexity / MaxAge / MinAge / History 옵션이 켜진 항목만 판정·점수에 반영한다.

## 검증

- 옵션 off(기본): 최소 길이 10 PASS, 나머지 N/A, 대시보드 25개 항목.
- 옵션 on: 최대 90 PASS / 최소 0 FAIL / 기억 1 PASS, 대시보드 28개 항목.

## 참고

- 최대/최소/이력을 화면에서 수정해 적용하는 기능은 이번 범위가 아니다(`SetPasswordPolicy`는 길이와 복잡성만 적용).
- 테스트 중 `AppDomain.BaseDirectory`가 실행 호스트 폴더라 `Config.xml`을 엉뚱한 위치에서 읽는 것을 발견해
  전용 호스트 실행 파일로 검증했다.
