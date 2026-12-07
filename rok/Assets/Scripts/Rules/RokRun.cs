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
        public int rerollCost = 3;         // 첫 유료 리롤
        public int rerollCostStep = 2;     // 유료 리롤 한 번 더 할 때마다 늘어나는 비용
        public int[] pillarOpenYears = { 20, 40 }; // 이 해가 시작될 때 다음 기둥이 열린다 (왼쪽부터 차례로)

        // 몬스터 체력 (임시: simulations.md 5번)
        public float monsterHp = 30f;      // 1년차 체력
        public float monsterHpGrowth = 1.13f; // 해마다 곱해지는 배수

        // 동물 공격 (게임이 만든 규칙). 자리마다 동물 1마리가 대표로 공격한다.
        public float attackInterval = 0.8f; // 공격 간격(초)
        public float attackRange = 0.11f;   // 사거리(길 한 바퀴 비율). 자리 각도에서 앞뒤로 이만큼
        public float baseDamage = 10f;
        public float countBonus = 0.1f;     // 그 자리 동물 1마리 늘 때마다 +10%
        public float levelBonus = 0.15f;    // 레벨 1 오를 때마다 +15%
        public float[] stageDamage = { 1f, 1.5f, 2.2f, 3.2f }; // 새끼·성체·왕·영수 배수

        // 레벨·경험치 (자리마다). 소환할 때 그 지지 자리에 경험치가 쌓인다.
        public int expPerAnimal = 10;       // 동물 1마리 소환 경험치
        public int expNeedBase = 5;         // 레벨 1→2에 필요한 경험치
        public int expNeedStep = 5;         // 레벨마다 늘어나는 필요 경험치
        public int maxLevel = 20;
        public int[] stageLevels = { 1, 5, 10, 15 }; // 이 레벨부터 새끼·성체·왕·영수

        // 공명 경험치 배수: 한 번 소환할 때 공명 기둥(천간·지지 같은 오행)이 2·3·4개면 확률에 따라 배수.
        // resMultN[i]가 나올 확률 = resWeightN[i] / 합. 공명 0~1개는 ×1.
        public int[] resMult2 = { 2, 3, 5 };   public int[] resWeight2 = { 60, 30, 10 };
        public int[] resMult3 = { 3, 5, 10 };  public int[] resWeight3 = { 50, 35, 15 };
        public int[] resMult4 = { 5, 10, 20 }; public int[] resWeight4 = { 50, 35, 15 };

        // 삼합 번개 (지지 삼합은 전통, 번개 효과는 게임이 만든 규칙).
        // 삼합 세 자리 동물이 모두 trineMinStage 단계 이상이면, 그 삼합이 갖춰진 때부터 trineInterval초마다(삼합마다 따로)
        // 세 자리 안테나가 번개로 이어져 삼각형을 이루고, 번개 선에 닿은 길 위 몬스터가 모두 피해를 받는다.
        public int trineMinStage = 1;      // 1 = 성체부터
        public float trineInterval = 3f;   // 번개 간격(초)
        public float trineDamage = 1f;     // 피해 = 세 자리 한 번 공격 피해 평균 × 이 값
        public float trineReach = 1.18f;   // 안테나 거리 ÷ 길 반지름 (화면이 실제 배치로 다시 넣는다)
        public float trineWidth = 0.15f;   // 번개에 맞는 너비(선에서 양옆, 길 반지름 비율)

        // 신수 (지지 방합은 전통, 신수 소환·공격은 게임이 만든 규칙).
        // 방합 가운데 자리가 guardianCenterStage(왕) 이상, 양옆 두 자리가 guardianSideStage(성체) 이상이면 신수가 나온다.
        // 신수는 자기 방위의 길(가운데 자리 각도에서 앞뒤 guardianRange)을 지나는 몬스터를 guardianInterval초마다 모두 친다.
        public int guardianCenterStage = 2;
        public int guardianSideStage = 1;
        public float guardianInterval = 2f;
        public float guardianRange = 0.125f;   // 길 한 바퀴 비율 (세 자리 몫 = 0.125)
        public float guardianDamage = 0.3f;    // 피해 = 가운데 자리 한 번 공격 피해 × 이 값
    }

    // 길 위 몬스터 한 마리
    [Serializable]
    public sealed class Monster
    {
        public int id;
        public int kind;
        public float lap; // 길 맨 위(子 앞, 0)에서 시계 방향으로 진행한 비율, 0~1
        public float hp;
        public int lastHit = -100; // 마지막으로 맞은 틱 (연출용)
    }

    // 연출용 공격 기록: 어느 자리가 길 어디(lap)의 몬스터를 쳤는지
    public struct Shot
    {
        public int seat;
        public float lap;
        public bool kill;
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
        public float[] trineCooldown = { -1f, -1f, -1f, -1f };    // 삼합마다 다음 번개까지 남은 시간(초), -1 = 안 갖춰짐
        public bool[] guardians = new bool[4];                    // 방합마다 신수가 나왔는지 (북 현무·동 청룡·남 주작·서 백호)
        public float[] guardianCooldown = new float[4];

        [NonSerialized] public WaveData data;
        [NonSerialized] public int spawnedThisTick; // 연출용: 이번 틱에 마법진에서 나온 수
        [NonSerialized] public readonly List<Shot> shots = new List<Shot>(); // 연출용: 이번 틱 공격
        // 연출용: 마지막 소환의 공명 기둥 수와 경험치 배수
        [NonSerialized] public int lastResonance, lastMultiplier = 1, summonSerial;
        // 연출용: 이번 틱에 번개가 나간 삼합 번호, 번개에 맞은 몬스터 자리(lap)와 처치 여부
        [NonSerialized] public readonly List<int> trineFired = new List<int>();
        [NonSerialized] public readonly List<Shot> trineHits = new List<Shot>();
        // 연출용: 마지막 소환에서 기둥마다 동물이 들어간 자리(-1 = 닫힌 기둥)
        [NonSerialized] public readonly int[] lastSummonSeats = { -1, -1, -1, -1 };
        [NonSerialized] public readonly int[] lastSummonExp = new int[4]; // 기둥마다 들어간 경험치(새로 온 동물은 0)
        [NonSerialized] readonly int[] summonMult = new int[4];
        // 연출용: 이번 틱에 공격한 신수 번호, 신수에 맞은 몬스터(seat = 신수 번호)
        [NonSerialized] public readonly List<int> guardianFired = new List<int>();
        [NonSerialized] public readonly List<Shot> guardianHits = new List<Shot>();

        // draw(n): 0~n-1 난수
        public RokRun(WaveData data, Func<int, int> draw)
        {
            this.data = data;
            int open = Math.Min(data.startPillars, pillars.Length);
            for (int i = 0; i < open; i++) pillars[i] = draw(60);
            coins = data.startCoins;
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

        // 자리마다 사거리 안에서 가장 먼저 나온 몬스터를 친다. 죽으면 길에서 뺀다.
        void Attack()
        {
            float dt = data.tick;
            for (int s = 0; s < 12; s++)
            {
                if (seats[s] <= 0) continue;
                if (seatCooldown[s] > 0f) { seatCooldown[s] -= dt; if (seatCooldown[s] > 0f) continue; }
                float at = s / 12f;
                Monster target = null;
                for (int i = 0; i < monsters.Count; i++)
                {
                    var m = monsters[i];
                    if (LapDistance(m.lap, at) > data.attackRange) continue;
                    if (target == null || m.id < target.id) target = m; // 먼저 나온 몬스터 먼저
                }
                if (target == null) continue;
                seatCooldown[s] += data.attackInterval;
                if (seatCooldown[s] < 0f) seatCooldown[s] = 0f;
                target.hp -= Damage(s);
                target.lastHit = tickCount;
                bool kill = target.hp <= 0f;
                shots.Add(new Shot { seat = s, lap = target.lap, kill = kill });
                if (kill) { monsters.Remove(target); Killed(); }
            }
        }

        // 몬스터를 잡으면 엽전
        void Killed()
        {
            kills++;
            coins += data.killCoins;
        }

        // 지지 삼합: 申子辰(수), 亥卯未(목), 寅午戌(화), 巳酉丑(금). 자리 번호(子=0 … 亥=11), 원 위에서 정삼각형.
        public static readonly int[][] Trines = { new[] { 8, 0, 4 }, new[] { 11, 3, 7 }, new[] { 2, 6, 10 }, new[] { 5, 9, 1 } };

        // 삼합 세 자리 동물이 모두 trineMinStage(성체) 이상
        public bool TrineActive(int g)
        {
            var t = Trines[g];
            int m = data.trineMinStage;
            return Stage(t[0]) >= m && Stage(t[1]) >= m && Stage(t[2]) >= m;
        }

        // 삼합 번개: 삼합마다 따로, 갖춰진 때부터 간격마다 번개를 쏜다. 갖춰지지 않으면 시계를 끈다(-1).
        void Trine()
        {
            for (int g = 0; g < Trines.Length; g++)
            {
                if (!TrineActive(g)) { trineCooldown[g] = -1f; continue; }
                if (trineCooldown[g] < 0f) { trineCooldown[g] = data.trineInterval; continue; } // 방금 갖춰짐
                trineCooldown[g] -= data.tick;
                if (trineCooldown[g] > 1e-4f) continue;
                trineCooldown[g] += data.trineInterval;
                trineFired.Add(g);
                var t = Trines[g];
                float dmg = data.trineDamage * (Damage(t[0]) + Damage(t[1]) + Damage(t[2])) / 3f;
                for (int i = monsters.Count - 1; i >= 0; i--)
                {
                    var m = monsters[i];
                    if (!OnTriangle(m.lap, t)) continue;
                    m.hp -= dmg;
                    m.lastHit = tickCount;
                    bool kill = m.hp <= 0f;
                    trineHits.Add(new Shot { seat = g, lap = m.lap, kill = kill });
                    if (kill) { monsters.RemoveAt(i); Killed(); }
                }
            }
        }

        // 지지 방합과 신수: 북 亥子丑 현무, 동 寅卯辰 청룡, 남 巳午未 주작, 서 申酉戌 백호. 가운데(1번)가 왕, 양옆이 성체 이상.
        public static readonly int[][] Directions = { new[] { 11, 0, 1 }, new[] { 2, 3, 4 }, new[] { 5, 6, 7 }, new[] { 8, 9, 10 } };

        public bool GuardianReady(int g)
        {
            var d = Directions[g];
            return Stage(d[1]) >= data.guardianCenterStage && Stage(d[0]) >= data.guardianSideStage && Stage(d[2]) >= data.guardianSideStage;
        }

        // 신수: 조건이 처음 갖춰지면 나와서(단계는 내려가지 않아 계속 남는다) 자기 방위 길의 몬스터를 간격마다 모두 친다.
        void Guardians()
        {
            for (int g = 0; g < 4; g++)
            {
                if (!guardians[g])
                {
                    if (!GuardianReady(g)) continue;
                    guardians[g] = true;
                    guardianCooldown[g] = data.guardianInterval;
                    continue;
                }
                guardianCooldown[g] -= data.tick;
                if (guardianCooldown[g] > 1e-4f) continue;
                guardianCooldown[g] += data.guardianInterval;
                var d = Directions[g];
                float at = d[1] / 12f, dmg = data.guardianDamage * Damage(d[1]);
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

        // 길 위 lap 지점이 삼합 삼각형(세 안테나를 잇는 선) 가까이 있는지. 길 반지름 = 1, 안테나 = trineReach.
        bool OnTriangle(float lap, int[] t)
        {
            double a = lap * Math.PI * 2;
            double px = Math.Sin(a), py = Math.Cos(a);
            for (int k = 0; k < 3; k++)
            {
                double a0 = t[k] * Math.PI / 6, a1 = t[(k + 1) % 3] * Math.PI / 6;
                double x0 = data.trineReach * Math.Sin(a0), y0 = data.trineReach * Math.Cos(a0);
                double x1 = data.trineReach * Math.Sin(a1), y1 = data.trineReach * Math.Cos(a1);
                double dx = x1 - x0, dy = y1 - y0;
                double u = Math.Max(0, Math.Min(1, ((px - x0) * dx + (py - y0) * dy) / (dx * dx + dy * dy)));
                double ex = x0 + dx * u - px, ey = y0 + dy * u - py;
                if (ex * ex + ey * ey <= data.trineWidth * data.trineWidth) return true;
            }
            return false;
        }

        // 정해진 해가 되면 닫힌 기둥 중 가장 왼쪽을 연다.
        void OpenPillarIfDue(Func<int, int> draw)
        {
            if (data.pillarOpenYears == null) return;
            for (int k = 0; k < data.pillarOpenYears.Length; k++)
            {
                if (data.pillarOpenYears[k] != year) continue;
                for (int i = 0; i < pillars.Length; i++)
                    if (pillars[i] < 0) { pillars[i] = draw(60); break; }
            }
        }

        // 소환문 위치(길 비율): 1년차는 子 앞(맨 위), 해마다 시계 방향으로 한 자리(1/12)씩 옮긴다.
        public static float GateLap(int year) => ((year - 1) % 12) / 12f;

        // 이번 해 몬스터가 아직 다 나오지 않았으면 소환문이 열려 있다.
        public bool GateOpen => !lost && !cleared && spawned < WaveCount;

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
            trineFired.Clear();
            trineHits.Clear();
            guardianFired.Clear();
            guardianHits.Clear();
            if (lost || cleared) return;
            tickCount++;

            float dt = data.tick;
            waveTime += dt;

            float step = dt / data.lapSeconds;
            for (int i = 0; i < monsters.Count; i++)
            {
                var m = monsters[i];
                m.lap += step;
                if (m.lap >= 1f) m.lap -= 1f;
            }

            while (spawned < WaveCount && waveTime >= data.firstDelay + spawned * data.spawnInterval)
            {
                monsters.Add(new Monster { id = nextId++, kind = (year - 1) % data.kinds, lap = GateLap(year), hp = MonsterHp(year) });
                spawned++;
                spawnedThisTick++;
            }

            Attack();
            Trine();
            Guardians();

            if (monsters.Count > data.lossCount) { lost = true; return; }

            if (waveTime >= data.waveSeconds)
            {
                if (year >= data.years) { cleared = true; return; }
                year++;
                waveTime = 0f;
                coins += Income(year);
                OpenPillarIfDue(draw);
                spawned = 0;
            }
        }
    }
}
