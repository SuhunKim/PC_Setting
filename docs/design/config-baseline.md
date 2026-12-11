# Config.xml 기준 파일과 동기화 방법

메뉴별 기본 설정(점수 반영 `Score`, 메뉴 활성화 `Enable`, 새로고침 `Refresh`, 편집 `Edit`, 세부 항목 `Option`)이
세 곳에 따로 있어서 한쪽만 고치면 값이 어긋난다. 어긋나지 않도록 **기준 파일을 하나로 정한다.**

## 기준

| 위치 | 역할 |
|---|---|
| `ConfigFile\Config.xml` | **기준 파일.** 기본값을 바꿀 때는 여기를 먼저 고친다 |
| `_bin\Config.xml` | 배포 폴더에 들어가는 사본. 기준 파일과 **바이트 단위로 같아야 한다** |
| `ActiveMenuManager.CreateDefaultConfig()` | `Config.xml`이 없을 때 코드가 만드는 기본값. 기준 파일의 메뉴 값과 같아야 한다 |

프로그램은 실행 폴더(`_bin`)의 `Config.xml`을 읽는다. `ConfigFile\Config.xml`은 프로그램이 읽지 않는 배포 기준본이다.

## 기본값을 바꿀 때

1. `ConfigFile\Config.xml`을 수정한다.
2. 같은 내용으로 `_bin\Config.xml`을 덮어쓴다. (복사)
3. `ActiveMenuManager.CreateDefaultConfig()`의 해당 메뉴 값을 같게 고친다.
4. 같은지 확인한다.

```
fc /b ConfigFile\Config.xml _bin\Config.xml
```

`no differences encountered`가 나오면 일치한다.

## 현재 기준값에서 눈여겨볼 두 항목

- `PasswordPolicy`: `Edit="true"`. 암호 정책은 화면에서 적용할 수 있는 항목이다.
- `Setting`: `Score="false"`. 환경 설정 화면은 보안 점검 항목이 아니므로 점수에 넣지 않는다.

이 두 값이 `_bin\Config.xml`과 달랐던 것을 #56에서 기준 파일에 맞췄다.

## 주의

- 사용자 PC에서 환경 설정 화면의 Apply를 누르면 그 PC의 `_bin\Config.xml`이 바뀐다.
  기준 파일은 저장소에 있는 배포 기본값이며, 사용자가 바꾼 값과는 별개다.