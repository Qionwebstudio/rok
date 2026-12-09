using UnityEngine;

namespace Rok
{
    // 육합 연출 (2026-12-09 사용자 요청: 번개도 선도 아닌 색다른 것) — "음양 구슬 춤".
    // 두 동물 받침대에서 빛 구슬이 하나씩 떠올라 서로 반대쪽으로 휘어 날아가(잔상 꼬리) 가운데에서 만나고,
    // 서로를 빙글빙글 돌며 좁혀지다(음양처럼) 꽃처럼 피어난다(고리 + 꽃잎 터짐).
    // 칠 대상(고급 몬스터)이 있으면 합쳐진 구슬 하나가 대상으로 날아가 터진다. 대상이 없으면 피어난 뒤 흩어진다.
    // 색 = 그 육합의 고유 색(한 구슬은 진하게, 한 구슬은 밝게). 시간·크기는 Layout.json harmony*.
    public sealed partial class RokGame
    {
        const int HarmonyTrail = 6;                            // 구슬마다 잔상 수
        const float HTravel = .38f, HSpin = .62f, HFly = .88f; // 시간 비율: 만남 / 피어남 / 대상 도착
        readonly float[] harmonyT = new float[16];             // 연결마다 연출 시간 (-1 = 꺼짐)
        readonly int[] harmonyTarget = new int[16];
        readonly bool[] harmonyKill = new bool[16];
        readonly SpriteRenderer[] harmonyOrb = new SpriteRenderer[16 * 2], harmonyGlow = new SpriteRenderer[16 * 2];
        readonly SpriteRenderer[] harmonyTrailR = new SpriteRenderer[16 * 2 * HarmonyTrail];
        readonly SpriteRenderer[] harmonyBloom = new SpriteRenderer[16], harmonyFlyer = new SpriteRenderer[16];

        void SetupHarmony()
        {
            for (int g = 0; g < 16; g++)
            {
                harmonyT[g] = -1f;
                for (int k = 0; k < 2; k++)
                {
                    harmonyGlow[g * 2 + k] = MakeFx("HarmonyGlow", softDot, 2986);
                    harmonyOrb[g * 2 + k] = MakeFx("HarmonyOrb", softDot, 2988);
                    for (int i = 0; i < HarmonyTrail; i++) harmonyTrailR[(g * 2 + k) * HarmonyTrail + i] = MakeFx("HarmonyTrail", softDot, 2987);
                }
                harmonyBloom[g] = MakeFx("HarmonyBloom", ringSprite, 2989);
                harmonyFlyer[g] = MakeFx("HarmonyFlyer", softDot, 2989);
            }
        }

        void StartHarmony(int g, int target, bool kill)
        {
            harmonyT[g] = 0f;
            harmonyTarget[g] = target;
            harmonyKill[g] = kill;
        }

        // 숫자가 뜨기까지 기다리는 시간(대상에 닿는 때)
        float HarmonyHitDelay => layout.harmonySeconds * HFly;

