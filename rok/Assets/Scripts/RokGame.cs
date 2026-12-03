using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rok
{
    // 연출 설정 (Resources/Layout.json).
    // 전장 안 위치·크기는 전장 그림 비율(0~1, 위에서 아래), 화면 배치 높이는 세로 줄(column) 너비 비율로 적는다.
    [Serializable]
    public sealed class LayoutData
    {
        public string field;
        public string circle;
        public string[] enemies;
        public string boardFrame;
        public string[] cells;      // 오행 칸: 목·화·토·금·수·빈칸 순
        public float pathCx, pathCy, pathRx, pathRy; // 몬스터 길(주황 고리) 타원
        public float circleWidth;   // 소환문 너비 (전장 너비 비율) — 주황 길 폭 안에 들어가는 크기
        public float monsterHeight; // 몬스터 키 (전장 높이 비율)
        public float monsterFoot;   // 발끝을 길 중심보다 아래로 내리는 정도 (몬스터 키 비율)
        public bool enemiesFaceLeft;
        public float hudHeight;     // 정보줄 높이 (줄 너비 비율)
        public float gap;           // 전장·명식판 사이 간격 (줄 너비 비율)
        public float rowHeight;     // 맨 아래 버튼 줄 높이 (줄 너비 비율)
        public float[] boardInner;  // 명식판 틀 안쪽 칸 영역 x,y,w,h (틀 그림 비율)
        public float cellGap;       // 칸 사이 간격 (칸 크기 비율)
        public float pulseSeconds;  // 몬스터가 나올 때 소환문이 커졌다 돌아오는 시간
        public float pulseScale;
        public float gateRiseSeconds;  // 소환문이 땅에서 올라오는 시간
        public float gateSinkSeconds;  // 소환문이 땅 밑으로 가라앉는 시간
        public float gateShakeSeconds; // 가라앉기 전 흔들리는 시간
        public float gateSinkDepth;    // 가라앉으며 내려가는 거리 (소환문 높이 비율)
        public int dustCount;          // 가라앉을 때 튀는 흙먼지 수
        public float dustSeconds;
        public int maxSpeed;           // 배속 단계 (1~maxSpeed)
        public float[] background;     // 전장 밖 바탕색
    }

    // 화면 클래스: 규칙(RokRun)을 고정 틱으로 돌리고 그리기만 한다.
    public sealed class RokGame : MonoBehaviour
    {
        const float FieldWidth = 10f; // 전장 그림의 월드 너비
        const float RefW = 1080f;     // 글자 크기 기준 줄 너비

        enum Gate { Hidden, Rising, Open, Sinking }

        WaveData data;
        LayoutData layout;
        RokRun run;
        readonly System.Random rng = new System.Random();
        float acc;
        int speed = 1;

        Camera cam;
        Transform fieldT, circleT, holeT;
        SpriteRenderer circleR, holeR;
        float fieldH, gateH;
        Vector2 fieldPos;
        int lastW, lastH;
        Rect lastSafe;

        // 소환문 상태
        Gate gate = Gate.Hidden;
        float gateT, pulse;
        int gateYear = -1;
        float gateLap;

        // 흙먼지 (가라앉을 때)
        Sprite softDot;
        SpriteRenderer[] dust;
        Vector2[] dustVel;
        float dustT = -1f;

        // 화면 배치 (픽셀, 위에서 아래)
        float colX, colW;
        Rect hudRect, boardRect, rowRect;

        Sprite[] enemySprites;
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
        Texture2D boardTex;
        Texture2D[] cellTex;

        // 문자열은 바뀔 때만 다시 만든다.
        int shownYear = -1, shownCount = -1, shownLeft = -1, shownSpeed = -1;
        string yearText, countText, leftText, speedText;
        GUIStyle hudStyle, bigStyle, buttonStyle, cellStyle;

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
            run = new RokRun(data, rng.Next);

            SetupCamera();
            var fieldTex = Resources.Load<Texture2D>(layout.field);
            fieldH = FieldWidth * fieldTex.height / fieldTex.width;
            fieldT = MakeSprite("Field", fieldTex, new Vector2(.5f, .5f), fieldTex.width / FieldWidth, -3000).transform;

            softDot = MakeSoftDot(64);
            float gateW = layout.circleWidth * FieldWidth;
            var circleTex = Resources.Load<Texture2D>(layout.circle);
            gateH = gateW * circleTex.height / circleTex.width;
            holeR = new GameObject("GateHole").AddComponent<SpriteRenderer>();
            holeR.sprite = softDot;
            holeR.sortingOrder = -2600;
            holeT = holeR.transform;
            circleR = MakeSprite("SummonGate", circleTex, new Vector2(.5f, .5f), circleTex.width / gateW, -2500);
            circleT = circleR.transform;
            SetGateVisible(false);

            dust = new SpriteRenderer[Mathf.Max(0, layout.dustCount)];
            dustVel = new Vector2[dust.Length];
            for (int i = 0; i < dust.Length; i++)
            {
                dust[i] = new GameObject("Dust").AddComponent<SpriteRenderer>();
                dust[i].sprite = softDot;
                dust[i].sortingOrder = -2400;
                dust[i].enabled = false;
            }

            enemySprites = new Sprite[layout.enemies.Length];
            for (int i = 0; i < enemySprites.Length; i++)
            {
                var t = Resources.Load<Texture2D>(layout.enemies[i]);
                float ppu = t.height / (layout.monsterHeight * fieldH);
                enemySprites[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0f), ppu);
            }

            boardTex = Resources.Load<Texture2D>(layout.boardFrame);
            cellTex = new Texture2D[layout.cells.Length];
            for (int i = 0; i < cellTex.Length; i++) cellTex[i] = Resources.Load<Texture2D>(layout.cells[i]);
            Place();
        }

        void OnDestroy() => Time.timeScale = 1f;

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

        // 가장자리가 부드러운 흰 원 (흙먼지·구멍 그림자에 색을 입혀 쓴다). 월드 크기 1.
        static Sprite MakeSoftDot(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    float a = Mathf.Clamp01(1f - d);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * a * (3f - 2f * a) * 255f));
                }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
        }

        // 세로 한 줄로 배치한다: 정보줄 / 전장 / 명식판 / (빈 곳) / 버튼 줄.
        // 화면이 가로로 넓으면 줄을 가운데 두고 양옆을 비워, 어떤 비율에서도 잘리지 않게 한다.
        void Place()
        {
            lastW = Screen.width; lastH = Screen.height; lastSafe = Screen.safeArea;
            var safe = Screen.safeArea;
            float safeTop = Screen.height - safe.yMax;   // 위에서부터 픽셀
            float safeBottom = Screen.height - safe.yMin;

            float fieldRatio = fieldH / FieldWidth;
            float boardRatio = (float)boardTex.height / boardTex.width;
            float need = layout.hudHeight + fieldRatio + layout.gap + boardRatio + layout.gap + layout.rowHeight;
            colW = Mathf.Min(safe.width, safe.height / need);
            colX = safe.x + (safe.width - colW) / 2f;

            hudRect = new Rect(colX, safeTop, colW, layout.hudHeight * colW);
            float fieldTop = hudRect.yMax, fieldPx = fieldRatio * colW;
            boardRect = new Rect(colX, fieldTop + fieldPx + layout.gap * colW, colW, boardRatio * colW);
            float rowH = layout.rowHeight * colW;
            rowRect = new Rect(colX, safeBottom - rowH, colW, rowH);

            float ppw = colW / FieldWidth; // 월드 1당 픽셀
            cam.orthographicSize = Screen.height / 2f / ppw;
            fieldPos = new Vector2((colX + colW / 2f - Screen.width / 2f) / ppw, (Screen.height / 2f - (fieldTop + fieldPx / 2f)) / ppw);
            fieldT.position = fieldPos;
        }

        // 전장 그림 비율 좌표(u: 왼→오, v: 위→아래)를 월드 좌표로
        Vector2 FieldToWorld(float u, float v) =>
            new Vector2(fieldPos.x + (u - .5f) * FieldWidth, fieldPos.y + (.5f - v) * fieldH);

        // 길 위 점: lap 0 = 맨 위(子 앞), 시계 방향
        Vector2 PathPoint(float lap)
        {
            float a = lap * Mathf.PI * 2f;
            return FieldToWorld(layout.pathCx + layout.pathRx * Mathf.Sin(a), layout.pathCy - layout.pathRy * Mathf.Cos(a));
        }

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH || Screen.safeArea != lastSafe) Place();

            // 배속은 Time.timeScale로: 틱·연출이 함께 빨라진다.
            Time.timeScale = speed;
            acc += Time.deltaTime;
            int guard = 0;
            while (acc >= data.tick && guard++ < 20)
            {
                acc -= data.tick;
                run.Tick();
                if (run.spawnedThisTick > 0) pulse = layout.pulseSeconds;
            }
            if (guard >= 20) acc = 0f;

            UpdateGate(Time.deltaTime);
            DrawGate();
            DrawDust(Time.deltaTime);
            DrawMonsters();
        }

        // 소환문: 해가 시작되면 그해 자리에서 올라오고, 그해 몬스터가 다 나오면 땅 밑으로 가라앉는다.
        void UpdateGate(float dt)
        {
            switch (gate)
            {
                case Gate.Hidden:
                    if (run.GateOpen) { gate = Gate.Rising; gateT = 0f; gateYear = run.year; gateLap = RokRun.GateLap(run.year); SetGateVisible(true); }
                    break;
                case Gate.Rising:
                    gateT += dt;
                    if (!run.GateOpen || gateYear != run.year) StartSink();
                    else if (gateT >= layout.gateRiseSeconds) gate = Gate.Open;
                    break;
                case Gate.Open:
                    if (!run.GateOpen || gateYear != run.year) StartSink();
                    break;
                case Gate.Sinking:
                    gateT += dt;
                    if (gateT >= layout.gateShakeSeconds && dustT < 0f) StartDust();
                    if (gateT >= layout.gateShakeSeconds + layout.gateSinkSeconds) { gate = Gate.Hidden; SetGateVisible(false); }
                    break;
            }
        }

        void StartSink() { gate = Gate.Sinking; gateT = 0f; pulse = 0f; }

        void SetGateVisible(bool on) { circleR.enabled = on; holeR.enabled = on; }

        void DrawGate()
        {
            if (gate == Gate.Hidden) return;
            Vector2 at = PathPoint(gateLap);
            float sx = 1f, sy = 1f, down = 0f, alpha = 1f, hole = 0f, shake = 0f;
            Color tint = Color.white;

            if (gate == Gate.Rising)
            {
                float p = Mathf.Clamp01(gateT / layout.gateRiseSeconds);
                float e = 1f - (1f - p) * (1f - p);
                sx = Mathf.Lerp(.5f, 1f, e); sy = e;
                down = (1f - e) * layout.gateSinkDepth * gateH;
                alpha = e; hole = (1f - p) * .6f;
            }
            else if (gate == Gate.Open)
            {
                if (pulse > 0f) pulse -= Time.deltaTime;
                float k = pulse > 0f ? Mathf.Sin(pulse / layout.pulseSeconds * Mathf.PI) : 0f;
                sx = sy = 1f + layout.pulseScale * k;
                tint = Color.Lerp(Color.white, new Color(1f, .85f, 1f), k);
            }
            else // 가라앉기: 잠깐 떨다가 납작해지며 땅 밑으로 내려가고 어두워진다.
            {
                if (gateT < layout.gateShakeSeconds)
                {
                    shake = Mathf.Sin(gateT * 90f) * .04f * gateH;
                    tint = new Color(1f, .9f, .9f);
                }
                else
                {
                    float q = Mathf.Clamp01((gateT - layout.gateShakeSeconds) / layout.gateSinkSeconds);
                    float e = q * q;
                    sx = 1f - .45f * e; sy = 1f - e;
                    down = e * layout.gateSinkDepth * gateH;
                    tint = Color.Lerp(Color.white, new Color(.35f, .2f, .45f), q);
                    alpha = 1f - e;
                    hole = Mathf.Sin(q * Mathf.PI) * .65f;
                }
            }

            circleT.position = at + new Vector2(shake, -down);
            circleT.localScale = new Vector3(sx, sy, 1f);
            tint.a = alpha;
            circleR.color = tint;

            // 땅에 난 구멍 그림자
            float gw = layout.circleWidth * FieldWidth;
            holeT.position = at;
            holeT.localScale = new Vector3(gw * 1.15f, gateH * 1.15f, 1f);
            holeR.color = new Color(.12f, .06f, .05f, hole);
        }

        void StartDust()
        {
            dustT = 0f;
            Vector2 at = PathPoint(gateLap);
            float gw = layout.circleWidth * FieldWidth;
            for (int i = 0; i < dust.Length; i++)
            {
                float a = (i + (float)rng.NextDouble() * .6f) / dust.Length * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * gateH / gw);
                dust[i].transform.position = at + dir * gw * .45f;
                dustVel[i] = dir * gw * (.6f + (float)rng.NextDouble() * .5f) + new Vector2(0f, gateH * .9f);
                dust[i].enabled = true;
            }
        }

        void DrawDust(float dt)
        {
            if (dustT < 0f) return;
            dustT += dt;
            float p = dustT / layout.dustSeconds;
            if (p >= 1f)
            {
                for (int i = 0; i < dust.Length; i++) dust[i].enabled = false;
                dustT = -1f;
                return;
            }
            float size = layout.circleWidth * FieldWidth * Mathf.Lerp(.22f, .4f, p);
            var c = new Color(.78f, .62f, .45f, (1f - p) * .85f);
            for (int i = 0; i < dust.Length; i++)
            {
                var t = dust[i].transform;
                dustVel[i] *= 1f - 3f * dt;              // 공기 저항
                dustVel[i].y -= gateH * 2.5f * dt;       // 떨어짐
                t.position = (Vector2)t.position + dustVel[i] * dt;
                t.localScale = new Vector3(size, size * .8f, 1f);
                dust[i].color = c;
            }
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
            float s = colW / RefW;
            if (hudStyle == null) MakeStyles();
            hudStyle.fontSize = Mathf.RoundToInt(42 * s);
            bigStyle.fontSize = Mathf.RoundToInt(110 * s);
            buttonStyle.fontSize = Mathf.RoundToInt(52 * s);

            if (shownYear != run.year) { shownYear = run.year; yearText = string.Format(Texts.YearFormat, RokRun.YearName(run.year), run.year, data.years); }
            if (shownCount != run.monsters.Count) { shownCount = run.monsters.Count; countText = string.Format(Texts.MonsterFormat, shownCount, data.lossCount); }
            int left = Mathf.CeilToInt(run.YearLeft);
            if (shownLeft != left) { shownLeft = left; leftText = string.Format(Texts.NextFormat, left); }
            if (shownSpeed != speed) { shownSpeed = speed; speedText = string.Format(Texts.SpeedFormat, speed); }

            float pad = 24 * s;
            var bar = new Rect(hudRect.x + pad, hudRect.y, hudRect.width - pad * 2, hudRect.height);
            hudStyle.alignment = TextAnchor.MiddleLeft; GUI.Label(bar, yearText, hudStyle);
            hudStyle.alignment = TextAnchor.MiddleCenter; GUI.Label(bar, leftText, hudStyle);
            bool danger = run.monsters.Count > data.lossCount * 3 / 4;
            var old = hudStyle.normal.textColor;
            if (danger) hudStyle.normal.textColor = new Color(1f, .45f, .4f);
            hudStyle.alignment = TextAnchor.MiddleRight; GUI.Label(bar, countText, hudStyle);
            hudStyle.normal.textColor = old;

            DrawBoard();

            // 버튼 줄: 배속 (누를 때마다 1→2→…→최대→1)
            var sp = new Rect(rowRect.x + pad, rowRect.y + pad * .5f, rowRect.height * 1.5f, rowRect.height - pad);
            if (GUI.Button(sp, speedText, buttonStyle)) speed = speed % Mathf.Max(1, layout.maxSpeed) + 1;

            if (run.lost || run.cleared)
            {
                var mid = new Rect(colX, hudRect.yMax + colW * .2f, colW, 160 * s);
                GUI.Label(mid, run.lost ? Texts.Lost : Texts.Cleared, bigStyle);
                var btn = new Rect(colX + (colW - 360 * s) / 2, mid.yMax + 30 * s, 360 * s, 130 * s);
                if (GUI.Button(btn, Texts.Retry, buttonStyle)) Restart();
            }
        }

        // 명식판: 기둥 4개(왼쪽부터 시·일·월·연, 연주가 오른쪽) × 위 천간 / 아래 지지.
        // 칸 색 = 그 글자의 오행, 닫힌 기둥은 빈칸.
        void DrawBoard()
        {
            GUI.DrawTexture(boardRect, boardTex, ScaleMode.StretchToFill);
            var bi = layout.boardInner;
            var inner = new Rect(boardRect.x + bi[0] * boardRect.width, boardRect.y + bi[1] * boardRect.height,
                                 bi[2] * boardRect.width, bi[3] * boardRect.height);
            float cell = Mathf.Min(inner.width / 4f, inner.height / 2f);
            float size = cell * (1f - layout.cellGap);
            float x0 = inner.x + (inner.width - cell * 4f) / 2f, y0 = inner.y + (inner.height - cell * 2f) / 2f;
            cellStyle.fontSize = Mathf.RoundToInt(size * .5f);

            for (int c = 0; c < 4; c++)
            {
                int v = run.pillars[3 - c];
                for (int row = 0; row < 2; row++)
                {
                    var r = new Rect(x0 + c * cell + (cell - size) / 2f, y0 + row * cell + (cell - size) / 2f, size, size);
                    if (v < 0)
                    {
                        GUI.color = new Color(1f, 1f, 1f, .55f);
                        GUI.DrawTexture(r, cellTex[5], ScaleMode.ScaleToFit);
                        GUI.color = Color.white;
                        continue;
                    }
                    int el = row == 0 ? RokRun.StemElement(v) : RokRun.BranchElement(v);
                    GUI.DrawTexture(r, cellTex[el], ScaleMode.ScaleToFit);
                    string ch = row == 0 ? RokRun.StemName(v) : RokRun.BranchName(v);
                    var sh = new Rect(r.x + size * .02f, r.y + size * .03f, r.width, r.height);
                    cellStyle.normal.textColor = new Color(0f, 0f, 0f, .55f);
                    GUI.Label(sh, ch, cellStyle);
                    cellStyle.normal.textColor = Color.white;
                    GUI.Label(r, ch, cellStyle);
                }
            }
        }

        void MakeStyles()
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            hudStyle.normal.textColor = Color.white;
            bigStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold };
            cellStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
        }

        void Restart()
        {
            run = new RokRun(data, rng.Next);
            acc = 0f;
            gate = Gate.Hidden; gateYear = -1; SetGateVisible(false);
            shownYear = shownCount = shownLeft = -1;
        }
    }
}
