using UnityEngine;

namespace Rok
{
    // 동물 정보창 (2026-12-11 사용자 요청): 동물을 누르면 경험치·능력치·특성 창이 뜨고, 땅(창 밖)을 누르면 닫힌다.
    // 같은 동물을 다시 누르면 닫히고, 다른 동물을 누르면 그 동물로 바뀐다. 끌어 잇기와 겹치지 않게 "누르고 같은 자리에서 뗌"만 연다.
    // 2026-12-12 사용자 요청으로 바꿈: 화면을 가리는 큰 창 대신 누른 곳 바로 옆에 뜨는 작은 창(화면 가운데 쪽으로 펼침),
    // 판타지풍 모양(짙은 테두리 + 금테 + 모서리 보석 + 오행 색 머리 띠 + 금테 한자 메달), 이름 옆에 음양·오행 배지.
    // 규칙 값은 RokRun(Damage·AttackGap·ExpNeed·Stage·LinkOf·CurseCount·BranchYang)에서 읽기만 한다. 문구는 Texts.
    public sealed partial class RokGame
    {
        int infoSeat = -1;
        Rect infoRect;
        Vector2 infoAnchor;                 // 누른 곳 (창을 이 옆에 띄운다)
        SpriteRenderer infoMark;            // 고른 동물 받침대 밑에 은은히 도는 빛
        GUIStyle infoStyle;
        Texture2D infoFadeDown, infoFadeUp; // 위(아래)가 진하고 반대쪽으로 투명해지는 띠: 금테 광택·종이 바램
        int infoSig = int.MinValue;         // 글이 바뀌었는지 (같으면 문자열을 다시 만들지 않는다)
        string infoTitle, infoLevel, infoExp, infoNext, infoHanja, infoYinYang, infoElement;
        bool infoYang;
        readonly string[] infoStats = new string[6];
        readonly string[] infoTraits = new string[6];
        readonly Color[] infoTraitColor = new Color[6];
        int infoTraitN;
        float infoExpFill;

        static readonly Color InfoOutline = new Color(.16f, .08f, .05f);
        static readonly Color InfoPaper = new Color(1f, .95f, .84f);
        static readonly Color InfoInk = new Color(.27f, .16f, .1f);
        static readonly Color InfoSoft = new Color(.55f, .42f, .32f);
        static readonly Color InfoCell = new Color(.97f, .9f, .76f);
        static readonly Color InfoCellLine = new Color(.72f, .55f, .3f);
        static readonly Color InfoExpBack = new Color(.3f, .2f, .16f);
        static readonly Color InfoExpFill = new Color(1f, .8f, .28f);
        static readonly Color InfoGoldDeep = new Color(.78f, .52f, .14f);
        static readonly Color InfoGoldLight = new Color(1f, .9f, .5f);
        static readonly Color InfoYangFill = new Color(1f, .98f, .92f);
        static readonly Color InfoYinFill = new Color(.2f, .16f, .26f);

        void SetupInfo()
        {
            infoMark = MakeFx("InfoMark", softDot, -2936); // 연결 빛 위, 받침대 아래
            infoMark.enabled = false;
        }

        // 동물을 누르고 같은 자리에서 뗐을 때 (at = 뗀 곳 GUI 좌표)
        void TapSeat(int s, Vector2 at)
        {
            if (s < 0 || run.Stage(s) < 0 || shownStage[s] < 0) return;
            infoSeat = infoSeat == s ? -1 : s;
            infoAnchor = at;
            infoSig = int.MinValue;
        }

        // 자리가 아닌 곳을 눌렀을 때: 창 안이면 손가락을 먹고(아래로 안 새게) true, 밖이면 창을 닫는다(버튼은 그대로 눌림)
        bool InfoTapOutside(Vector2 at)
        {
            if (infoSeat < 0) return false;
            if (infoRect.Contains(at)) return true;
            infoSeat = -1;
            return false;
        }

        void UpdateInfoMark()
        {
            if (infoMark == null) return;
            if (infoSeat >= 0 && (run.Stage(infoSeat) < 0 || run.lost || run.cleared)) infoSeat = -1; // 바쳐서 사라지면 닫는다
            if (infoSeat < 0) { infoMark.enabled = false; return; }
            float edge = SeatEdge(infoSeat);
            float pulse = .5f + .5f * Mathf.Sin(Time.time * 4f);
            infoMark.enabled = true;
            infoMark.transform.position = SeatCenter(infoSeat);
            float sz = edge * (2.5f + .25f * pulse);
            infoMark.transform.localScale = new Vector3(sz, sz * .7f, 1f);
            var c = Color.Lerp(elementColor[RokRun.BranchElement(infoSeat)], Color.white, .55f);
            c.a = .55f + .35f * pulse;
            infoMark.color = c;
        }

