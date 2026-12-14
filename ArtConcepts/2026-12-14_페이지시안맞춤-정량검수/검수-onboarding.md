# onboarding 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 55% (그림 14/47, 글자 33/38), 평균 닮음 0.546

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 1 | p#0.0 | btn_paper_small | 닮음 0.58 |
| 2 | p#1.0 | icon_back | 위치 58px, 닮음 0.52 |
| 3 | p#2.0 | btn_paper_small | 닮음 0.51, 글자 위치 29px |
| 5 | p#4.0 | title_plate | 닮음 0.25, 글자 못 찾음 |
| 6 | p#5.0 | nav_label | 닮음 0.55 |
| 7 | p#6.0 | form_panel | 닮음 0.47 |
| 8 | p#7.0 | input_field_alt | 위치 53px, 닮음 0.25 |
| 9 | p#8.0 | tab_leaf_on | 위치 20px, 닮음 0.41 |
| 10 | p#8.1 | tab_leaf_on | 위치 29px, 닮음 0.40 |
| 11 | p#9.0 | tab_leaf_on | 위치 24px, 닮음 0.38 |
| 12 | p#9.1 | tab_leaf_on | 위치 24px, 닮음 0.37 |
| 13 | p#10.0 | input_field | 위치 27px, 닮음 0.39, 글자 크기 x0.70, 글자 위치 40px |
| 14 | p#11.0 | input_field_alt | 닮음 0.56 |
| 17 | p#12.0 | btn_gold | 닮음 0.55 |
| 18 | p#13.0 | btn_paper_small | 닮음 0.57 |
| 19 | p#14.0 | input_field_alt | 크기 x0.80 |
| 21 | p#16.0 | input_field_alt | 닮음 0.60 |
| 22 | p#16.1 | input_field_alt | 닮음 0.60 |
| 23 | p#17.0 | input_field_alt | 크기 x0.80 |
| 25 | p#19.0 | input_field | 위치 49px, 닮음 0.34, 글자 위치 30px |
| 26 | p#20.0 | panel_paper_pinned | 닮음 0.54 |
| 27 | p#21.0 | tab_leaf_on | 닮음 0.39 |
| 28 | p#22.0 | tab_leaf_off | 위치 36px, 크기 x0.80, 닮음 0.57 |
| 29 | p#22.1 | tab_leaf_off | 닮음 0.47 |
| 30 | p#22.2 | tab_leaf_off | 닮음 0.42 |
| 31 | p#22.3 | tab_leaf_off | 위치 55px, 닮음 0.55 |
| 32 | p#23.0 | pillar_card_empty | 닮음 0.47 |
| 35 | p#23.3 | pillar_card_empty | 닮음 0.51 |
| 40 | p#25.0 | input_field_alt | 닮음 0.41 |
| 41 | p#26.0 | btn_wood_arrow | 위치 52px, 닮음 0.24, 글자 위치 35px |
| 44 | p#29.0 | dropdown_arrow | 닮음 0.60 |
| 49 | p#31.0 | dropdown_arrow | 크기 x1.15 |
| 50 | p#32.0 | animal_rat_scribe | 닮음 0.56 |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
