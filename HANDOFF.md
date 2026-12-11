# HANDOFF

- 날짜: 2026-12-10
- 작업한 도구: Claude
- 한 일 (사용자 요청):
  - 충은 현상금 보스를 따라가지 않고 늘 한가운데로(대상 = 가운데 보스 또는 없음). 대신 두 자리 → 가운데 줄 위의 길 위 몬스터·현상금 보스를 모두 침(`RokRun.ClashLine`, 가운데 ×1 > 길 ×clashEdgeMult > 가장자리 ×clashSideMult). 숫자는 연결 모양으로 뜸(`clashHits`, Layout clashPathAt).
  - 밸런스: 그대로면 클리어 0%라 clashDamage 2·clashLineWidth .05·clashEdgeMult .75로 38.5%(simulations 16).
  - 받침대 빛: 여러 갈래 빛살 → 한 덩어리 그라데이션 번짐(연결 색 + 흰 속빛, 높이 예전 1/3쯤, Layout linkGlowBase·Width·Height, linkRay* 지움).
  - 앞서(12-09): 연결 간격·이을 조건, 육합 음양 구슬 춤, 연결 데미지 숫자 모양, 끌어 놓아 풀기, 모두 버튼 끄기, 몬스터 체력 막대, 카운트다운, 치명타, 리롤 10·20·30.
- 다음 할 일 (사용자): Play에서 받침대 빛 높이·진하기 확인(Layout.json linkGlow*·linkBeamAlpha 고쳐 저장하면 바로 반영). 쓰지 않는 `Resources/Art/field/battlefield.png` 지울지 알려 주기.
- 다음 할 일 (Claude): 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면 미확인(배치 모드는 라이선스 오류, 스크립트는 Unity csproj를 dotnet으로 빌드해 오류 0). 충 줄 연출(번개가 지나는 길 위 몬스터에 숫자)은 화면 미확인. "첫 현상금 보스를 약한 충 하나로 잡는다"는 이제 보스가 충 줄을 지날 때만 맞아 지켜지는지 미확인. 시뮬은 사람의 드래그 선택을 흉내 내지 못함. 저장 없음.
