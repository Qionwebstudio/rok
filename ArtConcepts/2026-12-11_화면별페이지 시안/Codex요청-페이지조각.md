# Codex 요청: 바깥 화면 페이지 조각 다시 만들기 (2026-12-12)

## 왜 다시 만드나
지난번 `rok/Assets/Resources/Art/ui/pages/` 조각은 완성된 시안을 오려 낸 것이라 배경이 붙어 있고(투명 0~4%), 글자가 박혀 있고, 바탕 배경판이 없어 시안처럼 조립할 수 없다. 이번에는 **새로 그린 깨끗한 조각**을 받는다. 지난 조각은 지우지 말고 그대로 둔다(나중에 사용자에게 물어 정리).

## 기준 그림
- 시안: `ArtConcepts/2026-12-11_화면별페이지 시안/` 의 PNG 8장(1 홈, 2 수호동물 특성, 3 오행 특성, 4 상점, 5 첫 운명 기록, 6 지도, 7 여정 기록, 8 오행 특성 대체안).
- 분위기·색·재질(나무 간판, 종이 패널, 금테, 풀·덩굴)은 시안 그대로 살린다.
- **동물은 그리지 않는다.** 게임 동물 그림(`rok/Assets/Resources/Art/animals/`)을 Claude가 얹는다. 동물이 서는 받침·원판·연못 같은 무대만 그린다.
- 게임 이름 글자(천명록)도 그림에 넣지 않는다.

## 꼭 지킬 것
1. **글자·숫자 없음**: 버튼·간판·탭·카드에 글자, 숫자, 레벨, 가격을 넣지 않는다(빈 판). Claude가 코드로 쓴다.
2. **투명 배경(RGBA)**: 배경판을 뺀 모든 조각은 그 물건만 있고 바깥은 완전히 투명하게. 풀밭·종이·이웃 조각이 붙지 않게.
3. **늘이는 판은 9-slice**: 간판·패널·버튼·입력칸·막대는 가운데만 늘려도 테두리가 안 깨지게 모서리 장식을 네 귀퉁이에 모은다. 파일마다 테두리 폭(왼·오른·위·아래 px)을 `조각목록.json`에 적는다.
4. **크기 기준 1080×1920(세로 화면)**: 배경판은 1080×1920. 조각은 1080 화면에서 쓰는 크기 그대로(시안이 941 폭이니 약 1.15배). 아이콘은 128×128 이상, 긴 변 512px 이하.
5. **상태별 따로**: 눌림·선택·잠김이 다르면 파일을 따로 만든다(예: `tab_on`, `tab_off`).
6. 그림체는 AGENTS.md "그림 파일" 화풍(굵은 짙은 외곽선, 단순 색면, 작은 명암).

## 저장 위치·이름
- 게임용: `rok/Assets/Resources/Art/ui/meta/<폴더>/<이름>.png` (영어 소문자). 폴더: `shared`, `home`, `traits`, `element`, `shop`, `onboarding`, `map`, `journey`.
- 보관: 작업 폴더 `ArtConcepts/2026-12-12_페이지조각/`에 원본·시안·확인용을 두고 `ArtConcepts/INDEX.md`에 한 줄.
- `조각목록.json`: 파일마다 `{ "file": "...", "size": [w,h], "slice": [l,r,t,b] 또는 null, "use": "어디에 쓰는지" }`.
- 확인용: 모든 조각을 어두운 바탕에 모은 `확인용-페이지조각-모음.png`, 그리고 조각으로 홈 화면을 대충 맞춰 본 `확인용-홈-조각으로맞춤.png`.

## 만들 것

### shared (모든 페이지 공통)
- `top_bar`: 위 정보줄 나무 틀(9-slice). 칸 나눔 장식은 빼고 빈 판.
- `res_slot`: 재화 하나를 담는 작은 판(9-slice).
- 아이콘(투명): `icon_heart`, `icon_coin`(엽전), `icon_essence`(물방울 정수), `icon_plus`, `icon_settings`, `icon_back`(왼쪽 화살표), `icon_help`(물음표), `icon_arrow_right`, `icon_lock`, `icon_check`, `badge_red`(빨간 알림 점).
- 아래 메뉴: `nav_bar`(나뭇가지·덩굴 띠, 9-slice 가로), 아이콘 `nav_home`(집), `nav_traits`(두루마리), `nav_map`(지도), `nav_shop`(엽전 주머니) — 글자판 없이 그림만, `nav_label`(글자 얹을 빈 이름판), `nav_glow`(선택된 칸 뒤 금빛 번짐).
- 판: `sign_title`(위 걸린 큰 나무 간판, 밧줄 포함, 9-slice), `panel_paper`(종이 패널, 9-slice), `panel_paper_pinned`(못·핀 달린 종이 패널), `btn_wood_big`(큰 나무 버튼), `btn_wood_arrow`(오른쪽이 화살표 모양인 큰 나무 표지판 버튼 — 전투 시작), `btn_paper_small`(작은 종이 버튼), `btn_gold`(금빛 버튼 — 받기·강화), `bar_frame`·`bar_fill_green`·`bar_fill_gold`(진행 막대 틀·채움, 9-slice), `tab_leaf_on`·`tab_leaf_off`(잎 모양 탭).

