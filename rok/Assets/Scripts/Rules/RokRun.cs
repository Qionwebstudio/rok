using System;
using System.Collections.Generic;

// 규칙 클래스: UnityEngine을 참조하지 않는다. 게임 상태와 규칙은 모두 여기에 둔다.
namespace Rok
{
    // 웨이브 밸런스 숫자 (Resources/WaveData.json)
    [Serializable]
    public sealed class WaveData
    {
        public float tick = 0.1f;          // 고정 틱(초)
        public int years = 60;             // 60라운드 = 육십갑자 한 바퀴
        public int lossCount = 80;         // 길 위 몬스터가 이 수를 넘으면 패배
        public float firstDelay = 2f;      // 해가 바뀐 뒤 첫 몬스터가 나오기까지(초)
        public float waveSeconds = 30f;    // 한 해(웨이브) 길이(초), 끝나면 자동으로 다음 해
        public float spawnInterval = 0.8f; // 마법진에서 몬스터가 나오는 간격(초)
        public int baseCount = 10;         // 1년차 몬스터 수
        public int countPerYear = 1;       // 해마다 늘어나는 몬스터 수
        public float lapSeconds = 20f;     // 몬스터가 원형 길을 한 바퀴 도는 시간(초)
        public int kinds = 4;              // 몬스터 종류 수 (해마다 돌아가며 나옴)
        public int startPillars = 2;       // 처음 열린 명식 기둥 수 (최대 4, 왼쪽부터 차례로 열림)
        // 엽전 (임시 숫자: simulations.md 8번). 소환 횟수 제한 없이 엽전이 모이면 언제든 소환한다.
        public int summonCost = 30;        // 소환 1번 비용
        public int startCoins = 30;        // 시작 엽전 (첫 소환 1번)
        public int incomeBase = 1;         // 해마다 들어오는 엽전
        public int incomeStepYears = 10;   // 이 햇수마다 수입 +1
        public int killCoins = 1;          // 몬스터 1마리 잡을 때마다 엽전
        // 리롤 4종(칸·기둥·줄·전체)은 비용이 모두 같다(2026-12-07 사용자 요청). 칸·줄은 60갑자 음양 짝을 지키며 지금과 다른 글자로 바꾼다.
        // 소환할 때마다 처음 freeRerolls번은 무료, 그다음부터 rerollCost + rerollCostStep × (유료로 한 번 수)로 점점 비싸진다.
        public int freeRerolls = 2;
        public int rerollCost = 10;        // 첫 유료 리롤 (2026-12-09 사용자 요청: 3 → 10, 패널티를 훨씬 크게)
        public int rerollCostStep = 10;    // 유료 리롤 한 번 더 할 때마다 늘어나는 비용 (2 → 10: 10·20·30…)
        // 3·4번째 기둥은 엽전으로 연다 (2026-12-09 사용자 결정: 싸지 않게, 빨리 여는 것도 실력). 왼쪽부터 차례로.
        public int[] pillarCosts = { 200, 500 };

        // 라이프 (2026-12-09 사용자 결정): 0이면 패배.
        public int startLife = 15;
        public float overflowLifeSeconds = 1f; // 길 위 몬스터가 lossCount를 넘는 동안 이 간격마다 라이프 1

        // 몬스터 체력 (임시: simulations.md 5번)
        public float monsterHp = 9f;      // 1년차 체력
        public float monsterHpGrowth = 1.1f; // 해마다 곱해지는 배수

        // 동물 공격 (게임이 만든 규칙). 자리마다 동물 1마리가 대표로 공격한다.
        public float attackInterval = 0.8f; // 공격 간격(초)
        public float attackRange = 0.042f;  // 사거리(길 한 바퀴 비율). 자리 각도에서 앞뒤로 이만큼 (0.042 = 자리 하나 폭, 눈앞만)
        public float baseDamage = 10f;
        public float countBonus = 0.1f;     // 그 자리 동물 1마리 늘 때마다 +10%
        public float levelBonus = 0.15f;    // 레벨 1 오를 때마다 +15%
        public float[] stageDamage = { 1f, 1.5f, 2.2f, 3.2f }; // 새끼·성체·왕·영수 배수
        // 2026-12-09 사용자 요청: 왕부터는 평타가 가운데 보스까지 닿는다(보스가 있으면 보스를 먼저 친다).
        public int bossHitStage = 2;        // 이 단계부터 평타로 보스를 친다 (2 = 왕, 99 = 끔)
        public float critChance = 0.1f;     // 평타 치명타 확률
        public float critMult = 2f;         // 치명타 피해 배수

        // 레벨·경험치 (자리마다). 소환할 때 그 지지 자리에 경험치가 쌓인다.
        public int expPerAnimal = 10;       // 동물 1마리 소환 경험치
        public int expNeedBase = 5;         // 레벨 1→2에 필요한 경험치
        public int expNeedStep = 1;         // 레벨마다 늘어나는 필요 경험치
        public int maxLevel = 20;
        public int[] stageLevels = { 1, 5, 13, 20 }; // 이 레벨부터 새끼·성체·왕·영수

        // 공명 경험치 배수: 한 번 소환할 때 공명 기둥(천간·지지 같은 오행)이 2·3·4개면 확률에 따라 배수.
        // resMultN[i]가 나올 확률 = resWeightN[i] / 합. 공명 0~1개는 ×1.
        public int[] resMult2 = { 2, 3, 5 };   public int[] resWeight2 = { 60, 30, 10 };
        public int[] resMult3 = { 3, 5, 10 };  public int[] resWeight3 = { 50, 35, 15 };
        public int[] resMult4 = { 5, 10, 20 }; public int[] resWeight4 = { 50, 35, 15 };

        // 연결: 삼합·충·육합 (지지 관계는 전통, 연결·공격 대상은 게임이 만든 규칙, 2026-12-09 사용자 결정).
        // 플레이어가 동물끼리 잇고, 한 동물은 연결 하나만. 연결마다 따로 이어진 때부터 linkInterval초마다 쏜다.
        // 삼합·육합 → 회색 칸 고급 몬스터, 충 → 가운데 보스. 피해 = 연결된 동물 한 번 공격 피해 합 × 배수.
        public float linkInterval = 3f;    // 아래 종류별 간격이 0이면 이 값
        public float trineInterval = 5f, clashInterval = 2f, harmonyInterval = 3f; // 2026-12-09 사용자 요청
        public int trineMinStage = 2;      // 삼합: 세 마리 모두 이 단계 이상이어야 이을 수 있다 (2 = 왕, 2026-12-09 사용자 요청)
        public int clashMinStage = 0;      // 충·육합: 0 = 새끼부터
        public int harmonyMinStage = 0;
        public float trineDamage = 1f, clashDamage = 1f, harmonyDamage = 1f;
        // 충의 선(2026-12-09 사용자 요청): 선이 길을 지나는 너비(자리 각도에서 앞뒤 길 비율), 길 위 피해 배수(가운데 = 1),
        // 선 가장자리 배수(선 한복판 = 1)
        public float clashLineWidth = 0.03f, clashEdgeMult = 0.4f, clashSideMult = 0.6f;
        // 정면 보너스(2026-12-09): 삼합·육합이 친 고급 몬스터 칸이 연결 동물 자리에서 이 각도 이내면 피해 배수.
        // 못 치는 연결은 만들지 않고(거리 제한 없음), 고급 몬스터가 나온 쪽에 맞는 연결로 바꿀 이유만 준다.
        public float linkFacingAngle = 15f, linkFacingBonus = 1.2f;
        public int startLinks = -1;        // 시작 연결: -1 없음(사용자 결정: 플레이어가 드래그해야만 이어진다), 0 모두 삼합, 1 모두 충, 2 모두 육합

