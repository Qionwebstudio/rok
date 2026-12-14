# map 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 57% (그림 31/71, 글자 29/34), 평균 닮음 0.581

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 6 | p#5.0 | tab_leaf_on | 위치 48px, 닮음 0.45 |
| 7 | p#6.0 | stars_1 | 위치 36px, 크기 x0.85 |
| 8 | p#7.0 | 9/30 | 글자 위치 25px |
| 13 | p#12.0 | animal_goat_scene | 위치 16px, 크기 x0.85 |
| 14 | p#13.0 | animal_phoenix_scene | 닮음 0.57 |
| 17 | p#16.0 | icon_chest_reward | 닮음 0.38 |
| 18 | p#17.0 | node_clear | 위치 49px, 닮음 0.24 |
| 19 | p#18.0 | node_clear | 위치 40px, 닮음 0.22 |
| 20 | p#19.0 | node_clear | 위치 14px, 닮음 0.19 |
| 21 | p#20.0 | nav_glow | 닮음 0.40 |
| 22 | p#21.0 | node_current | 위치 19px, 크기 x0.80, 닮음 0.47 |
| 23 | p#22.0 | node_locked | 닮음 0.26 |
| 24 | p#23.0 | node_locked | 위치 17px, 닮음 0.23 |
| 25 | p#24.0 | node_locked | 닮음 0.33 |
| 26 | p#25.0 | node_locked | 닮음 0.40 |
| 27 | p#26.0 | node_locked | 닮음 0.36 |
| 28 | p#27.0 | node_boss | 닮음 0.35 |
| 39 | p#38.0 | tab_leaf_on | 위치 35px, 닮음 0.24 |
| 40 | p#39.0 | tab_leaf_off | 크기 x1.10, 닮음 0.46, 글자 위치 13px |
| 41 | p#40.0 | book_detail | 닮음 0.57 |
| 42 | p#41.0 | 2-4 · 오래된  | 글자 위치 37px |
| 43 | p#42.0 | nav_label | 닮음 0.47 |
| 44 | p#43.0 | panel_paper | 닮음 0.38 |
| 45 | p#43.1 | panel_paper | 위치 11px, 닮음 0.29 |
| 46 | p#43.2 | panel_paper | 닮음 0.23 |
| 47 | p#44.0 | icon_attack | 위치 30px, 닮음 0.55 |
| 48 | p#44.1 | icon_attack | 위치 32px, 닮음 0.55 |
| 50 | p#45.1 | 내 전투력 | 글자 위치 15px |
| 52 | p#47.0 | 1,350 | 글자 위치 15px |
| 53 | p#48.0 | nav_label | 닮음 0.56 |
| 60 | p#55.0 | icon_heart | 위치 34px, 닮음 0.58 |
| 62 | p#57.0 | icon_check | 닮음 0.57 |
| 63 | p#58.0 | icon_check | 위치 35px, 닮음 0.44 |
| 64 | p#59.0 | icon_check | 닮음 0.48 |
| 70 | p#65.0 | animal_boar_scene | 닮음 0.39 |
| 72 | p#67.0 | animal_snake_card | 위치 10px, 닮음 0.36 |
| 73 | p#68.0 | emblem_water | 닮음 0.58 |
| 74 | p#69.0 | animal_goat_scene | 닮음 0.24 |
| 76 | p#71.0 | top_bar | 닮음 0.35 |
| 89 | p#84.0 | nav_glow | 닮음 0.44 |
| 92 | p#87.0 | nav_traits | 닮음 0.59 |
| 94 | p#89.0 | nav_map | 닮음 0.52 |
| 95 | p#90.0 | nav_label | 닮음 0.44 |
| 97 | p#92.0 | nav_label | 닮음 0.59 |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
