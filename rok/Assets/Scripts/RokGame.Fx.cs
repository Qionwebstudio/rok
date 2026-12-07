using UnityEngine;

namespace Rok
{
    // 소환 경험치 구슬(명식판 지지 카드 → 전장 동물)과 진화 연출.
    // 구슬이 동물에 닿을 때까지 그 자리의 동물 모습(등장·진화)은 바뀌지 않고 기다린다.
    public sealed partial class RokGame
    {
        const int OrbPool = 64;
        readonly Vector2[] orbFrom = new Vector2[OrbPool], orbBend = new Vector2[OrbPool]; // 화면 px(위→아래)
        readonly int[] orbSeat = new int[OrbPool];
        readonly float[] orbT = new float[OrbPool];      // 음수 = 출발 전 대기, -99 = 비었음
        readonly Color[] orbColor = new Color[OrbPool];
        int orbNext, fxSummon;
        readonly float[] seatHold = new float[12];       // 구슬이 닿을 때까지 남은 시간
        readonly Rect[] branchCardRect = new Rect[4];    // 명식판 지지 카드 자리(화면 px), DrawBoard가 채운다
        Texture2D orbTex, ringTex;
        // 소환 순간 카드가 오행 색으로 번쩍, 구슬이 닿으면 동물 자리에서 고리·빛이 터지고 얻은 것(+경험치·새끼/성체)이 떠오른다
        readonly float[] cardFlashT = { -1f, -1f, -1f, -1f };
        readonly Color[] cardFlashColor = new Color[4];
        readonly float[] impactWait = new float[12], impactT = { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
        readonly int[] impactExp = new int[12], impactMult = new int[12], impactNewStage = new int[12];
        readonly Color[] impactColor = new Color[12];
        readonly string[] impactText = new string[12];
        GUIStyle impactStyle;

        // 진화: 자리마다 빛기둥 1 + 바닥 고리 1 + 반짝이
        const int EvolveSparks = 10;
        readonly SpriteRenderer[] evolveBeam = new SpriteRenderer[12], evolveRing = new SpriteRenderer[12];
        readonly SpriteRenderer[] evolveSpark = new SpriteRenderer[12 * EvolveSparks];
        readonly float[] evolveT = { -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f, -1f };
        Sprite ringSprite;

        void SetupFx()
        {
            for (int i = 0; i < OrbPool; i++) orbT[i] = -99f;
            orbTex = softDot.texture;
            ringSprite = MakeRing(128);
            ringTex = ringSprite.texture;
            for (int s = 0; s < 12; s++)
            {
                evolveBeam[s] = MakeFx("EvolveBeam", softDot, 3050);
                evolveRing[s] = MakeFx("EvolveRing", ringSprite, 3049);
                for (int k = 0; k < EvolveSparks; k++) evolveSpark[s * EvolveSparks + k] = MakeFx("EvolveSpark", softDot, 3051);
            }
        }

        // 흰 고리 (월드 크기 1)
        static Sprite MakeRing(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - .82f) / .14f);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * a * (3f - 2f * a) * 255f));
                }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
        }

        // 소환이 일어났으면 기둥마다 지지 카드에서 그 자리 동물로 경험치 구슬을 띄운다
        void QueueSummonFx()
        {
            if (fxSummon == run.summonSerial) return;
            fxSummon = run.summonSerial;
            int n = Mathf.Max(1, layout.expOrbs);
            float fly = layout.expSeconds, gap = layout.expStagger;
            for (int s = 0; s < 12; s++) { impactExp[s] = 0; impactMult[s] = 1; impactNewStage[s] = -1; }
            for (int c = 0; c < 4; c++)
            {
                int s = run.lastSummonSeats[c];
                if (s < 0) continue;
                var card = branchCardRect[c];
                var col = elementColor[RokRun.BranchElement(s)];
                cardFlashT[c] = 0f; cardFlashColor[c] = col;
                // 닿을 때 띄울 것: 새로 온 동물이면 단계 이름, 아니면 +경험치(같은 공명 겹침이면 배수도)
                int exp = run.lastSummonExp[c];
                if (exp == 0 && impactExp[s] == 0) impactNewStage[s] = Mathf.Max(0, run.Stage(s));
                impactExp[s] += exp;
                if (exp > data.expPerAnimal) impactMult[s] = exp / Mathf.Max(1, data.expPerAnimal);
                impactColor[s] = col;
                for (int i = 0; i < n; i++)
                {
                    int k = orbNext; orbNext = (orbNext + 1) % OrbPool;
                    orbSeat[k] = s;
                    orbT[k] = -(i * gap + c * gap * .5f);
                    orbFrom[k] = card.center + new Vector2((Random.value - .5f) * card.width * .6f, (Random.value - .5f) * card.height * .4f);
                    // 휘어 날아가게 옆으로 미는 정도(화면 px)
                    orbBend[k] = new Vector2((Random.value - .5f) * colW * .35f, -Random.value * colW * .12f);
                    orbColor[k] = col;
                }
                seatHold[s] = Mathf.Max(seatHold[s], (n - 1) * gap + c * gap * .5f + fly);
                impactWait[s] = seatHold[s];
                impactT[s] = -1f;
            }
            for (int s = 0; s < 12; s++)
            {
                if (impactWait[s] <= 0f) continue;
                // 한 자리에 여러 기둥이 들어오면 새로 온 동물 단계 대신 합친 경험치를 보인다
                if (impactExp[s] > 0) impactText[s] = impactMult[s] > 1 ? string.Format(Texts.ExpGainMultFormat, impactExp[s], impactMult[s])
                                                                         : string.Format(Texts.ExpGainFormat, impactExp[s]);
                else impactText[s] = Texts.StageNames[Mathf.Clamp(impactNewStage[s], 0, 3)];
            }
        }

        Vector2 SeatScreen(int s)
        {
            Vector3 p = cam.WorldToScreenPoint(AnimalCenter(s));
            return new Vector2(p.x, Screen.height - p.y);
        }

        void UpdateOrbs(float dt)
        {
            for (int k = 0; k < OrbPool; k++)
            {
                if (orbT[k] <= -99f) continue;
                orbT[k] += dt;
                if (orbT[k] >= layout.expSeconds + layout.expTrail) orbT[k] = -99f; // 꼬리가 다 닿을 때까지
            }
            for (int c = 0; c < 4; c++)
                if (cardFlashT[c] >= 0f && (cardFlashT[c] += dt) >= layout.expCardFlash) cardFlashT[c] = -1f;
            for (int s = 0; s < 12; s++)
            {
                if (impactWait[s] > 0f) { impactWait[s] -= dt; if (impactWait[s] <= 0f) impactT[s] = 0f; continue; }
                if (impactT[s] >= 0f && (impactT[s] += dt) >= layout.expImpactSeconds) impactT[s] = -1f;
            }
        }

        // 화면 UI 위로 날아가야 해서 OnGUI(명식판 다음)에서 그린다
        void DrawOrbs(float s)
        {
            if (Event.current.type != EventType.Repaint) return;

            // 1) 소환 순간: 지지 카드가 오행 색으로 번쩍이며 빛 고리가 퍼진다 (구슬이 여기서 나온다는 표시)
            for (int c = 0; c < 4; c++)
            {
                if (cardFlashT[c] < 0f) continue;
                float p = cardFlashT[c] / layout.expCardFlash;
                var r = branchCardRect[c];
                var col = cardFlashColor[c];
                GUI.color = new Color(Mathf.Lerp(1f, col.r, p), Mathf.Lerp(1f, col.g, p), Mathf.Lerp(1f, col.b, p), .75f * (1f - p));
                float g = r.width * (.9f + .5f * p);
                GUI.DrawTexture(new Rect(r.center.x - g, r.center.y - g, g * 2f, g * 2f), orbTex);
                float rr = r.width * (.4f + 1.1f * p);
                GUI.color = new Color(1f, 1f, 1f, 1f - p);
                GUI.DrawTexture(new Rect(r.center.x - rr, r.center.y - rr, rr * 2f, rr * 2f), ringTex);
            }

            // 2) 구슬: 크고 밝은 오행 색 구슬이 꼬리를 끌며 휘어 날아간다
            float fly = layout.expSeconds, size = layout.expOrbSize * s, trail = layout.expTrail;
            const int Ghosts = 6;
            for (int k = 0; k < OrbPool; k++)
            {
                float t = orbT[k];
                if (t < 0f || t <= -99f) continue;
                Vector2 a = orbFrom[k], b = SeatScreen(orbSeat[k]);
                Vector2 mid = (a + b) * .5f + orbBend[k];
                var c = orbColor[k];
                for (int gI = Ghosts; gI >= 0; gI--)
                {
                    float tt = t - trail * gI / Ghosts;
                    if (tt < 0f || tt > fly) continue;
                    float p = tt / fly;
                    float e = p * p * (3f - 2f * p);
                    Vector2 pos = (1 - e) * (1 - e) * a + 2 * (1 - e) * e * mid + e * e * b; // 휘어진 길
                    float fade = 1f - (float)gI / (Ghosts + 1);
                    float z = size * (1f + .5f * Mathf.Sin(p * Mathf.PI)) * (gI == 0 ? 1f : .35f + .55f * fade);
                    if (gI == 0)
                    {
                        // 머리: 넓은 빛 + 색 구슬 + 흰 심지 + 십자 반짝임
                        GUI.color = new Color(c.r, c.g, c.b, .35f);
                        GUI.DrawTexture(new Rect(pos.x - z * 2.2f, pos.y - z * 2.2f, z * 4.4f, z * 4.4f), orbTex);
                        GUI.color = new Color(c.r, c.g, c.b, 1f);
                        GUI.DrawTexture(new Rect(pos.x - z, pos.y - z, z * 2f, z * 2f), orbTex);
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect(pos.x - z * .5f, pos.y - z * .5f, z, z), orbTex);
                        float sp = z * (1.6f + .4f * Mathf.Sin(t * 40f));
                        GUI.DrawTexture(new Rect(pos.x - sp, pos.y - z * .12f, sp * 2f, z * .24f), orbTex);
                        GUI.DrawTexture(new Rect(pos.x - z * .12f, pos.y - sp, z * .24f, sp * 2f), orbTex);
                    }
                    else
                    {
                        GUI.color = new Color(Mathf.Lerp(c.r, 1f, .3f), Mathf.Lerp(c.g, 1f, .3f), Mathf.Lerp(c.b, 1f, .3f), .7f * fade);
                        GUI.DrawTexture(new Rect(pos.x - z, pos.y - z, z * 2f, z * 2f), orbTex);
                    }
                }
            }

            // 3) 닿음: 동물 자리에서 빛이 번지고 고리 두 겹이 퍼지며, 얻은 것이 위로 떠오른다
            if (impactStyle == null)
            {
                impactStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
            }
            impactStyle.fontSize = Mathf.RoundToInt(layout.expTextSize * s);
            for (int i = 0; i < 12; i++)
            {
                if (impactT[i] < 0f) continue;
                float p = impactT[i] / layout.expImpactSeconds;
                Vector2 at = SeatScreen(i);
                var col = impactColor[i];
                float u = colW * .06f;
                float f = u * (1.2f + 1.4f * p);
                GUI.color = new Color(Mathf.Lerp(1f, col.r, p), Mathf.Lerp(1f, col.g, p), Mathf.Lerp(1f, col.b, p), .9f * (1f - p));
                GUI.DrawTexture(new Rect(at.x - f, at.y - f, f * 2f, f * 2f), orbTex);
                for (int k = 0; k < 2; k++)
                {
                    float q = Mathf.Clamp01(p * 1.4f - k * .25f);
                    if (q <= 0f) continue;
                    float rr = u * (.5f + 2.4f * q);
                    GUI.color = k == 0 ? new Color(1f, 1f, 1f, 1f - q) : new Color(col.r, col.g, col.b, 1f - q);
                    GUI.DrawTexture(new Rect(at.x - rr, at.y - rr * .7f, rr * 2f, rr * 1.4f), ringTex);
                }
                // 글자: 튀어 오르며 떠올라 사라진다
                float pop = 1f + .35f * Mathf.Clamp01(1f - p * 5f);
                impactStyle.fontSize = Mathf.RoundToInt(layout.expTextSize * s * pop);
                float a2 = p < .7f ? 1f : (1f - p) / .3f;
                var tr = new Rect(at.x - 200f * s, at.y - u * 1.6f - p * u * 1.5f - 40f * s, 400f * s, 80f * s);
                impactStyle.normal.textColor = new Color(0f, 0f, 0f, .8f * a2);
                for (int dx = -1; dx <= 1; dx += 2)
                    for (int dy = -1; dy <= 1; dy += 2)
                        GUI.Label(new Rect(tr.x + dx * 3f * s, tr.y + dy * 3f * s, tr.width, tr.height), impactText[i], impactStyle);
                impactStyle.normal.textColor = new Color(1f, .88f, .35f, a2);
                GUI.Label(tr, impactText[i], impactStyle);
            }
            GUI.color = Color.white;
        }

        void StartEvolve(int s)
        {
            evolveT[s] = 0f;
            Vector2 foot = FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1] + layout.animalFoot);
            for (int k = 0; k < EvolveSparks; k++)
            {
                var r = evolveSpark[s * EvolveSparks + k];
                r.transform.position = foot;
                r.enabled = true;
            }
        }

        // 진화: 금빛 기둥이 솟고, 발밑 고리가 퍼지고, 반짝이가 나선으로 올라간다. 동물은 금빛에서 제 색으로 돌아온다.
        void DrawEvolve(float dt)
        {
            float life = layout.evolveSeconds;
            for (int s = 0; s < 12; s++)
            {
                if (evolveT[s] < 0f) continue;
                evolveT[s] += dt;
                float p = evolveT[s] / life;
                var beam = evolveBeam[s]; var ring = evolveRing[s];
                if (p >= 1f)
                {
                    evolveT[s] = -1f;
                    beam.enabled = ring.enabled = false;
                    for (int k = 0; k < EvolveSparks; k++) evolveSpark[s * EvolveSparks + k].enabled = false;
                    animals[s].color = Color.white;
                    continue;
                }
                int st = Mathf.Clamp(shownStage[s], 0, 3);
                float h = layout.animalHeights[st] * pxToWorld;
                Vector2 foot = FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1] + layout.animalFoot);
                var gold = new Color(1f, .85f, .35f);

                beam.enabled = true;
                float bw = Mathf.Sin(Mathf.Min(1f, p * 1.6f) * Mathf.PI);
                beam.transform.position = foot + new Vector2(0f, h * .9f);
                beam.transform.localScale = new Vector3(h * .9f * bw, h * 2.6f, 1f);
                beam.color = new Color(gold.r, gold.g, gold.b, .8f * bw);

                ring.enabled = true;
                ring.transform.position = foot;
                float rs = h * (.4f + 1.8f * p);
                ring.transform.localScale = new Vector3(rs, rs * .45f, 1f);
                ring.color = new Color(gold.r, gold.g, gold.b, 1f - p);

                float sz = h * .12f;
                for (int k = 0; k < EvolveSparks; k++)
                {
                    var r = evolveSpark[s * EvolveSparks + k];
                    float a = k * Mathf.PI * 2f / EvolveSparks + p * 7f;
                    float rad = h * .55f * (1f - p * .5f);
                    r.transform.position = foot + new Vector2(Mathf.Cos(a) * rad, p * h * 1.8f + Mathf.Sin(a) * rad * .3f);
                    r.transform.localScale = Vector3.one * sz * (k % 2 == 0 ? 1f : .6f);
                    r.color = k % 3 == 0 ? new Color(1f, 1f, 1f, 1f - p) : new Color(gold.r, gold.g, gold.b, 1f - p);
                }
                animals[s].color = Color.Lerp(new Color(1f, .9f, .5f), Color.white, p);
            }
        }
    }
}
