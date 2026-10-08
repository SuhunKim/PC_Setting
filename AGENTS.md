# AGENTS.md

이 저장소의 작업 규칙(이슈 → 브랜치/워크트리 → 커밋 → push → PR → 정리)은
[`CLAUDE.md`](CLAUDE.md)가 기준이다. 에이전트 종류(Claude/Codex 등)와 무관하게
`CLAUDE.md`를 먼저 읽고 그대로 따른다.

특히 아래 두 가지는 반드시 지킨다:

- 워크트리는 저장소 루트 **안쪽이 아니라 상위 폴더에 형제 폴더로** 만든다
  (`git worktree add ../PC_Setting-issue<번호> -b <브랜치>`).
- push 직전에 `git fetch origin && git log HEAD..origin/master --oneline`으로
  `origin/master` 대비 뒤처짐을 확인한다 (`_bin/PC_Setting.exe` 충돌 방지).
