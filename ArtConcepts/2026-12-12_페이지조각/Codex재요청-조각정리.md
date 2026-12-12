# Codex 재요청 — 페이지 조각 정리 (2026-12-12, Claude 작성)

2026-12-12에 받은 `Resources/Art/ui/meta/` 조각 128장을 Claude가 검사했다. 대부분 그대로 쓴다. 아래 항목만 다시 만들어 주면 된다.

## Claude가 이미 고친 것 (다시 하지 않아도 됨)
- 이웃 조각이 묻은 42장: 떨어진 덩어리를 지웠다. 전후 비교: `확인용-묻은조각지우기-전후.png`.
- 모든 조각의 투명 여백을 4px만 남기고 잘랐다. 크기와 9-slice 값은 `Resources/Art/ui/meta/pieces.json`에 다시 적었다(게임은 이 파일을 읽는다).

## 1. 빈 그림 (1장)
- `map/stars_0.png`: 완전히 투명하다. **빈 별 3개**(회색·어두운 금 테두리, `stars_3`과 같은 배치·크기)로 그린다.

## 2. 가장자리가 잘린 그림 (22장)
원본 시트에서 자를 때 칸 경계에 걸려 그림 일부가 잘렸다. 괄호 안이 잘린 쪽이다. **잘리지 않은 온전한 그림**으로 다시 저장한다. 그림 내용은 지금과 똑같이 둔다(그림체만 바꾸기 규칙: 더하거나 빼지 않기).
- home: `chapter_plate`(왼), `day_slot_locked`(아래), `portrait_hero`(아래), `stage_round`(아래 — 3번에서 크게 다시 그림)
- journey: `reward_node`(왼)
- map: `stars_3`(왼)
- shared: `nav_glow`(아래), `panel_paper_pinned`(아래)
- shop: `ribbon_gift`(왼·오른), `tab_shop_off`(왼)
- traits: `book_panel`(왼·위), `card_animal_on`(위), `icon_attack`(아래), `icon_health`(아래), `icon_speed`(아래), `skill_icon_fang`(아래), `stat_plate`(왼), `shrine_stage`·`shrine_stage_<5>`(왼·위 — 3번에서 크게 다시 그림)

## 3. 화면에 크게 쓰는데 너무 작은 그림 (해상도)
1080×1920 화면에서 크게 놓이는 조각이 300px대라 흐려진다. 아래 크기(긴 변) 이상으로 다시 만든다. 모양·배치는 지금 그림 그대로.
- `home/stage_round`: **900px**. 가운데 음양 무늬가 깨지지 않게 매끈한 원으로.
- `traits/shrine_stage_<wood/fire/earth/metal/water>`: **900px**, 5장. 지금은 다섯 장 모두 물 무대 복제본이다. 무대 모양은 같게 두고 **물 웅덩이·빛 색만 오행 색**으로 바꾼다(나무 초록·불 주황빨강·흙 황토·쇠 은백·물 파랑). `traits/shrine_stage`(공용)는 지우지 않는다.
- `element/element_wheel`: **700px**.
- `onboarding/title_plate`: **800px**.
- `journey/chapter_art`: **1024px**(가로 띠, 글자 없음).
- `shop/featured_panel`: **900px**, 9-slice(테두리 폭을 `조각목록.json`에 적는다).

## 지킬 것
- 저장 위치와 이름은 지금과 같다: `rok/Assets/Resources/Art/ui/meta/<폴더>/<이름>.png`(덮어쓰기). 생성 원본 시트는 `ArtConcepts/2026-12-12_페이지조각/`에 `원본-재요청-...png`로 따로 둔다.
- 글자·숫자 없음, 투명 배경, 여백 4~8px, 이웃 조각이 묻지 않게.
- 다시 만든 파일의 크기·9-slice 값을 `ArtConcepts/2026-12-12_페이지조각/조각목록.json`에 고쳐 적는다. `pieces.json`(Resources 안)은 Claude가 맞춘다.
- 넘기기 전에 다시 만든 것만 모은 확인용 그림(`확인용-재요청-모음.png`)을 남기고 HANDOFF "한 일"에 파일 목록을 적는다.
