using System;
using Rok;

// 밸런스 시뮬레이션: RokRun 규칙을 그대로 돌린다.
// 사용법: RokSim.dll [판 수] [전략 0 그대로 / 1 기둥 / 2 칸 / 3 줄 / 4 전체 리롤로 공명 늘리기] [덮어쓸 숫자 json] [기둥 0 안 엶 / 1 모아서 엶]
// 연결: 보스가 있으면 모두 충, 없고 고급 몬스터가 있으면 모두 삼합(삼합이 하나도 안 갖춰지면 모두 육합)으로 바꾸는 플레이어.
static class Program
{
    static void Main(string[] args)
    {
        int games = args.Length > 0 ? int.Parse(args[0]) : 200;
        int strategy = args.Length > 1 ? int.Parse(args[1]) : 0;
        int pillarMode = args.Length > 3 ? int.Parse(args[3]) : 1;
        // 게임과 같은 숫자: rok/Assets/Resources/WaveData.json (+ 세 번째 인자로 덮어쓸 json 파일)
        var opt = new System.Text.Json.JsonSerializerOptions { IncludeFields = true };
        var data = System.Text.Json.JsonSerializer.Deserialize<WaveData>(System.IO.File.ReadAllText("../../rok/Assets/Resources/WaveData.json"), opt);
        if (args.Length > 2 && args[2] != "-")
        {
            var over = System.Text.Json.Nodes.JsonNode.Parse(System.IO.File.ReadAllText(args[2])).AsObject();
            var baseObj = System.Text.Json.Nodes.JsonNode.Parse(System.IO.File.ReadAllText("../../rok/Assets/Resources/WaveData.json")).AsObject();
            foreach (var kv in over) baseObj[kv.Key] = kv.Value?.DeepClone();
            data = System.Text.Json.JsonSerializer.Deserialize<WaveData>(baseObj.ToJsonString(), opt);
        }
        int clear = 0; long yearSum = 0; int[] yearHist = new int[61];
        double lvSum = 0; int guardianSum = 0, wardSum = 0; long lifeSum = 0, bossKill = 0, bossFail = 0, eliteKill = 0; long pillar3 = 0, pillar4 = 0; int p3n = 0, p4n = 0; int[] stageCount = new int[4]; int multSum = 0, summons = 0, jackpots = 0;
        for (int g = 0; g < games; g++)
        {
            var rng = new Random(g * 7919 + 1);
            Func<int, int> draw = rng.Next;
            var run = new RokRun(data, draw);
            int guard = 0;
            while (!run.lost && !run.cleared && guard++ < 2000000)
            {
                // 기둥: 모으는 전략이면 다음 기둥 비용을 먼저 모은다
                if (pillarMode == 1 && run.CanOpenPillar) { run.OpenPillar(draw); if (run.NextPillar == 3) { pillar3 += run.year; p3n++; } else { pillar4 += run.year; p4n++; } }
                // 현상금 보스: 부를 수 있게 되면 바로 부른다 (예전 자동 등장과 같은 때)
                run.SummonBounty();
                // 연결 바꾸기
                Links(run);
                // 엽전이 모이면 바로 소환. 리롤은 소환 비용을 남기고 남는 엽전으로만 한다.
                int from = run.NextPillar == 2 ? saveFrom : save4From;
                int save = pillarMode == 1 && run.NextPillar >= 0 && run.year >= from ? run.PillarCost : 0;
                while (run.CanSummon && run.coins >= data.summonCost + save)
                {
                    int keep = data.summonCost + save;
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
                // 신수·결계: SACRED=1이면 조합식이 맞는 대로 바로 바친다 (기본은 안 바침)
                if (sacred) for (int k = 0; k < 4; k++) { if (run.SummonGuardian(k)) guardianSum++; if (run.SummonWard(k)) wardSum++; }
                run.Tick(draw);
                if (run.bossResult == 1) bossKill++; else if (run.bossResult == 2) bossFail++;
                if (run.bountyResult == 1) bossKill++; else if (run.bountyResult == 2) bossFail++;
                foreach (var ls in run.linkShots) if (ls.kill && ls.target < 8) eliteKill++;
            }
            lifeSum += run.life;
            int y = run.cleared ? 61 : run.year;
            if (run.cleared) clear++;
            yearSum += Math.Min(y, 60); yearHist[Math.Min(y, 60)]++;
            for (int s = 0; s < 12; s++) { lvSum += run.seatLevel[s]; int st = run.Stage(s); if (st >= 0) stageCount[st]++; }
        }
        Console.WriteLine($"전략 {strategy} · {games}판 · 클리어 {100.0 * clear / games:F1}% · 평균 도달 {1.0 * yearSum / games:F1}년");
        Console.WriteLine($"끝났을 때 자리 평균 레벨 {lvSum / games / 12:F1} · 단계 수(판당) 새끼 {1.0*stageCount[0]/games:F1} 성체 {1.0*stageCount[1]/games:F1} 왕 {1.0*stageCount[2]/games:F1} 영수 {1.0*stageCount[3]/games:F1}");
        Console.WriteLine($"끝났을 때 라이프 {1.0 * lifeSum / games:F1} · 판당 보스 잡음 {1.0 * bossKill / games:F1} 놓침 {1.0 * bossFail / games:F1} · 고급 몬스터 잡음 {1.0 * eliteKill / games:F1}");
        Console.WriteLine($"기둥 연 해 평균: 3번째 {(p3n > 0 ? 1.0 * pillar3 / p3n : 0):F1}({100.0 * p3n / games:F0}%) 4번째 {(p4n > 0 ? 1.0 * pillar4 / p4n : 0):F1}({100.0 * p4n / games:F0}%)");
        Console.WriteLine($"판당 소환 {1.0 * summons / games:F1}번 · 소환 평균 배수 {1.0 * multSum / summons:F2} · 배수 붙은 소환 {100.0 * jackpots / summons:F1}%");
        string h = ""; for (int i = 1; i <= 60; i += 5) { int c = 0; for (int k = i; k < i + 5 && k <= 60; k++) c += yearHist[k]; h += $"{i}~{i+4}:{c} "; }
        Console.WriteLine($"판당 신수 {1.0 * guardianSum / games:F2} · 결계 {1.0 * wardSum / games:F2} (SACRED={(sacred ? 1 : 0)})");
        Console.WriteLine("끝난 해 분포 " + h);
    }

    // 3번째 기둥 비용을 모으기 시작하는 해, 4번째 기둥 비용을 모으기 시작하는 해 (환경 변수, 없으면 1·99)
    static int saveFrom = int.TryParse(Environment.GetEnvironmentVariable("SAVE_FROM"), out var v) ? v : 1;
    static bool sacred = Environment.GetEnvironmentVariable("SACRED") == "1";
    static int save4From = int.TryParse(Environment.GetEnvironmentVariable("SAVE4_FROM"), out var v4) ? v4 : 99;

    static void Links(RokRun r)
    {
        int want;
        if (r.bossKind >= 0 || r.bountyOn) want = RokRun.KindClash;
        else if (r.EliteCount(0) + r.EliteCount(1) + r.EliteCount(2) > 0)
        {
            bool trineOk = false;
            for (int g = 0; g < 4; g++) if (r.LinkReady(g)) trineOk = true;
            want = trineOk ? RokRun.KindTrine : RokRun.KindHarmony;
        }
        else return;
        for (int g = 0; g < RokRun.Links.Length; g++) if (r.linkOn[g] != (RokRun.LinkKind(g) == want)) { r.SetAllLinks(want); return; }
    }

    static int Open(RokRun r) { int n = 0; for (int i = 0; i < 4; i++) if (r.IsOpen(i)) n++; return n; }
    static int Resonant(RokRun r) { int n = 0; for (int i = 0; i < 4; i++) if (r.IsOpen(i) && RokRun.IsResonant(r.pillars[i])) n++; return n; }
}
