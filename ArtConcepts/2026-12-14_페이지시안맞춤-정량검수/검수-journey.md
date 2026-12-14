# journey 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 48% (그림 20/69, 글자 30/36), 평균 닮음 0.555

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 1 | p#0.0 | chapter_art | 위치 34px, 닮음 0.37 |
| 2 | p#1.0 | sign_title | 닮음 0.46 |
| 3 | p#2.0 | icon_back | 크기 x0.80 |
| 4 | p#3.0 | icon_arrow_right | 위치 12px, 크기 x0.80 |
| 5 | p#4.0 | chapter_plate | 위치 48px, 닮음 0.29 |
| 6 | p#5.0 | nav_label | 닮음 0.46 |
| 7 | p#6.0 | tab_leaf_on | 위치 52px, 닮음 0.24 |
| 8 | p#7.0 | tab_leaf_off | 위치 20px, 크기 x0.80, 글자 위치 27px |
| 10 | p#9.0 | card_stage_open | 닮음 0.55 |
| 11 | p#9.1 | card_stage_open | 닮음 0.51 |
| 12 | p#9.2 | card_stage_open | 닮음 0.45 |
| 13 | p#10.0 | nav_glow | 닮음 0.45 |
| 14 | p#11.0 | card_stage_selected | 크기 x1.10, 닮음 0.47 |
| 17 | p#13.0 | card_stage_locked | 닮음 0.57 |
| 18 | p#13.1 | card_stage_locked | 닮음 0.54 |
| 19 | p#13.2 | card_stage_locked | 닮음 0.59 |
| 23 | p#15.0 | stars_3 | 위치 34px, 크기 x0.80, 닮음 0.49 |
| 24 | p#15.1 | stars_3 | 위치 37px, 크기 x0.80, 닮음 0.52 |
| 25 | p#15.2 | stars_3 | 위치 35px, 크기 x0.80, 닮음 0.49 |
| 40 | p#24.0 | panel_paper | 닮음 0.50 |
| 41 | p#25.0 | btn_wood_big | 닮음 0.36 |
| 42 | p#26.0 | stars_1 | 위치 45px, 닮음 0.55 |
| 43 | p#27.0 | 별 9/30 | 글자 크기 x0.70, 글자 위치 40px |
| 45 | p#29.0 | bar_fill_green | 위치 50px, 크기 x0.85 |
| 46 | p#30.0 | icon_chest | 위치 37px, 닮음 0.41 |
| 47 | p#30.1 | icon_chest | 위치 49px, 닮음 0.38 |
| 48 | p#30.2 | icon_chest | 위치 47px, 닮음 0.36 |
| 49 | p#31.0 | 10 | 글자 크기 x0.80 |
| 50 | p#31.1 | 20 | 글자 위치 17px |
| 51 | p#31.2 | 30 | 글자 크기 x0.75 |
| 52 | p#32.0 | panel_paper | 위치 64px, 닮음 0.05 |
| 53 | p#33.0 | tab_leaf_on | 위치 36px, 닮음 0.21 |
| 54 | p#34.0 | btn_paper_small | 닮음 0.57 |
| 55 | p#35.0 | icon_attack | 위치 27px, 닮음 0.39 |
| 58 | p#38.0 | btn_paper_small | 위치 49px, 닮음 0.36 |
| 59 | p#38.1 | btn_paper_small | 위치 44px, 닮음 0.33 |
| 60 | p#39.0 | icon_coin | 위치 51px, 닮음 0.28 |
| 61 | p#39.1 | icon_essence | 위치 26px, 닮음 0.44 |
| 64 | p#41.0 | btn_wood_arrow | 위치 49px, 닮음 0.20 |
| 66 | p#43.0 | icon_heart | 위치 38px, 닮음 0.43 |
| 68 | p#45.0 | animal_rabbit_scene | 위치 24px, 닮음 0.38 |
| 69 | p#46.0 | animal_tiger_scene | 위치 11px, 닮음 0.36 |
| 70 | p#47.0 | animal_goat_scene | 위치 24px, 닮음 0.43 |
| 71 | p#48.0 | animal_dragon_scene | 위치 38px, 닮음 0.33 |
| 72 | p#49.0 | top_bar | 닮음 0.42 |
| 84 | p#61.0 | nav_bar | 닮음 0.56 |
| 85 | p#62.0 | nav_glow | 닮음 0.41 |
| 86 | p#63.0 | nav_home | 닮음 0.53 |
| 87 | p#64.0 | nav_label | 위치 14px, 글자 위치 16px |
| 88 | p#65.0 | nav_traits | 닮음 0.47 |
| 90 | p#67.0 | nav_map | 닮음 0.42 |
| 91 | p#68.0 | nav_label | 닮음 0.56 |
| 92 | p#69.0 | nav_shop | 위치 13px, 닮음 0.43 |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
