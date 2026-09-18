# PC_Setting 작업 시 유의사항

## `_bin/PC_Setting.exe` 바이너리 충돌 방지

- 이 저장소는 빌드 산출물인 `_bin/PC_Setting.exe`를 커밋에 포함시키는 관례를 따른다(과거 커밋들 참고).
- 이 바이너리는 병합(diff/merge) 불가능한 파일이라, 브랜치 작업 중 `master`가 먼저 바뀌어 다른 PR이 이 파일을 갱신하면 **거의 항상 머지 충돌**이 발생한다.
- 방지/해결 절차:
  1. PR을 열기 전, 그리고 PR에 충돌이 뜨면 먼저 `git fetch origin` 후 `git merge origin/master`(또는 rebase)로 최신 `master`를 반영한다.
  2. 소스 코드 충돌만 해결하고, `_bin/PC_Setting.exe`는 손으로 병합하지 말고 **병합된 소스 기준으로 다시 빌드**해서 그 결과물로 교체한다.
     - 빌드: `MSBuild.exe PC_Setting.sln /p:Configuration=Debug` (`dotnet build`는 리소스 관련 오류로 이 구형 .NET Framework 4.8 WinForms 프로젝트를 빌드하지 못하므로, Visual Studio에 포함된 `MSBuild.exe`를 사용해야 한다. 예: `C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\amd64\MSBuild.exe`)
  3. 새로 빌드된 `_bin/PC_Setting.exe`를 `git add` 하여 충돌을 해소하고 커밋/푸시한다.
- 코드만 리뷰/수정할 때는 매 커밋마다 무리해서 바이너리를 재빌드해 커밋하지 않아도 되지만, PR을 올리기 직전에는 최신 소스로 재빌드된 바이너리를 포함해야 충돌 없이 병합된다.
