using UnityEngine;

namespace Rok
{
    // 신수 연출: 방합(가운데 왕 + 양옆 성체)을 바쳐 소환하면 자기 방위 회색 칸(북 0·동 2·남 4·서 6)에 신수가 나타나고(빛과 함께 커지며 등장),
    // 공격할 때마다 오행 색 물결이 퍼지고 맞은 몬스터 위에 고리가 터진다. 규칙은 RokRun.Guardians.
    public sealed partial class RokGame
    {
        readonly SpriteRenderer[] guardianR = new SpriteRenderer[4];
        readonly SpriteRenderer[] guardianGlow = new SpriteRenderer[4];
        readonly SpriteRenderer[] guardianWave = new SpriteRenderer[4];
        readonly float[] guardianAppearT = { -1f, -1f, -1f, -1f };  // 등장 연출 시간(-1 = 끝남)
        readonly float[] guardianWaveT = { -1f, -1f, -1f, -1f };
        readonly bool[] guardianShown = new bool[4];
        const int GuardianHitPool = 48;
        readonly SpriteRenderer[] guardianHitR = new SpriteRenderer[GuardianHitPool];
        readonly float[] guardianHitT = new float[GuardianHitPool];
        int guardianHitNext;

        void SetupGuardians()
        {
            for (int g = 0; g < 4; g++)
            {
                var t = Resources.Load<Texture2D>(layout.guardianImages[g]);
                var r = new GameObject("신수 " + Texts.GuardianNames[g]).AddComponent<SpriteRenderer>();
                r.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), t.height); // 키 = 월드 1
                r.flipX = layout.guardianFlip[g];
                r.sortingOrder = -2905; // 가운데 고리 위, 길 위 몬스터 아래
                r.enabled = false;
                guardianR[g] = r;
                guardianGlow[g] = MakeFx("GuardianGlow", softDot, -2906);
                guardianWave[g] = MakeFx("GuardianWave", ringSprite, -2904);
            }
            for (int i = 0; i < GuardianHitPool; i++) { guardianHitR[i] = MakeFx("GuardianHit", ringSprite, 2996); guardianHitT[i] = -1f; }
        }

        // 신수 자리: 길 가운데에서 가운데 자리 방향으로 길 반지름 × guardianRing
        Vector2 GuardianPos(int g)
        {
            float a = RokRun.Directions[g][1] * Mathf.PI / 6f;
            float d = layout.pathRx * layout.guardianRing;
            return FieldToWorld(layout.pathCx + Mathf.Sin(a) * d, layout.pathCy - Mathf.Cos(a) * d);
        }

        void QueueGuardians()
        {
            var fired = run.guardianFired;
            for (int i = 0; i < fired.Count; i++) guardianWaveT[fired[i]] = 0f;
            var hits = run.guardianHits;
            for (int i = 0; i < hits.Count; i++)
            {
                int k = guardianHitNext; guardianHitNext = (guardianHitNext + 1) % GuardianHitPool;
                guardianHitT[k] = 0f;
                guardianHitR[k].transform.position = MonsterCenter(hits[i].lap);
                guardianHitR[k].color = elementColor[layout.guardianElement[hits[i].seat]];
            }
        }

        void DrawGuardians(float dt)
        {
            float h = layout.guardianHeight * pxToWorld;
            for (int g = 0; g < 4; g++)
            {
                var r = guardianR[g];
                bool on = run.guardians[g];
                if (on && !guardianShown[g]) guardianAppearT[g] = 0f; // 방금 나옴
                guardianShown[g] = on;
                if (!on)
                {
                    r.enabled = guardianGlow[g].enabled = guardianWave[g].enabled = false;
                    guardianAppearT[g] = guardianWaveT[g] = -1f;
                    continue;
                }
                var ec = elementColor[layout.guardianElement[g]];
                Vector2 pos = GuardianPos(g);
                float scale = 1f, bob = Mathf.Sin(Time.time * 2f + g) * h * .03f;
                var glow = guardianGlow[g];

                if (guardianAppearT[g] >= 0f)
                {
                    // 등장: 빛이 크게 번졌다 줄고, 신수는 작게 시작해 살짝 넘쳤다가 제 크기로
                    guardianAppearT[g] += dt;
                    float p = Mathf.Clamp01(guardianAppearT[g] / layout.guardianAppearSeconds);
                    scale = p < .6f ? Mathf.Lerp(0f, 1.15f, p / .6f) : Mathf.Lerp(1.15f, 1f, (p - .6f) / .4f);
                    glow.enabled = true;
                    glow.transform.position = pos;
                    glow.transform.localScale = Vector3.one * h * (1f + 2.2f * Mathf.Sin(p * Mathf.PI));
                    glow.color = new Color(Mathf.Lerp(1f, ec.r, p), Mathf.Lerp(1f, ec.g, p), Mathf.Lerp(1f, ec.b, p), .9f * (1f - p * p));
                    r.color = Color.Lerp(new Color(1f, .95f, .7f), Color.white, p);
                    if (p >= 1f) { guardianAppearT[g] = -1f; glow.enabled = false; r.color = Color.white; }
                }

                var wave = guardianWave[g];
                if (guardianWaveT[g] >= 0f)
                {
                    // 공격: 신수가 커졌다 돌아오고, 오행 색 물결이 자기 방위 길까지 퍼진다
                    guardianWaveT[g] += dt;
                    float q = guardianWaveT[g] / layout.guardianWaveSeconds;
                    if (q >= 1f) { guardianWaveT[g] = -1f; wave.enabled = false; }
                    else
                    {
                        scale *= 1f + .12f * Mathf.Sin(q * Mathf.PI);
                        wave.enabled = true;
                        wave.transform.position = pos;
                        float wr = layout.pathRx * pxToWorld * (.3f + 1.1f * q);
                        wave.transform.localScale = new Vector3(wr, wr, 1f);
                        wave.color = new Color(ec.r, ec.g, ec.b, .9f * (1f - q));
                    }
                }

                r.enabled = true;
                r.transform.position = pos + new Vector2(0f, bob);
                r.transform.localScale = new Vector3(h * scale, h * scale, 1f);
            }

            float hs = layout.trineBurstSize * pxToWorld;
            for (int i = 0; i < GuardianHitPool; i++)
            {
                var r = guardianHitR[i];
                if (guardianHitT[i] < 0f) { if (r.enabled) r.enabled = false; continue; }
                guardianHitT[i] += dt;
                float q = guardianHitT[i] / layout.trineBurstSeconds;
                if (q >= 1f) { guardianHitT[i] = -1f; r.enabled = false; continue; }
                r.enabled = true;
                r.transform.localScale = Vector3.one * hs * (.4f + .8f * q);
                var c = r.color; c.a = 1f - q; r.color = c;
            }
        }
    }
}
