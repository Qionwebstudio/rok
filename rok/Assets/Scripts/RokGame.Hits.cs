using UnityEngine;

namespace Rok
{
    // 타격감: 메이플 느낌 데미지 숫자, 보스가 맞을 때 움찔(흔들림·찌그러짐), 체력 막대 꼬리.
    // 데미지 숫자: 같은 대상을 연달아 치면 숫자가 위로 한 줄씩 쌓이고, 글자마다 위아래로 살짝 엇갈리며 서로 겹치고,
    // 위는 진한 색·아래는 밝은 색 두 톤에 굵은 어두운 테두리. 처음 크게 튀어나왔다가 잠깐 멈춘 뒤 천천히 솟으며 흐려진다.
    // 숫자는 Layout.json hit*, 움찔은 bossKick*, 꼬리는 hpTrail*. 에디터 Play 중 Layout.json을 저장하면 바로 반영된다(LayoutHotReload).
    public sealed partial class RokGame
    {
        const int HitPool = 128;
        // 숫자 색 종류: 0 일반 공격, 1 삼합, 2 충, 3 육합, 4 처치(마지막 일격), 5 치명타. 색은 Layout.json hitTop·hitBottom(종류마다 r,g,b).
        // 2026-12-09 사용자 요청: 치명타만 빨강, 나머지(평타 등)는 노랑.
        const int HitNormal = 0, HitKillStyle = 4, HitCritStyle = 5;
        readonly float[] hitT = new float[HitPool];        // -1 = 빈 칸, 음수가 아닌 값 = 뜬 뒤 지난 시간
        readonly float[] hitWait = new float[HitPool];     // 뜨기 전 기다림(공격 구슬·충 번개가 닿을 때까지)
        readonly int[] hitTarget = new int[HitPool];       // 8 보스, 9 현상금 보스, 0~7 고급 몬스터, -1 일반 몬스터(자리 고정)
        readonly int[] hitKey = new int[HitPool];          // 쌓기 묶음: 같은 대상끼리 (일반 몬스터는 1000 + 차례 번호)
        readonly int[] hitStack = new int[HitPool];        // 몇 번째 줄 (0 = 맨 아래)
        readonly int[] hitStyle = new int[HitPool];
        readonly int[] hitLink = new int[HitPool];         // 연결 숫자면 그 연결 번호(고유 색), 아니면 -1
        readonly bool[] hitKill = new bool[HitPool];
        readonly Vector2[] hitAt = new Vector2[HitPool];   // 뜬 자리(뜰 때 정함, 그 뒤로는 그 자리에서 솟음)
        readonly string[] hitText = new string[HitPool];
        int hitNext;
        float bossKickT = -1f, bountyKickT = -1f;
        float bossTrail = 1f, bountyTrail = 1f, bossTrailWait, bountyTrailWait;

        void InitHits() { for (int i = 0; i < HitPool; i++) hitT[i] = -1f; }

        void AddHit(int target, int key, Vector2 at, float value, bool kill, int style, float wait, bool crit = false, int link = -1)
        {
            if (value <= 0f) return;
            // 메이플처럼: 같은 대상 숫자는 찰나(hitStagger초)씩 차례로 떠서 아래에서 위로 쌓인다.
            // 같은 묶음에서 가장 늦게 뜨는(또는 뜬) 숫자보다 hitStagger만큼 뒤에 뜬다.
            float latest = float.MinValue;
            for (int i = 0; i < HitPool; i++)
            {
                if (hitT[i] < 0f || hitKey[i] != key) continue;
                float land = hitWait[i] > 0f ? hitWait[i] : -hitT[i]; // 지금 기준 뜨는 때 (이미 떴으면 음수)
                if (land > latest) latest = land;
            }
            if (latest > float.MinValue) wait = Mathf.Max(wait, latest + layout.hitStagger);
            int k = hitNext; hitNext = (hitNext + 1) % HitPool;
            hitT[k] = 0f; hitWait[k] = wait; hitTarget[k] = target; hitKey[k] = key; hitKill[k] = kill;
            // 연결(삼합·충·육합, 종류 1~3) 숫자는 처치여도 연결 모양을 지킨다
            hitStyle[k] = crit ? HitCritStyle : style >= 1 && style <= 3 ? style : kill ? HitKillStyle : style;
            hitLink[k] = link;
            hitAt[k] = at;
            hitText[k] = Mathf.Max(1, Mathf.RoundToInt(value)).ToString();
            hitStack[k] = -1;
            if (wait <= 0f) HitLand(k);
        }

