# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 요청):
  - 연결 간격 삼합 5·충 2·육합 3초(WaveData trine/clash/harmonyInterval). 연결한 때부터 대상이 없어도 간격마다 연출(LinkShot target -1, 피해 없음). 충은 대상 없으면 가운데서 작게(clashIdleScale), 흔들림 없음.
  - 이을 조건: 충·육합 새끼부터, 삼합은 세 마리 모두 왕부터(trineMinStage 2, `RokRun.CanLink`, 드래그·모두 버튼 모두 적용).
  - 육합 새 연출 "음양 구슬 춤"(`RokGame.Harmony.cs`, Layout harmony*): 구슬 둘이 휘어 날아가 돌며 만나 피어나고, 대상 있으면 합쳐진 구슬이 날아가 터짐. 숫자는 닿을 때 뜸.
  - 밸런스: 삼합 한 번 피해 1 → 1.4로 클리어 39.8%(simulations 15).
  - 이어서: 연결 데미지 숫자 새 모양(고유 색·빛 테두리·기울기, Layout hitLinkScale·hitLinkTilt), 받침대 빛은 땅 밑에서 부채꼴로 짧게(linkRay*), 동물 끌어 빈 땅에 놓으면 연결 풀기(`RokRun.ClearLink`), 모두 버튼 다시 누르면 끄기(`ToggleAllLinks`), 일반 몬스터 체력 막대(monsterHp*).
  - 앞서(같은 날): 연결 표시 = 받침대 밑에서 비추는 빛기둥·불티(연결마다 고유 색), 신수·결계 표시는 회색 칸에만, 전장 원판 그림 교체, 카운트다운, 치명타·왕 보스 평타, 리롤 10·20·30, 데미지 숫자 쌓기.
- 다음 할 일 (사용자): Play에서 육합 구슬 춤·연결 빛기둥·카운트다운 모양 확인(Layout.json 저장하면 Play 중 바로 반영). 쓰지 않는 `Resources/Art/field/battlefield.png` 지울지 알려 주기.
- 다음 할 일 (Claude): 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: Unity 화면 미확인(배치 모드는 라이선스 오류, 스크립트는 Unity csproj를 dotnet으로 빌드해 오류 0). 시뮬은 사람의 드래그 선택을 흉내 내지 못함. 저장 없음.
