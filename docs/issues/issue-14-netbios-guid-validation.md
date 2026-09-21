# Issue #14: NetbiosPolicyManager: ApplyNetbiosSetting() GUID 형식 검증 누락

- 브랜치: fix-issue14 / PR: #16
- 날짜: 2026-09-21

## 증상

`ApplyNetbiosSetting()`이 `settingID` 파라미터의 형식을 검증하지 않고 레지스트리
하위 키 경로 문자열에 그대로 삽입함. 현재 호출 경로(WMI `SettingID`)에서는
직접적인 악용 사례는 없으나, 방어적 코딩이 없어 값이 변조되는 상황에서
의도치 않은 레지스트리 키에 쓰기가 발생할 수 있는 구조였음.

## 원인

`PC_Setting/Kernel/Configuration/ComputerManagement/03_NetBIOSPolicy/NetbiosPolicyManager.cs`
:108-134의 `ApplyNetbiosSetting()`에서 `settingID`가 GUID 형식인지 확인하는
로직이 전혀 없었음.

## 수정 내용

클래스에 GUID 형식(`{8-4-4-4-12}` 16진수) 검증용 정규식 `GuidPattern`을 추가하고,
`ApplyNetbiosSetting()` 시작 부분에서 `settingID`가 이 패턴과 일치하지 않으면
즉시 `false`를 반환하도록 변경.

## 검증

- MSBuild.exe로 Debug 빌드 성공 확인 (기존 경고 외 신규 오류 없음)
- 정상 GUID 형식의 `settingID`는 기존과 동일하게 레지스트리에 값을 쓰고,
  빈 문자열/GUID가 아닌 문자열은 `false`를 반환함을 코드 리뷰로 확인

## 참고

- 취약점 분석 과정에서 발견 (2026-09-14 보안 취약점 분석 결과 항목 #8)
- PR #16 머지 과정에서 `_bin/PC_Setting.exe` 바이너리 충돌이 재발했고, 이를
  `origin/master` merge + 재빌드로 해소함. 재발 방지를 위해 `CLAUDE.md`의
  push 전 선제 점검 규칙을 보강함 (커밋 `8790239`).
