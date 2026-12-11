# Toast

## 목적
적용/저장 성공처럼 **사용자가 확인 버튼을 누를 이유가 없는 결과 알림**을 작업 흐름을 끊지 않고
보여준다. 호출한 컨트롤이 속한 최상위 Form 의 우측 하단에 뜨고 약 3초 뒤 서서히 사라진다.

- 토스트로 보여주는 것: "적용 성공", "저장 완료" 같은 단순 성공 알림.
- 계속 MessageBox 로 보여주는 것: 실패/오류, 관리자 권한 필요 같은 적용 불가 안내,
  되돌릴 수 없는 작업의 확인 질문(사용자의 응답이 필요한 것).

구현: `PC_Setting/_utility/Component/Toast.cs` (`Toast` 정적 클래스 + 내부 `ToastForm`).
UI 스레드 밖에서 호출해도 안전하다(`BeginInvoke` 로 UI 스레드에 넘김).

## 커스터마이즈 가능한 속성
| 속성 | 타입 | 기본값(토큰) | 설명 |
|---|---|---|---|
| 배경 | Color | `ColorRGB.Bg_Card` | 토스트 배경 |
| 보더 | Color | `ColorRGB.Border` | 1px 보더 |
| 본문 텍스트 | Color | `ColorRGB.Text_Primary` | 메시지 |
| 성공 아이콘 | Color | `ColorRGB.Status_Success` | 원형 아이콘(배경 전체는 칠하지 않음) |
| 경고 아이콘 | Color | `ColorRGB.Status_Warning` | 〃 |
| 오류 아이콘 | Color | `ColorRGB.Status_Danger` | 〃 |
| 모서리 | px | 8 | 카드/패널급 라운드(가이드 4/6/8 중 8) |
| 표시 시간 | ms | 3000 (`Toast.DefaultDurationMs`) | 호출 시 `durationMs` 로 변경. 안내 문구가 긴 경우만 늘린다 |
| 페이드 | ms | 인 150 / 아웃 300 | `ToastForm.FadeInMs / FadeOutMs` |
| 최대 동시 표시 | 개 | 3 | 넘치면 가장 오래된 것부터 닫음 |
| 우측/하단 여백 | px | 24 | 토스트 간 간격은 8 |

## 상태
- 표시 중: 비활성(포커스를 가져오지 않음). 마우스를 올려두면 사라지지 않고, 클릭하면 바로 닫힌다.
- 같은 메시지가 연달아 오면 쌓지 않고 표시 시간만 다시 센다. 다른 메시지는 위로 쌓는다(최대 3개).
- 메인 폼 이동/리사이즈에 따라 위치를 다시 계산한다. 폼이 닫히면 함께 닫히고 타이머를 정리한다.
- 최소화 상태에서는 표시하지 않는다. 띄울 폼이 아예 없으면 MessageBox 로 대체한다.

## 사용 예
```csharp
Toast.Success(this, "수정된 암호 정책이 성공적으로 적용되었습니다.");
Toast.Success(this, "설정이 저장되었습니다.\n변경사항은 재시작 후 반영됩니다.", 5000);
Toast.Warning(this, "...");
Toast.Error(this, "...");   // 복구 불가/확인 필요한 오류는 MessageBox 를 쓴다
```
