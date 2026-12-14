# shop_currency 정량 검수

- 합격 기준: 그림 위치 10px 이하·닮음 0.6 이상, 글자 크기 비 0.9~1.1·위치 10px 이하
- 결과: 합격률 46% (그림 22/67, 글자 24/33), 평균 닮음 0.639

| 번호 | 묶음 | 요소 | 문제 |
|---|---|---|---|
| 5 | p#1.3 | tab_pill_on | 크기 x1.15, 닮음 0.52 |
| 6 | p#2.0 | icon_star | 위치 10px, 크기 x1.15 |
| 8 | p#2.2 | icon_puzzle | 위치 64px |
| 9 | p#2.3 | icon_coin_stack | 닮음 0.59 |
| 15 | p#5.0 | 뽑기 판 | 위치 22px, 닮음 0.34 |
| 16 | p#6.0 | ribbon_title_blue | 닮음 0.30 |
| 18 | p#8.0 | chest_six_puzzles | 위치 19px, 닮음 0.45 |
| 19 | p#9.0 | badge_laurel | 위치 48px, 닮음 0.25, 글자 크기 x0.70, 글자 위치 45px |
| 21 | p#11.0 | icon_ad | 닮음 0.59 |
| 23 | p#13.0 | btn_blue_gold | 닮음 0.60 |
| 26 | p#16.0 | 엽전 교환 | 닮음 0.55 |
| 28 | p#18.0 | card_shop_item | 닮음 0.42 |
| 30 | p#18.2 | card_shop_item | 닮음 0.57 |
| 31 | p#19.0 | icon_coin_pile_s | 크기 x1.20, 닮음 0.57 |
| 32 | p#19.1 | icon_coin_pile_m | 위치 26px, 닮음 0.39 |
| 33 | p#19.2 | icon_coin_bag | 위치 44px, 닮음 0.36 |
| 34 | p#20.0 | 2,000 | 글자 크기 x0.80, 글자 위치 57px |
| 37 | p#21.0 | btn_green | 위치 26px, 닮음 0.36 |
| 40 | p#22.0 | icon_ad | 위치 31px, 크기 x0.85, 닮음 0.53 |
| 41 | p#22.1 | icon_droplet | 위치 18px |
| 43 | p#23.0 | 광고 보고 받기
( | 글자 크기 x1.15, 글자 위치 16px |
| 48 | p#25.0 | 보석 상점 | 닮음 0.60 |
| 52 | p#27.2 | card_shop_item | 닮음 0.53 |
| 53 | p#28.0 | icon_gem | 위치 15px, 닮음 0.45 |
| 54 | p#28.1 | icon_gem_pile | 위치 12px, 크기 x1.10, 닮음 0.51 |
| 55 | p#28.2 | icon_gem_chest | 위치 46px, 닮음 0.33 |
| 62 | p#31.0 | laurel_left | 위치 35px, 닮음 0.42 |
| 63 | p#32.0 | laurel_right | 위치 42px, 닮음 0.57 |
| 64 | p#33.0 | plaque_wood | 닮음 0.59 |
| 67 | top#1.2 | res_pill | 닮음 0.54 |
| 69 | top#2.1 | icon_coin2 | 크기 x1.15 |
| 70 | top#2.2 | icon_droplet | 위치 14px, 크기 x1.15 |
| 72 | top#3.1 | 재화 | 글자 크기 x1.15, 글자 위치 10px |
| 74 | top#4.0 | icon_plus_green | 위치 19px, 크기 x1.20 |
| 75 | top#4.1 | icon_plus_green | 크기 x1.20 |
| 76 | top#4.2 | icon_plus_green | 위치 16px, 크기 x1.20 |
| 77 | top#5.0 | btn_settings_round | 크기 x1.15 |
| 78 | nav#0.0 | nav5_bar | 닮음 0.28 |
| 79 | nav#1.0 | nav5_tile_off | 위치 16px, 닮음 0.59 |
| 80 | nav#1.1 | nav5_tile_off | 위치 15px |
| 81 | nav#1.2 | nav5_tile_off | 위치 17px |
| 82 | nav#1.3 | nav5_tile_off | 위치 15px |
| 83 | nav#1.4 | nav5_tile_off | 위치 15px |
| 84 | nav#3.0 | nav5_codex | 위치 23px, 크기 x0.85 |
| 85 | nav#3.1 | nav5_traits | 위치 18px |
| 86 | nav#3.2 | nav5_home | 위치 20px |
| 87 | nav#3.3 | nav5_shop | 위치 17px |
| 88 | nav#3.4 | nav5_quest | 위치 18px |
| 89 | nav#4.0 | 도감 | 글자 위치 12px |
| 90 | nav#4.1 | 특성 | 글자 위치 12px |
| 91 | nav#4.2 | 홈 | 글자 위치 12px |
| 92 | nav#4.3 | 상점 | 글자 위치 13px |
| 93 | nav#4.4 | 임무 | 글자 위치 13px |

닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다.
