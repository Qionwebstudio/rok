using UnityEngine;

namespace Rok
{
    // 가운데 두 겹: 회색 8칸 고급 몬스터(버프/디버프)와 가운데 음양 문양 위 보스·현상금 보스 (규칙은 RokRun).
    // 고급 몬스터 효과 연출:
    //  - 치유: 몸에서 초록 물결이 퍼지고, 길 위 몬스터마다 초록 빛 알갱이가 솟는다.
    //  - 수호: 살아 있는 동안 길 위 몬스터마다 푸른 보호막이 일렁인다.
    //  - 저주: 그 칸 방향 동물에게 어둠이 계속 감돈다(몸이 어두워지고 검보라 기운·연기가 피어오름).
    public sealed partial class RokGame
    {
        readonly SpriteRenderer[] eliteR = new SpriteRenderer[8], eliteAura = new SpriteRenderer[8], eliteWave = new SpriteRenderer[8];
        readonly int[] eliteShown = { -1, -1, -1, -1, -1, -1, -1, -1 };
        readonly float[] eliteAppearT = new float[8], eliteWaveT = new float[8], eliteHitT = new float[8];
        Sprite[] eliteSprites, bossSprites;
        SpriteRenderer bossR, bossAura;
        int bossShown = -1;
        float bossAppearT = -1f, bossHitT = -1f;
        // 길 위 현상금 보스 (2026-12-09 사용자 요청: 일반 몬스터 길에 등장, 머리 위에 제한시간·체력 막대)
        SpriteRenderer bountyR, bountyAura;
        bool bountyShown;
        float bountyAppearT = -1f, bountyHitT = -1f;
        Vector2 bountyLastFoot;
        Color[] eliteColor;
        // 저주: 자리마다 어둠 기운 + 연기 3개
        readonly SpriteRenderer[] curseAura = new SpriteRenderer[12];
        readonly SpriteRenderer[] curseSmoke = new SpriteRenderer[36];
        static readonly Color CurseTint = new Color(.55f, .45f, .7f);
        // 수호: 길 위 몬스터 보호막 (몬스터 수만큼 늘린다)
        readonly System.Collections.Generic.List<SpriteRenderer> shieldPool = new System.Collections.Generic.List<SpriteRenderer>();
        // 치유: 솟는 초록 알갱이
        const int HealPool = 96;
        readonly SpriteRenderer[] healR = new SpriteRenderer[HealPool];
        readonly float[] healT = new float[HealPool];
        readonly int[] healMonster = new int[HealPool]; // 따라갈 몬스터 id
        readonly float[] healX = new float[HealPool];
        int healNext;
        // 알림 글자 (보스 잡음·놓침, 라이프)
        string centerText; float centerT = -1f; Color centerColor;
        string[] secondsText;

        void SetupCenter()
        {
            var ec = layout.eliteColors;
            eliteColor = new Color[3];
            for (int i = 0; i < 3; i++) eliteColor[i] = new Color(ec[i * 3], ec[i * 3 + 1], ec[i * 3 + 2]);
            eliteSprites = new Sprite[3];
            for (int i = 0; i < 3; i++) eliteSprites[i] = FootSprite(layout.enemies[layout.eliteEnemy[i] % layout.enemies.Length], layout.eliteHeight);
            bossSprites = new Sprite[2];
            for (int i = 0; i < 2; i++) bossSprites[i] = FootSprite(layout.enemies[layout.bossEnemy[i] % layout.enemies.Length], layout.bossHeight);
            for (int k = 0; k < 8; k++)
            {
                eliteAura[k] = MakeFx("EliteAura", softDot, -2880);
                eliteR[k] = MakeFx("Elite", eliteSprites[0], -2870);
                eliteWave[k] = MakeFx("EliteWave", ringSprite, -2860);
                eliteWaveT[k] = eliteHitT[k] = -1f;
            }
            bossAura = MakeFx("BossAura", softDot, -2880);
            bossR = MakeFx("Boss", bossSprites[1], -2865);
            bountyAura = MakeFx("BountyAura", softDot, 0);
            bountyR = MakeFx("Bounty", FootSprite(layout.enemies[layout.bossEnemy[0] % layout.enemies.Length], BountyHeightPx), 0);
            for (int s = 0; s < 12; s++) curseAura[s] = MakeFx("CurseAura", softDot, 0);
            for (int i = 0; i < curseSmoke.Length; i++) curseSmoke[i] = MakeFx("CurseSmoke", softDot, 0);
            for (int i = 0; i < HealPool; i++) { healR[i] = MakeFx("HealMote", softDot, 2970); healT[i] = -1f; }
            secondsText = new string[121];
            for (int i = 0; i < secondsText.Length; i++) secondsText[i] = i + Texts.SecondsSuffix;
            SetupClashRings();
        }

