using UnityEngine;

namespace Rok
{
    // 삼합 번개 연출: 규칙(RokRun.Trine)이 번개를 쏘면 세 안테나 보석을 번개로 잇고(번개 그림 2장을 번갈아 깜빡임),
    // 안테나 보석 위에 불꽃, 맞은 몬스터 위에 터짐을 띄운다.
    public sealed partial class RokGame
    {
        const int TrineBurstPool = 48;
        readonly SpriteRenderer[] trineBeam = new SpriteRenderer[12];  // 삼합 4개 × 선 3개
        readonly float[] trineT = { -1f, -1f, -1f, -1f };               // 삼합마다 번개가 보인 시간(-1 = 꺼짐)
        readonly SpriteRenderer[] trineSparkR = new SpriteRenderer[12]; // 자리마다 안테나 불꽃
        readonly float[] trineSparkT = new float[12];
        readonly SpriteRenderer[] trineBurstR = new SpriteRenderer[TrineBurstPool];
        readonly float[] trineBurstT = new float[TrineBurstPool];
        int trineBurstNext;
        readonly SpriteRenderer[] trineCoreR = new SpriteRenderer[12]; // 번개 흰 심지(빛 위에 겹침)
        Sprite[] boltSprites, boltCoreSprites;
        float boltAspect; // 번개 그림 높이 ÷ 너비

        void SetupTrine()
        {
            // 번개 = 흰 빛(두 자리 오행 색을 합쳐 물들임) + 흰 심지
            boltSprites = new Sprite[layout.trineBolts.Length];
            boltCoreSprites = new Sprite[layout.trineBolts.Length];
            for (int i = 0; i < boltSprites.Length; i++)
            {
                var t = Resources.Load<Texture2D>(layout.trineBolts[i]);
                boltSprites[i] = FxSprite(layout.trineBolts[i]);
                boltCoreSprites[i] = FxSprite(layout.trineBoltCores[i]);
                boltAspect = (float)t.height / t.width;
            }
            for (int i = 0; i < trineBeam.Length; i++)
            {
                trineBeam[i] = MakeFx("TrineBolt", boltSprites[0], 2990);
                trineCoreR[i] = MakeFx("TrineBoltCore", boltCoreSprites[0], 2991);
            }
            var spark = FxSprite(layout.trineSpark);
            for (int i = 0; i < 12; i++) { trineSparkR[i] = MakeFx("TrineSpark", spark, 2992); trineSparkT[i] = -1f; }
            var burst = FxSprite(layout.trineBurst);
            for (int i = 0; i < TrineBurstPool; i++) { trineBurstR[i] = MakeFx("TrineBurst", burst, 2995); trineBurstT[i] = -1f; }
        }

