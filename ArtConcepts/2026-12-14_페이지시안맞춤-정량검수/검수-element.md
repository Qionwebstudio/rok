# element 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 41% (그림 11/61, 글자 27/32), 평균 닮음 0.494

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 1 | p#0.0 | btn_paper_small | 닮음 0.48 |
| 2 | p#1.0 | icon_back | 닮음 0.56 |
| 3 | p#2.0 | btn_paper_small | 닮음 0.49 |
| 4 | p#3.0 | icon_help | 위치 59px, 닮음 0.38 |
| 5 | p#4.0 | sign_title | 닮음 0.46 |
| 6 | p#5.0 | nav_glow | 닮음 0.44 |
| 8 | p#7.0 | tab_element_wood | 위치 48px, 닮음 0.23 |
| 9 | p#7.1 | tab_element_fire | 닮음 0.38 |
| 10 | p#7.2 | tab_element_earth | 닮음 0.25 |
| 11 | p#7.3 | tab_element_metal | 위치 25px, 닮음 0.31 |
| 12 | p#7.4 | tab_element_water | 닮음 0.44 |
| 13 | p#8.0 | element_wheel | 닮음 0.32 |
| 14 | p#9.0 | animal_deer_wood | 닮음 0.57 |
| 15 | p#10.0 | animal_phoenix_fire | 위치 17px, 닮음 0.40 |
| 16 | p#11.0 | animal_goat_earth | 크기 x0.85, 닮음 0.57 |
| 17 | p#12.0 | animal_tiger_metal | 닮음 0.56 |
| 18 | p#13.0 | animal_dragon_water | 닮음 0.32 |
| 19 | p#14.0 | emblem_wood | 닮음 0.44 |
| 20 | p#15.0 | emblem_wood | 닮음 0.29 |
| 21 | p#16.0 | icon_lock | 위치 41px, 닮음 0.32 |
| 22 | p#17.0 | emblem_fire | 닮음 0.52 |
| 23 | p#18.0 | emblem_fire | 닮음 0.50 |
| 24 | p#19.0 | icon_lock | 위치 46px, 닮음 0.34 |
| 25 | p#20.0 | emblem_earth | 닮음 0.53 |
| 26 | p#21.0 | emblem_earth | 닮음 0.50 |
| 27 | p#22.0 | icon_lock | 위치 20px, 닮음 0.32 |
| 28 | p#23.0 | emblem_metal | 닮음 0.38 |
| 29 | p#24.0 | emblem_metal | 닮음 0.47 |
| 30 | p#25.0 | icon_lock | 위치 65px, 닮음 0.24 |
| 31 | p#26.0 | emblem_water | 위치 61px, 닮음 0.32 |
| 32 | p#27.0 | emblem_water | 닮음 0.34 |
| 33 | p#28.0 | icon_lock | 위치 46px, 닮음 0.29 |
| 34 | p#29.0 | 木 | 글자 크기 x0.75 |
| 41 | p#36.0 | panel_paper | 닮음 0.43 |
| 44 | p#39.0 | nav_glow | 위치 43px, 크기 x0.85, 닮음 0.56 |
| 48 | p#43.0 | panel_paper_pinned | 위치 18px, 닮음 0.36 |
| 50 | p#45.0 | 물결의 힘 | 글자 위치 42px |
| 51 | p#46.0 | Lv.2 → Lv. | 글자 크기 x1.20, 글자 위치 54px |
| 53 | p#48.0 | btn_paper_small | 위치 47px, 닮음 0.32 |
| 54 | p#49.0 | btn_paper_small | 닮음 0.31 |
| 56 | p#51.0 | icon_essence | 위치 16px, 닮음 0.58 |
| 57 | p#52.0 | 정수 40 | 글자 크기 x0.70, 글자 위치 57px |
| 58 | p#53.0 | btn_wood_arrow | 위치 41px, 닮음 0.35, 글자 위치 37px |
| 59 | p#54.0 | top_bar | 닮음 0.46 |
| 71 | p#66.0 | nav_bar | 닮음 0.57 |
| 72 | p#67.0 | nav_glow | 닮음 0.41 |
| 73 | p#68.0 | nav_home | 닮음 0.50 |
| 74 | p#69.0 | nav_label | 닮음 0.59 |
| 75 | p#70.0 | nav_traits | 닮음 0.29 |
| 76 | p#71.0 | nav_label | 닮음 0.47 |
| 77 | p#72.0 | nav_map | 위치 21px, 닮음 0.44 |
| 78 | p#73.0 | nav_label | 닮음 0.57 |
| 79 | p#74.0 | nav_shop | 닮음 0.46 |
| 80 | p#75.0 | nav_label | 크기 x1.10, 닮음 0.47 |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