        // 발끝 기준 스프라이트 (키 = 전장 px)
        Sprite FootSprite(string path, float heightPx)
        {
            var t = Resources.Load<Texture2D>(path);
            return Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0f), t.height / (heightPx * pxToWorld));
        }

        // 회색 칸 가운데 (위에서 시계 방향 45도 × k)
        Vector2 EliteCenter(int k)
        {
            float a = k * Mathf.PI / 4f, d = layout.pathRx * layout.eliteRing;
            return FieldToWorld(layout.pathCx + Mathf.Sin(a) * d, layout.pathCy - Mathf.Cos(a) * d);
        }

        Vector2 BossCenter() => FieldToWorld(layout.pathCx, layout.pathCy);

        // 현상금 보스 키(전장 px). Layout.json bountyHeight가 없으면 일반 몬스터의 1.6배.
        float BountyHeightPx => layout.bountyHeight > 0f ? layout.bountyHeight : layout.monsterHeight * 1.6f;

        // 현상금 보스 발끝(월드): 일반 몬스터처럼 길 위, 틱 사이를 이어 그린다. 사라진 뒤에는 마지막 자리.
        Vector2 BountyFoot()
        {
            if (!run.bountyOn) return bountyLastFoot;
            float ahead = (run.lost || run.cleared) ? 0f : acc / Mathf.Max(.1f, run.data.bountyLapSeconds);
            bountyLastFoot = PathPoint(run.bountyLap + ahead) - new Vector2(0f, layout.monsterFoot * BountyHeightPx * pxToWorld);
            return bountyLastFoot;
        }

        // 현상금 보스 몸 가운데 (공격·충이 닿는 곳)
        Vector2 BountyCenter() => BountyFoot() + new Vector2(0f, BountyHeightPx * pxToWorld * .5f);

        void ShowCenterText(string text, Color c)
        {
            centerText = text; centerColor = c; centerT = 0f;
        }

        // 이번 틱 기록 → 연출
        void QueueCenter()
        {
            var shots = run.linkShots;
            for (int i = 0; i < shots.Count; i++)
            {
                int t = shots[i].target;
                if (t >= 0 && t < 8) eliteHitT[t] = 0f; // 보스는 숫자가 뜰 때(번개가 닿을 때) 붉어진다 (RokGame.Hits.HitLand)
            }
            var heals = run.eliteHeals;
            for (int i = 0; i < heals.Count; i++)
            {
                eliteWaveT[heals[i]] = 0f;
                // 길 위 몬스터마다 초록 알갱이 (많으면 앞에서부터)
                var list = run.monsters;
                for (int m = 0; m < list.Count && m < 24; m++)
                {
                    int k = healNext; healNext = (healNext + 1) % HealPool;
                    healT[k] = 0f; healMonster[k] = list[m].id; healX[k] = ((m * 37) % 11 - 5) * .1f;
                }
            }
            if (run.bossResult == 1) ShowCenterText(Texts.BossDown, Gold);
            if (run.bountyResult == 1)
            {
                ShowCenterText(string.Format(Texts.BountyRewardFormat, run.bossCoins), Gold);
                Burst(BountyCenter(), BountyHeightPx * pxToWorld * 1.8f, Gold);
            }
            if (run.bountyResult == 2) Burst(BountyCenter(), BountyHeightPx * pxToWorld * 1.4f, new Color(.5f, .3f, .3f)); // 시간 초과: 사라짐
            if (run.lifeLost > 0) ShowCenterText(string.Format(Texts.LifeLossFormat, run.lifeLost), new Color(1f, .35f, .3f));
            if (run.bossResult == 2 || run.bountyResult == 2) shakeT = 0f;
        }

        void DrawCenter(float dt)
        {
            // 고급 몬스터
            for (int k = 0; k < 8; k++)
            {
                int kind = run.eliteKind[k];
                if (kind != eliteShown[k])
                {
                    if (kind >= 0) { eliteAppearT[k] = 0f; eliteR[k].sprite = eliteSprites[kind]; }
                    else if (eliteShown[k] >= 0) Burst(EliteCenter(k), layout.eliteHeight * pxToWorld * 1.6f, eliteColor[eliteShown[k]]);
                    eliteShown[k] = kind;
                }
                var r = eliteR[k]; var aura = eliteAura[k]; var wave = eliteWave[k];
                if (kind < 0) { r.enabled = aura.enabled = wave.enabled = false; continue; }
                var ec = eliteColor[kind];
                Vector2 c = EliteCenter(k);
                float h = layout.eliteHeight * pxToWorld, scale = 1f;
                if (eliteAppearT[k] >= 0f)
                {
                    eliteAppearT[k] += dt;
                    float p = Mathf.Clamp01(eliteAppearT[k] / .6f);
                    scale = p < .7f ? Mathf.Lerp(0f, 1.2f, p / .7f) : Mathf.Lerp(1.2f, 1f, (p - .7f) / .3f);
                    if (p >= 1f) eliteAppearT[k] = -1f;
                }
                float bob = Mathf.Sin(Time.time * 2.5f + k) * h * .04f;
                r.enabled = true;
                r.transform.position = c + new Vector2(0f, -h * .45f + bob);
                r.transform.localScale = new Vector3(scale, scale, 1f);
                r.flipX = c.x < BossCenter().x; // 가운데를 보게
                Color body = Color.Lerp(Color.white, ec, .25f);
                if (eliteHitT[k] >= 0f) { eliteHitT[k] += dt; if (eliteHitT[k] > .25f) eliteHitT[k] = -1f; else body = new Color(1f, .5f, .5f); }
                r.color = body;
                // 종류 색 기운: 수호는 천천히 크게, 저주는 어둡게 일렁인다
                aura.enabled = true;
                aura.transform.position = c;
                float pulse = .5f + .5f * Mathf.Sin(Time.time * (kind == 2 ? 5f : 3f) + k);
                float az = h * (1.5f + .25f * pulse) * scale;
                aura.transform.localScale = new Vector3(az, az * .8f, 1f);
                aura.color = new Color(ec.r, ec.g, ec.b, .55f + .25f * pulse);
                // 효과 물결: 치유는 치유할 때 크게, 수호·저주는 계속 작게
                if (kind == 0 && eliteWaveT[k] >= 0f)
                {
                    eliteWaveT[k] += dt;
                    float q = eliteWaveT[k] / layout.eliteWaveSeconds;
                    if (q >= 1f) { eliteWaveT[k] = -1f; wave.enabled = false; }
                    else
                    {
                        wave.enabled = true;
                        wave.transform.position = c;
                        float wr = layout.pathRx * pxToWorld * (.2f + 1.3f * q);
                        wave.transform.localScale = Vector3.one * wr;
                        wave.color = new Color(ec.r, ec.g, ec.b, .9f * (1f - q));
                    }
                }
                else if (kind != 0)
                {
                    float q = (Time.time * .8f + k * .3f) % 1f;
                    wave.enabled = true;
                    wave.transform.position = c;
                    wave.transform.localScale = Vector3.one * h * (.8f + .9f * q);
                    wave.color = new Color(ec.r, ec.g, ec.b, .7f * (1f - q));
                }
                else wave.enabled = false;
            }

            DrawBoss(dt);
            DrawBounty(dt);
            DrawCurse();
            DrawShields();
            DrawHeals(dt);
        }

        void DrawBoss(float dt)
        {
            int kind = run.bossKind;
            if (kind != bossShown)
            {
                if (kind >= 0) { bossAppearT = 0f; bossR.sprite = bossSprites[kind]; }
                else if (bossShown >= 0) Burst(BossCenter(), layout.bossHeight * pxToWorld * 1.8f, bossShown == 0 ? Gold : new Color(1f, .4f, .3f));
                bossShown = kind;
            }
            if (kind < 0) { bossR.enabled = bossAura.enabled = false; return; }
            Vector2 c = BossCenter();
            float h = layout.bossHeight * pxToWorld, scale = 1f;
            Color glowC = kind == 0 ? new Color(1f, .8f, .3f) : new Color(.9f, .2f, .25f);
            if (bossAppearT >= 0f)
            {
                bossAppearT += dt;
                float p = Mathf.Clamp01(bossAppearT / layout.bossAppearSeconds);
                scale = p < .7f ? Mathf.Lerp(0f, 1.15f, p / .7f) : Mathf.Lerp(1.15f, 1f, (p - .7f) / .3f);
                if (p >= 1f) bossAppearT = -1f;
            }
            bossR.enabled = bossAura.enabled = true;
            bossR.transform.position = c + new Vector2(0f, -h * .4f + Mathf.Sin(Time.time * 1.6f) * h * .03f) + KickOffset(bossKickT, h);
            bossR.transform.localScale = Vector3.Scale(new Vector3(scale, scale, 1f), KickScale(bossKickT));
            Color body = kind == 0 ? new Color(1f, .92f, .7f) : Color.white;
            if (bossHitT >= 0f) { bossHitT += dt; if (bossHitT > layout.bossFlashSeconds) bossHitT = -1f; else body = new Color(1f, .45f, .4f); }
            // 제한시간이 얼마 안 남으면 붉게 깜빡
            if (run.bossTime < 8f) body = Color.Lerp(body, new Color(1f, .3f, .3f), .5f + .5f * Mathf.Sin(Time.time * 12f));
            bossR.color = body;
            float pulse = .5f + .5f * Mathf.Sin(Time.time * 2.2f);
            float az = h * (1.6f + .2f * pulse) * scale;
            bossAura.transform.position = c;
            bossAura.transform.localScale = new Vector3(az, az * .85f, 1f);
            bossAura.color = new Color(glowC.r, glowC.g, glowC.b, .6f + .2f * pulse);
        }

        // 길 위 현상금 보스: 일반 몬스터처럼 길을 돌고(아래쪽이 앞에), 발밑에 금빛 기운. 맞으면 붉게, 시간이 얼마 안 남으면 붉게 깜빡.
        void DrawBounty(float dt)
        {
            bool on = run.bountyOn;
            if (on && !bountyShown) bountyAppearT = 0f;
            bountyShown = on;
            if (!on) { bountyR.enabled = bountyAura.enabled = false; return; }
            Vector2 foot = BountyFoot();
            float h = BountyHeightPx * pxToWorld, scale = 1f;
            if (bountyAppearT >= 0f)
            {
                bountyAppearT += dt;
                float p = Mathf.Clamp01(bountyAppearT / layout.bossAppearSeconds);
                scale = p < .7f ? Mathf.Lerp(0f, 1.15f, p / .7f) : Mathf.Lerp(1.15f, 1f, (p - .7f) / .3f);
                if (p >= 1f) bountyAppearT = -1f;
            }
            int order = -(int)(foot.y * 100f);
            bountyR.enabled = bountyAura.enabled = true;
            bountyR.sortingOrder = order;
            bountyR.transform.position = foot + KickOffset(bountyKickT, h);
            bountyR.transform.localScale = Vector3.Scale(new Vector3(scale, scale, 1f), KickScale(bountyKickT));
            float ahead = (run.lost || run.cleared) ? 0f : acc / Mathf.Max(.1f, run.data.bountyLapSeconds);
            bool movingRight = Mathf.Cos((run.bountyLap + ahead) * Mathf.PI * 2f) > 0f;
            bountyR.flipX = layout.enemiesFaceLeft ? movingRight : !movingRight;
            Color body = new Color(1f, .92f, .7f);
            if (bountyHitT >= 0f) { bountyHitT += dt; if (bountyHitT > layout.bossFlashSeconds) bountyHitT = -1f; }
            if (bountyHitT >= 0f || run.tickCount - run.bountyLastHit < 2) body = new Color(1f, .45f, .4f);
            if (run.bountyTime < 8f) body = Color.Lerp(body, new Color(1f, .3f, .3f), .5f + .5f * Mathf.Sin(Time.time * 12f));
            bountyR.color = body;
            float pulse = .5f + .5f * Mathf.Sin(Time.time * 2.2f);
            float az = h * (1.3f + .15f * pulse) * scale;
            bountyAura.sortingOrder = order - 1;
            bountyAura.transform.position = foot + new Vector2(0f, h * .35f);
            bountyAura.transform.localScale = new Vector3(az, az * .8f, 1f);
            bountyAura.color = new Color(1f, .8f, .3f, .55f + .2f * pulse);
        }

        // 저주 받은 동물: 몸 뒤 검보라 기운 + 피어오르는 연기 3개 (계속)
        void DrawCurse()
        {
            for (int s = 0; s < 12; s++)
            {
                bool on = run.CurseCount(s) > 0 && animals[s].enabled;
                var aura = curseAura[s];
                if (!on)
                {
                    aura.enabled = false;
                    for (int k = 0; k < 3; k++) curseSmoke[s * 3 + k].enabled = false;
                    continue;
                }
                int st = Mathf.Max(0, run.Stage(s));
                float h = layout.animalHeights[st] * pxToWorld;
                Vector2 foot = animals[s].transform.position;
                int order = animals[s].sortingOrder;
                aura.enabled = true;
                aura.sortingOrder = order - 1;
                aura.transform.position = foot + new Vector2(0f, h * .45f);
                float pulse = .5f + .5f * Mathf.Sin(Time.time * 4f + s);
                aura.transform.localScale = new Vector3(h * (1.3f + .15f * pulse), h * (1.2f + .15f * pulse), 1f);
                aura.color = new Color(.22f, .05f, .32f, .6f + .2f * pulse);
                for (int k = 0; k < 3; k++)
                {
                    var sm = curseSmoke[s * 3 + k];
                    float q = (Time.time * .7f + k / 3f + s * .13f) % 1f;
                    sm.enabled = true;
                    sm.sortingOrder = order + 1;
                    float x = Mathf.Sin((q + k) * 6f) * h * .25f + (k - 1) * h * .2f;
                    sm.transform.position = foot + new Vector2(x, h * (.2f + 1.1f * q));
                    float z = h * (.25f + .3f * q);
                    sm.transform.localScale = new Vector3(z, z, 1f);
                    sm.color = new Color(.18f, .04f, .25f, .75f * Mathf.Sin(q * Mathf.PI));
                }
            }
        }

        // 수호: 길 위 몬스터마다 푸른 보호막
        void DrawShields()
        {
            bool on = run.EliteCount(1) > 0;
            var list = run.monsters;
            int n = on ? list.Count : 0;
            while (shieldPool.Count < n) shieldPool.Add(MakeFx("Shield", ringSprite, 0));
            float ahead = (run.lost || run.cleared) ? 0f : acc / run.data.lapSeconds;
            float z = layout.monsterHeight * pxToWorld * 1.15f;
            var ec = eliteColor[1];
            for (int i = 0; i < shieldPool.Count; i++)
            {
                var r = shieldPool[i];
                if (i >= n) { if (r.enabled) r.enabled = false; continue; }
                var m = list[i];
                Vector2 p = MonsterCenter(m.lap + ahead);
                float pulse = .5f + .5f * Mathf.Sin(Time.time * 5f + m.id);
                r.enabled = true;
                r.sortingOrder = -(int)(p.y * 100f) + 1;
                r.transform.position = p;
                r.transform.localScale = new Vector3(z * (1f + .06f * pulse), z * (1f + .06f * pulse), 1f);
                r.color = new Color(ec.r, ec.g, ec.b, .45f + .3f * pulse);
            }
        }

        // 치유: 몬스터 몸에서 초록 알갱이가 솟는다
        void DrawHeals(float dt)
        {
            float ahead = (run.lost || run.cleared) ? 0f : acc / run.data.lapSeconds;
            float h = layout.monsterHeight * pxToWorld, life = layout.eliteWaveSeconds;
            var ec = eliteColor[0];
            var list = run.monsters;
            for (int i = 0; i < HealPool; i++)
            {
                var r = healR[i];
                if (healT[i] < 0f) { if (r.enabled) r.enabled = false; continue; }
                healT[i] += dt;
                float q = healT[i] / life;
                Monster m = null;
                for (int j = 0; j < list.Count; j++) if (list[j].id == healMonster[i]) { m = list[j]; break; }
                if (q >= 1f || m == null) { healT[i] = -1f; r.enabled = false; continue; }
                r.enabled = true;
                r.transform.position = MonsterCenter(m.lap + ahead) + new Vector2(healX[i] * h, h * (.1f + .9f * q));
                float z = h * .35f * (1f - .5f * q);
                r.transform.localScale = new Vector3(z, z, 1f);
                r.color = new Color(Mathf.Lerp(1f, ec.r, .5f), Mathf.Lerp(1f, ec.g, .5f), Mathf.Lerp(1f, ec.b, .5f), 1f - q);
            }
        }

        // OnGUI: 고급 몬스터 체력 막대, 보스 체력 막대·남은 시간·이름, 알림 글자
        void DrawCenterBars(float s)
        {
            for (int k = 0; k < 8; k++)
            {
                if (run.eliteKind[k] < 0) continue;
                var p = GuiPos(EliteCenter(k));
                float w = layout.eliteHeight * pxToWorld * WorldToGui * 1.1f, bh = 9f * s;
                var r = new Rect(p.x - w / 2f, p.y - layout.eliteHeight * pxToWorld * WorldToGui * .75f, w, bh);
                HpBar(r, run.eliteHp[k] / Mathf.Max(1f, run.eliteMaxHp[k]), eliteColor[run.eliteKind[k]]);
            }
            if (run.bossKind >= 0)
            {
                var p = GuiPos(BossCenter());
                float hh = layout.bossHeight * pxToWorld * WorldToGui;
                float w = hh * 1.3f, bh = 14f * s;
                var r = new Rect(p.x - w / 2f, p.y - hh * .8f, w, bh);
                HpBarTrail(r, run.bossHp / Mathf.Max(1f, run.bossMaxHp), bossTrail, run.bossKind == 0 ? Gold : new Color(1f, .35f, .3f));
                smallStyle.fontSize = Mathf.RoundToInt(30 * s);
                smallStyle.alignment = TextAnchor.MiddleCenter;
                int sec = Mathf.Clamp(Mathf.CeilToInt(run.bossTime), 0, secondsText.Length - 1);
                Shadowed(new Rect(r.x, r.y - 38 * s, w, 36 * s), run.bossKind == 0 ? Texts.Bounty : Texts.Boss, smallStyle, run.bossKind == 0 ? Gold : new Color(1f, .5f, .45f), 2f * s);
                Shadowed(new Rect(r.x, r.yMax + 2 * s, w, 36 * s), secondsText[sec], smallStyle, run.bossTime < 8f ? new Color(1f, .4f, .35f) : Color.white, 2f * s);
                smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            }
            // 길 위 현상금 보스: 머리 위에 남은 시간, 그 아래 체력 막대
            if (run.bountyOn)
            {
                float hh = BountyHeightPx * pxToWorld * WorldToGui;
                var head = GuiPos(BountyFoot()); // 발끝 (화면 좌표)
                float w = hh * 1.2f, bh = 12f * s;
                var r = new Rect(head.x - w / 2f, head.y - hh - bh - 8f * s, w, bh);
                HpBarTrail(r, run.bountyHp / Mathf.Max(1f, run.bountyMaxHp), bountyTrail, Gold);
                smallStyle.fontSize = Mathf.RoundToInt(30 * s);
                smallStyle.alignment = TextAnchor.MiddleCenter;
                int sec = Mathf.Clamp(Mathf.CeilToInt(run.bountyTime), 0, secondsText.Length - 1);
                var tr = new Rect(head.x - 60f * s, r.y - 40f * s, 120f * s, 36f * s);
                Shadowed(tr, secondsText[sec], smallStyle, run.bountyTime < 8f ? new Color(1f, .4f, .35f) : Gold, 2f * s);
                smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            }
            if (centerT >= 0f)
            {
                centerT += Time.unscaledDeltaTime;
                float p = centerT / 1.6f;
                if (p >= 1f) centerT = -1f;
                else
                {
                    var c = GuiPos(BossCenter());
                    popupStyle.fontSize = Mathf.RoundToInt(64 * s * (1f + .2f * Mathf.Clamp01(1f - p * 4f)));
                    var r = new Rect(colX, c.y - 150 * s - p * 50 * s, colW, 100 * s);
                    float a = p < .7f ? 1f : (1f - p) / .3f;
                    popupStyle.normal.textColor = new Color(0f, 0f, 0f, .7f * a);
                    GUI.Label(new Rect(r.x + 3 * s, r.y + 3 * s, r.width, r.height), centerText, popupStyle);
                    popupStyle.normal.textColor = new Color(centerColor.r, centerColor.g, centerColor.b, a);
                    GUI.Label(r, centerText, popupStyle);
                }
            }
        }

        static void HpBar(Rect r, float f, Color c)
        {
            GUI.color = new Color(0f, 0f, 0f, .7f);
            GUI.DrawTexture(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), Texture2D.whiteTexture);
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(f), r.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
