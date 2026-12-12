using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

public class C
{
    public class Comp { public int area, x0, y0, x1, y1, id; public bool edge; }

    static byte[] Px(Bitmap b) {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var a = new byte[d.Stride * b.Height]; Marshal.Copy(d.Scan0, a, 0, a.Length); b.UnlockBits(d); return a;
    }

    public static List<Comp> Comps(Bitmap b, byte[] p, int[] lab, int th) {
        int w = b.Width, h = b.Height; var list = new List<Comp>(); var st = new Stack<int>();
        for (int i = 0; i < w * h; i++) lab[i] = 0;
        for (int i = 0; i < w * h; i++) {
            if (lab[i] != 0 || p[i * 4 + 3] <= th) continue;
            var c = new Comp { id = list.Count + 1, x0 = w, y0 = h, x1 = -1, y1 = -1 };
            lab[i] = c.id; st.Push(i);
            while (st.Count > 0) {
                int k = st.Pop(), x = k % w, y = k / w; c.area++;
                if (x < c.x0) c.x0 = x; if (x > c.x1) c.x1 = x; if (y < c.y0) c.y0 = y; if (y > c.y1) c.y1 = y;
                if (x == 0 || y == 0 || x == w - 1 || y == h - 1) c.edge = true;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) {
                    int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    int n = ny * w + nx; if (lab[n] == 0 && p[n * 4 + 3] > th) { lab[n] = c.id; st.Push(n); }
                }
            }
            list.Add(c);
        }
        return list;
    }

    // 폴더 전체 보고: 덩어리 2개 이상인 그림만
    public static string Report(string dir) {
        var sb = new StringBuilder();
        foreach (var f in Directory.GetFiles(dir, "*.png", SearchOption.AllDirectories)) {
            if (Path.GetFileName(f).StartsWith("bg_")) continue;
            using (var b = new Bitmap(f)) {
                var p = Px(b); var lab = new int[b.Width * b.Height];
                var cs = Comps(b, p, lab, 8); if (cs.Count < 2) continue;
                cs.Sort((a, c) => c.area - a.area); int big = cs[0].area;
                var line = new StringBuilder();
                int shown = 0;
                foreach (var c in cs) { if (c.area < 4) continue; if (shown++ > 6) break;
                    line.AppendFormat(" [{0} {1},{2}-{3},{4}{5}]", c.area, c.x0, c.y0, c.x1, c.y1, c.edge ? " E" : ""); }
                sb.AppendLine(f.Substring(dir.Length + 1) + " " + b.Width + "x" + b.Height + " n=" + cs.Count + line);
            }
        }
        return sb.ToString();
    }

    // 투명 여백을 m px만 남기고 자름. 반환 "왼 위 오른 아래 잘라낸 양 새가로 새세로"
    public static string Trim(string f, int m) {
        Bitmap nb; int x0, y0, x1, y1, w, h;
        using (var b = new Bitmap(f)) {
            var p = Px(b); w = b.Width; h = b.Height; x0 = w; y0 = h; x1 = -1; y1 = -1;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (p[(y * w + x) * 4 + 3] > 0) {
                if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
            if (x1 < 0) return "0 0 0 0 " + w + " " + h;
            x0 = Math.Max(0, x0 - m); y0 = Math.Max(0, y0 - m); x1 = Math.Min(w - 1, x1 + m); y1 = Math.Min(h - 1, y1 + m);
            if (x0 == 0 && y0 == 0 && x1 == w - 1 && y1 == h - 1) return "0 0 0 0 " + w + " " + h;
            nb = b.Clone(new Rectangle(x0, y0, x1 - x0 + 1, y1 - y0 + 1), PixelFormat.Format32bppArgb);
        }
        nb.Save(f, ImageFormat.Png); nb.Dispose();
        return x0 + " " + y0 + " " + (w - 1 - x1) + " " + (h - 1 - y1) + " " + (x1 - x0 + 1) + " " + (y1 - y0 + 1);
    }

    // 가장자리 줄에 진한 픽셀이 몇 개인지(잘림 의심): "왼 위 오른 아래"
    public static string Edges(string f) {
        using (var b = new Bitmap(f)) {
            var p = Px(b); int w = b.Width, h = b.Height, l = 0, t = 0, r = 0, d = 0;
            for (int y = 0; y < h; y++) { if (p[(y * w) * 4 + 3] > 60) l++; if (p[(y * w + w - 1) * 4 + 3] > 60) r++; }
            for (int x = 0; x < w; x++) { if (p[x * 4 + 3] > 60) t++; if (p[((h - 1) * w + x) * 4 + 3] > 60) d++; }
            return l + " " + t + " " + r + " " + d;
        }
    }

    // 확인용 모음: 전/후 두 칸씩, 어두운 바탕
    public static void Sheet(string[] before, string[] after, string[] names, string dst, int cell) {
        int cols = 4, rows = (names.Length + cols - 1) / cols, cw = cell * 2 + 16, ch = cell + 22;
        using (var o = new Bitmap(cols * cw, rows * ch)) using (var g = Graphics.FromImage(o)) using (var f = new Font("Malgun Gothic", 10)) {
            g.Clear(Color.FromArgb(48, 52, 58));
            for (int i = 0; i < names.Length; i++) {
                int x = (i % cols) * cw, y = (i / cols) * ch;
                for (int k = 0; k < 2; k++) {
                    using (var b = new Bitmap(k == 0 ? before[i] : after[i])) {
                        float s = Math.Min((float)cell / b.Width, (float)cell / b.Height);
                        int bx = x + k * (cell + 4), by = y;
                        g.FillRectangle(new SolidBrush(Color.FromArgb(k == 0 ? 70 : 60, k == 0 ? 60 : 75, 66)), bx, by, cell, cell);
                        g.DrawImage(b, bx, by, b.Width * s, b.Height * s);
                    }
                }
                g.DrawString(names[i], f, Brushes.White, x, y + cell + 2);
            }
            o.Save(dst, ImageFormat.Png);
        }
    }

    // 지울 덩어리: 가장 큰 덩어리의 frac 미만이면서, 가장자리에 닿거나 큰 덩어리 상자에서 gap px 넘게 떨어진 것
    public static string Clean(string f, double frac, int gap, bool write) {
        string res;
        Bitmap outB;
        using (var b = new Bitmap(f)) {
            var p = Px(b); int w = b.Width, h = b.Height; var lab = new int[w * h];
            var cs = Comps(b, p, lab, 0); if (cs.Count == 0) return Path.GetFileName(f) + " 빈 그림";
            var main = cs[0]; foreach (var c in cs) if (c.area > main.area) main = c;
            var kill = new HashSet<int>();
            foreach (var c in cs) {
                if (c == main || c.area >= main.area * frac) continue;
                int dx = Math.Max(0, Math.Max(main.x0 - c.x1, c.x0 - main.x1)), dy = Math.Max(0, Math.Max(main.y0 - c.y1, c.y0 - main.y1));
                if (c.edge || Math.Max(dx, dy) > gap) kill.Add(c.id);
            }
            int killed = 0;
            for (int i = 0; i < w * h; i++) if (kill.Contains(lab[i])) { p[i * 4] = p[i * 4 + 1] = p[i * 4 + 2] = p[i * 4 + 3] = 0; killed++; }
            res = Path.GetFileName(f) + " 지움 덩어리 " + kill.Count + " / 픽셀 " + killed;
            outB = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            var d = outB.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(p, 0, d.Scan0, p.Length); outB.UnlockBits(d);
        }
        if (write && res.IndexOf("덩어리 0 ") < 0) outB.Save(f, ImageFormat.Png);
        outB.Dispose();
        return res;
    }
}