        // 숫자가 뜨는 순간(구슬·번개가 닿는 순간): 자리와 쌓일 줄을 정하고 보스를 움찔하게
        void HitLand(int k)
        {
            if (hitTarget[k] >= 0) hitAt[k] = TargetPos(hitTarget[k]);
            // 같은 대상에 최근(hitStackWindow초 안) 뜬 숫자 수만큼 위로 쌓는다
            int n = 0;
            for (int i = 0; i < HitPool; i++)
                if (i != k && hitT[i] >= 0f && hitStack[i] >= 0 && hitKey[i] == hitKey[k] && hitT[i] < layout.hitStackWindow) n = Mathf.Max(n, hitStack[i] + 1);
            hitStack[k] = Mathf.Min(n, Mathf.Max(0, layout.hitStackMax - 1));
            if (hitTarget[k] == 8) { bossKickT = 0f; bossHitT = 0f; }
            else if (hitTarget[k] == 9) { bountyKickT = 0f; bountyHitT = 0f; }
        }

        // 이번 틱 기록 → 숫자
        void QueueHits()
        {
            var ls = run.linkShots;
            for (int i = 0; i < ls.Count; i++)
            {
                var sh = ls[i];
                if (sh.target < 0 || !LinkShown(sh.link)) continue;
                int kind = RokRun.LinkKind(sh.link);
                float wait = kind == RokRun.KindClash ? layout.clashTravel : kind == RokRun.KindHarmony ? HarmonyHitDelay : 0f; // 충은 번개가, 육합은 구슬이 닿을 때
                AddHit(sh.target, sh.target, Vector2.zero, sh.dmg, sh.kill, 1 + kind, wait, false, sh.link);
            }
            // 충의 선이 지나며 친 길 위 몬스터·현상금 보스: 번개가 길을 지날 때 뜬다
            var ch = run.clashHits;
            for (int i = 0; i < ch.Count; i++)
            {
                var h = ch[i];
                if (!LinkShown(h.link)) continue;
                float wait = layout.clashTravel * layout.clashPathAt;
                if (h.bounty) AddHit(9, 9, Vector2.zero, h.dmg, h.kill, 2, wait, false, h.link);
                else if (layout.hitMonsters) AddHit(-1, 1000 + h.id, MonsterCenter(h.lap), h.dmg, h.kill, 2, wait, false, h.link);
            }
            var shots = run.shots;
            for (int i = 0; i < shots.Count; i++)
            {
                var sh = shots[i];
                if (sh.boss) AddHit(8, 8, Vector2.zero, sh.dmg, sh.kill, HitNormal, layout.shotSeconds, sh.crit);
                else if (sh.bounty) AddHit(9, 9, Vector2.zero, sh.dmg, sh.kill, HitNormal, layout.shotSeconds, sh.crit);
                else if (layout.hitMonsters) AddHit(-1, 1000 + sh.id, MonsterCenter(sh.lap), sh.dmg, sh.kill, HitNormal, layout.shotSeconds, sh.crit);
            }
        }

        void UpdateHits(float dt)
        {
            for (int k = 0; k < HitPool; k++)
            {
                if (hitT[k] < 0f) continue;
                if (hitWait[k] > 0f) { hitWait[k] -= dt; if (hitWait[k] <= 0f) HitLand(k); continue; }
                hitT[k] += dt;
                if (hitT[k] >= layout.hitSeconds) hitT[k] = -1f;
            }
            if (bossKickT >= 0f) { bossKickT += dt; if (bossKickT >= layout.bossKickSeconds) bossKickT = -1f; }
            if (bountyKickT >= 0f) { bountyKickT += dt; if (bountyKickT >= layout.bossKickSeconds) bountyKickT = -1f; }
            Trail(ref bossTrail, ref bossTrailWait, run.bossKind >= 0 ? run.bossHp / Mathf.Max(1f, run.bossMaxHp) : 1f, dt);
            Trail(ref bountyTrail, ref bountyTrailWait, run.bountyOn ? run.bountyHp / Mathf.Max(1f, run.bountyMaxHp) : 1f, dt);
        }

        // 체력 꼬리: 깎이면 hpTrailDelay초 머물렀다가 hpTrailSpeed(전체 비율/초)로 따라 내려온다
        void Trail(ref float trail, ref float wait, float hp, float dt)
        {
            hp = Mathf.Clamp01(hp);
            if (hp >= trail) { trail = hp; wait = layout.hpTrailDelay; return; }
            if (wait > 0f) { wait -= dt; return; }
            trail = Mathf.Max(hp, trail - layout.hpTrailSpeed * dt);
        }

