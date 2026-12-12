# HANDOFF

- 날짜: 2026-12-12
- 작업한 도구: Claude (앞서 같은 날 Codex: 페이지 조각 128장 `Resources/Art/ui/meta/`)
- 한 일 (Claude): 조각 정리 — 이웃 조각 묻은 42장 지움, 모든 조각 투명 여백 4px로 자름, 크기·9-slice를 `Resources/Art/ui/meta/pieces.json`에(res_slot·nav_label·panel_paper·detail_panel 테두리 값은 좌우 같게 바로잡음, nav_traits 오른쪽 조각 잘라 냄). 전후 `ArtConcepts/2026-12-12_페이지조각/확인용-묻은조각지우기-전후.png`.
- 한 일 (Claude): 페이지 뼈대 — `Scripts/Pages/RokPages.cs`(uGUI, 1080 기준 가로 맞춤, 안전영역, 배경 꽉 채움, 위 정보줄·아래 메뉴·페이지 이동·뒤로, Play 중 `Pages.json` 저장하면 다시 그림). 게임 시작이 홈 페이지로 바뀜 → "전투 시작"을 누르면 전투(바로 전투는 `Pages.json` startPage "battle"). 홈은 시안대로 조립(동물은 게임 그림: 쥐 영수·소·호랑이·용·양 성체), 나머지 6페이지는 배경+제목+"준비 중". 글꼴 주아체 `Resources/Fonts/jua.ttf`(OFL). 미리보기 `ArtConcepts/2026-12-12_페이지조각/미리보기-홈-페이지조립.png`, 도구 `tools/art/page_preview.ps1`·`piece_clean.cs`.
- 다음 할 일 (Codex): `ArtConcepts/2026-12-12_페이지조각/Codex재요청-조각정리.md` — 빈 `stars_0`, 가장자리 잘린 22장, 크게 다시(stage_round·shrine_stage 5색·element_wheel·title_plate·chapter_art·featured_panel).
- 다음 할 일 (사용자): Play로 홈 확인(배치·글자 크기·누르기). 숫자는 `Pages.json`에서 바로 고침.
- 다음 할 일 (Claude): 홈 확인 뒤 지도 → 수호동물 특성 → 오행 → 상점 → 여정 → 첫 운명 기록 순서로 조립. 전투에서 홈으로 돌아오기. 전투 명식판 그림체 시안 4가지(`ArtConcepts/2026-12-12_전장명식판UI시안/`) 평가.
- 알려진 문제: Unity 화면 미확인(합성 미리보기와 dotnet 빌드 오류 0만 확인). JsonUtility가 Pages.json 빈 칸에 기본값(scale 1·py .5·n 1)을 넣는다고 보고 짰음 — 조각이 모두 아래로 붙거나 사라지면 이것부터 의심. 홈 원판 음양 무늬는 저해상도(재요청 중). 글자는 uGUI 기본 Text(나중에 TextMeshPro).
