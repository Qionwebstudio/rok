using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

public class PV
{
    static Bitmap o; static Graphics g; static PrivateFontCollection pfc;
    static PrivateFontCollection extra;
    public static void Clip(float x, float y, float w, float h) { g.SetClip(new RectangleF(x-w/2, y-h/2, w, h)); }
    public static void Unclip() { g.ResetClip(); }
    public static void FontFile(string path) {
        if (extra != null) { extra.Dispose(); extra = null; }
        if (!string.IsNullOrEmpty(path)) { extra = new PrivateFontCollection(); extra.AddFontFile(path); }
    }
    // mode: all(기본) · notext(글자 빼고) · textonly(투명 바탕에 글자만, 검수 도구가 글자 크기를 잴 때)
    public static string Mode = "all";
    public static void Begin(string bg, string font) {
        o = new Bitmap(1080, 1920, PixelFormat.Format32bppArgb); g = Graphics.FromImage(o);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.SmoothingMode = SmoothingMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        if (Mode != "textonly") using (var b = new Bitmap(bg)) g.DrawImage(b, 0, 0, 1080, 1920);
        pfc = new PrivateFontCollection(); pfc.AddFontFile(font);
    }
    // #RRGGBB 또는 #RRGGBBAA (Unity ColorUtility와 같은 순서)
    public static Color Col(string s) {
        if (!string.IsNullOrEmpty(s) && s.StartsWith("#") && s.Length == 9) {
            int v = Convert.ToInt32(s.Substring(1, 6), 16), a = Convert.ToInt32(s.Substring(7, 2), 16);
            return Color.FromArgb(a, (v >> 16) & 255, (v >> 8) & 255, v & 255);
        }
        return ColorTranslator.FromHtml(s);
    }
    // 9-slice: l r t b (그림 px), m = 모서리 줄임 배율
    public static void Img(string f, float x, float y, float w, float h, float py, bool flip, int l, int r, int t, int b) {
        if (Mode == "textonly") return;
        using (var src = new Bitmap(f)) {
            float left = x - w / 2, top = y - (1 - py) * h;
            var st = g.Save();
            if (flip) { g.TranslateTransform(x * 2, 0); g.ScaleTransform(-1, 1); }
            if (l + r + t + b == 0) g.DrawImage(src, left, top, w, h);
            else {
                float m = Math.Max(1f, Math.Max(src.Width / w, src.Height / h));
                float L = l / m, R = r / m, T = t / m, B = b / m;
                float[] sx = { 0, l, src.Width - r, src.Width }, sy = { 0, t, src.Height - b, src.Height };
                float[] dx = { left, left + L, left + w - R, left + w }, dy = { top, top + T, top + h - B, top + h };
                var ia = new ImageAttributes(); ia.SetWrapMode(WrapMode.TileFlipXY);
                for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) {
                    var d = new RectangleF(dx[i], dy[j], dx[i + 1] - dx[i], dy[j + 1] - dy[j]);
                    if (d.Width <= 0 || d.Height <= 0) continue;
                    g.DrawImage(src, new[] { new PointF(d.Left, d.Top), new PointF(d.Right, d.Top), new PointF(d.Left, d.Bottom) },
                        new RectangleF(sx[i], sy[j], sx[i + 1] - sx[i], sy[j + 1] - sy[j]), GraphicsUnit.Pixel, ia);
                }
            }
            g.Restore(st);
        }
    }
    // ow = 테두리 두께 px(0이면 크기 x 0.06), shadow = 그림자 색(없으면 안 그림), sx·sy = 그림자 어긋남
    public static void Text(string s, float x, float y, float size, string col, string outline, float ow, string shadow, float sx, float sy, string align, float tw) {
        if (Mode == "notext") return;
        var fam = extra == null ? pfc.Families[0] : extra.Families[0];
        using (var path = new GraphicsPath()) {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }; if (align == "left") { sf.Alignment = StringAlignment.Near; x -= tw / 2; } else if (align == "right") { sf.Alignment = StringAlignment.Far; x += tw / 2; }
            path.AddString(s, fam, 0, size, new PointF(x, y), sf);
            float d = ow > 0 ? ow : Math.Max(1.5f, size * .06f);
            if (!string.IsNullOrEmpty(shadow)) {
                if (sy == 0) sy = Math.Max(2f, size * .06f);
                using (var sp = (GraphicsPath)path.Clone()) {
                    var m = new Matrix(); m.Translate(sx, sy); sp.Transform(m);
                    var sc = Col(shadow);
                    if (!string.IsNullOrEmpty(outline)) using (var p = new Pen(sc, d * 2) { LineJoin = LineJoin.Round }) g.DrawPath(p, sp);
                    using (var br = new SolidBrush(sc)) g.FillPath(br, sp);
                }
            }
            if (!string.IsNullOrEmpty(outline)) using (var p = new Pen(Col(outline), d * 2) { LineJoin = LineJoin.Round }) g.DrawPath(p, path);
            using (var br = new SolidBrush(Col(col))) g.FillPath(br, path);
        }
    }
    public static void End(string dst) { o.Save(dst, ImageFormat.Png); g.Dispose(); o.Dispose(); }
}
