using UnityEngine;

namespace Rok
{
    // 연결(삼합·충·육합) 화면: 켜진 연결 선, 연결된 받침대 빛, 드래그로 잇기, 모두 바꾸기 버튼. 규칙은 RokRun(SetLink·SetAllLinks).
    // - 선은 받침대 가운데끼리를 잇는 방향으로, 받침대 끝자락에서 끝자락까지.
    // - 연결된 동물은 연결마다 같은 색으로 받침대 밑에서 위로 빛기둥이 솟았다가(짜잔) 받침대 둘레 빛으로 남는다.
    // - 드래그: 동물에서 동물로 끈다. 관계가 있는 짝에 닿으면 테두리, 삼합은 두 마리를 이으면 세 번째까지 가이드. 놓을 때 다 이었으면 연결.
    public sealed partial class RokGame
    {
        readonly int[] linkColor = new int[16];              // 연결마다 팔레트 색 번호 (-1 = 꺼짐)
        readonly bool[] linkShown = new bool[16];
        readonly SpriteRenderer[] linkLine = new SpriteRenderer[48]; // 연결 16 × 선 3
        readonly SpriteRenderer[] seatHalo = new SpriteRenderer[12], seatColumn = new SpriteRenderer[12];
        readonly float[] seatLightT = new float[12];         // 빛기둥 연출 시간 (-1 = 끝)
        Sprite lineSprite;
        Color[] linkPalette;

        // 드래그
        bool dragging;
        readonly int[] dragSeats = new int[3];
        int dragN, dragLink = -1;
        Vector2 dragPos;

        static readonly Color[] KindColors = { new Color(1f, .82f, .3f), new Color(1f, .3f, .22f), new Color(.45f, 1f, .55f) }; // 삼합·충·육합

        void SetupLinks()
        {
            lineSprite = MakeLineSprite();
            for (int i = 0; i < linkLine.Length; i++) linkLine[i] = MakeFx("LinkLine", lineSprite, -2890);
            for (int s = 0; s < 12; s++)
            {
                seatHalo[s] = MakeFx("SeatHalo", softDot, -2936);   // 받침대 뒤: 둘레로 빛이 번진다
                seatColumn[s] = MakeFx("SeatLight", softDot, 2980); // 동물 위: 솟는 빛기둥
                seatLightT[s] = -1f;
            }
            var p = layout.linkPalette;
            linkPalette = new Color[p.Length / 3];
            for (int i = 0; i < linkPalette.Length; i++) linkPalette[i] = new Color(p[i * 3], p[i * 3 + 1], p[i * 3 + 2]);
            for (int g = 0; g < 16; g++) linkColor[g] = -1;
        }

