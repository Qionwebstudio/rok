using UnityEngine;

namespace Rok
{
    // 신수·결계 소환 화면: 조합식이 맞으면 회색 칸이 빛나고 바칠 동물 자리에 금빛 테두리가 깜빡인다.
    // 칸을 누르면 동물을 바치고 신수(동서남북)·결계(대각선)가 내려앉는다. 규칙은 RokRun.SummonGuardian·SummonWard.
    // 결계 그림은 아직 없어서 괘 이름 한자(艮·巽·坤·乾)와 오행 색 고리로 그린다.
    public sealed partial class RokGame
    {
        static readonly int[] WardElement = { 2, 0, 2, 3 }; // 간 산 = 토, 손 바람 = 목, 곤 땅 = 토, 건 하늘 = 금

        float CellRadiusGui => layout.eliteHeight * pxToWorld * WorldToGui * .75f;

        // 조합식이 맞는 칸을 누르면 소환 (동물 끌기보다 먼저 받는다)
        void HandleSacredTap()
        {
            var e = Event.current;
            if (e.type != EventType.MouseDown || run.lost || run.cleared) return;
            for (int k = 0; k < 8; k++)
            {
                bool ready = k % 2 == 0 ? run.CanSummonGuardian(k / 2) : run.CanSummonWard(k / 2);
                if (!ready) continue;
                if ((GuiPos(EliteCenter(k)) - e.mousePosition).magnitude > CellRadiusGui * 1.3f) continue;
                if (k % 2 == 0)
                {
                    run.SummonGuardian(k / 2);
                    ShowCenterText(string.Format(Texts.GuardianSummonFormat, Texts.GuardianNames[k / 2]), Gold);
                }
                else
                {
                    run.SummonWard(k / 2);
                    ShowCenterText(string.Format(Texts.WardSummonFormat, Texts.WardNames[k / 2]), Gold);
                    Burst(EliteCenter(k), layout.eliteHeight * pxToWorld * 2.2f, elementColor[WardElement[k / 2]]);
                }
                shakeT = 0f;
                e.Use();
                return;
            }
        }

        // 신수·결계가 내려앉으며 고급 몬스터를 처치한 칸
        void QueueSacred()
        {
            var list = run.cellCleared;
            for (int i = 0; i < list.Count; i++) Burst(EliteCenter(list[i]), layout.eliteHeight * pxToWorld * 2f, Gold);
        }

        // OnGUI: 서 있는 결계, 소환할 수 있는 칸(빛나는 고리 + 이름 + 바칠 자리 테두리)
        void DrawSacred(float s)
        {
            float pulse = .5f + .5f * Mathf.Sin(Time.unscaledTime * 5f);
            float r = CellRadiusGui;
            smallStyle.alignment = TextAnchor.MiddleCenter;
            for (int c = 0; c < 4; c++)
            {
                if (!run.wards[c]) continue;
                var p = GuiPos(EliteCenter(RokRun.WardCell(c)));
                var ec = elementColor[WardElement[c]];
                GuiRing(p, r * (1f + .05f * pulse), new Color(ec.r, ec.g, ec.b, .8f), 9f * s);
                smallStyle.fontSize = Mathf.RoundToInt(56 * s);
                Shadowed(new Rect(p.x - r, p.y - r, r * 2f, r * 2f), Texts.WardHanja[c], smallStyle, Color.Lerp(ec, Color.white, .4f), 3f * s);
            }
            for (int k = 0; k < 8; k++)
            {
                int i = k / 2;
                bool ready = k % 2 == 0 ? run.CanSummonGuardian(i) : run.CanSummonWard(i);
                if (!ready) continue;
                var p = GuiPos(EliteCenter(k));
                GuiRing(p, r * (1.1f + .15f * pulse), new Color(Gold.r, Gold.g, Gold.b, .5f + .4f * pulse), 8f * s);
                smallStyle.fontSize = Mathf.RoundToInt(28 * s);
                string label = k % 2 == 0 ? Texts.GuardianNames[i] : Texts.WardNames[i];
                Shadowed(new Rect(p.x - 100f * s, p.y - 18f * s, 200f * s, 36f * s), label, smallStyle, Gold, 2f * s);
                var seats = k % 2 == 0 ? RokRun.Directions[i] : RokRun.Corners[i];
                foreach (var seat in seats) SeatRing(seat, new Color(Gold.r, Gold.g, Gold.b, .35f + .45f * pulse), 6f * s);
            }
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
        }

        void GuiRing(Vector2 p, float rad, Color c, float width)
        {
            GUI.color = c;
            for (float k = 0f; k < width; k += 3f)
                GUI.DrawTexture(new Rect(p.x - rad - k * .5f, p.y - rad - k * .5f, (rad + k * .5f) * 2f, (rad + k * .5f) * 2f), ringTex);
            GUI.color = Color.white;
        }
    }
}
