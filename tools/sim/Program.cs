using System;
using Rok;

// 밸런스 시뮬레이션: RokRun 규칙을 그대로 돌린다.
// 사용법: dotnet run -c Release -- [판 수] [전략 0 그대로 / 1 기둥 / 2 칸 / 3 줄 / 4 전체 리롤로 공명 늘리기] [덮어쓸 숫자 json]
static class Program
{
    static void Main(string[] args)
    {
        int games = args.Length > 0 ? int.Parse(args[0]) : 200;
        int strategy = args.Length > 1 ? int.Parse(args[1]) : 0;
        // 게임과 같은 숫자: rok/Assets/Resources/WaveData.json (+ 세 번째 인자로 덮어쓸 json 파일)
        var opt = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        var data = System.Text.Json.JsonSerializer.Deserialize<WaveData>(System.IO.File.ReadAllText("../../rok/Assets/Resources/WaveData.json"), opt);
        if (args.Length > 2)
        {
            var over = System.Text.Json.Nodes.JsonNode.Parse(System.IO.File.ReadAllText(args[2])).AsObject();
            var baseObj = System.Text.Json.Nodes.JsonNode.Parse(System.IO.File.ReadAllText("../../rok/Assets/Resources/WaveData.json")).AsObject();
            foreach (var kv in over) baseObj[kv.Key] = kv.Value?.DeepClone();
            data = System.Text.Json.JsonSerializer.Deserialize<WaveData>(baseObj.ToJsonString(), opt);
        }
        int clear = 0; long yearSum = 0; int[] yearHist = new int[61];
        double lvSum = 0; int guardianSum = 0; int[] stageCount = new int[4]; int multSum = 0, summons = 0, jackpots = 0;
        for (int g = 0; g < games; g++)
        {
            var rng = new Random(g * 7919 + 1);
            Func<int, int> draw = rng.Next;
            var run = new RokRun(data, draw);
            int guard = 0;
            while (!run.lost && !run.cleared && guard++ < 2000000)
            {
                // 엽전이 모이면 바로 소환. 리롤은 소환 비용을 남기고 남는 엽전으로만 한다.
                while (run.CanSummon)
                {
                    int keep = data.summonCost;
                    if (strategy == 1)
                    {
                        // 공명이 아닌 기둥은 엽전이 있으면 기둥 리롤
                        for (int i = 0; i < 4; i++)
                            while (run.IsOpen(i) && !RokRun.IsResonant(run.pillars[i]) && run.coins >= run.RerollCost + keep) run.Reroll(i, draw);
                    }
                    else if (strategy == 2)
                    {
                        // 공명이 아닌 기둥은 천간 칸만 리롤 (지지 = 자리는 그대로)
                        for (int i = 0; i < 4; i++)
                            while (run.IsOpen(i) && !RokRun.IsResonant(run.pillars[i]) && run.coins >= run.RerollCost + keep) run.RerollCell(i, 0, draw);
                    }
                    else if (strategy == 3)
                    {
                        // 공명 기둥이 절반 미만이면 천간 줄 리롤
                        while (run.coins >= run.RerollCost + keep && Resonant(run) * 2 < Open(run)) run.RerollRow(0, draw);
                    }
                    else if (strategy == 4)
                    {
                        // 공명 기둥이 2개 미만이면 전체 리롤
                        while (run.coins >= run.RerollCost + keep && Resonant(run) < 2) run.RerollAll(draw);
                    }
                    run.Summon(draw);
                    summons++; multSum += run.lastMultiplier; if (run.lastMultiplier > 1) jackpots++;
                }
                run.Tick(draw);
            }
            int y = run.cleared ? 61 : run.year;
            if (run.cleared) clear++;
            yearSum += Math.Min(y, 60); yearHist[Math.Min(y, 60)]++;
            for (int k = 0; k < 4; k++) if (run.guardians[k]) guardianSum++;
            for (int s = 0; s < 12; s++) { lvSum += run.seatLevel[s]; int st = run.Stage(s); if (st >= 0) stageCount[st]++; }
        }
        Console.WriteLine($"전략 {strategy} · {games}판 · 클리어 {100.0 * clear / games:F1}% · 평균 도달 {1.0 * yearSum / games:F1}년");
        Console.WriteLine($"끝났을 때 자리 평균 레벨 {lvSum / games / 12:F1} · 단계 수(판당) 새끼 {1.0*stageCount[0]/games:F1} 성체 {1.0*stageCount[1]/games:F1} 왕 {1.0*stageCount[2]/games:F1} 영수 {1.0*stageCount[3]/games:F1}");
        Console.WriteLine($"끝났을 때 신수 수(판당) {1.0 * guardianSum / games:F2}");
        Console.WriteLine($"판당 소환 {1.0 * summons / games:F1}번 · 소환 평균 배수 {1.0 * multSum / summons:F2} · 배수 붙은 소환 {100.0 * jackpots / summons:F1}%");
        string h = ""; for (int i = 1; i <= 60; i += 5) { int c = 0; for (int k = i; k < i + 5 && k <= 60; k++) c += yearHist[k]; h += $"{i}~{i+4}:{c} "; }
        Console.WriteLine("끝난 해 분포 " + h);
    }

    static int Open(RokRun r) { int n = 0; for (int i = 0; i < 4; i++) if (r.IsOpen(i)) n++; return n; }
    static int Resonant(RokRun r) { int n = 0; for (int i = 0; i < 4; i++) if (r.IsOpen(i) && RokRun.IsResonant(r.pillars[i])) n++; return n; }
}
