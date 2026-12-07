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
        Texture2D orbTex;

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
            for (int c = 0; c < 4; c++)
            {
                int s = run.lastSummonSeats[c];
                if (s < 0) continue;
                var card = branchCardRect[c];
                var col = elementColor[RokRun.BranchElement(s)];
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
                if (orbT[k] >= layout.expSeconds) orbT[k] = -99f;
            }
        }

        // 화면 UI 위로 날아가야 해서 OnGUI(명식판 다음)에서 그린다
        void DrawOrbs(float s)
        {
            if (Event.current.type != EventType.Repaint) return;
            float fly = layout.expSeconds, size = layout.expOrbSize * s;
            for (int k = 0; k < OrbPool; k++)
            {
                float t = orbT[k];
                if (t < 0f) continue;
                float p = Mathf.Clamp01(t / fly);
                float e = p * p * (3f - 2f * p);
                Vector2 a = orbFrom[k], b = SeatScreen(orbSeat[k]);
                Vector2 mid = (a + b) * .5f + orbBend[k];
                Vector2 pos = (1 - e) * (1 - e) * a + 2 * (1 - e) * e * mid + e * e * b; // 휘어진 길
                float z = size * (1f + .4f * Mathf.Sin(p * Mathf.PI));
                var c = orbColor[k];
                GUI.color = new Color(c.r, c.g, c.b, .85f);
                GUI.DrawTexture(new Rect(pos.x - z, pos.y - z, z * 2f, z * 2f), orbTex);
                GUI.color = new Color(1f, 1f, 1f, .95f);
                GUI.DrawTexture(new Rect(pos.x - z * .4f, pos.y - z * .4f, z * .8f, z * .8f), orbTex);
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
