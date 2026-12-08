using System.Text.RegularExpressions;
using UnityEngine;

namespace Rok
{
    // 원형 전장 조각: 원판(가운데 비움) + 가운데 고리(원판 그림을 줄여 그림) + 받침대 12개.
    // Unity Play 중 Hierarchy의 "전장" 아래 물체를 Scene 창에서 옮기거나 크기를 바꾸면 길·자리·동물·레벨이 바로 따라오고,
    // 메뉴 rok > 전장 배치 저장 으로 Layout.json에 남긴다(Assets/Editor/ArenaSave.cs).
    public sealed partial class RokGame
    {
        Transform arenaRoot, arenaOuterT, arenaInnerT;
        readonly Transform[] pedestalT = new Transform[12];
        readonly float[] pedestalD = new float[12];      // 받침대 그림의 크기 기준(px): 금테 꼭대기 ~ 작은 원 가운데
        // 마지막으로 놓은 자리(바뀌었는지 보려고)
        readonly Vector3[] arenaShownPos = new Vector3[15], arenaShownScale = new Vector3[15];

        // 원판 값에서 길·전장 아래끝을 낸다
        void ArenaDerive()
        {
            float s = layout.arenaRadius / layout.arenaRimPx;
            // 길 고리 가운데가 그림 기준점(바깥 테두리 가운데)과 어긋난 그림이면 그만큼 옮긴다 (가운데 고리 배율을 따라감)
            var pc = layout.arenaPathCenter != null && layout.arenaPathCenter.Length == 2 ? layout.arenaPathCenter : layout.arenaPivot;
            float k = s * layout.innerScale;
            layout.pathCx = layout.arenaCenter[0] + (pc[0] - layout.arenaPivot[0]) * k;
            layout.pathCy = layout.arenaCenter[1] + (pc[1] - layout.arenaPivot[1]) * k;
            layout.pathRx = layout.pathRy = layout.arenaPathPx * s * layout.innerScale;
            layout.arenaBottom = layout.arenaCenter[1] + layout.arenaBottomPx * s;
        }

        float LevelOffset(int seat) => layout.levelRatio * layout.pedestalSize * layout.seatSize[seat];

        void SetupArena()
        {
            arenaRoot = new GameObject("전장").transform;
            var tex = Resources.Load<Texture2D>(layout.arenaInner);
            var pivot = new Vector2(layout.arenaPivot[0] / tex.width, 1f - layout.arenaPivot[1] / tex.height);
            arenaInnerT = MakeArenaPiece("가운데 고리", tex, pivot, -2950);
            var outer = Resources.Load<Texture2D>(layout.arenaOuter);
            arenaOuterT = MakeArenaPiece("원판", outer, pivot, -2940);
            for (int i = 0; i < 12; i++)
            {
                int e = layout.seatElement[i];
                var t = Resources.Load<Texture2D>(layout.pedestals[e]);
                var pv = new Vector2(layout.pedestalPivot[e * 2] / t.width, 1f - layout.pedestalPivot[e * 2 + 1] / t.height);
                pedestalD[i] = layout.pedestalD[e];
                // 위쪽 자리부터 그려 아래 자리가 앞에 오게
                float y = -Mathf.Cos(i * Mathf.PI / 6f);
                pedestalT[i] = MakeArenaPiece("받침대 " + Texts.BranchReadings[i] + "(" + Texts.AnimalNames[i] + ")", t, pv, -2930 + Mathf.RoundToInt((y + 1f) * 5f));
            }
            if (layout.antennaShow)
            {
                // 안테나 그림: 똑바로 선 모양. 기준점 = 보석 가운데(번개가 이어지는 곳)
                var at = Resources.Load<Texture2D>(layout.antennaImage);
                var sp = Sprite.Create(at, new Rect(0, 0, at.width, at.height),
                                       new Vector2(layout.antennaPivot[0] / at.width, 1f - layout.antennaPivot[1] / at.height), at.height); // 키 = 월드 1
                var antRoot = new GameObject("안테나").transform;
                antRoot.SetParent(arenaRoot, false);
                for (int i = 0; i < 12; i++)
                {
                    var r = new GameObject("안테나 " + Texts.BranchReadings[i]).AddComponent<SpriteRenderer>();
                    r.sprite = sp; r.sortingOrder = -2915; // 받침대 위, 동물·몬스터 아래
                    r.transform.SetParent(antRoot, false);
                    antennaT[i] = r.transform;
                }
            }
        }

        readonly Transform[] antennaT = new Transform[12];
        readonly Vector2[] antennaPos = new Vector2[12]; // 보석 가운데(월드), 번개가 이어지는 곳

        // 안테나: 자리 방향, 몬스터 길 바깥 테두리. 원판 가운데·크기·가운데 고리 배율을 따라간다.
        // 규칙의 번개 판정(trineReach = 안테나 거리 ÷ 길 반지름)도 실제 배치로 맞춘다.
        void PlaceAntennas(float s)
        {
            float ringPx = layout.antennaRingPx * s / pxToWorld * layout.innerScale + layout.antennaOut; // 전장 px
            float pathPx = layout.arenaPathPx * s / pxToWorld * layout.innerScale;
            data.trineReach = ringPx / pathPx;
            Vector2 c = FieldToWorld(layout.pathCx, layout.pathCy); // 길 고리 가운데
            for (int i = 0; i < 12; i++)
            {
                float a = (i * 30f + layout.antennaAngle) * Mathf.Deg2Rad;
                antennaPos[i] = c + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * ringPx * pxToWorld; // 子(위)부터 시계 방향
                if (antennaT[i] == null) continue;
                antennaT[i].SetPositionAndRotation(antennaPos[i], Quaternion.identity); // 돌리지 않고 똑바로
                float h = layout.antennaHeight * pxToWorld;
                antennaT[i].localScale = new Vector3(h, h, 1f);
            }
        }

