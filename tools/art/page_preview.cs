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
    public static void Begin(string bg, string font) {
        o = new Bitmap(1080, 1920); g = Graphics.FromImage(o);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.SmoothingMode = SmoothingMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using (var b = new Bitmap(bg)) g.DrawImage(b, 0, 0, 1080, 1920);
        pfc = new PrivateFontCollection(); pfc.AddFontFile(font);
    }
    // 9-slice: l r t b (그림 px), m = 모서리 줄임 배율
    public static void Img(string f, float x, float y, float w, float h, float py, bool flip, int l, int r, int t, int b) {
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
    public static void Text(string s, float x, float y, float size, string col, string outline, string align, float tw) {
        var fam = extra == null ? pfc.Families[0] : extra.Families[0];
        using (var path = new GraphicsPath()) {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center }; if (align == "left") { sf.Alignment = StringAlignment.Near; x -= tw / 2; } else if (align == "right") { sf.Alignment = StringAlignment.Far; x += tw / 2; }
            path.AddString(s, fam, 0, size, new PointF(x, y), sf);
            if (!string.IsNullOrEmpty(outline)) using (var p = new Pen(ColorTranslator.FromHtml(outline), Math.Max(3f, size * .12f)) { LineJoin = LineJoin.Round }) g.DrawPath(p, path);
            using (var br = new SolidBrush(ColorTranslator.FromHtml(col))) g.FillPath(br, path);
        }
    }
    public static void End(string dst) { o.Save(dst, ImageFormat.Png); g.Dispose(); o.Dispose(); }
}
