# HANDOFF

- 날짜: 2026-12-04
- 작업한 도구: Claude
- 한 일: 첫 게임 코드. 세로 화면에 전장(폰 너비)을 깔고, 길 맨 위 보라 마법진에서 해마다 몬스터가 나와 주황 고리를 시계 방향으로 돈다. 정보줄(甲子년 1/60 · 다음 해 n초 · 몬스터 n/80), 80마리 넘으면 패배·다시 버튼. 규칙 `Scripts/Rules/RokRun.cs`, 화면 `Scripts/RokGame.cs`, 숫자 `Resources/WaveData.json`, 좌표 `Resources/Layout.json`. 그림은 `Resources/Art/field/`(전장·마법진), `enemies/`(천명록 임시 몬스터 4종). `ArtImport.cs`를 `Assets/Editor/`로 옮김. dotnet 컴파일 확인(오류·경고 0).
- 다음 할 일 (사용자): Unity로 `rokUnity`를 열어 Play. 생긴 `.meta` 파일은 다음 작업 때 Claude가 커밋.
- 다음 할 일 (Claude): 화면 확인 결과 반영, 명식판(전장 아래)·소환·동물 배치, 공격(지금은 몬스터가 죽지 않아 7년차쯤 패배). 수입·리롤은 C 이자형(상한 낮춤)+천간 리롤로 정함, 숫자 미정.
- 다음 할 일 (Codex): 새 게임용 몬스터 그림(지금은 천명록 imp·wisp·boar·warden 임시), 자리 켜짐 빛 3단계, 명식판 칸·버튼 틀(글자 없음).
- 알려진 문제: Unity 화면 미확인(Editor 실행 못 함). 저장 기능 아직 없음. 몬스터 그림 방향은 왼쪽 보기로 가정하고 오른쪽으로 갈 때 뒤집음.
