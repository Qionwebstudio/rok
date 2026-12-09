# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 결정): **신수·결계를 동물을 바쳐 소환**하게 하고 신수를 다시 켬(`WaveData.json` guardianOn true).
  - 신수 조합식(사용자): 방합 가운데 딱 **왕** + 양옆 딱 **성체**, 세 마리를 바침. **영수는 바칠 수 없음**(사용자). 단계가 정확히 맞아야 함(Claude 해석).
  - 결계(Claude 제안): 대각선 칸 양옆 두 마리(丑寅 간·辰巳 손·未申 곤·戌亥 건)가 딱 성체. 효과 간 = 동북 길 감속 30%, 손 = 공격 간격 1/1.15, 곤 = 해마다 라이프 +1, 건 = 연결 피해 +20%.
  - 규칙 `RokRun`: CanSummonGuardian/SummonGuardian, CanSummonWard/SummonWard, Sacrifice(자리 비움), ClearCell(그 칸 고급 몬스터 처치), CellTaken(고급 몬스터가 안 나옴). 신수 피해 = 바친 세 마리 피해 합 × 0.5(guardianPower). 저장 필드 wards·guardianPower 추가.
  - 화면 새 파일 `RokGame.Sacred.cs`: 조합식이 맞으면 회색 칸이 금빛으로 깜빡이고 이름이 뜨며 바칠 자리에 테두리. 칸을 누르면 소환("현무 강림"). 결계는 그림이 없어 괘 한자(艮巽坤乾) + 오행 색 고리로 그림. 신수 그림·등장은 기존 `RokGame.Guardian.cs`.
  - 시뮬 `tools/sim/Program.cs`: `SACRED=1`이면 조합식이 맞는 대로 바침, 판당 신수·결계 수 출력.
  - 기록: `docs/DESIGN.md` 12장 신수·결계, `AGENTS.md` 조합 줄.
- 다음 할 일 (사용자): Play에서 회색 칸 누르기·결계 글자 크기·신수 위치 확인. 결계 그림이 필요하면 Codex에 요청(괘 인장 4장).
- 다음 할 일 (Claude): **시뮬 다시 돌리기**(bountyHp, 정면 보너스, SACRED=1로 신수·결계 수치), 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: dotnet·Unity가 없는 컴퓨터에서 작업해 **컴파일·시뮬·화면 모두 미확인**. 결계 감속은 규칙만 느려지고 몬스터 그림 보간은 기본 속도로 그려 살짝 튈 수 있음. 저장 없음. 시뮬 기본 인자(SAVE_FROM=1)는 소환을 안 함.