        // 가로로 늘려 쓰는 선 그림: 1×1 월드, 위아래 가장자리가 부드럽다
        static Sprite MakeLineSprite()
        {
            const int n = 32;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            {
                float d = Mathf.Abs(y - (n - 1) / 2f) / ((n - 1) / 2f);
                byte a = (byte)(Mathf.Clamp01((1f - d) * 2.2f) * 255f);
                for (int x = 0; x < n; x++) px[y * n + x] = new Color32(255, 255, 255, a);
            }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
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

        static void PlaceLine(Transform t, Vector2 a, Vector2 b, float width)
        {
            var d = b - a;
            t.SetPositionAndRotation((a + b) * .5f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            t.localScale = new Vector3(d.magnitude, width, 1f);
        }

        // 연결된 동물이 모두 화면에 나타났는지 (등장 연출 전이면 공격 연출도 숨긴다)
        bool LinkShown(int g)
        {
            foreach (var s in RokRun.Links[g]) if (shownStage[s] < 0) return false;
            return true;
        }

        Color LinkColor(int g) => linkPalette[Mathf.Clamp(linkColor[g], 0, linkPalette.Length - 1)];

        int FreeLinkColor()
        {
            for (int i = 0; i < linkPalette.Length; i++)
            {
                bool used = false;
                for (int g = 0; g < 16; g++) if (linkShown[g] && linkColor[g] == i) used = true;
                if (!used) return i;
            }
            return 0;
        }

        void UpdateLinks(float dt)
        {
            // 새로 켜진 연결: 비어 있는 색을 주고 받침대 빛기둥을 솟게 한다
            for (int g = 0; g < 16; g++)
            {
                bool on = run.linkOn[g];
                if (on && !linkShown[g])
                {
                    linkColor[g] = FreeLinkColor();
                    foreach (var s in RokRun.Links[g]) seatLightT[s] = 0f;
                }
                if (!on) linkColor[g] = -1;
                linkShown[g] = on;
            }

            float w = layout.linkLineWidth * pxToWorld, pulse = .85f + .15f * Mathf.Sin(Time.time * 3f);
            for (int g = 0; g < 16; g++)
            {
                var m = RokRun.Links[g];
                int segs = m.Length == 3 ? 3 : 1;
                bool ready = run.LinkReady(g);
                for (int k = 0; k < 3; k++)
                {
                    var r = linkLine[g * 3 + k];
                    if (!run.linkOn[g] || k >= segs) { if (r.enabled) r.enabled = false; continue; }
                    int a = m[k], b = m[(k + 1) % m.Length];
                    // 양 끝 동물이 화면에 나타나기(구슬이 닿아 등장 연출) 전에는 선을 그리지 않는다
                    if (shownStage[a] < 0 || shownStage[b] < 0) { if (r.enabled) r.enabled = false; continue; }
                    Vector2 ca = SeatCenter(a), cb = SeatCenter(b);
                    r.enabled = true;
                    PlaceLine(r.transform, EdgeToward(a, cb), EdgeToward(b, ca), w * (ready ? 1f : .6f));
                    var c = LinkColor(g);
                    c.a = ready ? layout.linkLineAlpha * pulse : layout.linkDimAlpha; // 아직 못 쓰는 연결(동물 없음·단계 부족)은 흐리게
                    r.color = c;
                }
            }

            for (int s = 0; s < 12; s++)
            {
                int g = run.LinkOf(s);
                var halo = seatHalo[s]; var col = seatColumn[s];
                if (g < 0) { halo.enabled = col.enabled = false; seatLightT[s] = -1f; continue; }
                var c = LinkColor(g);
                bool ready = run.LinkReady(g);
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
                // 받침대 둘레 빛: 연결된 동안 계속 (못 쓰는 동안은 흐리게)
                halo.enabled = true;
                halo.transform.position = center + new Vector2(0f, -edge * .1f);
                float hs = edge * (2.9f + 1.2f * burst);
                halo.transform.localScale = new Vector3(hs, hs * .85f, 1f);
                c.a = (ready ? .7f + .2f * Mathf.Sin(Time.time * 3f + s) : .28f) + .3f * burst;
                halo.color = c;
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
                    dragN = 0; dragLink = -1;
                    e.Use();
                    break;
            }
        }

        void TryAddDrag(int t)
        {
            for (int i = 0; i < dragN; i++) if (dragSeats[i] == t) return;
            if (dragN == 1)
            {
                int g = RokRun.PairLink(dragSeats[0], t);
                if (g < 0) return; // 아무 관계 없는 짝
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
                    if (g < 0) continue;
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
                bool all = true;
                for (int g = 0; g < 16; g++) if (RokRun.LinkKind(g) == k && !run.linkOn[g]) all = false;
                var kc = KindColors[k];
                Box(r, Color.Lerp(CardDark, kc, all ? .55f : .25f), all ? Color.white : kc, (all ? 5f : 3f) * s);
                smallStyle.fontSize = Mathf.RoundToInt(Mathf.Min(h * .3f, w * .3f));
                smallStyle.alignment = TextAnchor.MiddleCenter;
                Shadowed(r, Texts.AllLinks[k], smallStyle, Color.white, 2f * s);
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && !run.lost && !run.cleared) run.SetAllLinks(k);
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