        // 보스 움찔: 맞은 순간 옆으로 튕겼다 돌아오고(흔들림), 납작해졌다 돌아온다(찌그러짐)
        Vector2 KickOffset(float t, float heightWorld)
        {
            if (t < 0f) return Vector2.zero;
            float q = t / Mathf.Max(.01f, layout.bossKickSeconds);
            float amp = layout.bossKick * pxToWorld * (1f - q) * (1f - q);
            return new Vector2(Mathf.Sin(q * Mathf.PI * 6f) * amp, 0f);
        }

        Vector3 KickScale(float t)
        {
            if (t < 0f) return Vector3.one;
            float q = t / Mathf.Max(.01f, layout.bossKickSeconds);
            float s = layout.bossKickSquash * Mathf.Sin(q * Mathf.PI) ;
            return new Vector3(1f + s, 1f - s, 1f);
        }

        // OnGUI: 데미지 숫자 (메이플 느낌)
        void DrawHits(float s)
        {
            if (Event.current.type != EventType.Repaint) return;
            var st = popupStyle;
            var old = st.normal.textColor;
            var oldAlign = st.alignment;
            st.alignment = TextAnchor.UpperLeft;
            for (int k = 0; k < HitPool; k++)
            {
                if (hitT[k] < 0f || hitWait[k] > 0f || hitStack[k] < 0) continue;
                float t = hitT[k], life = Mathf.Max(.05f, layout.hitSeconds);
                int target = hitTarget[k];
                float size = target >= 8 ? layout.hitBossSize : target >= 0 ? layout.hitSize : layout.hitMonsterSize;
                if (hitKill[k]) size *= layout.hitKillScale;
                if (hitLink[k] >= 0) size *= layout.hitLinkScale;
                // 튀어나옴: hitPop배에서 시작해 hitPopSeconds 동안 제 크기로
                float pop = t < layout.hitPopSeconds ? Mathf.Lerp(layout.hitPop, 1f, t / Mathf.Max(.01f, layout.hitPopSeconds)) : 1f;
                int font = Mathf.Max(1, Mathf.RoundToInt(size * pop * s));
                st.fontSize = font;
                // 움직임: hitHold초 멈췄다가 남은 시간 동안 hitRise만큼 천천히 솟는다
                float moveQ = Mathf.Clamp01((t - layout.hitHold) / Mathf.Max(.01f, life - layout.hitHold));
                float rise = layout.hitRise * s * moveQ;
                float fadeFrom = 1f - layout.hitFade;
                float q = t / life;
                float a = q < fadeFrom ? 1f : Mathf.Clamp01(1f - (q - fadeFrom) / Mathf.Max(.01f, layout.hitFade));
                var p = GuiPos(hitAt[k]);
                float line = size * s * layout.hitStackGap;
                float baseY = p.y - layout.hitOffsetY * s - rise - hitStack[k] * line;

                // 글자 폭을 재서 가운데 맞춤. 글자끼리 hitDigitOverlap 비율만큼 겹친다.
                string text = hitText[k];
                float total = 0f;
                for (int c = 0; c < text.Length; c++)
                {
                    float w = HitSize(st, text[c]).x;
                    total += c == text.Length - 1 ? w : w * (1f - layout.hitDigitOverlap);
                }
                float x = p.x - total * .5f;
                // 연결(삼합·충·육합) 숫자는 다른 모양(2026-12-09 사용자 요청): 그 연결의 고유 색(위 흰빛 → 아래 연결 색),
                // 바깥에 연결 색 빛 테두리, 비스듬히 기울어짐, 글자 엇갈림 없이 매끈하게.
                bool isLink = hitLink[k] >= 0;
                Color top, bottom, glow = Color.clear;
                if (isLink)
                {
                    var lc = LinkColor(hitLink[k]);
                    top = Color.Lerp(lc, Color.white, .8f); bottom = Color.Lerp(lc, Color.white, .15f);
                    glow = new Color(lc.r, lc.g, lc.b, .55f * a);
                }
                else { top = HitColor(layout.hitTop, hitStyle[k]); bottom = HitColor(layout.hitBottom, hitStyle[k]); }
                float flash = t < layout.hitPopSeconds ? 1f - t / Mathf.Max(.01f, layout.hitPopSeconds) : 0f; // 처음엔 하얗게
                top = Color.Lerp(top, Color.white, flash); bottom = Color.Lerp(bottom, Color.white, flash);
                top.a = bottom.a = a;
                var oldM = GUI.matrix;
                if (isLink) GUIUtility.RotateAroundPivot((hitStack[k] % 2 == 0 ? -1f : 1f) * layout.hitLinkTilt, new Vector2(p.x, baseY));
                for (int c = 0; c < text.Length; c++)
                {
                    string d = text[c].ToString();
                    var sz = HitSize(st, text[c]);
                    // 글자마다 위아래로 엇갈림 (짝수 위, 홀수 아래). 연결 숫자는 엇갈림 없음
                    float jy = isLink ? 0f : (c % 2 == 0 ? -1f : 1f) * layout.hitDigitJitter * s * pop;
                    DrawDigit(new Rect(x, baseY - sz.y * .5f + jy, sz.x, sz.y), d, st, top, bottom, a, s, glow);
                    x += sz.x * (1f - layout.hitDigitOverlap);
                }
                GUI.matrix = oldM;
            }
            st.normal.textColor = old;
            st.alignment = oldAlign;
        }