        void BuildInfoTexts(int s)
        {
            int lv = run.seatLevel[s], st = run.Stage(s), g = run.LinkOf(s), curse = run.CurseCount(s);
            bool wind = run.wards[RokRun.WardWind];
            int sig = ((((s * 31 + lv) * 131 + run.seatExp[s]) * 31 + run.seats[s]) * 31 + g) * 31 + curse * 2 + (wind ? 1 : 0);
            if (sig == infoSig) return;
            infoSig = sig;

            int el = RokRun.BranchElement(s);
            infoHanja = RokRun.BranchName(s);
            infoTitle = string.Format(Texts.InfoTitleFormat, Texts.AnimalNames[s], Texts.StageNames[Mathf.Clamp(st, 0, 3)]);
            infoYang = RokRun.BranchYang(s);
            infoYinYang = string.Format(Texts.InfoYinYangFormat, infoYang ? Texts.YangHanja : Texts.YinHanja, infoYang ? Texts.Yang : Texts.Yin);
            infoElement = string.Format(Texts.InfoElementFormat, Texts.ElementHanja[el], Texts.ElementNames[el]);
            infoLevel = string.Format(Texts.InfoLevelFormat, lv);
            if (lv >= data.maxLevel) { infoExp = Texts.InfoExpMax; infoExpFill = 1f; }
            else
            {
                int need = run.ExpNeed(lv);
                infoExp = string.Format(Texts.InfoExpFormat, run.seatExp[s], need);
                infoExpFill = need > 0 ? Mathf.Clamp01(run.seatExp[s] / (float)need) : 0f;
            }
            infoNext = "";
            for (int i = st + 1; i < data.stageLevels.Length && i < Texts.StageNames.Length; i++)
            {
                infoNext = string.Format(Texts.InfoNextFormat, Texts.StageNames[i], data.stageLevels[i]);
                break;
            }

            // 능력치: 공격력 · 공격 간격 · 초당 피해(치명타 기댓값 포함) · 마릿수 · 치명타 · 사거리
            float dmg = run.Damage(s), gap = run.AttackGap(s);
            float dps = gap > 0f ? dmg * (1f + data.critChance * (data.critMult - 1f)) / gap : 0f;
            infoStats[0] = dmg.ToString("0.#");
            infoStats[1] = string.Format(Texts.InfoGapFormat, gap);
            infoStats[2] = dps.ToString("0.#");
            infoStats[3] = run.seats[s].ToString();
            infoStats[4] = string.Format(Texts.InfoCritFormat, Mathf.RoundToInt(data.critChance * 100f), data.critMult.ToString("0.#"));
            infoStats[5] = st >= data.bossHitStage ? Texts.RangeBoss : Texts.RangeNear;

            // 특성 (오행은 이름 옆 배지로 옮김)
            int n = 0;
            if (g >= 0)
            {
                var sb = new System.Text.StringBuilder();
                foreach (var t in RokRun.Links[g]) sb.Append(RokRun.BranchName(t));
                infoTraits[n] = string.Format(Texts.TraitLinkFormat, Texts.LinkKinds[RokRun.LinkKind(g)], sb);
                infoTraitColor[n++] = LinkColor(g);
            }
            else { infoTraits[n] = Texts.TraitNoLink; infoTraitColor[n++] = InfoSoft; }
            infoTraits[n] = st >= data.bossHitStage ? Texts.TraitBoss : Texts.TraitBossLater;
            infoTraitColor[n++] = st >= data.bossHitStage ? new Color(1f, .45f, .25f) : InfoSoft;
            if (wind)
            {
                infoTraits[n] = string.Format(Texts.TraitHasteFormat, Mathf.RoundToInt(data.wardHaste * 100f));
                infoTraitColor[n++] = new Color(.35f, .8f, .55f);
            }
            if (curse > 0)
            {
                infoTraits[n] = string.Format(Texts.TraitCurseFormat, curse, Mathf.RoundToInt(Mathf.Min(data.eliteCurseMax, data.eliteCurse * curse) * 100f));
                infoTraitColor[n++] = new Color(.6f, .3f, .75f);
            }
            infoTraitN = n;
        }

