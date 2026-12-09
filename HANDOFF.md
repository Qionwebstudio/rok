# HANDOFF

- 날짜: 2026-12-09
- 작업한 도구: Claude
- 한 일 (사용자 요청): **보스 타격감 + 메이플 느낌 데미지 숫자** — `RokGame.Hits.cs`.
  - 데미지 숫자(메이플 느낌): 같은 대상 연타는 위로 쌓임(hitStack*), 글자 엇갈림·겹침(hitDigit*), 두 톤(hitTop·hitBottom, 위를 잘라 덮는 방식)+8방향 테두리, 튀어나옴→멈춤(hitHold)→솟으며 흐려짐. 일반 몬스터도 작게(hitMonsters). Shot에 몬스터 id 추가.
  - 보스 움찔: 맞는 순간 옆으로 튕기고 납작해졌다 돌아오며 붉게 번쩍(가운데 보스·길 위 현상금 보스 둘 다).
  - 체력 꼬리: 깎인 만큼 하얗게 남았다 0.35초 뒤 따라 줄어듦(HpBarTrail).
  - 규칙 `RokRun`: LinkShot·Shot에 dmg(들어간 피해), Shot에 bounty 추가.
  - **에디터 Play 중 Layout.json을 저장하면 바로 다시 읽음**(LayoutHotReload, 0.5초마다 확인). 숫자 `Layout.json` hit*·bossKick*·bossFlashSeconds·hpTrail*.
- 앞서 한 일(같은 날): 신수·결계를 동물을 바쳐 소환(`RokGame.Sacred.cs`, DESIGN 12장).
- 이어서 한 일: 연결 선 없앰 → 받침대 테두리에 연결마다 같은 색 불 고리(`RokGame.Links.cs` seatRim, 진하기 Layout linkLineAlpha·linkDimAlpha). 공격 번개는 그대로.
- 다음 할 일 (사용자): Play에서 숫자 크기·튀는 정도·보스 움찔 확인하고 Layout.json으로 다듬기. 신수·결계 칸 누르기 확인.
- 다음 할 일 (Claude): 시뮬 다시 돌리기(bountyHp, 정면 보너스, SACRED=1), 고급 몬스터·보스 전용 그림, 쏠림/태과 몬스터, 합성.
- 알려진 문제: dotnet·Unity가 없는 컴퓨터에서 작업해 **컴파일·시뮬·화면 모두 미확인**. 숫자는 OnGUI 글자라 글꼴은 기본 굵은 글꼴. 결계 감속 그림 보간 살짝 튈 수 있음. 저장 없음.
