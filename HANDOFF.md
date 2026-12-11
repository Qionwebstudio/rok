# HANDOFF

- 날짜: 2026-12-11
- 작업한 도구: Claude (앞서 같은 날 Codex)
- 한 일 (Claude, 사용자 요청):
  - 동물 정보창(`RokGame.Info.cs`): 동물을 눌렀다 같은 자리에서 떼면 창, 땅(창 밖) 누르면 닫힘, 같은 동물 다시 누르면 닫힘. 머리 띠 오행 색·한자 원판·이름·Lv, 경험치 막대·다음 단계, 능력치 6칸(공격력·간격·초당 피해·마릿수·치명타·사거리), 특성(오행·연결·보스 평타·손 결계·저주). 고른 동물 받침대 밑에 은은한 빛. `RokRun.AttackGap` public.
  - 앞서: `battlefield.png` 게임에서 지움(보관함 사본), 충은 늘 가운데 + 줄 위 몬스터 침(simulations 16), 받침대 빛 낮은 한 덩어리 번짐.
- 한 일 (Codex): 화면별 페이지 시안 8장 보관, UI 조각 102개 `Resources/Art/ui/pages/`(shared·home·traits·element·element_alt·shop·onboarding·map·journey). 확인용 `ArtConcepts/2026-12-11_화면별페이지 시안/확인용-페이지에셋-분리모음.png`.
- 다음 할 일 (사용자): Play에서 동물 정보창 모양·위치 확인.
- 다음 할 일 (Claude): 페이지 UI 조각을 화면에 배치(`Resources.Load("Art/ui/pages/<폴더>/<이름>")`, 글자는 코드로). 고급 몬스터·보스 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면 미확인(스크립트는 csproj dotnet 빌드 오류 0). 정보창이 열린 채 버튼을 누르면 창도 닫힘(버튼은 그대로 눌림). 페이지 UI 조각은 글자·주변 배경이 붙어 있고 일부 카드에 이웃 가장자리. 충 줄로 첫 현상금 보스를 약한 충 하나로 잡는지 미확인. 저장 없음.