        // 둥근 사각형 채우기
        static void RoundBox(Rect r, Color c, float radius)
        {
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Max(0f, radius));
        }

        static void TintBox(Rect r, Texture2D t, Color c, float radius)
        {
            GUI.DrawTexture(r, t, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Max(0f, radius));
        }

        static Rect Inset(Rect r, float d) => new Rect(r.x + d, r.y + d, r.width - d * 2f, r.height - d * 2f);

        // 세로 띠: down이면 위가 불투명하고 아래로 투명해진다
        static Texture2D MakeFade(bool down)
        {
            const int n = 32;
            var t = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < n; y++)
            {
                float a = y / (float)(n - 1);           // 텍스처 y=0이 아래
                t.SetPixel(0, y, new Color(1f, 1f, 1f, down ? a : 1f - a));
            }
            t.Apply();
            return t;
        }

        void InfoLabel(Rect r, string t, int size, Color c, TextAnchor a, bool outline = false)
        {
            infoStyle.fontSize = size;
            infoStyle.alignment = a;
            if (outline)
            {
                infoStyle.normal.textColor = InfoOutline;
                float o = Mathf.Max(1f, size * .07f);
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI / 4f;
                    GUI.Label(new Rect(r.x + Mathf.Cos(ang) * o, r.y + Mathf.Sin(ang) * o, r.width, r.height), t, infoStyle);
                }
            }
            infoStyle.normal.textColor = c;
            GUI.Label(r, t, infoStyle);
        }

        float InfoTextW(string t, int size)
        {
            infoStyle.fontSize = size;
            return infoStyle.CalcSize(new GUIContent(t)).x;
        }

        // 동그라미 겹: 짙은 테두리 → 금 → (속 색)
        void GoldDisc(Rect r, Color core, float s)
        {
            GUI.DrawTexture(r, discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
            var g = Inset(r, r.width * .14f);
            GUI.DrawTexture(g, discTex, ScaleMode.StretchToFill, true, 0f, InfoGoldDeep, 0f, 0f);
            GUI.DrawTexture(Inset(g, g.width * .08f), discTex, ScaleMode.StretchToFill, true, 0f, InfoGoldLight, 0f, 0f);
            var c = Inset(r, r.width * .32f);
            GUI.DrawTexture(c, discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
            GUI.DrawTexture(Inset(c, Mathf.Max(1f, c.width * .14f)), discTex, ScaleMode.StretchToFill, true, 0f, core, 0f, 0f);
        }

        // 배지(알약): 짙은 테두리 + 바탕색 + 글자, 오른쪽 끝 x를 돌려준다
        float InfoPill(float x, float y, float h, string t, Color fill, Color ink, bool outlineText, float s)
        {
            int fs = Mathf.RoundToInt(h * .68f);
            float w = InfoTextW(t, fs) + h * .7f;
            var r = new Rect(x, y, w, h);
            RoundBox(r, InfoOutline, h / 2f);
            var f = Inset(r, 2.5f * s);
            RoundBox(f, fill, f.height / 2f);
            TintBox(new Rect(f.x, f.y, f.width, f.height * .55f), infoFadeDown, new Color(1f, 1f, 1f, .35f), f.height / 2f);
            InfoLabel(r, t, fs, ink, TextAnchor.MiddleCenter, outlineText);
            return r.xMax;
        }

        // 금빛 나눔선 + 가운데 보석
        void InfoDivider(float x, float y, float w, float s)
        {
            RoundBox(new Rect(x, y - 2f * s, w, 4f * s), new Color(InfoCellLine.r, InfoCellLine.g, InfoCellLine.b, .7f), 2f * s);
            float d = 16f * s;
            GoldDisc(new Rect(x + w / 2f - d / 2f, y - d / 2f, d, d), InfoGoldLight, s);
        }

        void DrawInfo(float s)
        {
            if (Event.current.type == EventType.Repaint) UpdateInfoMark();
            if (infoSeat < 0) return;
            if (infoStyle == null) infoStyle = new GUIStyle(hudStyle) { clipping = TextClipping.Overflow, wordWrap = false };
            if (infoFadeDown == null) { infoFadeDown = MakeFade(true); infoFadeUp = MakeFade(false); }
            if (discTex == null) discTex = MakeDisc(128);
            int seat = infoSeat;
            BuildInfoTexts(seat);
            var el = elementColor[RokRun.BranchElement(seat)];

            // 크기: 누른 곳 옆에 붙는 작은 창 (기준 1080 폭에서 540)
            float rimW = 12f * s, pad = 16f * s;
            float headH = 124f * s, divH = 24f * s, cellH = 62f * s, cellGap = 6f * s, lineH = 34f * s;
            float w = 540f * s;
            float h = rimW + headH + divH + cellH * 2f + cellGap + divH + lineH * infoTraitN + pad * .5f + rimW;

            // 위치: 누른 곳에서 화면 가운데 쪽으로 펼치고, 세로는 누른 곳 높이에 맞춘다 (화면 밖으로 안 나가게)
            float off = 34f * s;
            float x = infoAnchor.x > colX + colW / 2f ? infoAnchor.x - off - w : infoAnchor.x + off;
            x = Mathf.Clamp(x, colX + 6f * s, colX + colW - w - 6f * s);
            float y = Mathf.Clamp(infoAnchor.y - h * .45f, hudRect.yMax + 6f * s, Screen.height - h - 6f * s);
            var r = new Rect(x, y, w, h);
            infoRect = r;

            // 틀: 그림자 · 짙은 테두리 · 금테(위가 밝음) · 가는 안쪽 선 · 종이(아래로 바램)
            float rad = 24f * s;
            RoundBox(new Rect(r.x + 6f * s, r.y + 9f * s, r.width, r.height), new Color(0f, 0f, 0f, .4f), rad);
            RoundBox(r, InfoOutline, rad);
            var gold = Inset(r, 3.5f * s);
            RoundBox(gold, InfoGoldDeep, rad - 3.5f * s);
            TintBox(gold, infoFadeDown, InfoGoldLight, rad - 3.5f * s);
            var line = Inset(gold, 5f * s);
            RoundBox(line, InfoOutline, rad - 8.5f * s);
            var paper = Inset(line, 2.5f * s);
            float pr = Mathf.Max(3f * s, rad - 11f * s);
            RoundBox(paper, InfoPaper, pr);
            TintBox(paper, infoFadeUp, new Color(.78f, .58f, .3f, .25f), pr);

            // 머리 띠: 오행 색 + 위쪽 광택 + 아래 금줄
            var head = new Rect(paper.x, paper.y, paper.width, headH);
            var corner = new Vector4(pr, pr, 0f, 0f);
            GUI.DrawTexture(head, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, el, Vector4.zero, corner);
            GUI.DrawTexture(head, infoFadeDown, ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, .3f), Vector4.zero, corner);
            RoundBox(new Rect(head.x, head.yMax - 1f * s, head.width, 8f * s), InfoOutline, 0f);
            RoundBox(new Rect(head.x, head.yMax + 1.5f * s, head.width, 3f * s), InfoGoldLight, 0f);

            // 한자 메달: 짙은 테두리 · 금 고리 · 종이 속 · 한자
            float dsz = 96f * s;
            var disc = new Rect(head.x + 12f * s, head.y + (headH - dsz) / 2f, dsz, dsz);
            GUI.DrawTexture(disc, discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
            var ring = Inset(disc, 3.5f * s);
            GUI.DrawTexture(ring, discTex, ScaleMode.StretchToFill, true, 0f, InfoGoldDeep, 0f, 0f);
            GUI.DrawTexture(Inset(ring, 2f * s), discTex, ScaleMode.StretchToFill, true, 0f, InfoGoldLight, 0f, 0f);
            var ringIn = Inset(ring, 7f * s);
            GUI.DrawTexture(ringIn, discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
            var face = Inset(ringIn, 2.5f * s);
            GUI.DrawTexture(face, discTex, ScaleMode.StretchToFill, true, 0f, InfoPaper, 0f, 0f);
            InfoLabel(face, infoHanja, Mathf.RoundToInt(face.height * .62f), Color.Lerp(el, InfoInk, .4f), TextAnchor.MiddleCenter);

            // 1줄: 이름 + 음양 배지 + 오행 배지
            float tx = disc.xMax + 12f * s, right = head.xMax - 14f * s;
            float rowY = head.y + 10f * s, rowH = 44f * s;
            int titleSize = Mathf.RoundToInt(34f * s);
            float tw = InfoTextW(infoTitle, titleSize);
            InfoLabel(new Rect(tx, rowY, tw + 4f * s, rowH), infoTitle, titleSize, Color.white, TextAnchor.MiddleLeft, true);
            float pillH = 32f * s, py = rowY + (rowH - pillH) / 2f;
            float px = InfoPill(tx + tw + 10f * s, py, pillH, infoYinYang, infoYang ? InfoYangFill : InfoYinFill, infoYang ? InfoInk : Color.white, false, s);
            InfoPill(px + 6f * s, py, pillH, infoElement, el, Color.white, true, s);

            // 2줄: 레벨 + 경험치 막대
            rowY += rowH + 4f * s;
            float barRowH = 32f * s;
            int lvSize = Mathf.RoundToInt(28f * s);
            float lw = InfoTextW(infoLevel, lvSize);
            InfoLabel(new Rect(tx, rowY, lw + 4f * s, barRowH), infoLevel, lvSize, InfoGoldLight, TextAnchor.MiddleLeft, true);
            float bx0 = tx + lw + 12f * s, bh = 24f * s, by = rowY + (barRowH - bh) / 2f;
            var bar = new Rect(bx0, by, Mathf.Max(bh, right - bx0), bh);
            RoundBox(bar, InfoOutline, bh / 2f);
            var bin = Inset(bar, 3f * s);
            RoundBox(bin, InfoExpBack, bin.height / 2f);
            if (infoExpFill > 0f)
            {
                var fill = new Rect(bin.x, bin.y, Mathf.Max(bin.height, bin.width * infoExpFill), bin.height);
                RoundBox(fill, InfoExpFill, bin.height / 2f);
                TintBox(new Rect(fill.x, fill.y, fill.width, fill.height * .5f), infoFadeDown, new Color(1f, 1f, 1f, .45f), bin.height / 2f);
            }
            InfoLabel(bar, infoExp, Mathf.RoundToInt(18f * s), Color.white, TextAnchor.MiddleCenter, true);

            // 3줄: 다음 단계
            rowY += barRowH + 2f * s;
            if (infoNext.Length > 0) InfoLabel(new Rect(tx, rowY, right - tx, 24f * s), infoNext, Mathf.RoundToInt(20f * s), Color.white, TextAnchor.MiddleRight, true);

            // 능력치 3×2 칸
            float bx = paper.x + pad, bw = paper.width - pad * 2f;
            float cy = head.yMax + 6f * s;
            InfoDivider(bx, cy + divH / 2f, bw, s);
            cy += divH;
            float cw = (bw - cellGap * 2f) / 3f;
            for (int i = 0; i < 6; i++)
            {
                var cell = new Rect(bx + (i % 3) * (cw + cellGap), cy + (i / 3) * (cellH + cellGap), cw, cellH);
                RoundBox(cell, InfoCellLine, 12f * s);
                RoundBox(Inset(cell, 2f * s), InfoCell, 10f * s);
                InfoLabel(new Rect(cell.x, cell.y + 4f * s, cell.width, cell.height * .4f), Texts.InfoStatNames[i], Mathf.RoundToInt(20f * s), InfoSoft, TextAnchor.MiddleCenter);
                InfoLabel(new Rect(cell.x, cell.y + cell.height * .4f, cell.width, cell.height * .56f), infoStats[i], Mathf.RoundToInt(27f * s), InfoInk, TextAnchor.MiddleCenter);
            }
            cy += cellH * 2f + cellGap;

            // 특성: 금테 보석 점 + 짧은 글
            InfoDivider(bx, cy + divH / 2f, bw, s);
            cy += divH;
            float dot = 22f * s;
            for (int i = 0; i < infoTraitN; i++)
            {
                var row = new Rect(bx, cy + i * lineH, bw, lineH);
                GoldDisc(new Rect(row.x + 2f * s, row.y + (lineH - dot) / 2f, dot, dot), infoTraitColor[i], s);
                InfoLabel(new Rect(row.x + dot + 12f * s, row.y, row.width - dot - 12f * s, lineH), infoTraits[i], Mathf.RoundToInt(24f * s), InfoInk, TextAnchor.MiddleLeft);
            }

            // 네 모서리 보석 (오행 색)
            float gem = 22f * s, gi = 1f * s;
            GoldDisc(new Rect(r.x + gi, r.y + gi, gem, gem), el, s);
            GoldDisc(new Rect(r.xMax - gem - gi, r.y + gi, gem, gem), el, s);
            GoldDisc(new Rect(r.x + gi, r.yMax - gem - gi, gem, gem), el, s);
            GoldDisc(new Rect(r.xMax - gem - gi, r.yMax - gem - gi, gem, gem), el, s);
        }
    }
}
