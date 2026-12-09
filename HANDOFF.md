# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 요청):
  - 연결 표시: 선·테두리 고리 없음 → 받침대 밑에서 위로 비추는 빛기둥 + 빛 웅덩이 + 불티, 늘 켜짐. 연결마다 고유 색(Layout linkTrineColors·linkClashColors·linkHarmonyColors, 크기 linkBeam*·linkEmber*). `RokGame.Links.cs`.
  - 신수·결계 소환 가능 표시는 회색 칸에만(동물 자리 테두리 없앰). `RokGame.Sacred.cs`.
  - 데미지 숫자: 같은 대상은 hitStagger(0.06초)씩 차례로 떠 아래에서 위로 쌓임. 치명타만 빨강, 나머지 노랑(Layout hitTop·hitBottom 5번 = 치명타).
  - 규칙: 평타 치명타(WaveData critChance 0.1·critMult 2), 왕부터 평타가 가운데 보스를 먼저 침(bossHitStage 2). 리롤 10·20·30…(rerollCost·rerollCostStep 10).
  - 다음 해 카운트다운: 몬스터 나오기 5초 전부터 나올 소환문 위에 메달(짙은 테두리·보라 원판·금테·크림 숫자, 마지막 1초 붉게). `RokGame.Countdown.cs`, Layout countdown*.
  - 전장 원판 그림 교체(사용자 새 그림, 배치 같아 좌표 그대로): `arena.png` = 원본, `arena_outer.png` = 같은 방식으로 가운데 비움. 원본은 `ArtConcepts/2026-12-09_전장원판교체/`.
  - 앞서: 신수·결계 바쳐 소환, 보스 타격감·메이플 숫자, 현상금 보스 버튼(DESIGN 12장).
- 다음 할 일 (사용자): Play에서 테두리 불·숫자 쌓임·카운트다운 메달 모양 확인(Layout.json 저장하면 Play 중 바로 반영).
- 다음 할 일 (Claude): **밸런스 다시 맞추기**(simulations 14: 기둥을 모아 열면 클리어 98~99.8%로 너무 쉬움), 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면 미확인(배치 모드는 라이선스 오류로 안 됨, 스크립트 컴파일은 Unity csproj를 dotnet으로 빌드해 오류 0 확인). 저장 없음.