        // 구슬 k(0·1)의 위치: 시간 비율 q (0~HSpin)
        Vector2 HarmonyOrbPos(int g, int k, float q)
        {
            var m = RokRun.Links[g];
            Vector2 a = SeatCenter(m[0]), b = SeatCenter(m[1]);
            Vector2 mid = (a + b) * .5f + new Vector2(0f, layout.animalHeights[1] * pxToWorld * .5f); // 동물 머리 높이쯤에서 만난다
            Vector2 from = (k == 0 ? a : b) + new Vector2(0f, layout.animalHeights[1] * pxToWorld * .35f);
            if (q <= HTravel)
            {
                // 서로 반대쪽으로 휘는 곡선 (2차 베지어)
                float p = q / HTravel; p = p * p * (3f - 2f * p);
                Vector2 d = mid - from;
                Vector2 n = new Vector2(-d.y, d.x).normalized * d.magnitude * layout.harmonyArc * (k == 0 ? 1f : -1f);
                Vector2 c = (from + mid) * .5f + n;
                return Vector2.Lerp(Vector2.Lerp(from, c, p), Vector2.Lerp(c, mid, p), p);
            }
            // 가운데를 빙글빙글 돌며 좁혀진다 (두 구슬은 늘 반대편)
            float s = Mathf.Clamp01((q - HTravel) / (HSpin - HTravel));
            float rad = layout.harmonyOrbSize * pxToWorld * 1.2f * (1f - s);
            float ang = s * Mathf.PI * 2f * layout.harmonySpins + (k == 0 ? 0f : Mathf.PI);
            return mid + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang) * .7f) * rad;
        }

        void DrawHarmony(float dt)
        {
            float life = Mathf.Max(.1f, layout.harmonySeconds);
            float orb = layout.harmonyOrbSize * pxToWorld;
            for (int g = 0; g < 16; g++)
            {
                bool on = harmonyT[g] >= 0f && harmonyT[g] < life;
                float tPrev = harmonyT[g];
                if (harmonyT[g] >= 0f) { harmonyT[g] += dt; if (harmonyT[g] >= life) { harmonyT[g] = -1f; on = false; } }
                if (!on) { HideHarmony(g); continue; }
                float q = harmonyT[g] / life, qPrev = Mathf.Max(0f, tPrev) / life;
                var lc = LinkColor(g);
                Color deep = lc, bright = Color.Lerp(lc, Color.white, .6f);
                var m = RokRun.Links[g];
                Vector2 mid = (SeatCenter(m[0]) + SeatCenter(m[1])) * .5f + new Vector2(0f, layout.animalHeights[1] * pxToWorld * .5f);

                // 두 구슬과 잔상 (피어나기 전까지)
                for (int k = 0; k < 2; k++)
                {
                    var o = harmonyOrb[g * 2 + k]; var gl = harmonyGlow[g * 2 + k];
                    bool show = q < HSpin;
                    o.enabled = gl.enabled = show;
                    for (int i = 0; i < HarmonyTrail; i++) harmonyTrailR[(g * 2 + k) * HarmonyTrail + i].enabled = false;
                    if (!show) continue;
                    float rise = Mathf.Clamp01(q / .08f);                 // 받침대에서 톡 떠오름
                    Vector2 p = HarmonyOrbPos(g, k, q);
                    var col = k == 0 ? deep : bright;
                    float sz = orb * (.5f + .5f * rise) * (1f + .15f * Mathf.Sin(harmonyT[g] * 30f + k * 3f));
                    o.transform.position = gl.transform.position = p;
                    o.transform.localScale = Vector3.one * sz;
                    o.color = new Color(Mathf.Lerp(col.r, 1f, .5f), Mathf.Lerp(col.g, 1f, .5f), Mathf.Lerp(col.b, 1f, .5f), 1f); // 밝은 심
                    gl.transform.localScale = Vector3.one * sz * 2.6f;
                    gl.color = new Color(col.r, col.g, col.b, .75f);
                    // 잔상: 조금 전 자리들에 작아지며 흐려지는 구슬
                    for (int i = 0; i < HarmonyTrail; i++)
                    {
                        float qi = q - (i + 1) * layout.harmonyTrailGap / life;
                        if (qi <= 0f) continue;
                        var tr = harmonyTrailR[(g * 2 + k) * HarmonyTrail + i];
                        tr.enabled = true;
                        tr.transform.position = HarmonyOrbPos(g, k, qi);
                        float f = 1f - (i + 1f) / (HarmonyTrail + 1f);
                        tr.transform.localScale = Vector3.one * sz * (.4f + .9f * f);
                        tr.color = new Color(col.r, col.g, col.b, .6f * f);
                    }
                }

                // 피어남: 만난 자리에서 고리가 퍼지고 꽃잎 터짐 (한 번)
                var bloom = harmonyBloom[g];
                if (q >= HSpin)
                {
                    float bq = Mathf.Clamp01((q - HSpin) / (1f - HSpin));
                    bloom.enabled = true;
                    bloom.transform.position = mid;
                    bloom.transform.localScale = Vector3.one * orb * (1.5f + 4f * Mathf.Sqrt(bq));
                    bloom.transform.rotation = Quaternion.Euler(0f, 0f, bq * 90f);
                    bloom.color = new Color(bright.r, bright.g, bright.b, 1f - bq);
                    if (qPrev < HSpin) { Burst(mid, orb * 3.2f, bright); Burst(mid, orb * 2f, deep); }
                }
                else bloom.enabled = false;

                // 대상이 있으면 합쳐진 구슬이 날아가 터진다
                var fl = harmonyFlyer[g];
                if (harmonyTarget[g] >= 0 && q >= HSpin && q < HFly)
                {
                    float fq = (q - HSpin) / (HFly - HSpin); fq = fq * fq;
                    fl.enabled = true;
                    fl.transform.position = Vector2.Lerp(mid, TargetPos(harmonyTarget[g]), fq);
                    fl.transform.localScale = Vector3.one * orb * 1.6f;
                    fl.color = new Color(bright.r, bright.g, bright.b, 1f);
                }
                else fl.enabled = false;
                if (harmonyTarget[g] >= 0 && qPrev < HFly && q >= HFly)
                    Burst(TargetPos(harmonyTarget[g]), layout.trineBurstSize * pxToWorld * (harmonyKill[g] ? 1.8f : 1.1f), bright);
            }
        }

        void HideHarmony(int g)
        {
            for (int k = 0; k < 2; k++)
            {
                harmonyOrb[g * 2 + k].enabled = harmonyGlow[g * 2 + k].enabled = false;
                for (int i = 0; i < HarmonyTrail; i++) harmonyTrailR[(g * 2 + k) * HarmonyTrail + i].enabled = false;
            }
            harmonyBloom[g].enabled = harmonyFlyer[g].enabled = false;
        }
    }
}