        // 글자 하나: 어두운 테두리(8방향) → 아래 밝은 색 전체 → 위쪽 hitSplit 비율만 진한 색으로 덮기(두 톤)
        void DrawDigit(Rect r, string d, GUIStyle st, Color top, Color bottom, float a, float s, Color glow)
        {
            float o = Mathf.Max(1f, layout.hitOutline * s);
            if (glow.a > 0f)
            {
                // 연결 숫자: 어두운 테두리 바깥에 연결 색 빛 테두리
                st.normal.textColor = glow;
                float go = o * 2.4f;
                for (int i = 0; i < 12; i++)
                {
                    float ang = i * Mathf.PI / 6f;
                    GUI.Label(new Rect(r.x + Mathf.Cos(ang) * go, r.y + Mathf.Sin(ang) * go, r.width, r.height), d, st);
                }
            }
            var oc = HitColor(layout.hitOutlineColor, 0);
            st.normal.textColor = new Color(oc.r, oc.g, oc.b, a);
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                GUI.Label(new Rect(r.x + Mathf.Cos(ang) * o, r.y + Mathf.Sin(ang) * o, r.width, r.height), d, st);
            }
            st.normal.textColor = bottom;
            GUI.Label(r, d, st);
            // 글자 몸통(글자 칸 위아래 여백 빼고)의 위쪽만 잘라 진한 색
            float body0 = r.y + r.height * .18f, body1 = r.y + r.height * .85f;
            float cut = Mathf.Lerp(body0, body1, layout.hitSplit);
            GUI.BeginGroup(new Rect(r.x - o, r.y - o, r.width + o * 2f, cut - (r.y - o)));
            st.normal.textColor = top;
            GUI.Label(new Rect(o, o, r.width, r.height), d, st);
            GUI.EndGroup();
        }

        static readonly GUIContent hitContent = new GUIContent();
        static Vector2 HitSize(GUIStyle st, char ch) { hitContent.text = ch.ToString(); return st.CalcSize(hitContent); }

        // Layout.json 색 배열(종류마다 r,g,b 세 개씩)에서 i번째 색
        static Color HitColor(float[] a, int i)
        {
            if (a == null || a.Length < (i + 1) * 3) return Color.white;
            return new Color(a[i * 3], a[i * 3 + 1], a[i * 3 + 2]);
        }

        // 체력 막대 + 꼬리(깎인 만큼 하얗게 남았다 따라 줄어듦)
        static void HpBarTrail(Rect r, float f, float trail, Color c)
        {
            GUI.color = new Color(0f, 0f, 0f, .7f);
            GUI.DrawTexture(new Rect(r.x - 2f, r.y - 2f, r.width + 4f, r.height + 4f), Texture2D.whiteTexture);
            GUI.color = new Color(1f, .95f, .85f, .9f);
            GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(trail), r.height), Texture2D.whiteTexture);
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width * Mathf.Clamp01(f), r.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

#if UNITY_EDITOR
        // 에디터 Play 중 Layout.json을 저장하면 연출 숫자를 바로 다시 읽는다(시작할 때 만드는 그림·크기는 다시 시작해야 바뀜).
        float layoutCheckT;
        System.DateTime layoutStamp;
        void LayoutHotReload(float dt)
        {
            layoutCheckT -= dt;
            if (layoutCheckT > 0f) return;
            layoutCheckT = .5f;
            string path = System.IO.Path.Combine(Application.dataPath, "Resources/Layout.json");
            if (!System.IO.File.Exists(path)) return;
            var stamp = System.IO.File.GetLastWriteTimeUtc(path);
            if (layoutStamp == default(System.DateTime)) { layoutStamp = stamp; return; }
            if (stamp == layoutStamp) return;
            layoutStamp = stamp;
            try { JsonUtility.FromJsonOverwrite(System.IO.File.ReadAllText(path), layout); Debug.Log("Layout.json 다시 읽음"); }
            catch (System.Exception e) { Debug.LogWarning("Layout.json 읽기 실패: " + e.Message); }
        }
#endif
    }
}
