# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 요청): 현상금 보스를 가운데가 아니라 **일반 몬스터 길**에 나오게 바꿈.
  - 규칙 `RokRun`: `bountyOn·bountyLap·bountyHp·bountyTime·bountyId` 등 길 위 현상금 보스 상태를 가운데 보스와 따로 둠. 올해 소환문에서 나와 30초에 한 바퀴(`WaveData.json` bountyLapSeconds). 자리 동물 일반 공격이 길 위 몬스터처럼 차례대로 치고, 충은 가운데 보스가 없으면 현상금 보스(연결 공격 대상 9)를 친다. 80마리 수에 안 셈, 치유 안 받음. 가운데 보스와 함께 있을 수 있음. 마지막 해는 현상금 보스도 끝나야 완주. 결과는 `bountyResult`.
  - 화면 `RokGame.Center.cs` DrawBounty: 길 위에 그림(키 `Layout.json` bountyHeight 115, 금빛 기운, 맞으면 붉게, 8초 남으면 깜빡). 머리 위에 남은 시간, 그 아래 금빛 체력 막대(DrawCenterBars). `RokGame.Trine.cs`: 충 번개·임팩트가 길 위 현상금 보스 자리로.
  - 보스 처치 알림에 지난 현상금 엽전이 잘못 뜰 수 있던 것도 바로잡음(보스 = "보스 처치", 현상금 = "현상금 +n").
  - 기록: `docs/DESIGN.md` 12-2, `AGENTS.md` 세 겹 전장 줄. 시뮬(`tools/sim/Program.cs`)도 현상금 결과·충 전환을 세게 고침.
- 다음 할 일 (사용자): Play에서 길 위 현상금 보스 크기·시간·체력 막대 위치, 충 번개가 움직이는 보스로 가는지 확인. 이전 확인 항목(현상금 버튼, 드래그 연결, 고급 몬스터 연출)과 안 쓰는 신수 코드·그림, `battlefield.png`·`tools/art/arena/` 삭제 여부도.
- 추가(2026-12-09): 삼합·육합 정면 보너스 — 친 고급 몬스터 칸이 연결 자리에서 15° 이내면 피해 ×1.2 (`RokRun.SlotAngle`, WaveData linkFacing*). DESIGN 12-2.
- 다음 할 일 (Claude): **시뮬 다시 돌리기**(현상금 보스가 일반 공격도 받아 쉬워졌을 수 있음 → bountyHp 조정, 정면 보너스 영향 확인), 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: 이번 작업은 dotnet·Unity가 없는 컴퓨터에서 해서 **컴파일·시뮬·화면 모두 미확인**. 저장 없음. 레벨 글자는 구슬이 닿기 전에 먼저 오름. 시뮬 기본 인자(SAVE_FROM=1)는 소환을 안 함 → `200 0 - 0` 또는 SAVE_FROM 지정.
