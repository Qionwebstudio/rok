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

        [NonSerialized] public WaveData data;
        [NonSerialized] public int spawnedThisTick; // 연출용: 이번 틱에 마법진에서 나온 수

        // draw(n): 0~n-1 난수
        public RokRun(WaveData data, Func<int, int> draw)
        {
            this.data = data;
            int open = Math.Min(data.startPillars, pillars.Length);
            for (int i = 0; i < open; i++) pillars[i] = draw(60);
            summonsLeft = data.summonsPerYear;
        }

        public bool CanSummon => !lost && !cleared && summonsLeft > 0;

        // 소환: 열린 기둥마다 지지 동물 1마리를 그 자리에 놓고, 다음 소환에 쓸 명식을 새로 뽑는다.
        // (지지 = 어느 자리에 들어가는지. 확률은 60갑자 그대로)
        public bool Summon(Func<int, int> draw)
        {
            if (!CanSummon) return false;
            for (int i = 0; i < pillars.Length; i++)
            {
                if (pillars[i] < 0) continue;
                seats[pillars[i] % 12]++;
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
                spawned = 0;
            }
        }
    }
}