        Transform MakeArenaPiece(string name, Texture2D tex, Vector2 pivot, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, 1f); // 그림 1px = 월드 1
            r.sortingOrder = order;
            r.transform.SetParent(arenaRoot, false);
            return r.transform;
        }

        // Layout 값 → 물체 자리·크기 (Place에서, 그리고 손으로 옮긴 뒤 정리할 때)
        void PlaceArena()
        {
            if (arenaRoot == null) return;
            float s = layout.arenaRadius / layout.arenaRimPx * pxToWorld;
            var c = FieldToWorld(layout.arenaCenter[0], layout.arenaCenter[1]);
            arenaRoot.SetPositionAndRotation(c, Quaternion.identity);
            arenaRoot.localScale = Vector3.one;
            SetPiece(arenaOuterT, c, s);
            SetPiece(arenaInnerT, c, s * layout.innerScale);
            for (int i = 0; i < 12; i++)
                SetPiece(pedestalT[i], FieldToWorld(layout.seats[i * 2], layout.seats[i * 2 + 1]),
                         layout.pedestalSize * layout.seatSize[i] / pedestalD[i] * pxToWorld);
            PlaceAntennas(s);
            RememberArena();
        }

        static void SetPiece(Transform t, Vector2 pos, float scale)
        {
            t.SetPositionAndRotation(pos, Quaternion.identity); // 돌리지 않는다
            t.localScale = new Vector3(scale, scale, 1f);
        }

        void RememberArena()
        {
            for (int i = 0; i < 15; i++) { var t = ArenaPiece(i); arenaShownPos[i] = t.position; arenaShownScale[i] = t.lossyScale; }
        }

        Transform ArenaPiece(int i) => i == 12 ? arenaRoot : i == 13 ? arenaOuterT : i == 14 ? arenaInnerT : pedestalT[i];

        Vector2 WorldToField(Vector3 w) => new Vector2((w.x - fieldTopLeft.x) / pxToWorld, (fieldTopLeft.y - w.y) / pxToWorld);

        // 에디터에서 손으로 옮기거나 키운 것을 Layout 값으로 읽어 온다.
        // "전장"을 옮기거나 키우면 전부 같이, "원판"만 옮기면 원판·가운데 고리·길만, 받침대는 하나씩.
        // 저장하지 않은 손 조절이 있는지 (Play를 끌 때 자동 저장용)
        [System.NonSerialized] public bool arenaDirty;

        // 일시정지 중이라 Update가 안 돌아도 저장 직전에 부른다
        public void ArenaSyncNow() => SyncArena(true);

        void SyncArena(bool force = false)
        {
            if (arenaRoot == null) return;
            bool changed = force;
            for (int i = 0; i < 15 && !changed; i++)
            {
                var t = ArenaPiece(i);
                if ((t.position - arenaShownPos[i]).sqrMagnitude > 1e-8f || (t.lossyScale - arenaShownScale[i]).sqrMagnitude > 1e-8f) changed = true;
            }
            if (!changed) return;
            if (!force) arenaDirty = true;
            var c =WorldToField(arenaOuterT.position);
            layout.arenaCenter[0] = c.x; layout.arenaCenter[1] = c.y;
            float outerS = Mathf.Abs(arenaOuterT.lossyScale.x);
            layout.arenaRadius = outerS / pxToWorld * layout.arenaRimPx;
            layout.innerScale = Mathf.Abs(arenaInnerT.lossyScale.x) / outerS;
            for (int i = 0; i < 12; i++)
            {
                var p = WorldToField(pedestalT[i].position);
                layout.seats[i * 2] = p.x; layout.seats[i * 2 + 1] = p.y;
                layout.seatSize[i] = Mathf.Abs(pedestalT[i].lossyScale.x) / pxToWorld * pedestalD[i] / layout.pedestalSize;
            }
            float oldBottom = layout.arenaBottom;
            ArenaDerive();
            for (int i = 0; i < 12; i++) animals[i].flipX = layout.seats[i * 2] < layout.pathCx - 20f;
            if (Mathf.Abs(oldBottom - layout.arenaBottom) > .5f) Place(); else PlaceArena();
        }

        // 지금 전장 배치를 Layout.json 글에 넣는다(숫자만 바꾸고 나머지 형식은 그대로). 에디터 저장 메뉴가 부른다.
        public string ArenaJsonPatch(string json)
        {
            json = SetArray(json, "arenaCenter", layout.arenaCenter, 1);
            json = SetNumber(json, "arenaRadius", layout.arenaRadius, 1);
            json = SetNumber(json, "innerScale", layout.innerScale, 3);
            json = SetArray(json, "seats", layout.seats, 0);
            json = SetArray(json, "seatSize", layout.seatSize, 3);
            return json;
        }

        static string Num(float v, int digits) => System.Math.Round(v, digits).ToString(System.Globalization.CultureInfo.InvariantCulture);

        static string SetNumber(string json, string key, float v, int digits) =>
            Regex.Replace(json, "(\"" + key + "\":\\s*)[-0-9.eE]+", m => m.Groups[1].Value + Num(v, digits));

        static string SetArray(string json, string key, float[] v, int digits)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < v.Length; i++)
            {
                if (i > 0) sb.Append(key == "seats" && i % 2 == 0 ? ", " : key == "seats" ? "," : ", ");
                sb.Append(Num(v[i], digits));
            }
            return Regex.Replace(json, "(\"" + key + "\":\\s*)\\[[^\\]]*\\]", m => m.Groups[1].Value + "[" + sb + "]");
        }
    }
}
