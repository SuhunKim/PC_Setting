# Issue #44: PC 정보: 버튼 잘림 수정, MAC 가상 어댑터 제외, Windows Update 마지막 검색 시각·Microsoft 제품 업데이트 옵션 표시

- 브랜치: feature-issue44 / PR: #50
- 날짜: 2026-11-02

## 증상

- "Windows 정보" 버튼 글자가 두 줄로 잘렸다.
- MAC 목록에 Hyper-V / VirtualBox / Wi-Fi Direct 등 가상 어댑터가 섞였다.
- Windows Update 카드가 "업데이트 확인 필요."만 보여 마지막 검색 시각과 고급 옵션
  ("다른 Microsoft 제품에 대한 업데이트 받기") 상태를 알 수 없었다.

## 원인

- 버튼 폭이 글자보다 좁았다.
- `GetMacAddress()`가 `NetworkInterface` 전체를 사용했다(OperationalStatus 필터는 주석 처리).
- 마지막 검색 성공 시각과 Microsoft Update 옵션을 조회하는 코드가 없었고, 기존 "마지막으로 확인한 날짜"는
  OS 기록이 아닌 `DateTime.Now`(앱 시점)였다.

## 수정 내용

- Windows 정보 / 정품 인증 확인 버튼 폭 조정(98px).
- MAC: `Win32_NetworkAdapter WHERE PhysicalAdapter = True`만 조회(중복 제거, 실패 시 기존 방식으로 대체).
- `InfoManager.LoadWindowsUpdateSettings()`:
  - `Microsoft.Update.AutoUpdate.Results.LastSearchSuccessDate`(UTC 값 → 로컬)를 "마지막으로 확인한 날짜"로 사용.
  - `Microsoft.Update.ServiceManager`에서 Microsoft Update 서비스(`7971f918-a847-4430-9279-4a52d1efe18d`)의
    `IsRegisteredWithAU`로 "Microsoft 제품에 대한 업데이트 포함/미포함" 판단.
  - 업데이트 검색이 끝나면 다시 읽는다.
- 카드의 상태 문구와 [업데이트 확인] 버튼 사이에 `lblUpdateAdvanced`("고급옵션 / - Microsoft 제품에 대한 업데이트
  포함|미포함|확인 불가")를 추가하고 확인 전에도 보이게 했다.

## 검증

- 오프스크린 렌더링: 버튼 글자 정상, MAC 4개(Intel 이더넷, Wi-Fi, Bluetooth, Realtek USB)만 표시.
- 시각이 UTC임은 `LastInstallationSuccessDate`(04:30)와 WindowsUpdateClient 이벤트 로그(13:30)의 9시간 차이로 확인.
- 이 PC에서 고급옵션 "포함"(Microsoft Update 서비스 등록 상태와 일치).
- "미포함" 경로는 시스템 설정을 바꿔야 해서 실행 검증하지 못했다.

## 참고

- 사용자 요청: 카드의 "업데이트 확인 필요/마지막으로 확인한 날짜"와 [업데이트 확인] 버튼 사이에
  "고급옵션 - Microsoft 제품에 대한 업데이트 포함/미포함"을 표시.