        // 고급 몬스터 (회색 8칸, 움직이지 않음). eliteStartYear부터 해마다 1 + (해-시작)/eliteStepYears 마리가 빈 칸에 랜덤하게.
        // 종류: 0 치유(eliteHealInterval초마다 길 위 몬스터 체력을 최대의 eliteHealPct만큼), 1 수호(길 위 몬스터가 받는 피해 -eliteArmor씩),
        // 2 저주(그 칸 방향 eliteCurseAngle도 안의 동물 공격 간격 +eliteCurse씩). 여럿이면 더하고 상한이 있다.
        public int eliteStartYear = 20;
        public int eliteStepYears = 10;
        public float eliteHpMult = 5f;    // 체력 = 그해 일반 몬스터 체력 × 이 값
        public int eliteCoins = 10;        // 잡으면 엽전
        public float eliteHealInterval = 3f, eliteHealPct = 0.05f;
        public float eliteArmor = 0.2f, eliteArmorMax = 0.6f;
        public float eliteCurse = 0.5f, eliteCurseMax = 1.5f, eliteCurseAngle = 45f;

        // 보스 (가운데 음양 문양): bossEvery년마다 보스가 자동으로 나온다. 충으로만 칠 수 있다.
        // 현상금 보스(중간 보스, 잡으면 엽전)는 플레이어가 버튼으로 부른다(2026-12-09 사용자 요청):
        // bountyOffset년, bountyOffset + bossEvery년…마다 한 번씩 부를 수 있게 되고, 안 부른 것은 쌓인다.
        // 현상금 보스는 일반 몬스터 길(올해 소환문)에서 나와 길을 돈다(2026-12-09 사용자 요청). 지나가는 자리 동물의 일반 공격과,
        // 가운데 보스가 없을 때 충이 친다. 길 위 몬스터 수(80)에는 세지 않는다.
        // 제한시간 안에 못 잡으면 라이프가 깎인다(n번째 보스 → bossLifeLoss[n]).
        public int bossEvery = 10, bountyOffset = 5;
        public float bountyLapSeconds = 30f; // 현상금 보스가 길 한 바퀴 도는 시간(초, 일반 몬스터보다 느리게)
        // 체력: n번째 보스 → bossHp[n]. 첫 현상금 보스·첫 보스는 약한 충 하나(새끼 둘)로도 잡히게(사용자 요청).
        public float[] bossHp = { 260f, 2000f, 4000f, 7000f, 11000f, 16000f };
        public float[] bountyHp = { 200f, 1000f, 2500f, 5000f, 8000f, 12000f };
        public float bossSeconds = 45f, bountySeconds = 40f; // 제한시간(초)
        public int[] bossLifeLoss = { 3, 4, 5, 6, 7, 8 };
        public int[] bountyLifeLoss = { 3, 3, 3, 4, 4, 5 };
        public int bountyCoinsBase = 30, bountyCoinsPerYear = 2; // 현상금 = 기본 + 해 × 이 값

        // 신수 (지지 방합은 전통, 신수 소환·공격은 게임이 만든 규칙). 2026-12-09 동물을 바쳐 소환하는 조합식으로 다시 켬(신수·결계가 앉은 칸은 고급 몬스터가 안 나옴).
        public bool guardianOn = true;
        // 신수 조합식: 방합 가운데 자리가 딱 guardianCenterStage(왕), 양옆 두 자리가 딱 guardianSideStage(성체)일 때 회색 칸을 눌러 세 동물을 바친다.
        // 신수는 자기 방위의 길(가운데 자리 각도에서 앞뒤 guardianRange)을 지나는 몬스터를 guardianInterval초마다 모두 친다.
        public int guardianCenterStage = 2;
        public int guardianSideStage = 1;
        public float guardianInterval = 2f;
        public float guardianRange = 0.125f;   // 길 한 바퀴 비율 (세 자리 몫 = 0.125)
        public float guardianDamage = 0.5f;    // 피해 = 바친 세 동물 한 번 공격 피해 합 × 이 값
        // 대각선 결계: 양옆 두 자리가 딱 wardStage(성체)일 때 두 동물을 바친다. 간 = 길 감속, 손 = 공격 빠르게, 곤 = 해마다 라이프, 건 = 연결 피해
        public int wardStage = 1;
        public float wardRange = 0.125f, wardSlow = 0.3f, wardHaste = 0.15f, wardLinkBonus = 0.2f;
        public int wardLife = 1;
    }

    // 길 위 몬스터 한 마리
    [Serializable]
    public sealed class Monster
    {
        public int id;
        public int kind;
        public float lap; // 길 맨 위(子 앞, 0)에서 시계 방향으로 진행한 비율, 0~1
        public float hp, maxHp;
        public int lastHit = -100; // 마지막으로 맞은 틱 (연출용)
    }

    // 연출용 연결 공격 기록: 어느 연결(link)이 무엇(target: 회색 칸 0~7, 8 = 가운데 보스)을 쳤는지
    public struct LinkShot
    {
        public int link, target;
        public bool kill;
        public float dmg;   // 들어간 피해 (데미지 숫자)
    }

    // 연출용: 충의 선이 지나며 친 길 위 몬스터(또는 현상금 보스)
    public struct ClashHit
    {
        public int link, id;   // id = 몬스터 차례 번호 (현상금 보스면 -1)
        public float lap, dmg;
        public bool kill, bounty;
    }

    // 연출용 공격 기록: 어느 자리가 길 어디(lap)의 몬스터를 쳤는지
    public struct Shot
    {
        public int seat;
        public float lap;
        public bool kill;
        public float dmg;   // 들어간 피해
        public bool bounty; // 현상금 보스를 쳤는지
        public int id;      // 맞은 몬스터 차례 번호 (데미지 숫자 쌓기)
        public bool boss;   // 가운데 보스를 쳤는지 (왕부터)
        public bool crit;   // 치명타였는지
    }

    [Serializable]
    public sealed class RokRun
    {
        static readonly string[] Stems = { "甲", "乙", "丙", "丁", "戊", "己", "庚", "辛", "壬", "癸" };
        static readonly string[] Branches = { "子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉", "戌", "亥" };