### home (시안 1)
- `bg_home`: 1080×1920. 숲·궁궐·석등·풀밭만. 위 정보줄·간판·버튼·아래 메뉴·동물은 없음.
- `stage_round`: 가운데 원형 무대(금테 원판 + 태극 + 받침 5개, 동물 없이), 투명.
- 아이콘: `icon_mail`, `icon_quest`, `icon_codex`(도감 책), `icon_event`(등롱), 각 아이콘을 담는 `menu_tile`(종이 타일, 매달린 끈).
- `profile_frame`: 왼쪽 위 초상화 둥근 금테(초상화는 빈칸), `portrait_hero`: 청운 초상화(투명, 사람 캐릭터 그림체 유지).
- `chapter_plate`: 장 이름판(9-slice), `icon_tree`(작은 나무 장식).
- `icon_chest`(출석 상자), `day_slot_done`·`day_slot_gift`·`day_slot_locked`(출석 칸 3상태), `icon_scroll_quest`(오늘의 임무 두루마리).

### traits (시안 2)
- `bg_traits`: 숲·석등·바위만.
- `shrine_stage`: 가운데 돌 아치 + 연못 무대(동물 없이), 오행별 물빛이 다르면 5가지(`shrine_stage_wood/fire/earth/metal/water`).
- `card_animal_off`·`card_animal_on`: 12지 동물 카드 빈 틀(이름·오행 글자 없음, 동물 그림 칸 비움), `badge_element_<wood/fire/earth/metal/water>`(오행 동그라미 배지, 글자 없음 — 색과 무늬로).
- `stat_plate`: 능력치 판(9-slice), `icon_attack`(교차 검), `icon_health`(초록 하트), `icon_speed`(날개).
- `book_panel`: 고리 달린 책 패널(9-slice), `skill_row`·`skill_row_selected`(능력 줄), `skill_icon_fang`·`skill_icon_water`·`skill_icon_strength`(능력 아이콘, 잠김 아이콘은 shared `icon_lock` 겹쳐 씀), `level_pill`(Lv 표시용 작은 알약 판).

### element (시안 3, 대체안 8 참고)
- `bg_element`, `element_wheel`(오행 원판 — 글자·숫자 없이 다섯 칸 색과 무늬), `tab_element_<5>`·`tab_all`(빈 깃발 탭), `emblem_<5>`(오행 큰 문장), `detail_panel`(9-slice).

### shop (시안 4)
- `bg_shop`, `tab_shop_on`·`tab_shop_off`, `card_item`(상품 카드 빈 틀, 9-slice), `featured_panel`(추천 큰 판), `icon_chest_big`, `icon_material_<wood/fire/earth/metal/water>`(성장 재료 5종), `ribbon_gift`(무료 선물 띠).

### onboarding (시안 5, 생년월일시 입력)
- `bg_onboarding`, `title_plate`(큰 제목판, 글자 없음), `form_panel`(9-slice), `input_field`(빈 입력칸, 9-slice), `dropdown_arrow`, `pillar_card_empty`(사주 기둥 빈 카드 — 물음표도 빼고 빈칸), `pillar_card_back`(뒤집힌 카드), `mascot_scribe`(안내하는 붓·두루마리 소품, 동물 아님).

### map (시안 6)
- `bg_map`: 숲길 지도 바탕(길 포함, 칸 표시는 없음).
- `node_clear`·`node_current`·`node_locked`·`node_boss`(스테이지 칸 4상태, 번호 없음), `stars_0~3`(별 표시), `icon_chest_reward`, `book_detail`(아래 펼친 책 패널, 9-slice).

### journey (시안 7)
- `bg_journey`, `chapter_art`(장 그림 띠, 글자 없음), `card_stage_open`·`card_stage_locked`·`card_stage_selected`(9-slice), `boss_card`(9-slice), `reward_track`(보상 줄 바탕), `reward_node`·`reward_node_done`.

## 끝나면
`HANDOFF.md`의 "한 일"에 만든 폴더·개수, "알려진 문제"에 못 만든 것·애매한 것을 적고 커밋·push.
