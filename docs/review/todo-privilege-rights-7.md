## TODO: 사용자 권한 할당 7종 자동 설정 기능 구현

### 배경
현재 `PrivilegeRightsManager.GetCurrentRights()` (Kernel/Configuration/LocalAccount/03_PrivilegeRights/PrivilegeRightsManager.cs)는
`secedit /export /areas USER_RIGHTS`로 아래 7개 권한의 현재 상태를 조회(PASS/FAIL 판정)만 하고,
실제 수정은 `secpol.msc`를 띄워 사용자가 수동으로 설정하도록 안내만 하고 있음 (PrivilegeRightsControl.cs).

이미 `Kernel/Configuration/UserRight/UserRights.cs`에 LSA API를 래핑한 `LocalSecurityEditor`
(Add/Remove/Set 메서드)가 구현되어 있으나, 어디에서도 호출되지 않는 미사용 코드 상태임.
→ 이 기존 로직을 PrivilegeRightsManager와 연결하는 방향으로 구현 가능.

### 대상 권한 7종
- [ ] 감사 및 보안 로그 관리 (SeSecurityPrivilege) — 권고값: Administrators 그룹만
- [ ] 네트워크에서 이 컴퓨터 액세스 (SeNetworkLogonRight) — 권고값: Administrators, Authenticated Users, AD/IIS 계정만
- [ ] 로컬 로그온 허용 (SeInteractiveLogonRight) — 권고값: Administrators, Backup Operators, Server Operators만
- [ ] 시스템 종료 (SeShutdownPrivilege) — 권고값: Administrators 그룹만
- [ ] 원격 시스템에서 강제로 시스템 종료 (SeRemoteShutdownPrivilege) — 권고값: Administrators 그룹만
- [ ] 파일 또는 다른 개체의 소유권 가져오기 (SeTakeOwnershipPrivilege) — 권고값: Administrators 그룹만
- [ ] 보안감사생성 (SeAuditPrivilege) — 권고값: LOCAL SERVICE, NETWORK SERVICE 그룹만

### 할 일
1. `LocalSecurityEditor` API가 각 권한(Se*)에 대해 Get/Set을 지원하는지 확인
2. `PrivilegeRightsManager`에 `SetPrivilegeRights()` 형태의 자동 적용 메서드 추가 (기존 `SetAuditPolicy()`, `SetPasswordComplexity()` 패턴 참고)
3. `PrivilegeRightsControl`에 "자동 설정" 버튼 추가 (현재는 `secpol.msc` 수동 안내 버튼만 존재)
4. 권한별로 권고 그룹과 실제 그룹 목록을 비교해 초과/누락 항목만 조정하는 로직 필요 (전체 덮어쓰기 금지 — 기존 커스텀 권한 유실 위험)
5. 적용 후 재조회로 검증

### 참고 파일
- Kernel/Configuration/LocalAccount/03_PrivilegeRights/PrivilegeRightsManager.cs
- Kernel/Configuration/LocalAccount/03_PrivilegeRights/PrivilegeRightsControl.cs
- Kernel/Configuration/UserRight/UserRights.cs (LocalSecurityEditor, 미사용)
