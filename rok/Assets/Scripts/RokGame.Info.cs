using UnityEngine;

namespace Rok
{
    // 동물 정보창 (2026-12-11 사용자 요청): 동물을 누르면 경험치·능력치·특성 창이 뜨고, 땅(창 밖)을 누르면 닫힌다.
    // 같은 동물을 다시 누르면 닫히고, 다른 동물을 누르면 그 동물로 바뀐다. 끌어 잇기와 겹치지 않게 "누르고 같은 자리에서 뗌"만 연다.
    // 모양: 그림체에 맞춰 짙은 굵은 테두리 + 크림색 종이 + 머리 띠는 그 동물 오행 색. 창은 고른 동물 반대쪽 전장 절반에 뜬다.
    // 규칙 값은 RokRun(Damage·AttackGap·ExpNeed·Stage·LinkOf·CurseCount)에서 읽기만 한다. 문구는 Texts.
    public sealed partial class RokGame
    {
        int infoSeat = -1;
        Rect infoRect;
        SpriteRenderer infoMark;            // 고른 동물 받침대 밑에 은은히 도는 빛
        GUIStyle infoStyle;
        int infoSig = int.MinValue;         // 글이 바뀌었는지 (같으면 문자열을 다시 만들지 않는다)
        string infoTitle, infoLevel, infoExp, infoNext, infoHanja;
        readonly string[] infoStats = new string[6];
        readonly string[] infoTraits = new string[6];
        readonly Color[] infoTraitColor = new Color[6];
        int infoTraitN;
        float infoExpFill;

        static readonly Color InfoOutline = new Color(.16f, .08f, .05f);
        static readonly Color InfoPaper = new Color(1f, .95f, .84f);
        static readonly Color InfoInk = new Color(.27f, .16f, .1f);
        static readonly Color InfoSoft = new Color(.55f, .42f, .32f);
        static readonly Color InfoCell = new Color(.95f, .87f, .72f);
        static readonly Color InfoExpBack = new Color(.42f, .3f, .22f);
        static readonly Color InfoExpFill = new Color(1f, .78f, .25f);

        void SetupInfo()
        {
            infoMark = MakeFx("InfoMark", softDot, -2936); // 연결 빛 위, 받침대 아래
            infoMark.enabled = false;
        }

        // 동물을 누르고 같은 자리에서 뗐을 때
        void TapSeat(int s)
        {
            if (s < 0 || run.Stage(s) < 0 || shownStage[s] < 0) return;
            infoSeat = infoSeat == s ? -1 : s;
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

            // 특성
            int n = 0;
            infoTraits[n] = string.Format(Texts.TraitElementFormat, Texts.ElementHanja[el], Texts.ElementNames[el]);
            infoTraitColor[n++] = elementColor[el];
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
            GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, radius);
        }

