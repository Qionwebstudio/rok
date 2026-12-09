using UnityEngine;

namespace Rok
{
    // 연결 공격 연출 (규칙은 RokRun.LinkAttacks).
    // - 삼합: 연결된 받침대 끝자락끼리 번개로 잇고(굵기 = 양 끝 동물 단계, 색 = 양 끝 오행 색 합침),
    //   고급 몬스터와 가장 가까운 받침대에서 그 몬스터로 번개가 내리꽂히며 터진다. 대상이 없으면 받침대끼리 번개만.
    // - 육합은 번개가 아니라 RokGame.Harmony(구슬 두 개가 춤추며 만나 피어남).
    // - 연결하면 칠 대상이 없어도 간격마다 연출이 나온다(2026-12-09 사용자 요청). 충은 대상이 없으면 한가운데에서 작게 부딪힌다.
    // - 충: 두 받침대 끝자락에서 붉은 번개가 가운데로 달려가 한가운데에서 부딪힌다. 삼합·육합보다 훨씬 큰 붉은 임팩트 + 화면 흔들림.
    public sealed partial class RokGame
    {
        const int TrineBurstPool = 48;
        readonly SpriteRenderer[] trineBeam = new SpriteRenderer[48];   // 연결 16 × 선 3
        readonly SpriteRenderer[] trineCoreR = new SpriteRenderer[48];
        readonly SpriteRenderer[] strikeBeam = new SpriteRenderer[16], strikeCore = new SpriteRenderer[16];
        readonly float[] linkFxT = new float[16];                       // 연결마다 연출 시간 (-1 = 꺼짐)
        readonly int[] linkFxTarget = new int[16];
        readonly SpriteRenderer[] trineBurstR = new SpriteRenderer[TrineBurstPool];
        readonly float[] trineBurstT = new float[TrineBurstPool];
        readonly float[] trineBurstSize = new float[TrineBurstPool];
        int trineBurstNext;
        Sprite[] boltSprites, boltCoreSprites;
        float boltAspect; // 번개 그림 높이 ÷ 너비
        // 충 임팩트 (한가운데 하나)
        SpriteRenderer clashBurst, clashRing, clashRing2, clashGlow;
        float clashImpactT = -1f, shakeT = -1f;
        Vector2 clashImpactAt; // 충 임팩트가 터지는 곳 (가운데 보스 또는 길 위 현상금 보스)
        float clashImpactScale = 1f; // 대상이 없을 때는 작게

        void SetupTrine()
        {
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
                trineBeam[i] = MakeFx("LinkBolt", boltSprites[0], 2990);
                trineCoreR[i] = MakeFx("LinkBoltCore", boltCoreSprites[0], 2991);
            }
            for (int g = 0; g < 16; g++)
            {
                strikeBeam[g] = MakeFx("LinkStrike", boltSprites[0], 2992);
                strikeCore[g] = MakeFx("LinkStrikeCore", boltCoreSprites[0], 2993);
                linkFxT[g] = -1f;
            }
            var burst = FxSprite(layout.trineBurst);
            for (int i = 0; i < TrineBurstPool; i++) { trineBurstR[i] = MakeFx("LinkBurst", burst, 2995); trineBurstT[i] = -1f; }
            clashGlow = MakeFx("ClashGlow", softDot, 2996);
            clashBurst = MakeFx("ClashBurst", burst, 2997);
        }

