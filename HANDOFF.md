# HANDOFF

- 날짜: 2026-12-05
- 작업한 도구: Claude
- 한 일: **Unity에서 전장 직접 조절**(사용자 요청). 전장을 한 장 그림 대신 조각으로 그림: 초원 `meadow`(9-slice) + 가운데 고리(`arena` 줄여서) + 원판(`arena_outer`) + 받침대 12개(`pedestal_*`, 좌우 대칭). 코드 `RokGame.Arena.cs`(RokGame을 partial로), 저장 메뉴 `Assets/Editor/ArenaSave.cs`. Play 중 Hierarchy "전장" 아래 물체를 Scene 창에서 옮기기/크기 바꾸기 → 길·자리·동물·레벨 글자·명식판 위치가 바로 따라옴 → 메뉴 **Rok > 전장 배치 저장 (Play 중)** → `Layout.json` arenaCenter·arenaRadius·innerScale·seats·seatSize. 회전은 매 프레임 0으로 되돌림. 길·전장 아래끝·레벨 위치는 원판 값에서 계산(Layout의 pathCx…·arenaBottom·levelOffset 없앰). 컴파일 오류 0(에디터·빌드).
- 이어서: 흙 받침대를 사용자 새 그림으로 교체(`pedestal_earth`, 좌우 대칭·같은 크기 기준, Layout pedestalPivot·pedestalD 흙 값). Unity가 만든 field 그림 `.meta` 커밋.
- 바로 앞 작업: 전장 합성·받침대 통일, arena.json 도구(이제 게임은 battlefield.png를 안 씀).
- 다음 할 일 (사용자): Play에서 조절·저장 해 보기. 새 그림·스크립트 `.meta`가 생기면 다음 작업 때 커밋. 안 쓰는 `battlefield.png`·`tools/art/arena/`와 `원형전장시안/`의 지워진 3장은 지울지 알려 주기.
- 다음 할 일 (Claude): 몬스터 밀도 5-1·해 길이 넘침(길 반지름 바뀜, 사거리·속도 다시 봄), 쏠림/태과 몬스터, 조합(사신·삼합), 합성.
- 다음 할 일 (Codex, 선택): card_frame 가운데 명암 고르게(늘렸을 때 세로 이음선).
- 알려진 문제: Unity 화면 미확인(확인용 그림은 게임 조각·같은 계산으로 따로 그린 것). 전장 저장: 일시정지 중 옮긴 것도 저장하도록 저장 직전에 다시 읽음, 저장 안 한 조절은 Play를 끌 때 자동 저장(Console에 "전장 배치 저장(…)" 줄). 사용자가 처음 저장했을 때 Layout.json에 안 남은 원인은 확정 못 함(일시정지 추정). 동물 크기는 seatSize를 따르지 않음. 오각형 칸은 `Sprites/Default` 셰이더 메시라 출시 빌드에서 분홍색이면 Always Included에 넣어야 함. 저장 없음. 29년차부터 그해 몬스터가 다 안 나옴.