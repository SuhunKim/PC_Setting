# Issue #43: InfoManager: 보안 프로그램 설치 판정에 일치한 프로그램 이름 표시

- 브랜치: feature-issue43 / PR: #49
- 날짜: 2026-11-02

## 증상

V3는 "AhnLab V3 Internet Security 9.0"과 "INISAFE CrossWeb EX V3"에, EPS는 "MarkAny EPSBroker"에 일치하는데
어떤 프로그램 때문에 "설치됨"으로 나왔는지 알 수 없었다.

## 원인

`InfoManager.isInstalled()`가 `DisplayName.Contains(키워드)`로 true/false만 반환하고 일치한 이름을 버렸다.

## 수정 내용

- 판정 로직(Contains)은 그대로 두고 일치한 DisplayName 목록을 반환하도록 `FindInstalledPrograms()`로 변경.
- `clPCInfo`에 `EPSPrograms` / `V3Programs` 추가.
- PC 정보 화면의 EPS/V3 "설치됨" 아래에 이름을 표시한다. 여러 개면 "첫 이름 외 N개", 전체 목록은 툴팁.

## 검증

- 오프스크린 렌더링: EPS "MarkAny EPSBroker 외 1개", V3 "AhnLab V3 Internet Security 9.0 외 1개".

## 참고

- 카드 폭(약 135px)이 좁아 이름은 상태 라벨 아래 줄에 8pt로 배치했다.
- `Contains` 방식 자체의 오탐 가능성(예: "V3"가 다른 제품명에 포함)은 이번 범위가 아니며 이름 표시로 판별할 수 있게 했다.
