using UnityEngine;

namespace Rok
{
    // 다음 해 카운트다운 (2026-12-09 사용자 요청): 몬스터가 나오기 countdownSeconds초 전부터 나올 자리(소환문) 위에 숫자 메달을 띄운다.
    // 그림체에 맞춰 굵고 짙은 외곽선 + 단순한 색면: 짙은 테두리 → 보라 원판(소환문 색) → 금테 고리 → 크림색 큰 숫자(짙은 테두리).
    // 초가 바뀔 때마다 숫자가 크게 튀어나왔다 돌아오고, 마지막 1초는 원판이 붉게 바뀐다.
    // 크기·위치는 Layout.json countdown*. 규칙은 RokRun.NextWaveIn·NextWaveYear.
    public sealed partial class RokGame
    {
        Texture2D discTex;
        static readonly Color CdOutline = new Color(.16f, .08f, .05f);
        static readonly Color CdFill = new Color(.42f, .2f, .62f), CdFillLast = new Color(.78f, .2f, .16f);
        static readonly Color CdShine = new Color(1f, 1f, 1f, .22f);
        static readonly Color CdRing = new Color(1f, .8f, .3f), CdText = new Color(1f, .96f, .82f);
        static readonly string[] CdDigits = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

        // 가장자리가 매끈한 꽉 찬 원 (흰색, 색은 GUI.color로)
        static Texture2D MakeDisc(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(c - d + .5f) * 255f));
                }
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        void DrawCountdown(float s)
        {
            if (Event.current.type != EventType.Repaint) return;
            float left = run.NextWaveIn;
            if (left <= 0f || left > layout.countdownSeconds) return;
            if (discTex == null) discTex = MakeDisc(128);

            int sec = Mathf.Clamp(Mathf.CeilToInt(left), 1, 9);
            float inSec = sec - left;                       // 이 숫자가 뜬 뒤 지난 시간(0~1)
            float pop = inSec < .18f ? Mathf.Lerp(1.45f, 1f, inSec / .18f) : 1f;
            float appear = Mathf.Clamp01((layout.countdownSeconds - left) / .25f); // 처음 뜰 때 살짝 커지며 나타남

            var p = GuiPos(PathPoint(RokRun.GateLap(run.NextWaveYear)));
            float d = layout.countdownSize * s * (.6f + .4f * appear) * (sec == 1 ? 1f + .06f * Mathf.Sin(Time.time * 18f) : 1f);
            var c = new Vector2(p.x, p.y - layout.countdownOffsetY * s);
            float o = Mathf.Max(2f, d * .07f);              // 굵은 외곽선
            float a = appear;

            Disc(c, d + o * 2f, new Color(CdOutline.r, CdOutline.g, CdOutline.b, a));
            var fill = sec == 1 ? CdFillLast : CdFill;
            Disc(c, d, new Color(fill.r, fill.g, fill.b, a));
            // 위쪽 작은 하이라이트(그림체의 부드러운 명암)
            Disc(c + new Vector2(-d * .14f, -d * .18f), d * .52f, new Color(CdShine.r, CdShine.g, CdShine.b, CdShine.a * a));
            // 금테 고리 (ringTex: 지름의 82% 자리에 선)
            GUI.color = new Color(CdRing.r, CdRing.g, CdRing.b, a);
            float rd = d * .98f;
            GUI.DrawTexture(new Rect(c.x - rd / 2f, c.y - rd / 2f, rd, rd), ringTex);
            GUI.color = Color.white;

            // 숫자: 8방향 짙은 테두리 + 크림색
            var st = popupStyle;
            var oldC = st.normal.textColor; var oldA = st.alignment; int oldF = st.fontSize;
            st.alignment = TextAnchor.MiddleCenter;
            st.fontSize = Mathf.Max(1, Mathf.RoundToInt(d * .62f * pop));
            float box = d * 1.6f;
            var r = new Rect(c.x - box / 2f, c.y - box / 2f + d * .02f, box, box);
            string txt = CdDigits[sec];
            float to = Mathf.Max(2f, d * .05f);
            st.normal.textColor = new Color(CdOutline.r, CdOutline.g, CdOutline.b, a);
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI / 4f;
                GUI.Label(new Rect(r.x + Mathf.Cos(ang) * to, r.y + Mathf.Sin(ang) * to, r.width, r.height), txt, st);
            }
            st.normal.textColor = new Color(CdText.r, CdText.g, CdText.b, a);
            GUI.Label(r, txt, st);
            st.normal.textColor = oldC; st.alignment = oldA; st.fontSize = oldF;
        }

        void Disc(Vector2 c, float size, Color col)
        {
            GUI.color = col;
            GUI.DrawTexture(new Rect(c.x - size / 2f, c.y - size / 2f, size, size), discTex);
            GUI.color = Color.white;
        }
    }
}
