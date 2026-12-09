using UnityEngine;

namespace Rok
{
    // 연결(삼합·충·육합) 화면: 연결된 받침대 빛, 드래그로 잇기, 모두 바꾸기 버튼. 규칙은 RokRun(SetLink·SetAllLinks).
    // - 동물끼리 잇는 선은 그리지 않는다(2026-12-09 사용자 요청). 연결은 받침대 땅 밑에서 부채꼴로 짧게 퍼져 오르는 빛살
    //   (받침대 뒤, 동물 위로는 안 올라감) + 받침대 위 빛 웅덩이 + 받침대 둘레 빛으로 보인다. 연결된 동안 늘 켜져 있다.
    // - 연결된 동물을 끌어 빈 땅에 놓으면 연결이 풀린다. 모두 버튼은 켜진 상태에서 다시 누르면 그 종류를 모두 끈다.
    // - 색은 연결마다 고정된 고유 색(삼합 4개·충 6개·육합 6개, 같은 종류끼리 겹치지 않음, Layout.json linkTrineColors·linkClashColors·linkHarmonyColors).
    // - 이을 때는 같은 색 빛기둥이 크게 솟았다가(짜잔) 늘 켜진 불빛으로 남는다.
    // - 드래그: 동물에서 동물로 끈다. 관계가 있는 짝에 닿으면 테두리, 삼합은 두 마리를 이으면 세 번째까지 가이드. 놓을 때 다 이었으면 연결.
    public sealed partial class RokGame
    {
        readonly bool[] linkShown = new bool[16];
        readonly Color[] linkColors = new Color[16];         // 연결마다 고정 색
        const int Rays = 9;                                  // 자리마다 땅 밑에서 퍼져 오르는 빛살 수
        readonly SpriteRenderer[] seatHalo = new SpriteRenderer[12], seatPool = new SpriteRenderer[12], seatColumn = new SpriteRenderer[12],
                                  seatRay = new SpriteRenderer[12 * Rays];
        Sprite beamSprite;
        readonly float[] seatLightT = new float[12];         // 빛기둥 연출 시간 (-1 = 끝)

        // 드래그
        bool dragging;
        readonly int[] dragSeats = new int[3];
        int dragN, dragLink = -1;
        Vector2 dragPos;

        static readonly Color[] KindColors = { new Color(1f, .82f, .3f), new Color(1f, .3f, .22f), new Color(.45f, 1f, .55f) }; // 삼합·충·육합

