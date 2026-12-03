using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rok
{
    // 연출 설정 (Resources/Layout.json). 위치·크기는 전장 그림 비율(0~1, 위에서 아래)로 적는다.
    [Serializable]
    public sealed class LayoutData
    {
        public string field;
        public string circle;
        public string[] enemies;
        public float pathCx, pathCy, pathRx, pathRy; // 몬스터 길(주황 고리) 타원
        public float circleWidth;   // 마법진 너비 (전장 너비 비율)
        public float monsterHeight; // 몬스터 키 (전장 높이 비율)
        public float monsterFoot;   // 발끝을 길 중심보다 아래로 내리는 정도 (몬스터 키 비율)
        public bool enemiesFaceLeft;
        public float hudTop;        // 화면 위 정보줄 높이 (화면 높이 비율)
        public float pulseSeconds;  // 몬스터가 나올 때 마법진이 커졌다 돌아오는 시간
        public float pulseScale;
        public float[] background;  // 전장 밖 바탕색
    }

    // 화면 클래스: 규칙(RokRun)을 고정 틱으로 돌리고 그리기만 한다.
    public sealed class RokGame : MonoBehaviour
    {
        const float FieldWidth = 10f; // 전장 그림의 월드 너비
        const float RefW = 1080f, RefH = 1920f; // IMGUI 기준 캔버스(세로)

        WaveData data;
        LayoutData layout;
        RokRun run;
        float acc;

        Camera cam;
        Transform fieldT, circleT;
        SpriteRenderer circleR;
        float fieldH;
        Vector2 fieldPos;
        int lastW, lastH;
        float pulse;

        Sprite[] enemySprites;
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();

        // 문자열은 바뀔 때만 다시 만든다.
        int shownYear = -1, shownCount = -1, shownLeft = -1;
        string yearText, countText, leftText;
        GUIStyle hudStyle, bigStyle, buttonStyle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<RokGame>() == null) new GameObject("RokGame").AddComponent<RokGame>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            data = JsonUtility.FromJson<WaveData>(Resources.Load<TextAsset>("WaveData").text);
            layout = JsonUtility.FromJson<LayoutData>(Resources.Load<TextAsset>("Layout").text);
            run = new RokRun(data);

            SetupCamera();
            var fieldTex = Resources.Load<Texture2D>(layout.field);
            fieldH = FieldWidth * fieldTex.height / fieldTex.width;
            fieldT = MakeSprite("Field", fieldTex, new Vector2(.5f, .5f), fieldTex.width / FieldWidth, -1000).transform;

            var circleTex = Resources.Load<Texture2D>(layout.circle);
            circleR = MakeSprite("SummonCircle", circleTex, new Vector2(.5f, .5f), circleTex.width / (layout.circleWidth * FieldWidth), -900);
            circleT = circleR.transform;

            enemySprites = new Sprite[layout.enemies.Length];
            for (int i = 0; i < enemySprites.Length; i++)
            {
                var t = Resources.Load<Texture2D>(layout.enemies[i]);
                float ppu = t.height / (layout.monsterHeight * fieldH);
                enemySprites[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0f), ppu);
            }
            Place();
        }

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null) cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            var b = layout.background;
            cam.backgroundColor = new Color(b[0], b[1], b[2]);
            cam.transform.SetPositionAndRotation(new Vector3(0, 0, -10), Quaternion.identity);
        }

        SpriteRenderer MakeSprite(string name, Texture2D tex, Vector2 pivot, float ppu, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu);
            r.sortingOrder = order;
            return r;
        }

        // 화면 크기에 맞춰 전장을 폰 너비에 맞추고, 정보줄 바로 아래에 붙인다.
        void Place()
        {
            lastW = Screen.width; lastH = Screen.height;
            float aspect = (float)Screen.width / Screen.height;
            float worldH = FieldWidth / aspect;
            cam.orthographicSize = worldH / 2f;
            float top = worldH / 2f - layout.hudTop * worldH - TopInsetWorld(worldH);
            fieldPos = new Vector2(0f, top - fieldH / 2f);
            fieldT.position = fieldPos;
            circleT.position = PathPoint(0f);
        }

        // 노치(안전 영역) 높이를 월드 단위로
        static float TopInsetWorld(float worldH) => (Screen.height - Screen.safeArea.yMax) / Screen.height * worldH;

        // 전장 그림 비율 좌표(u: 왼→오, v: 위→아래)를 월드 좌표로
        Vector2 FieldToWorld(float u, float v) =>
            new Vector2(fieldPos.x + (u - .5f) * FieldWidth, fieldPos.y + (.5f - v) * fieldH);

        // 길 위 점: lap 0 = 맨 위(마법진), 시계 방향
        Vector2 PathPoint(float lap)
        {
            float a = lap * Mathf.PI * 2f;
            return FieldToWorld(layout.pathCx + layout.pathRx * Mathf.Sin(a), layout.pathCy - layout.pathRy * Mathf.Cos(a));
        }

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH) Place();

            acc += Time.deltaTime;
            int guard = 0;
            while (acc >= data.tick && guard++ < 10)
            {
                acc -= data.tick;
                run.Tick();
                if (run.spawnedThisTick > 0) pulse = layout.pulseSeconds;
            }
            if (guard >= 10) acc = 0f;

            DrawCircle();
            DrawMonsters();
        }

        void DrawCircle()
        {
            if (pulse > 0f) pulse -= Time.deltaTime;
            float k = pulse > 0f ? Mathf.Sin(pulse / layout.pulseSeconds * Mathf.PI) : 0f;
            circleT.localScale = Vector3.one * (1f + layout.pulseScale * k);
            circleR.color = Color.Lerp(Color.white, new Color(1f, .85f, 1f), k);
        }

        void DrawMonsters()
        {
            var list = run.monsters;
            while (pool.Count < list.Count)
            {
                var r = new GameObject("Monster").AddComponent<SpriteRenderer>();
                pool.Add(r);
            }
            // 틱 사이를 이어 그려 부드럽게 움직인다.
            float ahead = (run.lost || run.cleared) ? 0f : acc / run.data.lapSeconds;
            float foot = layout.monsterFoot * layout.monsterHeight * fieldH;
            for (int i = 0; i < pool.Count; i++)
            {
                var r = pool[i];
                if (i >= list.Count) { if (r.enabled) r.enabled = false; continue; }
                var m = list[i];
                r.enabled = true;
                r.sprite = enemySprites[m.kind % enemySprites.Length];
                float lap = m.lap + ahead;
                Vector2 p = PathPoint(lap) - new Vector2(0f, foot);
                r.transform.position = p;
                bool movingRight = Mathf.Cos(lap * Mathf.PI * 2f) > 0f;
                r.flipX = layout.enemiesFaceLeft ? movingRight : !movingRight;
                r.sortingOrder = -(int)(p.y * 100f); // 아래쪽이 앞에
            }
        }

        void OnGUI()
        {
            float s = Mathf.Min(Screen.width / RefW, Screen.height / RefH);
            if (hudStyle == null) MakeStyles();
            hudStyle.fontSize = Mathf.RoundToInt(44 * s);
            bigStyle.fontSize = Mathf.RoundToInt(110 * s);
            buttonStyle.fontSize = Mathf.RoundToInt(52 * s);

            if (shownYear != run.year) { shownYear = run.year; yearText = string.Format(Texts.YearFormat, RokRun.YearName(run.year), run.year, data.years); }
            if (shownCount != run.monsters.Count) { shownCount = run.monsters.Count; countText = string.Format(Texts.MonsterFormat, shownCount, data.lossCount); }
            int left = Mathf.CeilToInt(run.YearLeft);
            if (shownLeft != left) { shownLeft = left; leftText = string.Format(Texts.NextFormat, left); }

            float inset = Screen.height - Screen.safeArea.yMax;
            float barH = layout.hudTop * Screen.height;
            float pad = 24 * s;
            var bar = new Rect(pad, inset, Screen.width - pad * 2, barH);
            hudStyle.alignment = TextAnchor.MiddleLeft; GUI.Label(bar, yearText, hudStyle);
            hudStyle.alignment = TextAnchor.MiddleCenter; GUI.Label(bar, leftText, hudStyle);
            bool danger = run.monsters.Count > data.lossCount * 3 / 4;
            var old = hudStyle.normal.textColor;
            if (danger) hudStyle.normal.textColor = new Color(1f, .45f, .4f);
            hudStyle.alignment = TextAnchor.MiddleRight; GUI.Label(bar, countText, hudStyle);
            hudStyle.normal.textColor = old;

            if (run.lost || run.cleared)
            {
                var mid = new Rect(0, Screen.height * .38f, Screen.width, 160 * s);
                GUI.Label(mid, run.lost ? Texts.Lost : Texts.Cleared, bigStyle);
                var btn = new Rect((Screen.width - 360 * s) / 2, mid.yMax + 30 * s, 360 * s, 130 * s);
                if (GUI.Button(btn, Texts.Retry, buttonStyle)) Restart();
            }
        }

        void MakeStyles()
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            hudStyle.normal.textColor = Color.white;
            bigStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold };
        }

        void Restart()
        {
            run = new RokRun(data);
            acc = 0f;
            shownYear = shownCount = shownLeft = -1;
        }
    }
}
