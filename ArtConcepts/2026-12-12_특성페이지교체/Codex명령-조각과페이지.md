> **이 명령은 쓰지 않는다.** 2026-12-12 `ArtConcepts/2026-12-12_전체페이지-시안맞춤/Codex명령-전체페이지-시안맞춤.md`로 합쳤다.

# Codex에 붙여 넣을 명령 (2026-12-12, Claude 작성)

```
git pull 후 AGENTS.md와 HANDOFF.md를 읽고 시작해.
AGENTS.md "역할 분담"의 새 예외(바깥 페이지 조립)대로, 이번에는 그림 조각을 만들고 Pages.json으로 페이지 조립까지 해.
C# 코드(*.cs)는 고치지 말고, Pages.json 기능으로 안 되는 건 HANDOFF "다음 할 일"에 Claude 몫으로 적어.

[1] 아까 멈춘 작업 이어서: 홈·상점 페이지를 시안과 최대한 똑같이 다시 맞추기
- 기준 시안: ArtConcepts/2026-12-12_페이지교체-홈상점/원본시안/ (원본-홈, 원본-상점추천, 원본-상점일일, 원본-상점재화)
- 지금 배치: rok/Assets/Resources/Pages.json의 home, shop, shop_daily, shop_currency
- 미리보기: powershell -File tools/art/page_preview.ps1 <rok 폴더> <페이지 이름> <출력.png>
- 시안과 미리보기를 나란히 놓고 위치·크기·겹침 순서를 맞춰.
- 상점 추천: 진열 장면(shop2/shop_scene_tall)을 뒤판·계산대 앞판 두 조각으로 나눠서, 상인이 시안처럼 계산대 뒤에 서게 해.
- 동물·상인은 AGENTS 규칙대로 게임 동물 그림(rok/Assets/Resources/Art/animals/)을 쓴다. 상인은 게임 돼지 그림.
- 비교 그림 저장 위치: ArtConcepts/2026-12-12_페이지교체-홈상점/비교-<페이지>-시안대조.png

[2] 특성 페이지: 조각 만들고 바로 페이지까지
- ArtConcepts/2026-12-12_특성페이지교체/Codex요청-특성페이지.md 요청서대로 조각을 만들어.
  - 저장: rok/Assets/Resources/Art/ui/meta/traits2/
  - 조각목록.json, 확인용 그림 3장도 만들어.
- 만든 조각은 pieces.json에 크기·9-slice를 추가해.
  - 형식은 기존 항목과 같게. slice 순서는 [l, r, t, b].
  - 조각 둘레의 투명 여백은 4px로 잘라.
- Pages.json 조립
  - traits(목록)를 새 시안 왼쪽 화면대로 다시 만들고, trait_detail(상세) 페이지를 새로 만들어.
  - 목록의 동물 카드 12장은 모두 go: "trait_detail"(지금은 어느 카드든 쥐 상세가 떠도 된다).
  - 상세의 "목록으로"는 go: "back".
  - 상세는 위 정보줄 없이(top: false), 아래 메뉴는 특성을 밝혀(navAs: "traits").
  - 목록 화면 위 정보줄은 배경에 맞으면 bareTop: true.
  - 동물은 게임 동물 그림을 쓰고, 미보유 동물은 tint로 어둡게. 스킬은 모양만(가짜 이름).
  - 글자·숫자는 가짜 값. 글꼴(주아체)에 없는 기호 · × → ₩ 와 한자는 쓰지 마. 가운뎃점은 띄어쓰기 두 칸, 곱하기는 x, 가격은 "원".
- 비교 그림 저장 위치: ArtConcepts/2026-12-12_특성페이지교체/비교-특성목록-시안대조.png, 비교-특성상세-시안대조.png

[3] 정리
- ArtConcepts/2026-12-12_전장명식판UI시안/(커밋 안 된 전투 화면 시안 4장)을 ArtConcepts/INDEX.md에 한 줄 적고 같이 커밋해.
- HANDOFF.md를 갱신하고(15줄 이내), 커밋·push 해.
```
