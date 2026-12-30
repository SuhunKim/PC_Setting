# #76. 네트워크 액세스 권한에 Administrators만 있어도 PASS, v1.2.2

- 브랜치: feature/issue-76 / PR: #77
- 되돌리기 태그: `pre-76-20261230` (7284321)

## 무엇을 왜
"네트워크에서 이 컴퓨터 액세스"에 Administrators만 있는 PC가 FAIL로 나왔고 사유도 표시되지 않았다.
Authenticated Users를 필수 계정으로 요구한 것이 원인이다. Administrators만 허용하는 쪽이 더 엄격하므로
필수 조건을 제거했다. Everyone이 있거나 설정이 비어 있으면 FAIL인 것은 그대로다.

## 잰 것
- Release 빌드: 경고 0, 오류 0
- `--selftest`: Everyone, Authenticated Users, Administrators인 PC에서 FAIL 유지

## 못 본 것
- Administrators만 있는 PC에서의 PASS 표시

## 틀렸던 것
- 처음에는 다른 PC의 설정 문제로 보고 "Administrators는 판정에 영향 없다"고만 답했다. 화면 사진을 보고 필수 계정 누락이 원인임을 확인했다.
