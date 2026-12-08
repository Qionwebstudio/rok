# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 요청):
  - 현상금 보스를 버튼으로 부르게 바꿈: 소환 버튼 오른쪽 금빛 "현상금 n" 버튼. 5·15…55년마다 1번씩 쌓이고, 가운데가 비어 있을 때 누르면 나온다. `RokRun.SummonBounty`·`BountyReady`, `RokGame.Links.cs` DrawBountyButton.
  - 보스는 10년마다 자동. 그때 현상금 보스가 있으면 끝난 뒤 나온다(`bossPendingTier`). 마지막 해는 기다리는 보스까지 끝나야 완주.
  - 시뮬(부를 수 있으면 바로 부름): 기둥 안 열면 평균 52.7년, 보스 잡음 9.5/놓침 0.5로 전과 같음.
  - 그 전 작업(연결 드래그·세 겹 전장·라이프·엽전 기둥)은 `docs/DESIGN.md` 12장·`docs/simulations.md` 13.
- 다음 할 일 (사용자): Play에서 현상금 버튼 위치·크기, 드래그 연결·충 임팩트·고급 몬스터 연출 확인. 안 쓰는 신수 코드·그림(`RokGame.Guardian.cs`, `Art/guardians/`), `battlefield.png`·`tools/art/arena/`를 지울지 알려 주기.
- 다음 할 일 (Claude): 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면·에디터 컴파일 미확인(규칙은 시뮬로 컴파일됨). 저장 없음. 시뮬 기본 인자(기둥 모으기 SAVE_FROM=1)로 돌리면 소환을 안 함 → `200 0 - 0` 또는 SAVE_FROM 지정. 레벨 글자는 구슬이 닿기 전에 먼저 오름.
