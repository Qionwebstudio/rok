using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// 동물 그림 구멍 고치기 (2026-12-12): 투명 처리 때 지워진 얼굴·발굽을 원본 RGB 시트에서 되살리고, 칸 경계에 묻은 이웃 조각을 지운다.
public static class Holes
{
    public static int BarR = 1;
    public static int StrayW = 12;

    public static int Alpha(int c) { return (c >> 24) & 255; }
    static double Lum(int c) { return .299 * ((c >> 16) & 255) + .587 * ((c >> 8) & 255) + .114 * (c & 255); }

    public static int[] ReadArgb(Bitmap b)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var a = new int[b.Width * b.Height];
        Marshal.Copy(d.Scan0, a, 0, a.Length);
        b.UnlockBits(d);
        return a;
    }

    public static void WriteArgb(Bitmap b, int[] a)
    {
        var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Marshal.Copy(a, 0, d.Scan0, a.Length);
        b.UnlockBits(d);
    }

    // 바깥과 이어지지 않은 투명 칸(알파 < thr) 영역 라벨. 바깥 = -1
    public static int[] Label(int[] px, int w, int h, int thr, out List<int> sizes)
    {
        var lab = new int[w * h];
        sizes = new List<int> { 0 };
        var q = new Queue<int>();
        for (int i = 0; i < w * h; i++)
        {
            int x = i % w, y = i / w;
            if ((x == 0 || y == 0 || x == w - 1 || y == h - 1) && Alpha(px[i]) < thr && lab[i] == 0) { lab[i] = -1; q.Enqueue(i); }
        }
        Flood(px, w, h, thr, lab, q, -1);
        int id = 0;
        for (int i = 0; i < w * h; i++)
        {
            if (lab[i] != 0 || Alpha(px[i]) >= thr) continue;
            id++;
            lab[i] = id; q.Enqueue(i);
            sizes.Add(Flood(px, w, h, thr, lab, q, id) + 1);
        }
        return lab;
    }

    static int Flood(int[] px, int w, int h, int thr, int[] lab, Queue<int> q, int id)
    {
        int n = 0;
        while (q.Count > 0)
        {
            int i = q.Dequeue(), x = i % w, y = i / w;
            for (int k = 0; k < 4; k++)
            {
                int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                int j = ny * w + nx;
                if (lab[j] != 0 || Alpha(px[j]) >= thr) continue;
                lab[j] = id; q.Enqueue(j); n++;
            }
        }
        return n;
    }

    // 원본 시트에서 게임 픽셀 하나 몫(박스 평균) 색. 게임(512) = (원본 - 그림자 가운데) × scale + (256, 488)
    static int Sample(int[] sp, int sw, int sh, double scale, double shX, double shY, int x, int y)
    {
        double x0 = (x - 256.0) / scale + shX, x1 = (x + 1 - 256.0) / scale + shX;
        double y0 = (y - 488.0) / scale + shY, y1 = (y + 1 - 488.0) / scale + shY;
        double r = 0, g = 0, b = 0, n = 0;
        for (int sy = (int)Math.Floor(y0); sy < (int)Math.Ceiling(y1); sy++)
            for (int sx = (int)Math.Floor(x0); sx < (int)Math.Ceiling(x1); sx++)
            {
                if (sx < 0 || sy < 0 || sx >= sw || sy >= sh) continue;
                double wx = Math.Min(sx + 1, x1) - Math.Max(sx, x0), wy = Math.Min(sy + 1, y1) - Math.Max(sy, y0);
                double wt = wx * wy; if (wt <= 0) continue;
                int c = sp[sy * sw + sx];
                r += ((c >> 16) & 255) * wt; g += ((c >> 8) & 255) * wt; b += (c & 255) * wt; n += wt;
            }
        if (n <= 0) return 0;
        return unchecked((int)0xFF000000) | ((int)(r / n + .5) << 16) | ((int)(g / n + .5) << 8) | (int)(b / n + .5);
    }

    static bool[] Morph(bool[] m, int w, int h, int r, bool dilate)
    {
        var o = new bool[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool v = !dilate;
                for (int dy = -r; dy <= r && v != dilate; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        if (dx * dx + dy * dy > r * r) continue;
                        int nx = x + dx, ny = y + dy;
                        bool s = nx >= 0 && ny >= 0 && nx < w && ny < h && m[ny * w + nx];
                        if (dilate && s) { v = true; break; }
                        if (!dilate && !s) { v = false; break; }
                    }
                o[y * w + x] = v;
            }
        return o;
    }

    static int[] Load(string path, out int w, out int h)
    {
        using (var b = new Bitmap(path)) { w = b.Width; h = b.Height; return ReadArgb(b); }
    }

    static void Save(string path, int[] px, int w, int h)
    {
        using (var v = new Bitmap(w, h, PixelFormat.Format32bppArgb)) { WriteArgb(v, px); v.Save(path); }
    }

    // 구멍(minSize 이상)은 빨강, 그림은 불투명하게, 바깥은 회색. 큰 구멍 크기 목록
    public static string Check(string path, string visPath, int thr, int minSize)
    {
        int w, h; var px = Load(path, out w, out h);
        List<int> sizes; var lab = Label(px, w, h, thr, out sizes);
        var o = new int[w * h];
        for (int i = 0; i < o.Length; i++)
        {
            if (lab[i] > 0 && sizes[lab[i]] >= minSize) o[i] = unchecked((int)0xFFFF0000);
            else if (Alpha(px[i]) >= thr) o[i] = px[i] | unchecked((int)0xFF000000);
            else o[i] = unchecked((int)0xFF3C3C3C);
        }
        Save(visPath, o, w, h);
        var big = new List<string>();
        for (int k = 1; k < sizes.Count; k++) if (sizes[k] >= minSize) big.Add(sizes[k].ToString());
        return string.Join(",", big.ToArray());
    }

    // 고치기: ① 몸 안 구멍 중 원본이 어두운 곳(발굽 등) ② rects 안 닫힌 몸 모양 안 빈 곳(얼굴) ③ 칸 경계의 가는 이웃 조각 지움
    public static string Repair(string gamePath, string rgbPath, string outPath, double scale, double shX, double shY,
        double rangeX0, double rangeX1, int[] rects, int closeR, double darkLum)
    {
        int w, h, sw, sh;
        var px = Load(gamePath, out w, out h);
        var sp = Load(rgbPath, out sw, out sh);
        var fill = new bool[w * h];

        List<int> sizes; var lab = Label(px, w, h, 128, out sizes);
        var sum = new double[sizes.Count];
        for (int i = 0; i < w * h; i++) if (lab[i] > 0) sum[lab[i]] += Lum(Sample(sp, sw, sh, scale, shX, shY, i % w, i / w));
        int holeFill = 0;
        for (int i = 0; i < w * h; i++)
            if (lab[i] > 0 && sizes[lab[i]] >= 6 && sum[lab[i]] / sizes[lab[i]] < darkLum) { fill[i] = true; holeFill++; }

        int faceFill = 0;
        if (rects != null && rects.Length >= 4)
        {
            var m = new bool[w * h];
            for (int i = 0; i < w * h; i++) m[i] = Alpha(px[i]) >= 128;
            var closed = Morph(Morph(m, w, h, closeR, true), w, h, closeR, false);
            var cpx = new int[w * h];
            for (int i = 0; i < w * h; i++) cpx[i] = closed[i] ? unchecked((int)0xFF000000) : 0;
            List<int> cs; var cl = Label(cpx, w, h, 128, out cs);
            for (int k = 0; k + 3 < rects.Length; k += 4)
                for (int y = Math.Max(0, rects[k + 1]); y < Math.Min(h, rects[k + 3]); y++)
                    for (int x = Math.Max(0, rects[k]); x < Math.Min(w, rects[k + 2]); x++)
                    {
                        int i = y * w + x;
                        if (Alpha(px[i]) < 128 && (closed[i] || cl[i] > 0) && !fill[i]) { fill[i] = true; faceFill++; }
                    }
        }

        var grow = Morph(fill, w, h, 1, true);
        for (int i = 0; i < w * h; i++)
        {
            if (!grow[i]) continue;
            if (!fill[i] && Alpha(px[i]) < 8) continue;
            px[i] = Sample(sp, sw, sh, scale, shX, shY, i % w, i / w);
        }

        int g0 = (int)Math.Round((rangeX0 - shX) * scale + 256), g1 = (int)Math.Round((rangeX1 - shX) * scale + 256);
        var comp = new int[w * h]; var csz = new List<int> { 0 }; var cminx = new List<int> { 0 }; var cmaxx = new List<int> { 0 };
        var q = new Queue<int>();
        for (int i = 0; i < w * h; i++)
        {
            if (comp[i] != 0 || Alpha(px[i]) < 24) continue;
            int id = csz.Count; csz.Add(0); cminx.Add(w); cmaxx.Add(0);
            comp[i] = id; q.Enqueue(i);
            while (q.Count > 0)
            {
                int j = q.Dequeue(), x = j % w, y = j / w;
                csz[id]++; if (x < cminx[id]) cminx[id] = x; if (x > cmaxx[id]) cmaxx[id] = x;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    int n = ny * w + nx; if (comp[n] != 0 || Alpha(px[n]) < 24) continue;
                    comp[n] = id; q.Enqueue(n);
                }
            }
        }
        int main = 0; for (int k = 1; k < csz.Count; k++) if (csz[k] > main) main = csz[k];
        int removed = 0; var kill = new bool[csz.Count];
        for (int k = 1; k < csz.Count; k++)
            if (csz[k] < main * .03 && cmaxx[k] - cminx[k] <= StrayW && (cminx[k] <= g0 + 1 || cmaxx[k] >= g1 - 1)) kill[k] = true;
        for (int i = 0; i < w * h; i++) if (comp[i] > 0 && kill[comp[i]]) { px[i] = 0; removed++; }

        Save(outPath, px, w, h);
        return "hole " + holeFill + " face " + faceFill + " stray " + removed;
    }

    // 페인트 통: 씨앗에서 외곽선(원본 lum < 60 또는 게임 그림의 짙은 불투명 칸, BarR만큼 두껍게)에 막힐 때까지 번지며 투명 칸을 원본 색으로
    public static string Bucket(string gamePath, string rgbPath, string outPath, double scale, double shX, double shY,
        int[] seeds, int[] rect, double lineLum)
    {
        int w, h, sw, sh;
        var px = Load(gamePath, out w, out h);
        var sp = Load(rgbPath, out sw, out sh);
        var src = new int[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) src[y * w + x] = Sample(sp, sw, sh, scale, shX, shY, x, y);
        var barRaw = new bool[w * h];
        for (int i = 0; i < w * h; i++) barRaw[i] = Lum(src[i]) < 60 || (Alpha(px[i]) >= 128 && Lum(px[i]) < lineLum);
        var bar = Morph(barRaw, w, h, BarR, true);
        var seen = new bool[w * h]; var fill = new bool[w * h];
        var q = new Queue<int>();
        for (int k = 0; k + 1 < seeds.Length; k += 2) { int i = seeds[k + 1] * w + seeds[k]; seen[i] = true; q.Enqueue(i); }
        int n = 0;
        while (q.Count > 0)
        {
            int i = q.Dequeue(), x = i % w, y = i / w;
            if (Alpha(px[i]) < 128) { fill[i] = true; n++; }
            for (int k = 0; k < 4; k++)
            {
                int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (nx < rect[0] || ny < rect[1] || nx >= rect[2] || ny >= rect[3]) continue;
                int j = ny * w + nx;
                if (seen[j] || bar[j]) continue;
                seen[j] = true; q.Enqueue(j);
            }
        }
        var dbg = new int[w * h];
        for (int i = 0; i < w * h; i++)
            dbg[i] = fill[i] ? unchecked((int)0xFFFF0000) : bar[i] ? unchecked((int)0xFF000000) : (src[i] | unchecked((int)0xFF000000));
        Save(outPath + ".dbg.png", dbg, w, h);
        // 채운 곳을 BarR+1 넓혀 외곽선까지 붙인다 (외곽선 칸 자체는 불투명이라 그대로)
        var grow = Morph(fill, w, h, BarR + 1, true);
        for (int i = 0; i < w * h; i++)
            if (grow[i] && Alpha(px[i]) < 250 && (fill[i] || !barRaw[i] || Alpha(px[i]) >= 8)) px[i] = src[i];
        Save(outPath, px, w, h);
        return "bucket " + n;
    }

    // 확인용: 게임 좌표로 원본 RGB를 다시 그린 그림
    public static void SourceView(string rgbPath, string outPath, int w, int h, double scale, double shX, double shY)
    {
        int sw, sh; var sp = Load(rgbPath, out sw, out sh);
        var o = new int[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) o[y * w + x] = Sample(sp, sw, sh, scale, shX, shY, x, y) | unchecked((int)0xFF000000);
        Save(outPath, o, w, h);
    }
}