        // public 필드가 저장 포맷이다.
        public int year = 1;      // 1~60
        public float waveTime;    // 이번 해에 지난 시간(초)
        public int spawned;       // 이번 해에 나온 몬스터 수
        public int nextId;
        public List<Monster> monsters = new List<Monster>();
        public bool lost;
        public bool cleared;
        // 명식 기둥 4개: 육십갑자 번호(0 = 甲子), -1 = 아직 닫힘. 0번이 맨 왼쪽이고 왼쪽부터 차례로 열린다.
        public int[] pillars = { -1, -1, -1, -1 };
        // 12자리(子=0 … 亥=11)에 소환된 동물 수. 한 마리 = 구슬 하나.
        public int[] seats = new int[12];
        public int coins;         // 엽전
        public int rerolls;       // 마지막 소환 뒤 한 리롤 수 (무료 포함)
        // 소환한 오행 수 (0 목, 1 화, 2 토, 3 금, 4 수). 소환한 기둥마다 천간 1 + 지지 1을 센다.
        public int[] elements = new int[5];
        // 자리마다 레벨(0 = 동물 없음)과 다음 레벨까지 모은 경험치
        public int[] seatLevel = new int[12];
        public int[] seatExp = new int[12];
        public float[] seatCooldown = new float[12];
        public int tickCount;
        public int kills;
        public bool[] guardians = new bool[4];                    // 방합마다 신수가 나왔는지 (북 현무·동 청룡·남 주작·서 백호)
        public float[] guardianCooldown = new float[4];
        public float[] guardianPower = new float[4];              // 신수 한 번 공격 피해 (바칠 때 정해짐)
        public bool[] wards = new bool[4];                        // 대각선 결계 (0 동북 간·1 동남 손·2 서남 곤·3 서북 건)
        public int life;                                          // 라이프 (0이면 패배)
        public float overflowTime;                                // 몬스터가 넘친 채로 지난 시간
        // 연결 16개(Links 순서)가 켜졌는지, 다음 공격까지 남은 시간(-1 = 안 갖춰짐)
        public bool[] linkOn = new bool[16];
        public float[] linkCooldown = { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
        // 회색 8칸 고급 몬스터 (위에서 시계 방향 45도마다, -1 = 빈 칸)
        public int[] eliteKind = { -1, -1, -1, -1, -1, -1, -1, -1 };
        public float[] eliteHp = new float[8], eliteMaxHp = new float[8], eliteTimer = new float[8];
        // 가운데 보스: -1 없음, 1 보스(0은 예전 현상금 보스 자리, 지금은 안 씀). bossTier = 몇 번째(0부터), bossTime = 남은 제한시간
        public int bossKind = -1, bossTier;
        public float bossHp, bossMaxHp, bossTime;
        public int bountyUsed;                                    // 지금까지 부른 현상금 보스 수
        public int bossPendingTier = -1;                          // 가운데가 비기를 기다리는 보스(몇 번째, -1 = 없음)
        // 길 위 현상금 보스: 있는지, 몇 번째, 길 위치(lap), 체력, 남은 제한시간, 차례 번호(일반 몬스터 id와 같은 순서), 마지막으로 맞은 틱
        public bool bountyOn;
        public int bountyTier, bountyId, bountyLastHit = -100;
        public float bountyLap, bountyHp, bountyMaxHp, bountyTime;
        public bool yearEventDone;                                // 이번 해 고급 몬스터·보스가 나왔는지

        [NonSerialized] public WaveData data;
        [NonSerialized] public int spawnedThisTick; // 연출용: 이번 틱에 마법진에서 나온 수
        [NonSerialized] public readonly List<Shot> shots = new List<Shot>(); // 연출용: 이번 틱 공격
        // 연출용: 마지막 소환의 공명 기둥 수와 경험치 배수
        [NonSerialized] public int lastResonance, lastMultiplier = 1, summonSerial;
        // 연출용: 이번 틱 연결 공격, 치유한 고급 몬스터 칸, 보스 결과(0 없음, 1 잡음, 2 시간 초과)와 깎인 라이프
        [NonSerialized] public readonly List<LinkShot> linkShots = new List<LinkShot>();
        [NonSerialized] public readonly List<ClashHit> clashHits = new List<ClashHit>(); // 연출용: 이번 틱 충의 선이 친 길 위 몬스터
        [NonSerialized] public readonly List<int> eliteHeals = new List<int>();
        [NonSerialized] public int bossResult, lifeLost, bossCoins;
        [NonSerialized] public int bountyResult; // 이번 틱 현상금 보스 결과: 0 없음, 1 잡음(현상금 = bossCoins), 2 시간 초과
        // 연출용: 마지막 소환에서 기둥마다 동물이 들어간 자리(-1 = 닫힌 기둥)
        [NonSerialized] public readonly int[] lastSummonSeats = { -1, -1, -1, -1 };
        [NonSerialized] public readonly int[] lastSummonExp = new int[4]; // 기둥마다 들어간 경험치(새로 온 동물은 0)
        [NonSerialized] readonly int[] summonMult = new int[4];
        // 연출용: 이번 틱에 공격한 신수 번호, 신수에 맞은 몬스터(seat = 신수 번호)
        [NonSerialized] public readonly List<int> guardianFired = new List<int>();
        [NonSerialized] public readonly List<Shot> guardianHits = new List<Shot>();
        [NonSerialized] public readonly List<int> cellCleared = new List<int>(); // 연출용: 신수·결계가 내려앉으며 고급 몬스터를 처치한 칸

        // draw(n): 0~n-1 난수
        public RokRun(WaveData data, Func<int, int> draw)
        {
            this.data = data;
            int open = Math.Min(data.startPillars, pillars.Length);
            for (int i = 0; i < open; i++) pillars[i] = draw(60);
            coins = data.startCoins;
            life = data.startLife;
            if (data.startLinks >= 0) SetAllLinks(data.startLinks);
        }

        // 다음에 열 기둥(가장 왼쪽 닫힌 기둥, -1 = 모두 열림)과 그 비용
        public int NextPillar
        {
            get { for (int i = 0; i < pillars.Length; i++) if (pillars[i] < 0) return i; return -1; }
        }
        public int PillarCost
        {
            get
            {
                int k = NextPillar - data.startPillars;
                var c = data.pillarCosts;
                return NextPillar < 0 || c == null || c.Length == 0 ? 0 : c[Math.Max(0, Math.Min(k, c.Length - 1))];
            }
        }
        public bool CanOpenPillar => Playing && NextPillar >= 0 && coins >= PillarCost;

        // 기둥 열기: 엽전을 내고 가장 왼쪽 닫힌 기둥을 연다.
        public bool OpenPillar(Func<int, int> draw)
        {
            if (!CanOpenPillar) return false;
            coins -= PillarCost;
            pillars[NextPillar] = draw(60);
            return true;
        }

        // 해가 바뀔 때 들어오는 엽전
        public int Income(int y) => data.incomeBase + (y - 1) / Math.Max(1, data.incomeStepYears);

        bool Playing => !lost && !cleared;
        public bool IsOpen(int i) => i >= 0 && i < pillars.Length && pillars[i] >= 0;
        // 다음 리롤 비용 (무료 남았으면 0). 어느 리롤이든 같다.
        public int RerollCost => rerolls < data.freeRerolls ? 0 : data.rerollCost + data.rerollCostStep * (rerolls - data.freeRerolls);
        public int FreeRerollsLeft => Math.Max(0, data.freeRerolls - rerolls);
        bool CanPayReroll => Playing && coins >= RerollCost;
        public bool CanReroll(int i) => CanPayReroll && IsOpen(i);
        public bool CanRerollCell(int i) => CanPayReroll && IsOpen(i);
        public bool CanRerollRow => CanPayReroll && IsOpen(0);
        public bool CanRerollAll => CanPayReroll && IsOpen(0);

        void PayReroll()
        {
            coins -= RerollCost;
            rerolls++;
        }

        // 기둥 리롤: 기둥 하나를 다시 뽑는다. 천간은 다른 오행, 지지는 다른 동물(같은 토라도 다른 토 동물)만 나온다.
        public bool Reroll(int i, Func<int, int> draw)
        {
            if (!CanReroll(i)) return false;
            PayReroll();
            pillars[i] = Redraw(pillars[i], draw);
            return true;
        }

        // 지금 기둥과 천간 오행도, 지지 동물도 다른 60갑자 중에서 고르게 뽑는다 (2026-12-07 사용자 요청).
        // 같은 음양 천간 5개는 오행이 모두 달라 "다른 천간 = 다른 오행"이다. 후보는 60개 중 40개.
        public static int Redraw(int old, Func<int, int> draw)
        {
            if (old < 0) return draw(60);
            int count = 0;
            for (int n = 0; n < 60; n++) if (StemElement(n) != StemElement(old) && n % 12 != old % 12) count++;
            int k = draw(count);
            for (int n = 0; n < 60; n++)
                if (StemElement(n) != StemElement(old) && n % 12 != old % 12 && k-- == 0) return n;
            return draw(60);
        }

        // 칸 리롤: row 0 = 천간, 1 = 지지. 다른 칸은 그대로 두고, 음양이 같은 다른 글자로 바꾼다.
        public bool RerollCell(int i, int row, Func<int, int> draw)
        {
            if (!CanRerollCell(i)) return false;
            PayReroll();
            ChangeCell(i, row, draw);
            return true;
        }

        // 줄 리롤: 열린 기둥의 천간 전부(row 0) 또는 지지 전부(row 1)를 칸 리롤처럼 바꾼다.
        public bool RerollRow(int row, Func<int, int> draw)
        {
            if (!CanRerollRow) return false;
            PayReroll();
            for (int i = 0; i < pillars.Length; i++) if (IsOpen(i)) ChangeCell(i, row, draw);
            return true;
        }

        // 전체 리롤: 열린 기둥을 모두 다시 뽑는다 (기둥마다 기둥 리롤과 같이 다른 오행·다른 동물).
        public bool RerollAll(Func<int, int> draw)
        {
            if (!CanRerollAll) return false;
            PayReroll();
            for (int i = 0; i < pillars.Length; i++) if (IsOpen(i)) pillars[i] = Redraw(pillars[i], draw);
            return true;
        }

        // 천간은 5개, 지지는 6개 중 음양이 같은 글자만 짝이 된다. 지금 글자를 뺀 나머지에서 고른다.
        // (같은 음양 천간 5개는 오행이 모두 달라 천간 칸 리롤은 늘 다른 오행, 지지 칸 리롤은 늘 다른 동물)
        void ChangeCell(int i, int row, Func<int, int> draw)
        {
            int v = pillars[i], stem = v % 10, branch = v % 12, parity = v % 2;
            if (row == 0)
            {
                int k = draw(4);                       // 같은 음양 천간 5개 중 지금 것 빼고 4개
                int pick = parity + 2 * k;
                if (pick >= stem) pick += 2;
                pillars[i] = Sexagenary(pick, branch);
            }
            else
            {
                int k = draw(5);                       // 같은 음양 지지 6개 중 지금 것 빼고 5개
                int pick = parity + 2 * k;
                if (pick >= branch) pick += 2;
                pillars[i] = Sexagenary(stem, pick);
            }
        }

        // 음양 바꾸기(무료): 지지를 짝 자리로(子↔亥, 丑↔辰, 寅↔卯, 巳↔午, 未↔戌, 申↔酉),
        // 천간은 같은 오행의 반대 음양으로(甲↔乙 …) 바꿔 60갑자 짝을 유지한다.
        static readonly int[] PairBranch = { 11, 4, 3, 2, 1, 6, 5, 10, 9, 8, 7, 0 };
        public bool FlipYinYang(int i)
        {
            if (!Playing || !IsOpen(i)) return false;
            int v = pillars[i];
            pillars[i] = Sexagenary((v % 10) ^ 1, PairBranch[v % 12]);
            return true;
        }

        // 천간·지지 번호로 육십갑자 번호 (둘의 음양이 같아야 한다)
        public static int Sexagenary(int stem, int branch)
        {
            for (int n = 0; n < 60; n++) if (n % 10 == stem && n % 12 == branch) return n;
            return -1;
        }

        // 양(甲丙戊庚壬 / 子寅辰午申戌)이면 true
        public static bool IsYang(int sexagenary) => sexagenary % 2 == 0;
        // 지지(0=子 … 11=亥)가 양이면 true: 子寅辰午申戌 양, 丑卯巳未酉亥 음
        public static bool BranchYang(int branch) => branch % 2 == 0;

        public bool CanSummon => Playing && coins >= data.summonCost;

        // 소환: 엽전을 내고 열린 기둥마다 지지 동물 1마리를 그 자리에 놓은 뒤, 명식을 자동으로 새로 뽑는다(무료 전체 리롤).
        // (지지 = 어느 자리에 들어가는지. 확률은 60갑자 그대로)
        // 오행은 실제 사주처럼 천간·지지 글자를 모두 센다. 공명(천간·지지 같은 오행)이면 그 오행에 2가 쌓인다.
        // 동물 단계(게임이 만든 규칙, 2026-12-07 사용자 결정):
        //  - 빈 자리에 처음 오는 동물은 공명이 아니면 새끼 Lv1, 공명이면 성체 첫 레벨(stageLevels[1] = Lv5)로 온다.
        //  - 이미 동물이 있는 자리면 경험치가 쌓이고, 공명이면 적어도 성체 첫 레벨까지 오른다.
        //  - 경험치 배수는 **같은 공명 기둥**(같은 동물·같은 공명 = 같은 60갑자)이 2개 이상 겹칠 때만, 그 기둥들에만 붙는다.
        //    서로 다른 공명 기둥이 따로 나오면 배수 없이 성체로만 온다.
        public bool Summon(Func<int, int> draw)
        {
            if (!CanSummon) return false;
            coins -= data.summonCost;
            rerolls = 0; // 새 명식: 무료 리롤 다시 2번
            lastResonance = 0; lastMultiplier = 1;
            int[] mult = summonMult;
            for (int i = 0; i < pillars.Length; i++) mult[i] = 1;
            for (int i = 0; i < pillars.Length; i++)
            {
                int v = pillars[i];
                if (v < 0 || !IsResonant(v) || mult[i] != 1) continue;
                int same = 0;
                for (int j = i; j < pillars.Length; j++) if (pillars[j] == v) same++;
                if (same < 2) continue;
                int m = ResonanceMultiplier(same, draw);
                for (int j = i; j < pillars.Length; j++) if (pillars[j] == v) mult[j] = m;
                if (m > lastMultiplier) { lastResonance = same; lastMultiplier = m; } // 알림은 가장 큰 배수
            }
            int adultLevel = data.stageLevels.Length > 1 ? data.stageLevels[1] : 1;
            for (int i = 0; i < pillars.Length; i++)
            {
                int v = pillars[i];
                lastSummonSeats[i] = v < 0 ? -1 : v % 12;
                lastSummonExp[i] = 0;
                if (v < 0) continue;
                int s = v % 12;
                bool res = IsResonant(v);
                seats[s]++;
                if (seatLevel[s] == 0)
                {
                    seatLevel[s] = res ? adultLevel : 1; // 새로 온 동물
                    seatExp[s] = 0;
                }
                else
                {
                    if (res && seatLevel[s] < adultLevel) { seatLevel[s] = adultLevel; seatExp[s] = 0; }
                    lastSummonExp[i] = data.expPerAnimal * mult[i];
                    AddExp(s, lastSummonExp[i]);
                }
                elements[StemElement(v)]++;
                elements[BranchElement(v)]++;
                pillars[i] = Redraw(v, draw); // 자동 리롤도 다른 오행·다른 동물
            }
            summonSerial++;
            return true;
        }

        // 공명: 한 기둥의 천간과 지지가 같은 오행 (甲寅·乙卯·丙午·丁巳·戊辰·戊戌·己丑·己未·庚申·辛酉·壬子·癸亥)
        public static bool IsResonant(int sexagenary) => StemElement(sexagenary) == BranchElement(sexagenary);

        public int ResonanceMultiplier(int resonance, Func<int, int> draw)
        {
            int[] mult, weight;
            if (resonance >= 4) { mult = data.resMult4; weight = data.resWeight4; }
            else if (resonance == 3) { mult = data.resMult3; weight = data.resWeight3; }
            else if (resonance == 2) { mult = data.resMult2; weight = data.resWeight2; }
            else return 1;
            int total = 0;
            for (int i = 0; i < weight.Length; i++) total += weight[i];
            if (total <= 0) return 1;
            int r = draw(total);
            for (int i = 0; i < weight.Length; i++) { if (r < weight[i]) return mult[i]; r -= weight[i]; }
            return mult[mult.Length - 1];
        }

        // 레벨 L에서 L+1로 가는 데 필요한 경험치
        public int ExpNeed(int level) => data.expNeedBase + data.expNeedStep * (level - 1);

        void AddExp(int s, int exp)
        {
            if (seatLevel[s] >= data.maxLevel) return;
            seatExp[s] += exp;
            while (seatLevel[s] < data.maxLevel && seatExp[s] >= ExpNeed(seatLevel[s]))
            {
                seatExp[s] -= ExpNeed(seatLevel[s]);
                seatLevel[s]++;
            }
            if (seatLevel[s] >= data.maxLevel) seatExp[s] = 0;
        }

        // 성장 단계: 0 새끼, 1 성체, 2 왕, 3 영수 (-1 = 동물 없음)
        public int Stage(int s)
        {
            int lv = seatLevel[s];
            if (lv <= 0) return -1;
            int st = 0;
            for (int i = 0; i < data.stageLevels.Length; i++) if (lv >= data.stageLevels[i]) st = i;
            return st;
        }

        // 한 번 공격 피해
        public float Damage(int s)
        {
            int st = Stage(s);
            if (st < 0) return 0f;
            float stage = st < data.stageDamage.Length ? data.stageDamage[st] : 1f;
            return data.baseDamage * stage * (1f + data.levelBonus * (seatLevel[s] - 1)) * (1f + data.countBonus * (seats[s] - 1));
        }

        // 그 해 몬스터 체력
        public float MonsterHp(int y) => data.monsterHp * (float)Math.Pow(data.monsterHpGrowth, y - 1);

        // 두 lap 사이 거리(원이라 0~0.5)
        static float LapDistance(float a, float b)
        {
            float d = Math.Abs(a - b) % 1f;
            return d > .5f ? 1f - d : d;
        }

        // 평타 치명타면 배수를 곱한다
        float Crit(float dmg, Func<int, int> draw, out bool crit)
        {
            crit = data.critChance > 0f && draw(10000) < data.critChance * 10000f;
            return crit ? dmg * data.critMult : dmg;
        }

        // 자리마다 사거리 안에서 가장 먼저 나온 몬스터를 친다. 죽으면 길에서 뺀다.
        // 왕부터는 가운데 보스가 있으면 보스를 친다.
        void Attack(Func<int, int> draw)
        {
            float dt = data.tick;
            // 고급 몬스터 수호(받는 피해 감소)·저주(공격 간격 증가)
            int armor = EliteCount(1);
            float dmgMul = 1f - Math.Min(data.eliteArmorMax, data.eliteArmor * armor);
            for (int s = 0; s < 12; s++)
            {
                if (seats[s] <= 0) continue;
                if (seatCooldown[s] > 0f) { seatCooldown[s] -= dt; if (seatCooldown[s] > 0f) continue; }
                bool hitBoss = bossKind >= 0 && Stage(s) >= data.bossHitStage;
                float at = s / 12f;
                Monster target = null;
                if (hitBoss)
                {
                    seatCooldown[s] += AttackGap(s);
                    if (seatCooldown[s] < 0f) seatCooldown[s] = 0f;
                    float xd = Crit(Damage(s) * dmgMul, draw, out bool xc);
                    bossHp -= xd;
                    bool xk = bossHp <= 0f;
                    shots.Add(new Shot { seat = s, kill = xk, dmg = xd, boss = true, crit = xc });
                    if (xk) { bossKind = -1; bossResult = 1; }
                    continue;
                }
                for (int i = 0; i < monsters.Count; i++)
                {
                    var m = monsters[i];
                    if (LapDistance(m.lap, at) > data.attackRange) continue;
                    if (target == null || m.id < target.id) target = m; // 먼저 나온 몬스터 먼저
                }
                // 현상금 보스도 길 위 몬스터처럼 차례(id)대로 맞는다
                bool bounty = bountyOn && LapDistance(bountyLap, at) <= data.attackRange && (target == null || bountyId < target.id);
                if (target == null && !bounty) continue;
                seatCooldown[s] += AttackGap(s);
                if (seatCooldown[s] < 0f) seatCooldown[s] = 0f;
                if (bounty)
                {
                    float bd = Crit(Damage(s) * dmgMul, draw, out bool bc);
                    bountyHp -= bd;
                    bountyLastHit = tickCount;
                    bool down = bountyHp <= 0f;
                    shots.Add(new Shot { seat = s, lap = bountyLap, kill = down, dmg = bd, bounty = true, crit = bc });
                    if (down) BountyKilled();
                    continue;
                }
                float md = Crit(Damage(s) * dmgMul, draw, out bool mc);
                target.hp -= md;
                target.lastHit = tickCount;
                bool kill = target.hp <= 0f;
                shots.Add(new Shot { seat = s, lap = target.lap, kill = kill, dmg = md, id = target.id, crit = mc });
                if (kill) { monsters.Remove(target); Killed(); }
            }
        }

        // 평타 간격: 손 결계는 빠르게, 저주는 느리게
        public float AttackGap(int s) => data.attackInterval / (wards[WardWind] ? 1f + data.wardHaste : 1f) * (1f + Math.Min(data.eliteCurseMax, data.eliteCurse * CurseCount(s)));

        // 현상금 보스를 잡으면 현상금(엽전)
        void BountyKilled()
        {
            bountyOn = false;
            bountyResult = 1;
            bossCoins = data.bountyCoinsBase + data.bountyCoinsPerYear * year;
            coins += bossCoins;
        }

        // 몬스터를 잡으면 엽전
        void Killed()
        {
            kills++;
            coins += data.killCoins;
        }

        // 연결 16개: 0~3 삼합(申子辰 수·亥卯未 목·寅午戌 화·巳酉丑 금), 4~9 충(子午·丑未·寅申·卯酉·辰戌·巳亥),
        // 10~15 육합(子丑·寅亥·卯戌·辰酉·巳申·午未). 자리 번호(子=0 … 亥=11). 어떤 두 자리든 함께 든 연결은 많아야 하나다.
        public static readonly int[][] Links =
        {
            new[] { 8, 0, 4 }, new[] { 11, 3, 7 }, new[] { 2, 6, 10 }, new[] { 5, 9, 1 },
            new[] { 0, 6 }, new[] { 1, 7 }, new[] { 2, 8 }, new[] { 3, 9 }, new[] { 4, 10 }, new[] { 5, 11 },
            new[] { 0, 1 }, new[] { 2, 11 }, new[] { 3, 10 }, new[] { 4, 9 }, new[] { 5, 8 }, new[] { 6, 7 },
        };
        public const int KindTrine = 0, KindClash = 1, KindHarmony = 2;
        public static int LinkKind(int g) => g < 4 ? KindTrine : g < 10 ? KindClash : KindHarmony;

        // 두 자리가 함께 든 연결 (없으면 -1)
        public static int PairLink(int a, int b)
        {
            if (a == b) return -1;
            for (int g = 0; g < Links.Length; g++)
            {
                bool hasA = false, hasB = false;
                foreach (var s in Links[g]) { if (s == a) hasA = true; if (s == b) hasB = true; }
                if (hasA && hasB) return g;
            }
            return -1;
        }

        // 그 자리가 든 켜진 연결 (없으면 -1)
        public int LinkOf(int seat)
        {
            for (int g = 0; g < Links.Length; g++)
                if (linkOn[g]) foreach (var s in Links[g]) if (s == seat) return g;
            return -1;
        }

        // 연결 켜기: 같은 동물이 든 다른 연결은 끈다(한 동물은 연결 하나만). 새 연결은 이은 때부터 간격을 센다.
        public bool SetLink(int g)
        {
            if (!Playing || g < 0 || g >= Links.Length) return false;
            if (linkOn[g]) return true;
            if (!CanLink(g)) return false;
            foreach (var s in Links[g])
            {
                int old = LinkOf(s);
                if (old >= 0) { linkOn[old] = false; linkCooldown[old] = -1f; }
            }
            linkOn[g] = true;
            linkCooldown[g] = -1f;
            return true;
        }

        // 모두 삼합 / 모두 충 / 모두 육합: 그 종류 중 이을 수 있는(CanLink) 연결만 잇는다. 이미 켜진 같은 연결은 간격을 이어 간다.
        // 이을 수 없는 동물의 다른 연결은 그대로 둔다.
        public void SetAllLinks(int kind)
        {
            for (int g = 0; g < Links.Length; g++)
                if (LinkKind(g) == kind && CanLink(g)) SetLink(g);
        }

        // 연결 풀기 (2026-12-09 사용자 요청: 동물을 끌어 땅을 찍으면 풀린다)
        public bool ClearLink(int g)
        {
            if (!Playing || g < 0 || g >= Links.Length || !linkOn[g]) return false;
            linkOn[g] = false;
            linkCooldown[g] = -1f;
            return true;
        }

        // 그 종류에서 이을 수 있는 연결이 하나 이상 있고, 모두 이미 켜져 있는지 (모두 버튼이 켜진 상태)
        public bool AllLinked(int kind)
        {
            bool any = false;
            for (int g = 0; g < Links.Length; g++)
            {
                if (LinkKind(g) != kind) continue;
                if (linkOn[g]) { any = true; continue; }
                if (CanLink(g)) return false;
            }
            return any;
        }

        // 모두 버튼: 켜진 상태에서 한 번 더 누르면 그 종류 연결을 모두 끈다(2026-12-09 사용자 요청)
        public void ToggleAllLinks(int kind)
        {
            if (AllLinked(kind)) { for (int g = 0; g < Links.Length; g++) if (LinkKind(g) == kind) ClearLink(g); }
            else SetAllLinks(kind);
        }

        // 이을 수 있는지(2026-12-09 사용자 요청): 연결된 동물이 모두 있고 단계 조건을 넘어야 한다.
        // 충·육합은 새끼부터, 삼합은 세 마리 모두 왕부터 (WaveData clashMinStage·harmonyMinStage·trineMinStage).
        public bool CanLink(int g) => g >= 0 && g < Links.Length && LinkReady(g);

        // 연결된 동물이 모두 있고 단계 조건을 넘는지
        public bool LinkReady(int g)
        {
            int kind = LinkKind(g);
            int min = kind == KindTrine ? data.trineMinStage : kind == KindClash ? data.clashMinStage : data.harmonyMinStage;
            foreach (var s in Links[g]) if (seats[s] <= 0 || Stage(s) < min) return false;
            return true;
        }

        public bool LinkActive(int g) => linkOn[g] && LinkReady(g);

        // 연결 간격(초): 삼합 5·충 2·육합 3 (2026-12-09 사용자 요청)
        public float LinkInterval(int g)
        {
            int kind = LinkKind(g);
            float v = kind == KindTrine ? data.trineInterval : kind == KindClash ? data.clashInterval : data.harmonyInterval;
            return v > 0f ? v : data.linkInterval;
        }

        bool LinkAnimals(int g) { foreach (var s in Links[g]) if (seats[s] <= 0) return false; return true; }

        // 연결 공격: 연결마다 따로, 이은 때부터 간격마다 늘 쏜다(2026-12-09 사용자 요청: 칠 대상이 없어도 연출은 나온다).
        // 삼합·육합 → 가까운 고급 몬스터, 충 → 가운데 보스. 대상이 없거나 단계 조건(LinkReady)이 모자라면 피해 없이 연출만(target -1).
        void LinkAttacks()
        {
            for (int g = 0; g < Links.Length; g++)
            {
                if (!linkOn[g] || !LinkAnimals(g)) { linkCooldown[g] = -1f; continue; }
                if (linkCooldown[g] < -.5f) { linkCooldown[g] = LinkInterval(g); continue; } // 방금 이어짐
                linkCooldown[g] -= data.tick;
                if (linkCooldown[g] > 1e-4f) continue;
                linkCooldown[g] += LinkInterval(g);
                int kind = LinkKind(g);
                bool ready = LinkReady(g);
                float sum = 0f;
                if (ready) foreach (var s in Links[g]) sum += Damage(s);
                float dmg = sum * (kind == KindTrine ? data.trineDamage : kind == KindClash ? data.clashDamage : data.harmonyDamage);
                if (wards[WardHeaven]) dmg *= 1f + data.wardLinkBonus; // 건(하늘) 결계
                // 충(2026-12-09 사용자 요청): 늘 가운데로 모인다(현상금 보스를 따라가지 않음). 지나는 선 위의 길 몬스터·현상금 보스도 모두 치고,
                // 한가운데(보스)가 가장 세며 가운데에서 멀수록 약하다.
                if (kind == KindClash && ready) ClashLine(g, dmg);
                int target = !ready ? -1 : kind == KindClash ? (bossKind >= 0 ? 8 : -1) : EliteTarget(g);
                if (target < 0) { linkShots.Add(new LinkShot { link = g, target = -1 }); continue; }
                // 정면 보너스: 고급 몬스터가 연결 동물 바로 앞쪽 칸(linkFacingAngle도 이내)이면 피해 ×linkFacingBonus
                if (target < 8 && SlotAngle(g, target) <= data.linkFacingAngle + .01f) dmg *= data.linkFacingBonus;
                bool kill;
                if (target == 8)
                {
                    bossHp -= dmg;
                    kill = bossHp <= 0f;
                    if (kill) { bossKind = -1; bossResult = 1; }
                }
                else if (target == 9)
                {
                    bountyHp -= dmg;
                    bountyLastHit = tickCount;
                    kill = bountyHp <= 0f;
                    if (kill) BountyKilled();
                }
                else
                {
                    eliteHp[target] -= dmg;
                    kill = eliteHp[target] <= 0f;
                    if (kill) { eliteKind[target] = -1; coins += data.eliteCoins; }
                }
                linkShots.Add(new LinkShot { link = g, target = target, kill = kill, dmg = dmg });
            }
        }

        // 충의 선: 두 동물 자리에서 한가운데로 가는 두 선이 길을 지나는 곳(자리 각도에서 앞뒤 clashLineWidth 안)의 몬스터를 모두 친다.
        // 피해 = 충 피해 × (가운데 1 → 길 clashEdgeMult, 가운데에서 멀수록 약함) × (선 한복판 1 → 선 가장자리 clashSideMult). 수호 고급 몬스터 감소도 받는다.
        // 회색 칸 고급 몬스터는 치지 않는다(삼합·육합 몫).
        void ClashLine(int g, float dmg)
        {
            float w = Math.Max(.001f, data.clashLineWidth);
            float armorMul = 1f - Math.Min(data.eliteArmorMax, data.eliteArmor * EliteCount(1));
            foreach (var s in Links[g])
            {
                float at = s / 12f;
                for (int i = monsters.Count - 1; i >= 0; i--)
                {
                    var m = monsters[i];
                    float d = LapDistance(m.lap, at);
                    if (d > w) continue;
                    float hit = dmg * data.clashEdgeMult * (1f - (1f - data.clashSideMult) * d / w) * armorMul;
                    m.hp -= hit;
                    m.lastHit = tickCount;
                    bool kill = m.hp <= 0f;
                    clashHits.Add(new ClashHit { link = g, id = m.id, lap = m.lap, dmg = hit, kill = kill });
                    if (kill) { monsters.RemoveAt(i); Killed(); }
                }
                if (bountyOn)
                {
                    float d = LapDistance(bountyLap, at);
                    if (d <= w)
                    {
                        float hit = dmg * data.clashEdgeMult * (1f - (1f - data.clashSideMult) * d / w);
                        bountyHp -= hit;
                        bountyLastHit = tickCount;
                        bool kill = bountyHp <= 0f;
                        clashHits.Add(new ClashHit { link = g, id = -1, lap = bountyLap, dmg = hit, kill = kill, bounty = true });
                        if (kill) BountyKilled();
                    }
                }
            }
        }

        // 연결된 자리 방향과 가장 가까운 고급 몬스터 칸 (-1 = 없음). 거리 제한은 없다(어느 칸이든 친다).
        int EliteTarget(int g)
        {
            int best = -1; float bestD = float.MaxValue;
            for (int k = 0; k < 8; k++)
            {
                if (eliteKind[k] < 0) continue;
                float d = SlotAngle(g, k);
                if (d < bestD) { bestD = d; best = k; }
            }
            return best;
        }

        // 연결 g의 동물 자리 중 회색 칸 k와 가장 가까운 각도(0~180). 칸 k는 위에서 시계 방향 45도 × k, 자리 s는 30도 × s.
        // 삼합은 정면 칸 1개(0도)와 대각선 칸 2개(15도), 육합은 그런 칸이 2개다.
        public static float SlotAngle(int g, int k)
        {
            float best = 180f;
            foreach (var s in Links[g])
            {
                float d = Math.Abs(k * 45f - s * 30f) % 360f;
                if (d > 180f) d = 360f - d;
                if (d < best) best = d;
            }
            return best;
        }

        // 자리 s에 걸린 저주 수: 저주 고급 몬스터 칸 방향에서 eliteCurseAngle도 안
        public int CurseCount(int s)
        {
            int n = 0;
            for (int k = 0; k < 8; k++)
            {
                if (eliteKind[k] != 2) continue;
                float d = Math.Abs(k * 45f - s * 30f) % 360f;
                if (d > 180f) d = 360f - d;
                if (d <= data.eliteCurseAngle + .01f) n++;
            }
            return n;
        }

        public int EliteCount(int kind)
        {
            int n = 0;
            for (int k = 0; k < 8; k++) if (eliteKind[k] == kind) n++;
            return n;
        }

        // 해마다 firstDelay가 지나면 고급 몬스터와 보스가 나온다.
        void YearEvents(Func<int, int> draw)
        {
            if (data.eliteStartYear > 0 && year >= data.eliteStartYear)
            {
                int n = 1 + (year - data.eliteStartYear) / Math.Max(1, data.eliteStepYears);
                for (int i = 0; i < n; i++)
                {
                    int empty = 0;
                    for (int k = 0; k < 8; k++) if (eliteKind[k] < 0 && !CellTaken(k)) empty++;
                    if (empty == 0) break;
                    int pick = draw(empty);
                    for (int k = 0; k < 8; k++)
                    {
                        if (eliteKind[k] >= 0 || CellTaken(k) || pick-- > 0) continue;
                        eliteKind[k] = draw(3);
                        eliteHp[k] = eliteMaxHp[k] = MonsterHp(year) * data.eliteHpMult;
                        eliteTimer[k] = data.eliteHealInterval;
                        break;
                    }
                }
            }
            // 보스는 자동: 가운데가 비어 있으면 바로, 현상금 보스가 있으면 끝난 뒤 나온다(Tick).
            if (data.bossEvery > 0 && year % data.bossEvery == 0) bossPendingTier = year / data.bossEvery - 1;
        }

        static float Pick(float[] a, int i) => a[Math.Max(0, Math.Min(i, a.Length - 1))];
        static int Pick(int[] a, int i, int none) => a == null || a.Length == 0 ? none : a[Math.Max(0, Math.Min(i, a.Length - 1))];

        // 가운데 보스 등장
        void StartBoss(int tier)
        {
            bossKind = 1;
            bossTier = tier;
            bossHp = bossMaxHp = Pick(data.bossHp, tier);
            bossTime = data.bossSeconds;
        }

        // 지금까지 부를 수 있게 된 현상금 보스 수 - 부른 수
        public int BountyReady
        {
            get
            {
                if (data.bossEvery <= 0 || year < data.bountyOffset) return 0;
                return (year - data.bountyOffset) / data.bossEvery + 1 - bountyUsed;
            }
        }

        // 길에 현상금 보스가 없고 부를 현상금 보스가 있으면 부를 수 있다(가운데 보스와 함께 있어도 된다).
        public bool CanSummonBounty => Playing && !bountyOn && BountyReady > 0;

        // 현상금 보스 부르기 (버튼): 올해 소환문(일반 몬스터가 나오는 곳)에서 나와 길을 돈다.
        public bool SummonBounty()
        {
            if (!CanSummonBounty) return false;
            bountyOn = true;
            bountyTier = bountyUsed++;
            bountyHp = bountyMaxHp = Pick(data.bountyHp, bountyTier);
            bountyTime = data.bountySeconds;
            bountyLap = GateLap(year);
            bountyId = nextId++;
            bountyLastHit = -100;
            return true;
        }

        // 보스 제한시간이 다 되면 라이프가 깎이고 보스는 사라진다.
        public int BossLifeLoss => Pick(data.bossLifeLoss, bossTier, 3);
        public int BountyLifeLoss => Pick(data.bountyLifeLoss, bountyTier, 3);

        // 치유 고급 몬스터: 간격마다 길 위 몬스터 체력을 채운다.
        void EliteHeal()
        {
            for (int k = 0; k < 8; k++)
            {
                if (eliteKind[k] != 0) continue;
                eliteTimer[k] -= data.tick;
                if (eliteTimer[k] > 1e-4f) continue;
                eliteTimer[k] += data.eliteHealInterval;
                eliteHeals.Add(k);
                for (int i = 0; i < monsters.Count; i++)
                {
                    var m = monsters[i];
                    m.hp = Math.Min(m.maxHp, m.hp + m.maxHp * data.eliteHealPct);
                }
            }
        }

        // 지지 방합과 신수: 북 亥子丑 현무, 동 寅卯辰 청룡, 남 巳午未 주작, 서 申酉戌 백호. 1번이 가운데.
        public static readonly int[][] Directions = { new[] { 11, 0, 1 }, new[] { 2, 3, 4 }, new[] { 5, 6, 7 }, new[] { 8, 9, 10 } };
        // 대각선 결계: 회색 대각선 칸 양옆 두 자리(계절 끝 + 다음 계절 시작). 0 동북 간(丑寅), 1 동남 손(辰巳), 2 서남 곤(未申), 3 서북 건(戌亥)
        public static readonly int[][] Corners = { new[] { 1, 2 }, new[] { 4, 5 }, new[] { 7, 8 }, new[] { 10, 11 } };
        public const int WardStop = 0, WardWind = 1, WardEarth = 2, WardHeaven = 3;
        public static int GuardianCell(int g) => g * 2;  // 신수가 앉는 회색 칸 (북 0·동 2·남 4·서 6)
        public static int WardCell(int c) => c * 2 + 1;   // 결계가 서는 회색 칸 (동북 1·동남 3·서남 5·서북 7)

        // 신수 조합식(2026-12-09 사용자 결정): 가운데가 딱 왕, 양옆이 딱 성체. 영수는 바칠 수 없다(단계가 정확히 맞아야 함).
        public bool CanSummonGuardian(int g)
        {
            if (!Playing || !data.guardianOn || g < 0 || g >= 4 || guardians[g]) return false;
            var d = Directions[g];
            return Stage(d[1]) == data.guardianCenterStage && Stage(d[0]) == data.guardianSideStage && Stage(d[2]) == data.guardianSideStage;
        }

        // 결계 조합식: 양옆 두 자리가 딱 성체(영수·왕·새끼는 안 됨)
        public bool CanSummonWard(int c)
        {
            if (!Playing || !data.guardianOn || c < 0 || c >= 4 || wards[c]) return false;
            foreach (var s in Corners[c]) if (Stage(s) != data.wardStage) return false;
            return true;
        }

        // 신수 소환: 방합 세 동물을 바친다(자리가 비고 연결도 끊긴다). 신수는 이 판 끝까지 남고, 피해는 바친 세 동물 피해 합 × guardianDamage.
        public bool SummonGuardian(int g)
        {
            if (!CanSummonGuardian(g)) return false;
            float sum = 0f;
            foreach (var s in Directions[g]) { sum += Damage(s); Sacrifice(s); }
            guardians[g] = true;
            guardianPower[g] = sum * data.guardianDamage;
            guardianCooldown[g] = data.guardianInterval;
            ClearCell(GuardianCell(g));
            return true;
        }

        // 결계 세우기: 두 동물을 바친다. 결계는 이 판 끝까지 남는다.
        public bool SummonWard(int c)
        {
            if (!CanSummonWard(c)) return false;
            foreach (var s in Corners[c]) Sacrifice(s);
            wards[c] = true;
            ClearCell(WardCell(c));
            return true;
        }

        // 바친 자리는 비운다(다시 소환하면 새끼·공명 성체부터)
        void Sacrifice(int s)
        {
            seats[s] = 0; seatLevel[s] = 0; seatExp[s] = 0; seatCooldown[s] = 0f;
        }

        // 신수·결계가 내려앉는 칸의 고급 몬스터는 단번에 처치(엽전도 준다)
        void ClearCell(int k)
        {
            if (eliteKind[k] < 0) return;
            eliteKind[k] = -1;
            coins += data.eliteCoins;
            cellCleared.Add(k);
        }

        // 신수나 결계가 차지한 칸 (고급 몬스터가 나오지 않음)
        public bool CellTaken(int k) => k % 2 == 0 ? guardians[k / 2] : wards[k / 2];

        // 신수: 자기 방위 길의 몬스터를 간격마다 모두 친다.
        void Guardians()
        {
            for (int g = 0; g < 4; g++)
            {
                if (!guardians[g]) continue;
                guardianCooldown[g] -= data.tick;
                if (guardianCooldown[g] > 1e-4f) continue;
                guardianCooldown[g] += data.guardianInterval;
                float at = Directions[g][1] / 12f, dmg = guardianPower[g];
                bool any = false;
                for (int i = monsters.Count - 1; i >= 0; i--)
                {
                    var m = monsters[i];
                    if (LapDistance(m.lap, at) > data.guardianRange) continue;
                    any = true;
                    m.hp -= dmg;
                    m.lastHit = tickCount;
                    bool kill = m.hp <= 0f;
                    guardianHits.Add(new Shot { seat = g, lap = m.lap, kill = kill });
                    if (kill) { monsters.RemoveAt(i); Killed(); }
                }
                if (any) guardianFired.Add(g);
            }
        }

        // 간(산) 결계: 동북 칸 방향 길(앞뒤 wardRange)에서 몬스터가 느려진다
        float MoveFactor(float lap) => wards[WardStop] && LapDistance(lap, 45f / 360f) <= data.wardRange ? 1f - data.wardSlow : 1f;

        // 소환문 위치(길 비율): 1년차는 子 앞(맨 위), 해마다 시계 방향으로 한 자리(1/12)씩 옮긴다.
        public static float GateLap(int year) => ((year - 1) % 12) / 12f;

        // 이번 해 몬스터가 아직 다 나오지 않았으면 소환문이 열려 있다.
        public bool GateOpen => !lost && !cleared && spawned < WaveCount;

        // 다음 해 몬스터가 처음 나오기까지 남은 시간(초, -1 = 없음)과 그 해 (카운트다운 표시용)
        public float NextWaveIn
        {
            get
            {
                if (lost || cleared) return -1f;
                if (spawned == 0 && waveTime < data.firstDelay) return data.firstDelay - waveTime;
                if (year >= data.years) return -1f;
                return data.waveSeconds - waveTime + data.firstDelay;
            }
        }
        public int NextWaveYear => spawned == 0 && waveTime < data.firstDelay ? year : year + 1;

        // 오행 번호: 0 목, 1 화, 2 토, 3 금, 4 수
        public static int StemElement(int sexagenary) => (sexagenary % 10) / 2;
        static readonly int[] BranchElements = { 4, 2, 0, 0, 2, 1, 1, 2, 3, 3, 2, 4 };
        public static int BranchElement(int sexagenary) => BranchElements[sexagenary % 12];
        // 오행 비율(0~1). 아직 소환하지 않았으면 모두 20%.
        public float ElementShare(int e)
        {
            int total = 0;
            for (int i = 0; i < elements.Length; i++) total += elements[i];
            return total == 0 ? 1f / elements.Length : (float)elements[e] / total;
        }

        public static string StemName(int sexagenary) => Stems[sexagenary % 10];
        public static string BranchName(int sexagenary) => Branches[sexagenary % 12];

        // 이번 해에 나올 몬스터 수
        public int WaveCount => data.baseCount + data.countPerYear * (year - 1);

        // 이번 해가 끝나기까지 남은 시간(초)
        public float YearLeft => Math.Max(0f, data.waveSeconds - waveTime);

        // 육십갑자 이름 (1 = 甲子)
        public static string YearName(int year) => Stems[(year - 1) % 10] + Branches[(year - 1) % 12];

        // 한 틱 진행: 이동 → 마법진 소환 → 패배 판정 → 해 넘김
        public void Tick(Func<int, int> draw)
        {
            spawnedThisTick = 0;
            shots.Clear();
            linkShots.Clear();
            clashHits.Clear();
            eliteHeals.Clear();
            bossResult = bountyResult = lifeLost = 0;
            guardianFired.Clear();
            guardianHits.Clear();
            cellCleared.Clear();
            if (lost || cleared) return;
            tickCount++;

            float dt = data.tick;
            waveTime += dt;

            float step = dt / data.lapSeconds;
            for (int i = 0; i < monsters.Count; i++)
            {
                var m = monsters[i];
                m.lap += step * MoveFactor(m.lap);
                if (m.lap >= 1f) m.lap -= 1f;
            }
            if (bountyOn)
            {
                bountyLap += dt / Math.Max(.1f, data.bountyLapSeconds);
                if (bountyLap >= 1f) bountyLap -= 1f;
            }

            while (spawned < WaveCount && waveTime >= data.firstDelay + spawned * data.spawnInterval)
            {
                float hp = MonsterHp(year);
                monsters.Add(new Monster { id = nextId++, kind = (year - 1) % data.kinds, lap = GateLap(year), hp = hp, maxHp = hp });
                spawned++;
                spawnedThisTick++;
            }
            if (!yearEventDone && waveTime >= data.firstDelay) { yearEventDone = true; YearEvents(draw); }
            if (bossPendingTier >= 0 && bossKind < 0) { StartBoss(bossPendingTier); bossPendingTier = -1; }

            Attack(draw);
            LinkAttacks();
            EliteHeal();
            if (data.guardianOn) Guardians();

            // 보스 제한시간
            if (bossKind >= 0)
            {
                bossTime -= dt;
                if (bossTime <= 0f) { lifeLost += BossLifeLoss; bossKind = -1; bossResult = 2; }
            }
            if (bountyOn)
            {
                bountyTime -= dt;
                if (bountyTime <= 0f) { lifeLost += BountyLifeLoss; bountyOn = false; bountyResult = 2; }
            }
            // 몬스터가 넘치면 간격마다 라이프 1
            if (monsters.Count > data.lossCount)
            {
                overflowTime += dt;
                while (overflowTime >= data.overflowLifeSeconds) { overflowTime -= data.overflowLifeSeconds; lifeLost++; }
            }
            else overflowTime = 0f;
            if (lifeLost > 0) { life = Math.Max(0, life - lifeLost); if (life <= 0) { lost = true; return; } }

            if (waveTime >= data.waveSeconds)
            {
                // 마지막 해는 가운데 보스와 현상금 보스가 끝나야(잡거나 시간이 다 되어야) 완주
                if (year >= data.years) { if (bossKind < 0 && bossPendingTier < 0 && !bountyOn) cleared = true; return; }
                year++;
                waveTime = 0f;
                coins += Income(year);
                if (wards[WardEarth]) life = Math.Min(data.startLife, life + data.wardLife); // 곤(땅) 결계
                spawned = 0;
                yearEventDone = false;
            }
        }
    }
}
