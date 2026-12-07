# HANDOFF

- 날짜: 2026-12-07
- 작업한 도구: Claude
- 한 일 (사용자 요청 묶음):
  - 삼합: 세 자리 모두 성체부터 발동, 삼합마다 갖춰진 때부터 따로 3초. 번개 선 굵기 = 양 끝 동물 단계 배수 평균(`Layout.json` trineStageThick).
  - 소환 연출: 지지 카드에서 전장 동물로 경험치 구슬(`RokGame.Fx.cs`), 구슬이 닿을 때 등장·구슬 염주·진화가 바뀜. 진화 연출(금빛 기둥·발밑 고리·나선 반짝이).
  - 신수: 방합 가운데 왕 + 양옆 성체면 등장(가운데 고리 안 자기 방위), 자기 쪽 길 몬스터를 2초마다 모두 침(피해 0.3배). 그림은 천명록 신수(`Resources/Art/guardians/`), 연출 `RokGame.Guardian.cs`.
  - 리롤: 소환마다 2번 무료, 그다음 4종 같은 비용 3·5·7…. 리롤 전략이 너무 쉬워 몬스터 체력 증가율 1.11→1.115(`docs/simulations.md` 9).
  - 사용자가 Unity에서 저장한 전장 배치(`Layout.json`)와 번개 그림 `.meta` 함께 커밋. 컴파일 오류 0(에디터·빌드).
- 다음 할 일 (사용자): Play에서 구슬·진화·신수 등장·번개 굵기 확인. 신수 위치·크기는 `Layout.json` guardianRing·guardianHeight. 안 쓰는 `battlefield.png`·`tools/art/arena/`는 지울지 알려 주기.
- 다음 할 일 (Claude): 몬스터 밀도 5-1·해 길이 넘침, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면 미확인. 레벨 글자는 구슬이 닿기 전에 먼저 오름. 신수 새 그림 `.meta`는 Unity를 열면 생김. 오각형 칸은 `Sprites/Default` 셰이더 메시(출시 빌드 분홍이면 Always Included). 저장 없음. 29년차부터 그해 몬스터가 다 안 나옴.
