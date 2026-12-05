using System; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
// 원형 전장 합성: 초원 배경 + 원형 전장(가운데 고리만 조금 줄임) + 오행 받침대 12개 → 1080×1920
public static class Compose2 {
  const int W = 1080, H = 1920;
  public static string Run(string dir, string outPath, double cx, double cy, double rimR, double inner, double seatR, double diskR) {
    var bg = new Bitmap(dir + "/밝은 라임그린 카툰 초원 배경-2.png");
    var arena = new Bitmap(dir + "/황금 테두리 원형 몬스터 전장-1.png");
    var outB = new Bitmap(W, H, PixelFormat.Format32bppArgb);
    var g = Graphics.FromImage(outB);
    g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.SmoothingMode = SmoothingMode.AntiAlias;
    g.DrawImage(bg, 0, 0, W, H);
    // 전장 그림: 가운데 (626,615), 원판 가장자리 반지름 565
    double ax = 626, ay = 615, s = rimR / 565.0;
    // A: 전체를 inner배로 줄여 그림(가운데 고리 + 그 둘레 크림 띠)
    DrawAt(g, arena, cx, cy, ax, ay, s * inner);
    // B: 원래 크기, 반지름 380 안쪽은 부드럽게 비움 → 바깥 띠·테두리만 덮음
    var hole = (Bitmap)arena.Clone(new Rectangle(0, 0, arena.Width, arena.Height), PixelFormat.Format32bppArgb);
    var bd = hole.LockBits(new Rectangle(0, 0, hole.Width, hole.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
    unsafe { byte* p = (byte*)bd.Scan0; for (int y = 0; y < hole.Height; y++) for (int x = 0; x < hole.Width; x++) {
      double r = Math.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay)); double f = Math.Min(1, Math.Max(0, (r - 372) / 24.0)); f = f * f * (3 - 2 * f);
      byte* q = p + y * bd.Stride + x * 4; q[3] = (byte)(q[3] * f); } }
    hole.UnlockBits(bd);
    DrawAt(g, hole, cx, cy, ax, ay, s);
    // 받침대: 子부터 시계 방향. 0 목 1 화 2 토 3 금 4 수
    string[] files = { "초록 덩굴 원소 받침대-3.png", "붉은 불꽃 원소 받침대-4.png", "은회색 대지 원소 받침대-5.png", "황금 금속 원소 받침대-7.png", "푸른 물결 원소 받침대-6.png" };
    // 작은 원 가운데(측정값). 세로 축 = 작은 원 가운데 x, 크기 기준 D = 금테 꼭대기 ~ 작은 원 가운데
    double[,] small = { { 615.6, 930.1 }, { 620.6, 883.1 }, { 618.9, 907.1 }, { 617.0, 932.7 }, { 614.9, 923.4 } };
    int[] el = { 4, 2, 0, 0, 2, 1, 1, 2, 3, 3, 2, 4 };
    var ped = new Bitmap[5]; var disk = new double[5, 3];
    for (int e = 0; e < 5; e++) {
      int axis = (int)Math.Round(small[e, 0]);
      ped[e] = Mirror(new Bitmap(dir + "/" + files[e]), axis);
      int top = 0; while (ped[e].GetPixel(axis, top).A < 200) top++;
      double D = small[e, 1] - top;
      disk[e, 0] = axis; disk[e, 1] = top + 0.475 * D; disk[e, 2] = D; // 기준점 = 큰 원 가운데쯤
      ped[e].Save(dir + "/../2026-12-05_전장합성/조각-받침대-좌우대칭-" + new[]{"나무","불","흙","쇠","물"}[e] + ".png", ImageFormat.Png);
    }
    var seats = new System.Text.StringBuilder();
    int[] order = { 0, 1, 11, 2, 10, 3, 9, 4, 8, 5, 7, 6 }; // 위에서 아래로
    var pos = new double[24];
    for (int i = 0; i < 12; i++) { double a = i * Math.PI / 6; pos[i * 2] = cx + seatR * Math.Sin(a); pos[i * 2 + 1] = cy - seatR * Math.Cos(a); }
    foreach (int i in order) { int e = el[i]; DrawAt(g, ped[e], pos[i * 2], pos[i * 2 + 1], disk[e, 0], disk[e, 1], diskR / disk[e, 2]); }
    for (int i = 0; i < 12; i++) seats.Append((i > 0 ? ", " : "") + Math.Round(pos[i * 2]) + "," + Math.Round(pos[i * 2 + 1]));
    g.Dispose(); outB.Save(outPath, ImageFormat.Png);
    return "seats [" + seats + "]  pathR " + (310 * s * inner).ToString("F1") + "  ringOuter " + (366 * s * inner).ToString("F0") + " ringInner " + (252 * s * inner).ToString("F0") + "  arenaBottom " + (cy + 601 * s).ToString("F0");
  }
  // 왼쪽 절반을 축(x=axis) 기준으로 오른쪽에 뒤집어 붙여 좌우 대칭으로
  static Bitmap Mirror(Bitmap src, int axis) {
    var b = src.Clone(new Rectangle(0, 0, src.Width, src.Height), PixelFormat.Format32bppArgb); src.Dispose();
    var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
    unsafe { byte* p = (byte*)d.Scan0; for (int y = 0; y < b.Height; y++) { uint* row = (uint*)(p + y * d.Stride);
      for (int x = axis + 1; x < b.Width; x++) { int sx = 2 * axis - x; row[x] = sx >= 0 ? row[sx] : 0u; } } }
    b.UnlockBits(d); return b;
  }
  static void DrawAt(Graphics g, Bitmap b, double cx, double cy, double ax, double ay, double k) {
    g.DrawImage(b, new RectangleF((float)(cx - ax * k), (float)(cy - ay * k), (float)(b.Width * k), (float)(b.Height * k)));
  }
}