        // 위로 비추는 빛기둥 그림(월드 1×1, 아래 가운데가 기준점): 가로는 가운데가 밝고 양옆으로 부드럽게, 세로는 아래가 진하고 위로 갈수록 사라진다
        static Sprite MakeBeam(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (h - 1f);                          // 0 아래 ~ 1 위
                float fy = Mathf.Pow(1f - v, 1.4f) * Mathf.Clamp01(v * 12f + .35f); // 맨 아래는 살짝 부드럽게
                for (int x = 0; x < w; x++)
                {
                    float u = Mathf.Abs(x - (w - 1) / 2f) / ((w - 1) / 2f);
                    float fx = Mathf.Clamp01(1f - u); fx = fx * fx * (3f - 2f * fx);
                    px[y * w + x] = new Color32(255, 255, 255, (byte)(fx * fy * 255f));
                }
            }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(.5f, 0f), w);
        }

        void SetupLinks()
        {
            beamSprite = MakeBeam(48, 192);
            for (int s = 0; s < 12; s++)
            {
                seatHalo[s] = MakeFx("SeatHalo", softDot, -2938);      // 받침대 뒤: 둘레로 빛이 번진다
                for (int k = 0; k < Rays; k++) seatRay[s * Rays + k] = MakeFx("SeatRay", beamSprite, -2937); // 받침대 뒤: 땅 밑에서 부채꼴로 퍼져 오르는 빛살
                seatPool[s] = MakeFx("SeatPool", softDot, -2890);      // 받침대 위 빛 웅덩이
                seatColumn[s] = MakeFx("SeatLight", softDot, 2980);    // 이을 때 동물 앞으로 솟는 빛기둥(짜잔)
                seatLightT[s] = -1f;
            }
            // 연결마다 고정 색: 종류 안에서 차례대로 그 종류 색 목록에서 고른다
            int[] n = new int[3];
            for (int g = 0; g < 16; g++)
            {
                int kind = RokRun.LinkKind(g);
                var list = kind == RokRun.KindTrine ? layout.linkTrineColors : kind == RokRun.KindClash ? layout.linkClashColors : layout.linkHarmonyColors;
                int i = n[kind]++;
                linkColors[g] = list != null && list.Length >= 3 ? HitColor(list, i % (list.Length / 3)) : Color.white;
            }
        }

        Vector2 SeatCenter(int s) => FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1]);

        // 받침대 큰 원 반지름(월드)
        float SeatEdge(int s) => layout.pedestalSize * layout.seatSize[s] * layout.linkEdge * pxToWorld;

        // 받침대 끝자락: 자리 a 가운데에서 to 쪽으로 반지름만큼
        Vector2 EdgeToward(int a, Vector2 to)
        {
            var c = SeatCenter(a);
            return c + (to - c).normalized * SeatEdge(a);
        }

        // 연결된 동물이 모두 화면에 나타났는지 (등장 연출 전이면 공격 연출도 숨긴다)
        bool LinkShown(int g)
        {
            foreach (var s in RokRun.Links[g]) if (shownStage[s] < 0) return false;
            return true;
        }

        Color LinkColor(int g) => linkColors[g];

        void UpdateLinks(float dt)
        {
            // 새로 켜진 연결: 받침대 빛기둥을 크게 솟게 한다
            for (int g = 0; g < 16; g++)
            {
                bool on = run.linkOn[g];
                if (on && !linkShown[g]) foreach (var s in RokRun.Links[g]) seatLightT[s] = 0f;
                linkShown[g] = on;
            }

            for (int s = 0; s < 12; s++)
            {
                int g = run.LinkOf(s);
                var halo = seatHalo[s]; var col = seatColumn[s];
                if (g < 0)
                {
                    halo.enabled = col.enabled = seatPool[s].enabled = false;
                    for (int k = 0; k < Rays; k++) seatRay[s * Rays + k].enabled = false;
                    seatLightT[s] = -1f;
                    continue;
                }
                var c = LinkColor(g);
                float edge = SeatEdge(s);
                Vector2 center = SeatCenter(s);
                float burst = 0f;
                if (seatLightT[s] >= 0f)
                {
                    // 짜잔: 받침대 밑에서 위로 빛기둥이 솟았다가 사라진다
                    seatLightT[s] += dt;
                    float p = seatLightT[s] / layout.linkGlowSeconds;
                    if (p >= 1f) { seatLightT[s] = -1f; col.enabled = false; }
                    else
                    {
                        burst = Mathf.Sin(p * Mathf.PI);
                        float rise = 1f - (1f - p) * (1f - p);
                        float h = layout.animalHeights[1] * pxToWorld * 1.8f * rise;
                        Vector2 bottom = center - new Vector2(0f, edge * .9f);
                        col.enabled = true;
                        col.transform.position = bottom + new Vector2(0f, h * .5f);
                        col.transform.localScale = new Vector3(edge * 1.3f * (1f - .4f * p), Mathf.Max(h, edge * .2f), 1f);
                        col.color = new Color(Mathf.Lerp(1f, c.r, .6f), Mathf.Lerp(1f, c.g, .6f), Mathf.Lerp(1f, c.b, .6f), .85f * (1f - p * p));
                    }
                }
                else col.enabled = false;
                // 받침대 둘레 빛: 연결된 동안 늘 켜져 있다 (2026-12-09 사용자 요청: 흐려지지 않고 계속 불이 들어온 상태)
                halo.enabled = true;
                halo.transform.position = center + new Vector2(0f, -edge * .1f);
                float hs = edge * (2.9f + 1.2f * burst);
                halo.transform.localScale = new Vector3(hs, hs * .85f, 1f);
                c.a = .85f + .15f * burst;
                halo.color = c;

                // 받침대 땅 밑에서 부채꼴로 퍼져 오르는 빛살 (2026-12-09 사용자 요청: 하늘까지·동물 위로 올라가지 않게).
                // 받침대 뒤에 그려 받침대 둘레로만 삐져나오고, 짧게(받침대 반지름 × linkRayLength) 끝난다. 빛살마다 길이가 따로 일렁인다.
                var lc = LinkColor(g);
                float flick = 1f + .06f * Mathf.Sin(Time.time * 9f + s * 1.7f) + .04f * Mathf.Sin(Time.time * 23f + s);
                Vector2 basePos = center - new Vector2(0f, edge * layout.linkBeamBase);
                float spread = layout.linkRaySpread;
                for (int k = 0; k < Rays; k++)
                {
                    var ray = seatRay[s * Rays + k];
                    float u = Rays == 1 ? 0f : k / (Rays - 1f) * 2f - 1f;            // -1 왼쪽 ~ 1 오른쪽
                    float ang = u * spread;                                         // 세로에서 기운 각도(도)
                    float wav = 1f + .18f * Mathf.Sin(Time.time * (5f + k * .7f) + k * 2.1f + s);
                    float len = edge * layout.linkRayLength * (1f - .25f * Mathf.Abs(u)) * wav * (1f + .35f * burst);
                    ray.enabled = true;
                    ray.transform.SetPositionAndRotation(basePos, Quaternion.Euler(0f, 0f, -ang));
                    ray.transform.localScale = new Vector3(edge * layout.linkRayWidth * (k % 2 == 0 ? 1f : .7f), len, 1f);
                    var rc = k % 2 == 0 ? lc : Color.Lerp(lc, Color.white, .45f);   // 진한 빛살·밝은 빛살 번갈아
                    rc.a = layout.linkBeamAlpha;
                    ray.color = rc;
                }
                // 받침대 위 빛 웅덩이(납작한 타원)
                var pool = seatPool[s];
                pool.enabled = true;
                pool.transform.position = center + new Vector2(0f, -edge * .05f);
                float ps = edge * 2.2f * flick;
                pool.transform.localScale = new Vector3(ps, ps * .45f, 1f);
                var pc = Color.Lerp(lc, Color.white, .25f); pc.a = .7f;
                pool.color = pc;
            }
        }

        // ---- 드래그로 잇기 (OnGUI, 화면 좌표는 위에서 아래) ----

        Vector2 GuiPos(Vector2 world)
        {
            Vector3 p = cam.WorldToScreenPoint(world);
            return new Vector2(p.x, Screen.height - p.y);
        }

        float WorldToGui => colW / FieldWidth; // 월드 1당 화면 px

        // 손가락 아래 자리: 받침대 원 또는 그 위 동물 몸
        int SeatAt(Vector2 gui)
        {
            int best = -1; float bestD = float.MaxValue;
            float minR = layout.minTouch * colW * .5f;
            for (int s = 0; s < 12; s++)
            {
                float r = Mathf.Max(SeatEdge(s) * WorldToGui * 1.1f, minR);
                float d = Mathf.Min((GuiPos(SeatCenter(s)) - gui).magnitude, (GuiPos(AnimalCenter(s)) - gui).magnitude);
                if (d <= r && d < bestD) { bestD = d; best = s; }
            }
            return best;
        }

        void HandleDrag()
        {
            var e = Event.current;
            switch (e.type)
            {
                case EventType.MouseDown:
                {
                    if (run.lost || run.cleared) return;
                    int s = SeatAt(e.mousePosition);
                    if (s < 0) return;
                    dragging = true; dragN = 1; dragSeats[0] = s; dragLink = -1; dragPos = e.mousePosition;
                    e.Use();
                    break;
                }
                case EventType.MouseDrag:
                {
                    if (!dragging) return;
                    dragPos = e.mousePosition;
                    int t = SeatAt(dragPos);
                    if (t >= 0) TryAddDrag(t);
                    e.Use();
                    break;
                }
                case EventType.MouseUp:
                    if (!dragging) return;
                    dragging = false;
                    // 다 이었을 때만 연결 (관계없는 조합·덜 이은 삼합은 그대로)
                    if (dragLink >= 0 && dragN == RokRun.Links[dragLink].Length) run.SetLink(dragLink);
                    // 연결된 동물을 끌어 빈 땅(어느 자리도 아닌 곳)에 놓으면 그 연결이 풀린다
                    else if (UnlinkDrop(e.mousePosition))
                    {
                        int g = run.LinkOf(dragSeats[0]);
                        if (run.ClearLink(g)) foreach (var st in RokRun.Links[g]) Burst(SeatCenter(st), SeatEdge(st) * 2.4f, new Color(.75f, .72f, .7f));
                    }
                    dragN = 0; dragLink = -1;
                    e.Use();
                    break;
            }
        }

        // 지금 놓으면 연결이 풀리는지: 짝을 하나도 안 이었고, 시작 동물이 연결돼 있고, 손가락이 자리가 아닌 땅에 충분히 멀리 있을 때
        bool UnlinkDrop(Vector2 at)
        {
            if (!dragging && dragN == 0) return false;
            if (dragN != 1 || run.LinkOf(dragSeats[0]) < 0 || SeatAt(at) >= 0) return false;
            return (at - GuiPos(SeatCenter(dragSeats[0]))).magnitude > layout.minTouch * colW;
        }

        void TryAddDrag(int t)
        {
            for (int i = 0; i < dragN; i++) if (dragSeats[i] == t) return;
            if (dragN == 1)
            {
                int g = RokRun.PairLink(dragSeats[0], t);
                if (g < 0 || !run.CanLink(g)) return; // 아무 관계 없는 짝, 또는 아직 이을 수 없음(동물 없음·삼합은 왕 전)
                dragLink = g;
                dragSeats[dragN++] = t;
            }
            else if (dragN == 2 && dragLink >= 0 && RokRun.Links[dragLink].Length == 3 && System.Array.IndexOf(RokRun.Links[dragLink], t) >= 0)
                dragSeats[dragN++] = t;
        }

        // 끄는 동안: 이을 수 있는 자리(흐린 테두리) / 이은 자리(진한 테두리) / 삼합 세 번째 가이드(점선·깜빡이는 테두리) / 손가락까지 선
        void DrawDragGuide(float s)
        {
            if (!dragging) return;
            float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 8f);
            if (dragN == 1)
            {
                for (int t = 0; t < 12; t++)
                {
                    int g = RokRun.PairLink(dragSeats[0], t);
                    if (g < 0 || !run.CanLink(g)) continue;
                    var kc = KindColors[RokRun.LinkKind(g)];
                    SeatRing(t, new Color(kc.r, kc.g, kc.b, .35f + .25f * pulse), 4f * s);
                    KindLabel(t, RokRun.LinkKind(g), new Color(kc.r, kc.g, kc.b, .8f), s);
                }
            }
            Color c = dragLink >= 0 ? KindColors[RokRun.LinkKind(dragLink)] : Color.white;
            for (int i = 0; i + 1 < dragN; i++) GuiLine(GuiPos(SeatCenter(dragSeats[i])), GuiPos(SeatCenter(dragSeats[i + 1])), 8f * s, c);
            if (dragLink >= 0 && RokRun.Links[dragLink].Length == 3 && dragN == 2)
            {
                int third = -1;
                foreach (var t in RokRun.Links[dragLink]) if (t != dragSeats[0] && t != dragSeats[1]) third = t;
                GuiDashed(GuiPos(SeatCenter(dragSeats[1])), GuiPos(SeatCenter(third)), 6f * s, new Color(c.r, c.g, c.b, .5f + .4f * pulse));
                SeatRing(third, new Color(c.r, c.g, c.b, .4f + .5f * pulse), 6f * s);
            }
            for (int i = 0; i < dragN; i++) SeatRing(dragSeats[i], c, 9f * s);
            if (dragLink >= 0) KindLabel(dragSeats[dragN - 1], RokRun.LinkKind(dragLink), c, s);
            // 놓으면 풀리는 곳: 손가락까지 회색 점선 + 손가락 자리에 "풀기" 표시
            if (UnlinkDrop(dragPos))
            {
                var gray = new Color(.85f, .82f, .8f, .75f);
                GuiDashed(GuiPos(SeatCenter(dragSeats[0])), dragPos, 5f * s, gray);
                float rr = 34f * s;
                GUI.color = new Color(.2f, .12f, .1f, .8f);
                GUI.DrawTexture(new Rect(dragPos.x - rr, dragPos.y - rr, rr * 2f, rr * 2f), ringTex);
                GUI.color = Color.white;
                smallStyle.fontSize = Mathf.RoundToInt(30 * s);
                smallStyle.alignment = TextAnchor.MiddleCenter;
                Shadowed(new Rect(dragPos.x - 80 * s, dragPos.y - rr - 44 * s, 160 * s, 40 * s), Texts.Unlink, smallStyle, gray, 2f * s);
                return;
            }
            GuiLine(GuiPos(SeatCenter(dragSeats[dragN - 1])), dragPos, 5f * s, new Color(1f, 1f, 1f, .6f));
        }

        void SeatRing(int seat, Color c, float width)
        {
            var p = GuiPos(SeatCenter(seat));
            float r = SeatEdge(seat) * WorldToGui * 1.2f;
            GUI.color = c;
            // 링 그림은 테두리가 얇아서 겹쳐 그려 굵기를 낸다
            for (float k = 0f; k < width; k += 3f)
                GUI.DrawTexture(new Rect(p.x - r - k * .5f, p.y - r - k * .5f, (r + k * .5f) * 2f, (r + k * .5f) * 2f), ringTex);
            GUI.color = Color.white;
        }

        void KindLabel(int seat, int kind, Color c, float s)
        {
            var p = GuiPos(SeatCenter(seat));
            float r = SeatEdge(seat) * WorldToGui;
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            smallStyle.alignment = TextAnchor.MiddleCenter;
            Shadowed(new Rect(p.x - 80 * s, p.y + r * .9f, 160 * s, 40 * s), Texts.LinkKinds[kind], smallStyle, c, 2f * s);
        }

        static void GuiLine(Vector2 a, Vector2 b, float w, Color c)
        {
            var d = b - a;
            float len = d.magnitude;
            if (len < 1f) return;
            var m = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, a);
            GUI.color = c;
            GUI.DrawTexture(new Rect(a.x, a.y - w * .5f, len, w), Texture2D.whiteTexture);
            GUI.matrix = m;
            GUI.color = Color.white;
        }

        static void GuiDashed(Vector2 a, Vector2 b, float w, Color c)
        {
            float len = (b - a).magnitude, dash = w * 3f;
            int n = Mathf.Max(1, Mathf.FloorToInt(len / (dash * 2f)));
            for (int i = 0; i < n; i++)
            {
                float t0 = i * 2f * dash / len, t1 = Mathf.Min(1f, t0 + dash / len);
                GuiLine(Vector2.Lerp(a, b, t0), Vector2.Lerp(a, b, t1), w, c);
            }
        }

        // 모두 삼합 / 모두 충 / 모두 육합 버튼: 소환 버튼 왼쪽에 한 줄
        void DrawLinkButtons(float s)
        {
            float left = colX + layout.boardPad * colW, right = summonRect.x - 16f * s;
            float gap = 10f * s, w = (right - left - gap * 2f) / 3f;
            float h = Mathf.Min(summonRect.height * .8f, Mathf.Max(w, layout.minTouch * colW));
            float y = summonRect.center.y - h / 2f;
            for (int k = 0; k < 3; k++)
            {
                var r = new Rect(left + k * (w + gap), y, w, h);
                bool all = run.AllLinked(k); // 켜진 상태(이을 수 있는 것이 모두 이어짐): 한 번 더 누르면 모두 꺼진다
                var kc = KindColors[k];
                Box(r, Color.Lerp(CardDark, kc, all ? .55f : .25f), all ? Color.white : kc, (all ? 5f : 3f) * s);
                smallStyle.fontSize = Mathf.RoundToInt(Mathf.Min(h * .3f, w * .3f));
                smallStyle.alignment = TextAnchor.MiddleCenter;
                Shadowed(r, Texts.AllLinks[k], smallStyle, Color.white, 2f * s);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !run.lost && !run.cleared) run.ToggleAllLinks(k);
            }
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
        }

        // 현상금 보스 부르기 버튼: 소환 버튼 오른쪽. 부를 수 있으면 금빛, 아니면 흐리게. 글자 = 부를 수 있는 수.
        int bountyTextCount = -1;
        string bountyText;
        void DrawBountyButton(float s)
        {
            float left = summonRect.xMax + 16f * s, right = colX + colW - layout.boardPad * colW;
            float h = Mathf.Min(summonRect.height * .8f, Mathf.Max((right - left) * .5f, layout.minTouch * colW));
            float w = Mathf.Min(right - left, h * 1.3f);
            var r = new Rect(left + (right - left - w) / 2f, summonRect.center.y - h / 2f, w, h);
            int ready = run.BountyReady;
            if (ready != bountyTextCount) { bountyTextCount = ready; bountyText = string.Format(Texts.BountyButtonFormat, ready); }
            bool can = run.CanSummonBounty;
            Box(r, Color.Lerp(CardDark, Gold, can ? .55f : .15f), can ? Color.white : Dim, (can ? 5f : 3f) * s);
            smallStyle.fontSize = Mathf.RoundToInt(Mathf.Min(h * .3f, w * .26f));
            smallStyle.alignment = TextAnchor.MiddleCenter;
            Shadowed(r, bountyText, smallStyle, can ? Color.white : Dim, 2f * s);
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) run.SummonBounty();
        }
    }
}
