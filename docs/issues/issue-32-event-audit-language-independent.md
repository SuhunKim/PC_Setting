# Issue #32: EventAuditManager: 영문 Windows에서 감사 정책 현재값을 읽지 못함

- 브랜치: fix-issue32 / PR: #35 (머지 커밋 15f6b92)
- 날짜: 2026-10-22

## 증상

영문 Windows에서 감사 정책 화면과 기본 점검 화면이 실제 설정과 상관없이 모든 감사 항목을 0(감사 없음)으로
표시했다. 그 결과 대시보드의 감사 정책 점검이 항상 미충족으로 나왔다.

## 원인

`EventAuditManager.GetAuditPolicy()`가 `auditpol /get /category:*`의 지역화된 출력을 한글 문자열로 파싱했다.

- 범주명 매칭: `GetAuditKRName()` ("계정 관리", "로그온" 등)
- 설정값 판별: 줄에 "성공"/"실패"가 들어 있는지
- 폴백 조건: "사용법:"

영문 OS는 "Account Management", "Success and Failure" 등으로 출력하므로 어떤 줄도 매칭되지 않았다.
또 한글 OS에서도 auditpol 자체 문자열(머리글, 설정값)은 콘솔 코드 페이지에 따라 영문으로 바뀌는 것을
확인했다(UTF-8 콘솔에서 "No Auditing" 출력). CSV 출력(`/r`)의 Inclusion Setting도 같은 이유로 믿을 수 없어,
CSV 파싱 대신 advapi32 API를 쓰기로 했다. `SetAuditPolicy()`는 원래 범주 GUID를 쓰므로 영향이 없었다.

### 기존 범주 값이 정해지던 방식 (분석 결과)

기존 코드는 각 줄에서 범주명이 포함된 첫 항목(이름이 긴 순)을 찾아 값을 **덮어썼다**. 그래서 범주 값은
범주명이 포함된 "마지막 줄"의 서브카테고리 하나로 정해졌다.

| 범주 | 실제로 값을 정하던 서브카테고리 | GUID |
|---|---|---|
| 계정 관리 | 사용자 계정 관리 | `{0CCE9235-69AE-11D9-BED3-505054503030}` |
| 계정 로그온 | 기타 계정 로그온 이벤트 | `{0CCE9241-69AE-11D9-BED3-505054503030}` |
| 로그온 | 기타 로그온/로그오프 이벤트 | `{0CCE921C-69AE-11D9-BED3-505054503030}` |
| 정책 변경 | 기타 정책 변경 이벤트 | `{0CCE9234-69AE-11D9-BED3-505054503030}` |
| 시스템 이벤트 | 기타 시스템 이벤트 | `{0CCE9214-69AE-11D9-BED3-505054503030}` |
| 개체 액세스 | 기타 개체 액세스 이벤트 | `{0CCE9227-69AE-11D9-BED3-505054503030}` |
| 권한 사용 | 중요한 권한 사용 | `{0CCE9228-69AE-11D9-BED3-505054503030}` |
| DS 액세스 | 없음 (범주명이 포함된 서브카테고리 줄이 없어 항상 0) | — |
| 세부 추적 | 없음 (같은 이유로 항상 0) | — |

사용되지 않던 `GetSubCategoryList()`의 "대표 서브카테고리"가 원래 의도로 보이지만, 이름부터 실제와 달랐다
(예: "민감한 권한 사용" → 실제 "중요한 권한 사용", "프로세스 생성" → 실제 "프로세스 만들기").

## 수정 내용

- 서브카테고리를 OR/AND로 합산하면 서브카테고리 값이 섞인 PC(Windows 기본 상태 등)에서 한글 OS 결과가
  달라진다. 그래서 사용자 결정에 따라 **언어 독립화에만 한정하고 위 대응을 그대로 유지**했다(A안).
- `AuditQuerySystemPolicy`(advapi32)로 위 서브카테고리 GUID의 `AuditingInformation`을 직접 조회하고
  `AuditFree`로 해제했다. 결과는 `AuditSubCategoryGuid`로 매칭한다.
  `POLICY_AUDIT_EVENT_SUCCESS(0x1)` → 2, `POLICY_AUDIT_EVENT_FAILURE(0x2)` → 1로 바꿔 기존 값 체계(0/2/1/3)를
  유지했다.
- `GetAuditSubCategoryGuid()`를 추가하고 대응 근거를 주석으로 남겼다. 조회에 실패하면 기존과 같이 모두 0이다.
- 더 이상 쓰지 않는 `GetAuditKRName()`, 미사용 `GetSubCategoryList()`, 주석 처리된 `ConvertAuditType()`,
  불필요한 using을 지웠다.
- `_bin/PC_Setting.exe`: push 전 점검에서 #31(#33) 머지로 뒤처진 것을 확인해, `origin/master`를 merge하고
  병합된 소스로 재빌드한 결과물로 바이너리 충돌을 해소했다.

## 검증

- `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` 빌드 성공(오류 0, 기존 경고만).
- 현재 PC(한글 Windows, 관리자): 빌드된 exe를 `Assembly.LoadFrom`으로 불러 `GetAuditPolicy()`를 호출하고
  기존 파싱 로직 결과와 9개 항목을 대조해 모두 일치했다. 다만 이 PC는 전 항목 "감사 없음"이라 값이 모두 0이었다.
- 0이 아닌 값: 실제 한글 auditpol 출력의 60개 서브카테고리 줄에 무작위 설정 20000가지를 넣어, 기존 파싱
  결과와 새 GUID 대응 결과를 비교해 전부 일치했다. 서브카테고리 이름과 GUID의 대응은
  `AuditLookupSubCategoryName`으로 확인했다.
- 영문 Windows 실기기 확인은 PR 체크리스트의 실기기 항목으로 남겨 두었다.

## 참고

- **감사 정책 확인 방법 (재사용 가능)**: 감사 설정을 바꾸지 않고 확인하려면 C# 코드를 PowerShell
  `Add-Type`으로 올려 `AuditEnumerateSubCategories`(범주 GUID → 서브카테고리 GUID 목록),
  `AuditQuerySystemPolicy`, `AuditLookupSubCategoryNameW`를 호출하면 서브카테고리별 GUID/이름/값을 한 번에
  덤프할 수 있다(관리자 권한 필요, auditpol과 같은 조건).
- 서브카테고리 GUID는 OS 언어와 무관하게 고정이다(`auditpol /list /subcategory:* /v`로 확인 가능).
- 남은 문제(별도 이슈 후보):
  - 범주 값이 사실상 "기타 ○○ 이벤트" 같은 서브카테고리 하나로 정해지고, DS 액세스/세부 추적은 항상 0이다.
  - 대시보드(`01_Basic.cs`)는 정책 변경/시스템 이벤트가 정확히 `==2`일 때만 충족으로 봐서, "성공 및 실패"(3)로
    설정하면 오히려 미충족으로 나온다.
- push 직전 점검에서 #34(docs) 커밋 2개가 더 앞서 있었지만, 점검과 push를 한 명령으로 이어 실행해 merge 없이
  push됐다. 변경이 문서 파일 하나뿐이라 충돌 없이 머지되었다. 앞으로는 점검 결과를 확인한 뒤 push한다.
