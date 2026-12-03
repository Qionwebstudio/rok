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
    }

    // 길 위 몬스터 한 마리
    [Serializable]
    public sealed class Monster
    {
        public int id;
        public int kind;
        public float lap; // 마법진(0)에서 시계 방향으로 진행한 비율, 0~1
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

        [NonSerialized] public WaveData data;
        [NonSerialized] public int spawnedThisTick; // 연출용: 이번 틱에 마법진에서 나온 수

        public RokRun(WaveData data) { this.data = data; }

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
                monsters.Add(new Monster { id = nextId++, kind = (year - 1) % data.kinds, lap = 0f });
                spawned++;
                spawnedThisTick++;
            }

            if (monsters.Count > data.lossCount) { lost = true; return; }

            if (waveTime >= data.waveSeconds)
            {
                if (year >= data.years) { cleared = true; return; }
                year++;
                waveTime = 0f;
                spawned = 0;
            }
        }
    }
}
