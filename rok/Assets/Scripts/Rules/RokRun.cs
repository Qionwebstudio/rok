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
        public int summonsPerYear = 1;     // 한 해에 소환할 수 있는 횟수
        // 엽전 (임시 숫자: simulations.md 3번 A안 m≈0.2, 한 판 리롤 약 40번)
        public int startCoins = 5;         // 시작 엽전
        public int incomeBase = 1;         // 해마다 들어오는 엽전
        public int incomeStepYears = 10;   // 이 햇수마다 수입 +1
        public int rerollCost = 5;         // 기둥 하나 리롤 비용
    }

    // 길 위 몬스터 한 마리
    [Serializable]
    public sealed class Monster
    {
        public int id;
        public int kind;
        public float lap; // 길 맨 위(子 앞, 0)에서 시계 방향으로 진행한 비율, 0~1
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
        public int summonsLeft;   // 올해 남은 소환 횟수
        public int coins;         // 엽전
        // 소환한 오행 수 (0 목, 1 화, 2 토, 3 금, 4 수). 소환한 기둥마다 천간 1 + 지지 1을 센다.
        public int[] elements = new int[5];

        [NonSerialized] public WaveData data;
        [NonSerialized] public int spawnedThisTick; // 연출용: 이번 틱에 마법진에서 나온 수

        // draw(n): 0~n-1 난수
        public RokRun(WaveData data, Func<int, int> draw)
        {
            this.data = data;
            int open = Math.Min(data.startPillars, pillars.Length);
            for (int i = 0; i < open; i++) pillars[i] = draw(60);
            summonsLeft = data.summonsPerYear;
            coins = data.startCoins;
        }

        // 해가 바뀔 때 들어오는 엽전
        public int Income(int y) => data.incomeBase + (y - 1) / Math.Max(1, data.incomeStepYears);

        bool Playing => !lost && !cleared;
        public bool IsOpen(int i) => i >= 0 && i < pillars.Length && pillars[i] >= 0;
        public bool CanReroll(int i) => Playing && IsOpen(i) && coins >= data.rerollCost;

        // 리롤: 기둥 하나를 엽전을 내고 다시 뽑는다 (60갑자 그대로).
        public bool Reroll(int i, Func<int, int> draw)
        {
            if (!CanReroll(i)) return false;
            coins -= data.rerollCost;
            pillars[i] = draw(60);
            return true;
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

        public bool CanSummon => Playing && summonsLeft > 0;

        // 소환: 열린 기둥마다 지지 동물 1마리를 그 자리에 놓고, 다음 소환에 쓸 명식을 새로 뽑는다.
        // (지지 = 어느 자리에 들어가는지. 확률은 60갑자 그대로)
        // 오행은 실제 사주처럼 천간·지지 글자를 모두 센다. 공명(천간·지지 같은 오행)이면 그 오행에 2가 쌓인다.
        public bool Summon(Func<int, int> draw)
        {
            if (!CanSummon) return false;
            for (int i = 0; i < pillars.Length; i++)
            {
                int v = pillars[i];
                if (v < 0) continue;
                seats[v % 12]++;
                elements[StemElement(v)]++;
                elements[BranchElement(v)]++;
                pillars[i] = draw(60);
            }
            summonsLeft--;
            return true;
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
        public void Tick()
        {
            spawnedThisTick = 0;
            if (lost || cleared) return;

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
                monsters.Add(new Monster { id = nextId++, kind = (year - 1) % data.kinds, lap = GateLap(year) });
                spawned++;
                spawnedThisTick++;
            }

            if (monsters.Count > data.lossCount) { lost = true; return; }

            if (waveTime >= data.waveSeconds)
            {
                if (year >= data.years) { cleared = true; return; }
                year++;
                waveTime = 0f;
                summonsLeft = data.summonsPerYear;
                coins += Income(year);
                spawned = 0;
            }
        }
    }
}
