# AGENTS.md

이 저장소(PC Setting AI, WPF)의 작업 규칙(이슈 → 브랜치 → 커밋 → push → PR → 정리)은
[`CLAUDE.md`](CLAUDE.md)가 기준이다. 에이전트 종류(Claude/Codex 등)와 무관하게
`CLAUDE.md`를 먼저 읽고 그대로 따른다.

특히 아래 세 가지는 반드시 지킨다:

- 기능 추가/버그 수정 요청을 받으면(대화 중 추가 요청 포함) master에서 바로 코드를 고치지 말고,
  이슈를 만들고 `feature/issue-<번호>` 브랜치에서 작업한다 (`CLAUDE.md` 0번 섹션). 워크트리는 쓰지 않는다.
- push 직전에 `git fetch origin && git log HEAD..origin/master --oneline`으로
  `origin/master` 대비 뒤처짐을 확인한다.
- 빌드 산출물(`obj/`, `_bin/`)은 커밋하지 않는다. 빌드는 `dotnet build PC_Setting_AI.csproj -c Release`.
