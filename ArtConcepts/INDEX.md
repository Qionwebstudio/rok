# 그림 보관함 목록

새 작업 폴더를 만들면 맨 아래에 한 줄씩 적는다. 형식: `폴더` · 만든 도구 · 내용 · 게임에 넣은 최종본 경로(있으면)

- `references/` · 천명록에서 가져옴(사용자 제공·Codex) · 화풍·캐릭터 기준 그림: `새끼12마리.png`, `성체12마리.png`, `왕12마리.png`, `영수12마리.png`(합본), `영수12마리/`(영수 12종 개별 원본 `*-spirit.png`), `rat/`(Codex 쥐 4단계) · 최종본 없음(새 게임에서 다시 정함). `외부게임참고/`(다른 게임 화면, 빌드·출시에 쓰지 않음)
- `천명록/` · 2026-12-04 Claude가 천명록 폴더에서 복사 · 천명록 그림 전체 사본. `보관함/`(천명록 ArtConcepts 작업 폴더들과 그 INDEX.md), `게임그림/Resources-Art/`(천명록 게임용 최종본), `게임그림/OriginalWeb-assets/`(웹판 그림) · 최종본 없음(쓸 것만 골라 `Resources/Art/`로)
- `2026-12-04_원형전장시안/` · 사용자 제공 + Claude 확인용 · 원형 전장 배경 `시안-원형전장-보라인장없음.png`(1536×1024, 몬스터 길 = 안쪽 주황 고리), `보라색 몬스터 소환 마법진.png`(1254×1254 투명), `확인용-마법진-몬스터-길위치.png`(길 타원·마법진·임시 몬스터 배치 확인) · 최종본 `Resources/Art/field/battlefield.png`(x 96~1440 잘라 1344×1024), `field/summon_circle.png`(512×371), 임시 몬스터 `enemies/imp·wisp·boar·warden.png`(천명록에서)
- `2026-12-04_명식판배치/` · Claude 확인용 · `미리보기-세로화면-전장명식판-1080x1920.png`(정보줄·전장·명식판·배속 버튼 배치, 소환문 크기를 子·丑·寅·午 자리에 겹쳐 확인) · 최종본 `Resources/Art/ui/board_frame.png`, `cell_wood·fire·earth·metal·water·empty.png`(천명록 `게임그림/Resources-Art/ui/four-pillars/` 명식판-바탕·명식칸에서 복사)
- `2026-12-04_원형전장시안/초원의 열두 별자리 아레나.png` · 사용자 제공(916×1717, 세로 전체 배경: 위 원형 전장 + 아래 풀밭) · 최종본 `Resources/Art/field/battlefield.png`로 교체(이전 1344×1024 전장을 대신함). 확인용 `2026-12-04_명식판배치/미리보기-새전장-명식판소환버튼-1080x1920.png`, `-1080x2400.png`(소환문 4자리·구슬·명식판·소환 버튼·배속). 소환 버튼 최종본 `Resources/Art/ui/summon_button.png`(천명록 `소환버튼.png`)
- `2026-12-04_명식판배치/미리보기-명식판-음양리롤-축소-1080x1920.png` · Claude 확인용 · 명식판 줄 너비 76%·세로 비율 0.6, 기둥 위 음양(해·달)·아래 리롤 버튼, 정보줄 엽전 · 최종본 `Resources/Art/ui/yang_button.png`, `yin_button.png`, `reroll_button.png`(천명록 `음양버튼-양·음`, `리롤버튼-열`)
- `2026-12-04_오행오각형/` · Codex 시안 · `시안-오행오각형-균등.png` · 최종본 `rok/Assets/Resources/Art/ui/five_elements_pentagon.png`
- `2026-12-04_오행오각형/시안-오행오각형-중심꼭짓점.png` · Codex 수정 시안 · 중심점에서 다섯 꼭짓점에 선 연결 · 최종본 `rok/Assets/Resources/Art/ui/five_elements_pentagon.png`
- `2026-12-04_오행오각형/미리보기-오행오각형-비율면적-20·쏠림·태과.png` · Claude 확인용 · 게임과 같은 꼭짓점 좌표로 그린 비율별 모습(모두 20% / 목 35% / 목 45% = 테두리에 꼭 맞음). 바탕 어둡게 + 오행 삼각형(가운데 점 기준 넓이 ∝ 비율) + 테두리 · 최종본 그대로 `rok/Assets/Resources/Art/ui/five_elements_pentagon.png`(좌표는 `Layout.json` pentagon*)
- `2026-12-05_유니티화면확인/` · 사용자 제공 · Unity 에디터 스크린샷(플레이 전 Game 창, 1080:1920) · 최종본 없음
- `2026-12-05_동물소환연결/` · Claude 확인용 · `확인용-새끼12마리-여백정리.png`(천명록 cubs 12마리 여백 6px 정리, 모두 왼쪽 보기), `미리보기-12자리-동물배치-구슬.png`(받침대 위 배치·좌우 뒤집기·구슬 앞뒤) · 최종본 `Resources/Art/animals/rat·ox·tiger·rabbit·dragon·snake·horse·goat·monkey·rooster·dog·pig.png`(천명록 `게임그림/Resources-Art/cubs/`에서)
- `2026-12-05_동물소환연결/` (추가) · Claude 확인용 · `확인용-4단계48마리-새끼성체왕영수.png`, `확인용-4단계48마리-조각제거·왼쪽보기.png`(왕 용·뱀·양 아래 옆칸 조각 제거, 성체 개·왕 쥐 좌우 뒤집어 왼쪽 보기), `미리보기-단계섞임-레벨표시-공명알림.png` · 최종본 `Resources/Art/animals/adult·king·spirit/<영어이름>.png`(천명록 adults·kings·spirits에서)
- `2026-12-05_명식판개편/` · 사용자 제공 · `참고-명식판-카드형-금동물·공명배지.png`(바꾸고 싶은 명식판 모습: 연월일시 기둥, 음양 배지, 오행 색 카드·한자·읽기·오행 도장, 지지 칸 금빛 동물, 공명 배지, 칸·줄·기둥·전체 리롤), Claude `미리보기-명식판-카드형-임시카드.png`(코드로 그린 임시 카드 확인용, 1080×1920) · Codex: UI 9개 원본·완성본·시안·전체 및 9분할 확인용 그림 보관, 최종본 rok/Assets/Resources/Art/ui/board/ (card_frame·card_gold_frame·stamp·badge_yang·badge_yin·resonance_badge·icon_cell·icon_row·icon_all). 첨부 2장 보관: 참고-명식판-금동물과선택카드.png·참고-명식판-공명과음양배지.png(User attachment 원본 유지). 금빛 쥐 시안은 사용자 변경 지시로 게임에 미사용.