        void InfoLabel(Rect r, string t, int size, Color c, TextAnchor a, bool outline = false)
        {
            infoStyle.fontSize = size;
            infoStyle.alignment = a;
            if (outline)
            {
                infoStyle.normal.textColor = InfoOutline;
                float o = Mathf.Max(1f, size * .06f);
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI / 4f;
                    GUI.Label(new Rect(r.x + Mathf.Cos(ang) * o, r.y + Mathf.Sin(ang) * o, r.width, r.height), t, infoStyle);
                }
            }
            infoStyle.normal.textColor = c;
            GUI.Label(r, t, infoStyle);
        }

        void DrawInfo(float s)
        {
            if (Event.current.type == EventType.Repaint) UpdateInfoMark();
            if (infoSeat < 0) return;
            if (infoStyle == null) infoStyle = new GUIStyle(hudStyle) { clipping = TextClipping.Overflow, wordWrap = false };
            int seat = infoSeat;
            BuildInfoTexts(seat);

            float pad = 26 * s, headH = 120 * s, expH = 84 * s, secH = 46 * s, cellH = 92 * s, lineH = 50 * s;
            float w = colW * .7f;
            float h = headH + pad + expH + secH + cellH * 2 + 10 * s + pad * .6f + secH + lineH * infoTraitN + pad;
            // 고른 동물 반대쪽 전장 절반에 띄운다
            Vector2 mid = GuiPos(FieldToWorld(layout.pathCx, layout.pathCy));
            bool above = GuiPos(SeatCenter(seat)).y < mid.y;
            float y = above ? mid.y + 20 * s : mid.y - 20 * s - h;
            y = Mathf.Clamp(y, hudRect.yMax + 8 * s, Screen.height - h - 8 * s);
            var r = new Rect(colX + (colW - w) / 2f, y, w, h);
            infoRect = r;

            float rad = 28 * s, line = 6 * s;
            var el = elementColor[RokRun.BranchElement(seat)];
            // 그림자 · 짙은 테두리 · 종이
            RoundBox(new Rect(r.x + 8 * s, r.y + 10 * s, r.width, r.height), new Color(0f, 0f, 0f, .35f), rad);
            RoundBox(r, InfoOutline, rad);
            var paper = new Rect(r.x + line, r.y + line, r.width - line * 2, r.height - line * 2);
            RoundBox(paper, InfoPaper, rad - line);
            // 머리 띠: 오행 색
            var head = new Rect(paper.x, paper.y, paper.width, headH);
            GUI.DrawTexture(head, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, el, Vector4.zero, new Vector4(rad - line, rad - line, 0f, 0f));
            GUI.DrawTexture(new Rect(head.x, head.yMax - line * .5f, head.width, line), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);

            // 한자 원판 + 이름 + 레벨
            if (discTex == null) discTex = MakeDisc(128);
            float dsz = headH * .86f;
            var disc = new Rect(head.x + pad * .6f, head.y + (headH - dsz) / 2f, dsz, dsz);
            GUI.DrawTexture(disc, discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
            var inner = new Rect(disc.x + line, disc.y + line, disc.width - line * 2, disc.height - line * 2);
            GUI.DrawTexture(inner, discTex, ScaleMode.StretchToFill, true, 0f, InfoPaper, 0f, 0f);
            InfoLabel(inner, infoHanja, Mathf.RoundToInt(dsz * .55f), Color.Lerp(el, InfoInk, .35f), TextAnchor.MiddleCenter);
            float tx = disc.xMax + pad * .6f;
            InfoLabel(new Rect(tx, head.y, head.xMax - tx - pad, headH), infoTitle, Mathf.RoundToInt(50 * s), Color.white, TextAnchor.MiddleLeft, true);
            InfoLabel(new Rect(tx, head.y, head.xMax - tx - pad, headH), infoLevel, Mathf.RoundToInt(58 * s), new Color(1f, .9f, .45f), TextAnchor.MiddleRight, true);

            // 경험치 막대
            float cy = head.yMax + pad;
            float bx = paper.x + pad, bw = paper.width - pad * 2, bh = 40 * s;
            RoundBox(new Rect(bx, cy, bw, bh), InfoOutline, bh / 2f);
            var bin = new Rect(bx + 4 * s, cy + 4 * s, bw - 8 * s, bh - 8 * s);
            RoundBox(bin, InfoExpBack, bin.height / 2f);
            if (infoExpFill > 0f) RoundBox(new Rect(bin.x, bin.y, Mathf.Max(bin.height, bin.width * infoExpFill), bin.height), InfoExpFill, bin.height / 2f);
            InfoLabel(new Rect(bx, cy, bw, bh), infoExp, Mathf.RoundToInt(30 * s), Color.white, TextAnchor.MiddleCenter, true);
            if (infoNext.Length > 0) InfoLabel(new Rect(bx, cy + bh, bw, expH - bh), infoNext, Mathf.RoundToInt(30 * s), InfoSoft, TextAnchor.MiddleRight);
            cy += expH;

            // 능력치 3×2 칸
            InfoLabel(new Rect(bx, cy, bw, secH), Texts.InfoStats, Mathf.RoundToInt(36 * s), InfoInk, TextAnchor.MiddleLeft);
            cy += secH;
            float gapX = 10 * s, cw = (bw - gapX * 2) / 3f;
            for (int i = 0; i < 6; i++)
            {
                var cell = new Rect(bx + (i % 3) * (cw + gapX), cy + (i / 3) * (cellH + 10 * s), cw, cellH);
                RoundBox(cell, InfoCell, 14 * s);
                InfoLabel(new Rect(cell.x, cell.y + 6 * s, cell.width, cell.height * .42f), Texts.InfoStatNames[i], Mathf.RoundToInt(26 * s), InfoSoft, TextAnchor.MiddleCenter);
                InfoLabel(new Rect(cell.x, cell.y + cell.height * .42f, cell.width, cell.height * .52f), infoStats[i], Mathf.RoundToInt(38 * s), InfoInk, TextAnchor.MiddleCenter);
            }
            cy += cellH * 2 + 10 * s + pad * .6f;

            // 특성: 색 점 + 짧은 글
            InfoLabel(new Rect(bx, cy, bw, secH), Texts.InfoTraits, Mathf.RoundToInt(36 * s), InfoInk, TextAnchor.MiddleLeft);
            cy += secH;
            float dot = 22 * s;
            for (int i = 0; i < infoTraitN; i++)
            {
                var row = new Rect(bx, cy + i * lineH, bw, lineH);
                GUI.DrawTexture(new Rect(row.x + 4 * s, row.y + (lineH - dot) / 2f, dot, dot), discTex, ScaleMode.StretchToFill, true, 0f, InfoOutline, 0f, 0f);
                GUI.DrawTexture(new Rect(row.x + 4 * s + 3 * s, row.y + (lineH - dot) / 2f + 3 * s, dot - 6 * s, dot - 6 * s), discTex, ScaleMode.StretchToFill, true, 0f, infoTraitColor[i], 0f, 0f);
                InfoLabel(new Rect(row.x + dot + 18 * s, row.y, row.width - dot - 18 * s, lineH), infoTraits[i], Mathf.RoundToInt(32 * s), InfoInk, TextAnchor.MiddleLeft);
            }
        }
    }
}
