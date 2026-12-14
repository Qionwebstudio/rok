using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Rok
{
    // 바깥 화면 페이지 (홈·특성·지도·상점 ...). 2026-12-12 사용자 결정: 페이지 모양만 먼저, uGUI로.
    // 배치는 모두 Resources/Pages.json(기준 1080×1920, 왼쪽 위 0,0, 좌표 = 조각 가운데). 조각 크기·9-slice는 Art/ui/meta/pieces.json.
    // 에디터 Play 중 Pages.json을 저장하면 지금 페이지를 다시 만든다. 글자·숫자는 모양 확인용 가짜 값.

    [Serializable]
    public sealed class PageNode
    {
        public string @in, font;
        public string id;
        public string piece;            // Art/ui/meta/ 아래 조각 이름 (예: shared/top_bar)
        public string sprite;           // 조각이 아닌 그림의 Resources 경로 (예: Art/animals/king/rat)
        public string[] pieces;         // 반복할 때 칸마다 다른 조각
        public string[] sprites;        // 반복할 때 칸마다 다른 그림 (Resources 경로)
        public float x, y, w, h;        // w·h가 0이면 그림 크기 × scale
        public float scale = 1f;
        public float py = .5f;          // 그림 기준점 높이 (0 아래 ~ 1 위). 동물은 발끝
        public string anchor;           // top(기본)·bottom·mid: 화면이 길어질 때 어느 쪽에 붙는지
        public bool flip;
        public float fill = 1f;         // 막대 채움 (0~1, 왼쪽부터)
        public string tint;
        public string text;
        public string[] texts;          // 반복할 때 칸마다 다른 글자
        public string style;            // 글자 스타일 이름 (PagesData.styles). 아래 글자 값을 적으면 그 값이 스타일보다 앞선다
        public float size;              // 0이면 스타일 크기, 스타일도 없으면 36
        public string color;
        public string outline;
        public float ow;                // 테두리 두께 px (0이면 스타일 값, 그것도 없으면 크기 x 0.06)
        public float tx, ty, tw;        // 글자 위치 어긋남, 글자 칸 너비 (0이면 w)
        public string align;            // left·right·center(기본)
        public string go;               // 누르면: 페이지 이름·battle·back
        public string[] gos;            // 반복할 때 칸마다 다른 go
        public int n = 1;               // 반복 개수
        public float dx, dy;            // 반복 간격
    }

    [Serializable]
    public sealed class PageDef
    {
        public PageScroll[] scrolls;
        public string name;
        public string bg;
        public bool top = true, nav = true;
        public string navAs;            // 아래 메뉴에서 이 페이지 대신 밝힐 칸 (예: 오행 도감 → home)
        public bool bareTop;            // 위 정보줄의 나무 띠(id가 topBar로 시작)를 빼고 재화만 (배경에 처마가 그려진 상점 등)
        public PageNode[] nodes;
    }

    [Serializable]
    public sealed class PagesData
    {
        public string hanjaFont = "Fonts/hanja";
        public string startPage = "home";   // battle이면 바로 전투
        public string font;
        public string textColor;
        public string textStyle;            // style을 적지 않은 글자가 쓰는 스타일 이름
        public TextStyle[] styles;          // 글자 스타일 (2026-12-14: 시안 글자 굵기·테두리·그림자를 한곳에서 맞춤)
        public string[] navPages;
        public float[] navX;
        public PageNode[] top;
        public PageNode[] nav;
        public PageDef[] pages;
    }

    // 글자 스타일: 시안에서 잰 글자 높이·색·테두리·그림자. 미리보기(tools/art/page_preview)도 같은 값으로 그린다.
    [Serializable] public sealed class TextStyle
    {
        public string name, font, color, outline, shadow;
        public float size, ow;          // 크기, 테두리 두께 px
        public float sx, sy;            // 그림자 어긋남 px (아래가 +)
    }

    [Serializable] public sealed class PageScroll
    {
        public string id, anchor, track, thumb;
        public float x, y, w, h, contentH, barX, barW = 16f;
    }
    [Serializable] sealed class PieceInfo { public string name; public int w, h; public int[] slice; }
    [Serializable] sealed class PieceList { public PieceInfo[] pieces; }

    public sealed partial class RokPages : MonoBehaviour
    {
        const float RefW = 1080f, RefH = 1920f;
        PagesData data;
        readonly Dictionary<string, PieceInfo> info = new Dictionary<string, PieceInfo>();
        readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        readonly Stack<string> history = new Stack<string>();
        Canvas canvas;
        RectTransform bgRoot, safe, pageRoot;
        Font font;
        string current;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<RokPages>() == null && FindAnyObjectByType<RokGame>() == null)
                new GameObject("RokPages").AddComponent<RokPages>();
        }

        void Awake()
        {
            Application.targetFrameRate = 60;
            data = JsonUtility.FromJson<PagesData>(Resources.Load<TextAsset>("Pages").text);
            foreach (var p in JsonUtility.FromJson<PieceList>(Resources.Load<TextAsset>("Art/ui/meta/pieces").text).pieces) info[p.name] = p;
            font = Resources.Load<Font>(data.font);
            bool home = homeNext; homeNext = false;
            if (data.startPage == "battle" && !home) { StartBattle(); return; }
            SetupCanvas();
            Show(home ? "home" : data.startPage, false);
        }

        // 전투에서 포기: 장면을 다시 불러 전투가 만든 물체를 모두 지우고 홈 페이지를 띄운다.
        static bool homeNext;
        public static void BackToHome()
        {
            Time.timeScale = 1f;
            homeNext = true;
            SceneManager.sceneLoaded += OnHomeLoaded;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        static void OnHomeLoaded(Scene s, LoadSceneMode m)
        {
            SceneManager.sceneLoaded -= OnHomeLoaded;
            if (FindAnyObjectByType<RokPages>() == null) new GameObject("RokPages").AddComponent<RokPages>();
        }

        void SetupCanvas()
        {
            if (Camera.main == null) { var c = new GameObject("Main Camera").AddComponent<Camera>(); c.tag = "MainCamera"; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; }
            canvas = new GameObject("페이지").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(RefW, RefH);
            scaler.matchWidthOrHeight = 0f; // 가로 1080 고정, 세로는 폰 비율만큼
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            if (FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            bgRoot = NewRect("배경판", canvas.transform);
            safe = NewRect("안전영역", canvas.transform);
            ApplySafeArea();
        }

        Rect lastSafe;
        void ApplySafeArea()
        {
            var a = Screen.safeArea; lastSafe = a;
            safe.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height);
            safe.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height);
            safe.offsetMin = safe.offsetMax = Vector2.zero;
        }

        void Update()
        {
            if (canvas == null) return;
            if (Screen.safeArea != lastSafe) ApplySafeArea();
#if UNITY_EDITOR
            PagesHotReload(Time.unscaledDeltaTime);
#endif
        }

        // ---------- 페이지 만들기 ----------
        void Show(string name, bool push)
        {
            if (push && current != null && current != name) history.Push(current);
            current = name;
            if (pageRoot != null) Destroy(pageRoot.gameObject);
            for (int i = bgRoot.childCount - 1; i >= 0; i--) Destroy(bgRoot.GetChild(i).gameObject);
            pageRoot = NewRect(name, safe);
            var page = Find(name);
            if (page == null) { Debug.LogWarning("Pages.json에 없는 페이지: " + name); return; }
            if (!string.IsNullOrEmpty(page.bg)) Background(page.bg);
            var body = NewRect("내용", pageRoot);
            BuildPage(page, body);
            if (page.top) Build(data.top, NewRect("위 정보줄", pageRoot), page.bareTop ? "topBar" : null);
            if (page.nav) { var nav = NewRect("아래 메뉴", pageRoot); Build(data.nav, nav); MarkNav(nav, string.IsNullOrEmpty(page.navAs) ? name : page.navAs); }
        }

        PageDef Find(string name)
        {
            foreach (var p in data.pages) if (p.name == name) return p;
            return null;
        }

        // 첫 소속 노드 위치에 창을 만들어 앞뒤 순서를 보존한다.
        void BuildPage(PageDef page, RectTransform body)
        {
            var contents = new Dictionary<string, RectTransform>();
            if (page.nodes == null) return;
            foreach (var nd in page.nodes) {
                PageScroll def = null;
                if (!string.IsNullOrEmpty(nd.@in) && page.scrolls != null)
                    foreach (var s in page.scrolls) if (s.id == nd.@in) { def = s; break; }
                var parent = body;
                if (def != null) {
                    if (!contents.TryGetValue(def.id, out parent)) {
                        parent = MakeScroll(def, body); contents.Add(def.id, parent);
                    }
                }
                for (int i = 0; i < Mathf.Max(1, nd.n); i++) {
                    Node(nd, i, parent);
                    if (def != null) {
                        var rt = (RectTransform)parent.GetChild(parent.childCount - 1);
                        rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1f);
                        rt.anchoredPosition = new Vector2(nd.x + nd.dx * i - def.x - nd.w * (1f - Mathf.Clamp01(nd.fill)) * .5f,
                            -(nd.y + nd.dy * i - (def.y - def.h * .5f)));
                    }
                }
            }
        }

        RectTransform MakeScroll(PageScroll s, RectTransform parent)
        {
            var root = NewRect(s.id, parent);
            Place(root, s.anchor, s.x, s.y, s.w, s.h, .5f);
            var viewport = NewRect("보이는 영역", root);
            viewport.gameObject.AddComponent<RectMask2D>();
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            var content = NewRect("스크롤 내용", viewport);
            content.anchorMin = new Vector2(0f, 1f); content.anchorMax = Vector2.one;
            content.pivot = new Vector2(.5f, 1f);
            content.sizeDelta = new Vector2(0f, Mathf.Max(s.h, s.contentH));
            content.anchoredPosition = Vector2.zero;
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport; scroll.content = content;
            scroll.horizontal = false; scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Elastic; scroll.inertia = true;
            if (!string.IsNullOrEmpty(s.track) && !string.IsNullOrEmpty(s.thumb)) {
                var bar = NewRect("스크롤 막대", root);
                bar.anchorMin = bar.anchorMax = new Vector2(.5f, .5f);
                bar.sizeDelta = new Vector2(s.barW, s.h);
                bar.anchoredPosition = new Vector2(s.barX - s.x, 0f);
                var track = bar.gameObject.AddComponent<Image>(); track.sprite = Piece(s.track); track.type = Image.Type.Sliced;
                var handle = NewRect("손잡이", bar);
                var thumb = handle.gameObject.AddComponent<Image>(); thumb.sprite = Piece(s.thumb); thumb.type = Image.Type.Sliced;
                var sb = bar.gameObject.AddComponent<Scrollbar>();
                sb.handleRect = handle; sb.targetGraphic = thumb; sb.direction = Scrollbar.Direction.BottomToTop;
                scroll.verticalScrollbar = sb;
            }
            return content;
        }

        // 배경은 화면 전체(안전영역 밖까지)를 덮는다: 가로세로 비율을 지키며 꽉 채움
        void Background(string piece)
        {
            var rt = NewRect("배경", bgRoot);
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Piece(piece); img.raycastTarget = false;
            var fit = rt.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = img.sprite != null ? img.sprite.rect.width / img.sprite.rect.height : RefW / RefH;
        }

        void Build(PageNode[] nodes, RectTransform parent, string skipId = null)
        {
            if (nodes == null) return;
            foreach (var nd in nodes)
            {
                if (skipId != null && nd.id != null && nd.id.StartsWith(skipId)) continue;
                for (int i = 0; i < Mathf.Max(1, nd.n); i++) Node(nd, i, parent);
            }
        }

        void Node(PageNode nd, int i, RectTransform parent)
        {
            string pieceName = nd.pieces != null && i < nd.pieces.Length ? nd.pieces[i] : nd.piece;
            string plain = nd.sprites != null && i < nd.sprites.Length ? nd.sprites[i] : nd.sprite;
            Sprite sp = !string.IsNullOrEmpty(pieceName) ? Piece(pieceName) : !string.IsNullOrEmpty(plain) ? Plain(plain) : null;
            float w = nd.w, h = nd.h;
            if (sp != null) {
                float sc = nd.scale > 0f ? nd.scale : 1f;
                if (w <= 0f && h <= 0f) { w = sp.rect.width * sc; h = sp.rect.height * sc; }
                else if (w <= 0f) w = h * sp.rect.width / sp.rect.height;
                else if (h <= 0f) h = w * sp.rect.height / sp.rect.width;
            }
            float x = nd.x + nd.dx * i, y = nd.y + nd.dy * i;
            float fw = w * Mathf.Clamp01(nd.fill);
            x -= (w - fw) * .5f; w = fw;

            string go = nd.gos != null && i < nd.gos.Length ? nd.gos[i] : nd.go;
            var rt = NewRect(string.IsNullOrEmpty(nd.id) ? (pieceName ?? plain ?? "글자") : nd.id, parent);
            Place(rt, nd.anchor, x, y, w, h, sp != null ? nd.py : .5f);
            if (sp != null) {
                var img = rt.gameObject.AddComponent<Image>();
                img.sprite = sp;
                img.raycastTarget = !string.IsNullOrEmpty(go);
                if (sp.border != Vector4.zero) {
                    img.type = Image.Type.Sliced;
                    // 그림보다 작게 놓으면 모서리도 같이 줄인다 (막대·작은 판)
                    img.pixelsPerUnitMultiplier = Mathf.Max(1f, sp.rect.width / Mathf.Max(1f, w), sp.rect.height / Mathf.Max(1f, h));
                }
                if (!string.IsNullOrEmpty(nd.tint)) img.color = Hex(nd.tint, Color.white);
                if (nd.flip) rt.localScale = new Vector3(-1f, 1f, 1f);
            }
            string txt = nd.texts != null && i < nd.texts.Length ? nd.texts[i] : nd.text;
            if (!string.IsNullOrEmpty(txt)) Label(rt, nd, txt, w, h);
            if (!string.IsNullOrEmpty(go)) {
                if (sp == null) rt.gameObject.AddComponent<Image>().color = Color.clear;
                var b = rt.gameObject.AddComponent<Button>();
                b.onClick.AddListener(() => Press(go));
            }
        }

        // (x, y)는 기준점 위치(보통 가운데, 동물은 발끝). y는 1920 기준 위에서부터.
        // bottom은 화면 아래에서 (1920 - y), mid는 가운데에서 (y - 960)만큼 떨어져 붙는다.
        static void Place(RectTransform rt, string anchor, float x, float y, float w, float h, float py)
        {
            rt.sizeDelta = new Vector2(w, h);
            rt.pivot = new Vector2(.5f, py);
            switch (anchor) {
                case "bottom": rt.anchorMin = rt.anchorMax = new Vector2(.5f, 0f); rt.anchoredPosition = new Vector2(x - RefW * .5f, RefH - y); break;
                case "mid":    rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f); rt.anchoredPosition = new Vector2(x - RefW * .5f, RefH * .5f - y); break;
                default:       rt.anchorMin = rt.anchorMax = new Vector2(.5f, 1f); rt.anchoredPosition = new Vector2(x - RefW * .5f, -y); break;
            }
        }

        TextStyle StyleOf(PageNode nd)
        {
            string name = string.IsNullOrEmpty(nd.style) ? data.textStyle : nd.style;
            if (!string.IsNullOrEmpty(name) && data.styles != null)
                foreach (var st in data.styles) if (st.name == name) return st;
            return null;
        }

        static string Pick(string a, string b) => string.IsNullOrEmpty(a) ? b : a;

        void Label(RectTransform parent, PageNode nd, string s, float w, float h)
        {
            var st = StyleOf(nd);
            float size = nd.size > 0f ? nd.size : st != null && st.size > 0f ? st.size : 36f;
            var rt = NewRect("글자", parent);
            rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f);
            rt.pivot = new Vector2(.5f, .5f);
            float tw = nd.tw > 0f ? nd.tw : Mathf.Max(w, 40f);
            rt.sizeDelta = new Vector2(tw, Mathf.Max(h, size * 1.6f));
            rt.anchoredPosition = new Vector2(nd.tx, -nd.ty); // 그림 가운데 기준
            if (nd.flip) rt.localScale = new Vector3(-1f, 1f, 1f);
            var t = rt.gameObject.AddComponent<Text>();
            string path = nd.font;
            if (string.IsNullOrEmpty(path)) foreach (char c in s) if (c >= '\u4e00' && c <= '\u9fff') { path = data.hanjaFont; break; }
            // 글꼴 순서: 노드 font > 한자가 들면 한자 글꼴 > 스타일 font > 기본 font
            if (string.IsNullOrEmpty(path) && st != null) path = st.font;
            t.font = string.IsNullOrEmpty(path) ? font : Resources.Load<Font>(path) ?? font;
            t.text = s; t.fontSize = Mathf.RoundToInt(size);
            t.color = Hex(Pick(nd.color, Pick(st?.color, data.textColor)), new Color(.29f, .17f, .07f));
            t.alignment = nd.align == "left" ? TextAnchor.MiddleLeft : nd.align == "right" ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            string outline = Pick(nd.outline, st?.outline);
            if (!string.IsNullOrEmpty(outline)) {
                float d = nd.ow > 0f ? nd.ow : st != null && st.ow > 0f ? st.ow : Mathf.Max(1.5f, size * .06f);
                var oc = Hex(outline, Color.black);
                var o = rt.gameObject.AddComponent<Outline>(); o.effectColor = oc; o.effectDistance = new Vector2(d, -d);
                if (d >= 3f) { var o2 = rt.gameObject.AddComponent<Outline>(); o2.effectColor = oc; o2.effectDistance = new Vector2(d * .5f, -d * .5f); }
            }
            // 그림자는 테두리 뒤에 붙여 테두리까지 함께 드리운다
            if (st != null && !string.IsNullOrEmpty(st.shadow)) {
                var sh = rt.gameObject.AddComponent<Shadow>();
                sh.effectColor = Hex(st.shadow, new Color(0f, 0f, 0f, .5f));
                sh.effectDistance = new Vector2(st.sx, -(st.sy != 0f ? st.sy : Mathf.Max(2f, size * .06f)));
            }
        }

        // 아래 메뉴: 지금 페이지 칸 뒤에 금빛 번짐(id navGlow)을 옮기고, 그 칸 이름판을 밝게
        void MarkNav(RectTransform nav, string page)
        {
            int k = data.navPages != null ? Array.IndexOf(data.navPages, page) : -1;
            var glow = nav.Find("navGlow") as RectTransform;
            if (glow == null) return;
            glow.gameObject.SetActive(k >= 0 && data.navX != null && k < data.navX.Length);
            if (glow.gameObject.activeSelf) glow.anchoredPosition = new Vector2(data.navX[k] - RefW * .5f, glow.anchoredPosition.y);
        }

        void Press(string go)
        {
            if (go == "battle") { StartBattle(); return; }
            if (go == "back") { if (history.Count > 0) Show(history.Pop(), false); return; }
            if (Find(go) != null) { if (go != current) Show(go, true); return; }
            Debug.Log("아직 없는 화면: " + go);
        }

        // 전투 시작: 페이지를 지우고 전투(RokGame)를 띄운다. 돌아오기는 전투 일시정지 창의 포기(BackToHome).
        void StartBattle()
        {
            if (canvas != null) Destroy(canvas.gameObject);
            canvas = null;
            if (FindAnyObjectByType<RokGame>() == null) new GameObject("RokGame").AddComponent<RokGame>();
            Destroy(gameObject);
        }

        // ---------- 그림 ----------
        Sprite Piece(string name)
        {
            if (sprites.TryGetValue(name, out var s)) return s;
            var t = Resources.Load<Texture2D>("Art/ui/meta/" + name);
            if (t == null) { Debug.LogWarning("조각 없음: " + name); sprites[name] = null; return null; }
            var b = Vector4.zero;
            if (info.TryGetValue(name, out var pi) && pi.slice != null && pi.slice.Length == 4)
                b = new Vector4(pi.slice[0], pi.slice[3], pi.slice[1], pi.slice[2]); // 유니티 순서: 왼·아래·오른·위
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, b);
            sprites[name] = s; return s;
        }

        Sprite Plain(string path)
        {
            if (sprites.TryGetValue(path, out var s)) return s;
            var t = Resources.Load<Texture2D>(path);
            s = t == null ? null : Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), 100f);
            if (t == null) Debug.LogWarning("그림 없음: " + path);
            sprites[path] = s; return s;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Color Hex(string s, Color fallback)
        {
            if (string.IsNullOrEmpty(s)) return fallback;
            return ColorUtility.TryParseHtmlString(s, out var c) ? c : fallback;
        }

#if UNITY_EDITOR
        float checkT; DateTime stamp;
        void PagesHotReload(float dt)
        {
            checkT -= dt;
            if (checkT > 0f) return;
            checkT = .5f;
            string path = System.IO.Path.Combine(Application.dataPath, "Resources/Pages.json");
            if (!System.IO.File.Exists(path)) return;
            var st = System.IO.File.GetLastWriteTimeUtc(path);
            if (stamp == default(DateTime)) { stamp = st; return; }
            if (st == stamp) return;
            stamp = st;
            try { data = JsonUtility.FromJson<PagesData>(System.IO.File.ReadAllText(path)); Show(current, false); Debug.Log("Pages.json 다시 읽음"); }
            catch (Exception e) { Debug.LogWarning("Pages.json 읽기 실패: " + e.Message); }
        }
#endif
    }
}