        static Sprite FxSprite(string path)
        {
            var t = Resources.Load<Texture2D>(path);
            return Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), t.width); // 너비 = 월드 1
        }

        static SpriteRenderer MakeFx(string name, Sprite sp, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = sp;
            r.sortingOrder = order;
            r.enabled = false;
            return r;
        }

        float StageThick(int seat)
        {
            var k = layout.trineStageThick;
            return k[Mathf.Clamp(run.Stage(seat), 0, k.Length - 1)];
        }

        // 이번 틱 번개 기록을 연출로 바꾼다
        void QueueTrine()
        {
            var fired = run.trineFired;
            for (int i = 0; i < fired.Count; i++)
            {
                int g = fired[i];
                trineT[g] = 0f;
                var seats = RokRun.Trines[g];
                for (int k = 0; k < 3; k++) trineSparkT[seats[k]] = 0f;
            }
            var hits = run.trineHits;
            for (int i = 0; i < hits.Count; i++)
            {
                int k = trineBurstNext; trineBurstNext = (trineBurstNext + 1) % TrineBurstPool;
                trineBurstT[k] = 0f;
                trineBurstR[k].transform.position = MonsterCenter(hits[i].lap);
            }
        }

        void DrawTrine(float dt)
        {
            float life = layout.trineSeconds, thick = layout.trineBoltThick * pxToWorld;
            for (int g = 0; g < 4; g++)
            {
                bool on = trineT[g] >= 0f && trineT[g] < life;
                if (trineT[g] >= 0f) { trineT[g] += dt; if (!on) trineT[g] = -1f; }
                int frame = on ? (int)(trineT[g] / Mathf.Max(.01f, layout.trineFlicker)) : 0;
                float p = on ? trineT[g] / life : 1f;
                float alpha = p < .6f ? 1f : 1f - (p - .6f) / .4f;
                var seats = RokRun.Trines[g];
                for (int k = 0; k < 3; k++)
                {
                    var r = trineBeam[g * 3 + k];
                    var core = trineCoreR[g * 3 + k];
                    r.enabled = core.enabled = on;
                    if (!on) continue;
                    int s0 = seats[k], s1 = seats[(k + 1) % 3];
                    Vector2 a = antennaPos[s0], b = antennaPos[s1];
                    Vector2 d = b - a;
                    // 깜빡임: 그림 2장을 번갈아, 그다음엔 위아래를 뒤집어 매번 다른 모양처럼
                    int f = (frame + k) % boltSprites.Length;
                    r.sprite = boltSprites[f];
                    core.sprite = boltCoreSprites[f];
                    float flip = ((frame + k) / boltSprites.Length) % 2 == 0 ? 1f : -1f;
                    r.transform.SetPositionAndRotation((a + b) * .5f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
                    // 굵기: 이어지는 두 동물의 단계 배수 평균 (왕–성체 선은 성체–성체 선보다 굵다)
                    float w = thick * (StageThick(s0) + StageThick(s1)) * .5f;
                    r.transform.localScale = new Vector3(d.magnitude / layout.trineBoltSpan, flip * w / boltAspect, 1f);
                    core.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                    core.transform.localScale = r.transform.localScale;
                    // 빛 색 = 이어지는 두 자리(받침대) 오행 색을 합친 색, 조금 밝게
                    var mix = (elementColor[layout.seatElement[s0]] + elementColor[layout.seatElement[s1]]) * .5f;
                    mix = Color.Lerp(mix, Color.white, layout.trineTintWhite);
                    mix.a = alpha;
                    r.color = mix;
                    core.color = new Color(1f, 1f, 1f, alpha);
                }
            }
            // 안테나 보석 위 불꽃: 번개와 같이 커졌다 사라짐
            float spark = layout.trineSparkSize * pxToWorld;
            for (int i = 0; i < 12; i++)
            {
                var r = trineSparkR[i];
                if (trineSparkT[i] < 0f) { r.enabled = false; continue; }
                trineSparkT[i] += dt;
                float q = trineSparkT[i] / life;
                if (q >= 1f) { trineSparkT[i] = -1f; r.enabled = false; continue; }
                r.enabled = true;
                r.transform.position = antennaPos[i];
                r.transform.localScale = Vector3.one * spark * (.7f + .5f * Mathf.Sin(q * Mathf.PI));
                r.color = new Color(1f, 1f, 1f, 1f - q * q);
            }
            // 맞은 몬스터 위 터짐
            float burst = layout.trineBurstSize * pxToWorld, bt = layout.trineBurstSeconds;
            for (int i = 0; i < TrineBurstPool; i++)
            {
                var r = trineBurstR[i];
                if (trineBurstT[i] < 0f) { r.enabled = false; continue; }
                trineBurstT[i] += dt;
                float q = trineBurstT[i] / bt;
                if (q >= 1f) { trineBurstT[i] = -1f; r.enabled = false; continue; }
                r.enabled = true;
                r.transform.localScale = Vector3.one * burst * (.6f + .6f * q);
                r.color = new Color(1f, 1f, 1f, 1f - q * q);
            }
        }
    }
}
