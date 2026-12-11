# Issue #56: Config.xml: ConfigFile과 _bin 기본 설정 불일치 정리

- 브랜치: feature/issue-56 / PR: #61
- 날짜: 2026-12-11

## 증상

- `ConfigFile\Config.xml`과 `_bin\Config.xml`의 기본값이 달랐다(PasswordPolicy `Edit` true/false, Setting `Score` false/true).

## 원인

- 두 파일을 따로 고쳐 오면서 동기화되지 않았고, 어느 쪽이 기준인지 정해져 있지 않았다.

## 수정 내용

- `ConfigFile\Config.xml`을 기준으로 정했다(`ActiveMenuManager.CreateDefaultConfig()`의 메뉴 값과 모두 일치).
- `_bin\Config.xml`을 같은 내용으로 맞췄다(2줄).
- 기준 파일, 기본값을 바꾸는 순서, 일치 확인 방법(`fc /b`)을 `docs/design/config-baseline.md`에 정리.

## 검증

- 두 파일 바이트 단위 일치(차이 없음). `_bin` 사본으로 암호 정책 화면이 이전과 동일하게 열림.
- 환경 설정 화면 맨 아래 `Setting` 행의 "점수 반영"이 기본으로 꺼져 있음을 화면으로 확인.

## 참고

- 소스/exe 변경이 없어 #53~#55 머지 후 병합에서도 바이너리 충돌이 없었다.