        void SetupClashRings()
        {
            clashRing = MakeFx("ClashRing", ringSprite, 2998);
            clashRing2 = MakeFx("ClashRing2", ringSprite, 2998);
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

        // 터짐 하나 띄우기 (크기: 월드)
        void Burst(Vector2 at, float size, Color c)
        {
            int k = trineBurstNext; trineBurstNext = (trineBurstNext + 1) % TrineBurstPool;
            trineBurstT[k] = 0f;
            trineBurstSize[k] = size;
            trineBurstR[k].transform.position = at;
            trineBurstR[k].color = c;
        }

        // 공격 대상 자리(월드): 회색 칸 0~7, 8 = 가운데 보스, 9 = 길 위 현상금 보스(움직이므로 그때그때), -1 = 대상 없음(한가운데)
        Vector2 TargetPos(int target) => target == 8 || target < 0 ? BossCenter() : target == 9 ? BountyCenter() : EliteCenter(target);

        // 이번 틱 연결 공격 기록을 연출로 바꾼다
        void QueueTrine()
        {
            var shots = run.linkShots;
            for (int i = 0; i < shots.Count; i++)
            {
                var sh = shots[i];
                if (!LinkShown(sh.link)) continue; // 동물이 아직 안 나타났으면 공격 연출 없음
                int kind = RokRun.LinkKind(sh.link);
                if (kind == RokRun.KindHarmony) { StartHarmony(sh.link, sh.target, sh.kill); continue; } // 육합은 RokGame.Harmony
                linkFxT[sh.link] = 0f;
                linkFxTarget[sh.link] = sh.target;
                if (kind == RokRun.KindClash || sh.target < 0) continue; // 충은 부딪힐 때 터진다, 대상이 없으면 터짐 없음
                Burst(TargetPos(sh.target), layout.trineBurstSize * pxToWorld * (sh.kill ? 1.8f : 1f), Color.white);
            }
        }

        // 번개 한 줄: a → b, 굵기 w(월드), 색 col, 그림 번호 frame
        void Bolt(SpriteRenderer r, SpriteRenderer core, Vector2 a, Vector2 b, float w, Color col, int frame, float alpha)
        {
            r.enabled = core.enabled = true;
            Vector2 d = b - a;
            int f = frame % boltSprites.Length;
            r.sprite = boltSprites[f];
            core.sprite = boltCoreSprites[f];
            float flip = (frame / boltSprites.Length) % 2 == 0 ? 1f : -1f; // 위아래 뒤집어 매번 다른 모양처럼
            r.transform.SetPositionAndRotation((a + b) * .5f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            r.transform.localScale = new Vector3(d.magnitude / layout.trineBoltSpan, flip * w / boltAspect, 1f);
            core.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
            core.transform.localScale = r.transform.localScale;
            col.a = alpha;
            r.color = col;
            core.color = new Color(1f, 1f, 1f, alpha);
        }

        void DrawTrine(float dt)
        {
            float life = layout.trineSeconds, thick = layout.trineBoltThick * pxToWorld;
            for (int g = 0; g < 16; g++)
            {
                var m = RokRun.Links[g];
                if (RokRun.LinkKind(g) == RokRun.KindHarmony) continue; // 육합은 번개가 아니라 RokGame.Harmony
                bool clash = RokRun.LinkKind(g) == RokRun.KindClash;
                float dur = clash ? layout.clashSeconds : life;
                bool on = linkFxT[g] >= 0f && linkFxT[g] < dur;
                if (linkFxT[g] >= 0f) { linkFxT[g] += dt; if (!on) linkFxT[g] = -1f; }
                for (int k = 0; k < 3; k++) { trineBeam[g * 3 + k].enabled = trineCoreR[g * 3 + k].enabled = false; }
                strikeBeam[g].enabled = strikeCore[g].enabled = false;
                if (!on) continue;
                float t = linkFxT[g];
                int frame = (int)(t / Mathf.Max(.01f, layout.trineFlicker));

                if (clash)
                {
                    // 붉은 번개가 두 받침대 끝자락에서 가운데 보스(또는 길 위 현상금 보스)로 달려가 부딪힌다
                    Vector2 center = TargetPos(linkFxTarget[g]);
                    float travel = layout.clashTravel;
                    float p = Mathf.Clamp01(t / travel);
                    float alpha = t < travel ? 1f : 1f - Mathf.Clamp01((t - travel) / (dur - travel));
                    var red = new Color(1f, .3f, .22f);
                    for (int k = 0; k < 2; k++)
                    {
                        Vector2 from = EdgeToward(m[k], center);
                        Vector2 to = Vector2.Lerp(from, center, p * p * (3f - 2f * p) * .999f + .001f);
                        float w = thick * layout.clashThick * StageThick(m[k]);
                        Bolt(trineBeam[g * 3 + k], trineCoreR[g * 3 + k], from, to, w, red, frame + k, alpha);
                    }
                    if (t - dt < travel && t >= travel)
                    {
                        // 부딪힘: 보스가 있으면 큰 임팩트 + 화면 흔들림, 대상이 없으면 작게(흔들림 없음)
                        clashImpactT = 0f; clashImpactAt = center;
                        clashImpactScale = linkFxTarget[g] >= 0 ? 1f : layout.clashIdleScale;
                        if (linkFxTarget[g] >= 0) shakeT = 0f;
                    }
                    continue;
                }

                // 삼합·육합: 받침대 끝자락끼리 번개
                float a2 = t / life;
                float alpha2 = a2 < .6f ? 1f : 1f - (a2 - .6f) / .4f;
                int segs = m.Length == 3 ? 3 : 1;
                for (int k = 0; k < segs; k++)
                {
                    int s0 = m[k], s1 = m[(k + 1) % m.Length];
                    Vector2 c0 = SeatCenter(s0), c1 = SeatCenter(s1);
                    var mix = (elementColor[layout.seatElement[s0]] + elementColor[layout.seatElement[s1]]) * .5f;
                    mix = Color.Lerp(mix, Color.white, layout.trineTintWhite);
                    Bolt(trineBeam[g * 3 + k], trineCoreR[g * 3 + k], EdgeToward(s0, c1), EdgeToward(s1, c0),
                         thick * (StageThick(s0) + StageThick(s1)) * .5f, mix, frame + k, alpha2);
                }
                // 고급 몬스터와 가장 가까운 받침대에서 내리꽂는 번개 (대상이 없으면 받침대끼리만)
                if (linkFxTarget[g] < 0) continue;
                Vector2 target = TargetPos(linkFxTarget[g]);
                int near = m[0]; float nd = float.MaxValue;
                foreach (var s in m) { float d = (SeatCenter(s) - target).sqrMagnitude; if (d < nd) { nd = d; near = s; } }
                var lc = LinkColor(g);
                Bolt(strikeBeam[g], strikeCore[g], EdgeToward(near, target), target, thick * 1.2f * StageThick(near), Color.Lerp(lc, Color.white, .25f), frame + 1, alpha2);
            }

            // 충 임팩트: 한가운데에서 크게 터지는 붉은 빛·고리 두 겹
            float size = layout.clashImpactSize * pxToWorld * clashImpactScale;
            if (clashImpactT >= 0f)
            {
                clashImpactT += dt;
                float q = clashImpactT / layout.clashImpactSeconds;
                if (q >= 1f) { clashImpactT = -1f; clashBurst.enabled = clashRing.enabled = clashRing2.enabled = clashGlow.enabled = false; }
                else
                {
                    Vector2 c = clashImpactAt;
                    clashGlow.enabled = clashBurst.enabled = clashRing.enabled = clashRing2.enabled = true;
                    clashGlow.transform.position = clashBurst.transform.position = clashRing.transform.position = clashRing2.transform.position = c;
                    clashGlow.transform.localScale = Vector3.one * size * (1.6f + .8f * q);
                    clashGlow.color = new Color(1f, .25f, .15f, .85f * (1f - q));
                    clashBurst.transform.localScale = Vector3.one * size * (.5f + .9f * Mathf.Sqrt(q));
                    clashBurst.transform.rotation = Quaternion.Euler(0f, 0f, q * 40f);
                    clashBurst.color = new Color(1f, .45f, .3f, 1f - q * q);
                    clashRing.transform.localScale = Vector3.one * size * (.3f + 1.8f * q);
                    clashRing.color = new Color(1f, .3f, .2f, 1f - q);
                    float q2 = Mathf.Clamp01(q * 1.6f - .2f);
                    clashRing2.transform.localScale = Vector3.one * size * (.2f + 1.2f * q2);
                    clashRing2.color = new Color(1f, .85f, .6f, (1f - q2) * (q2 > 0f ? 1f : 0f));
                }
            }
            // 화면 흔들림 (충 임팩트)
            if (shakeT >= 0f)
            {
                shakeT += dt;
                float q = shakeT / layout.clashShakeSeconds;
                float amp = q >= 1f ? 0f : layout.clashShake * pxToWorld * (1f - q);
                if (q >= 1f) shakeT = -1f;
                cam.transform.position = new Vector3(Mathf.Sin(shakeT * 90f) * amp, Mathf.Cos(shakeT * 73f) * amp, -10f);
            }

            // 맞은 곳 터짐
            float bt = layout.trineBurstSeconds;
            for (int i = 0; i < TrineBurstPool; i++)
            {
                var r = trineBurstR[i];
                if (trineBurstT[i] < 0f) { if (r.enabled) r.enabled = false; continue; }
                trineBurstT[i] += dt;
                float q = trineBurstT[i] / bt;
                if (q >= 1f) { trineBurstT[i] = -1f; r.enabled = false; continue; }
                r.enabled = true;
                r.transform.localScale = Vector3.one * trineBurstSize[i] * (.6f + .6f * q);
                var c = r.color; c.a = 1f - q * q; r.color = c;
            }
        }
    }
}
