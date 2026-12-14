# shop_daily 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 53% (그림 29/74, 글자 30/38), 평균 닮음 0.66

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 1 | p#0.0 | shop_scene_strip | 닮음 0.40 |
| 4 | p#2.1 | tab_pill_on | 닮음 0.45 |
| 9 | p#3.2 | icon_puzzle | 위치 54px, 닮음 0.53 |
| 10 | p#3.3 | icon_coin_stack | 닮음 0.54 |
| 17 | p#7.0 | ribbon_title_blue | 닮음 0.53 |
| 28 | p#12.0 | puzzle_rat_face | 크기 x1.10 |
| 29 | p#12.1 | puzzle_pig_face | 크기 x1.10 |
| 37 | p#15.0 | pill_limit | 닮음 0.59 |
| 38 | p#15.1 | pill_limit | 닮음 0.58 |
| 39 | p#15.2 | pill_limit | 닮음 0.59 |
| 40 | p#16.0 | pill_limit | 닮음 0.60 |
| 41 | p#16.1 | pill_limit | 닮음 0.59 |
| 42 | p#16.2 | pill_limit | 닮음 0.59 |
| 46 | p#18.0 | btn_blue_gold | 크기 x1.10, 닮음 0.58 |
| 51 | p#19.2 | icon_gem | 위치 11px, 크기 x0.80, 닮음 0.59 |
| 52 | p#20.0 | icon_ad | 크기 x1.10 |
| 53 | p#20.1 | icon_coin2 | 크기 x1.25 |
| 54 | p#20.2 | icon_gem | 크기 x0.85 |
| 61 | p#23.0 | 광고 보고 받기
( | 글자 크기 x1.15 |
| 62 | p#24.0 | laurel_left | 닮음 0.43 |
| 63 | p#25.0 | pill_refresh | 닮음 0.58 |
| 64 | p#26.0 | icon_refresh | 닮음 0.54 |
| 68 | p#30.0 | tag_pill | 위치 24px, 닮음 0.28 |
| 69 | p#31.0 | laurel_right | 닮음 0.42 |
| 70 | p#32.0 | panel_gacha | 위치 38px, 닮음 0.21 |
| 71 | p#33.0 | ribbon_title_blue | 닮음 0.36 |
| 72 | p#34.0 | tag_pill | 크기 x1.15, 닮음 0.55, 글자 크기 x1.25 |
| 73 | p#35.0 | chest_animal_puzzles | 위치 22px, 닮음 0.21 |
| 76 | top#1.2 | res_pill | 닮음 0.54 |
| 78 | top#2.1 | icon_coin2 | 크기 x1.15 |
| 79 | top#2.2 | icon_droplet | 위치 14px, 크기 x1.15 |
| 81 | top#3.1 | 재화 | 글자 크기 x1.15, 글자 위치 10px |
| 83 | top#4.0 | icon_plus_green | 위치 19px, 크기 x1.20 |
| 84 | top#4.1 | icon_plus_green | 크기 x1.20 |
| 85 | top#4.2 | icon_plus_green | 위치 16px, 크기 x1.20 |
| 86 | top#5.0 | btn_settings_round | 크기 x1.15 |
| 87 | nav#0.0 | nav5_bar | 닮음 0.29 |
| 88 | nav#1.0 | nav5_tile_off | 위치 15px, 닮음 0.57 |
| 89 | nav#1.1 | nav5_tile_off | 위치 16px |
| 90 | nav#1.2 | nav5_tile_off | 위치 17px |
| 91 | nav#1.3 | nav5_tile_off | 위치 15px |
| 92 | nav#1.4 | nav5_tile_off | 위치 15px |
| 93 | nav#3.0 | nav5_codex | 위치 23px, 크기 x0.85 |
| 94 | nav#3.1 | nav5_traits | 위치 18px |
| 95 | nav#3.2 | nav5_home | 위치 20px |
| 96 | nav#3.3 | nav5_shop | 위치 16px |
| 97 | nav#3.4 | nav5_quest | 위치 18px |
| 98 | nav#4.0 | 도감 | 글자 위치 12px |
| 99 | nav#4.1 | 특성 | 글자 위치 12px |
| 100 | nav#4.2 | 홈 | 글자 위치 12px |
| 101 | nav#4.3 | 상점 | 글자 위치 13px |
| 102 | nav#4.4 | 임무 | 글자 위치 13px |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
