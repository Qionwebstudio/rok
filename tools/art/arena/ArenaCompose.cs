using System; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
// 원형 전장 합성: 초원 배경 + 원형 전장(가운데 고리만 줄임) + 좌우 대칭 오행 받침대 12개 → 1080×1920
// 값은 arena.json에서 받는다(make_arena.ps1이 읽어 넘김).
public static class ArenaCompose {
  const int W = 1080, H = 1920;
  // 받침대 순서(파일·측정값 배열 순서): 0 나무 1 불 2 흙 3 쇠 4 물. 자리(子부터 시계 방향)의 오행:
  static readonly int[] SeatElement = { 4, 2, 0, 0, 2, 1, 1, 2, 3, 3, 2, 4 };

  // 반환: 자리 12곳 받침대 윗면 가운데 x,y (24개) + 길 반지름 + 전장 아래끝
  public static double[] Run(string pieceDir, string outPath, string pieceOutDir,
      string bgFile, string arenaFile, string[] pedFiles, double[] pedSmall,
      double cx, double cy, double rimR, double inner, double seatR, double pedSize,
      double[] seatDx, double[] seatDy, double[] seatSize, double[] seatAngle) {
    var bg = new Bitmap(pieceDir + "/" + bgFile);
    var arena = new Bitmap(pieceDir + "/" + arenaFile);
    var outB = new Bitmap(W, H, PixelFormat.Format32bppArgb);
    var g = Graphics.FromImage(outB);
    g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.SmoothingMode = SmoothingMode.AntiAlias;
    g.DrawImage(bg, 0, 0, W, H);
    // 원형 전장 그림 측정값: 가운데 (626,615), 원판 가장자리 반지름 565, 길 가운데 반지름 310, 아래 장식 끝 601
    double ax = 626, ay = 615, s = rimR / 565.0;
    DrawAt(g, arena, cx, cy, ax, ay, s * inner);           // 줄인 전체(가운데 고리 + 둘레 크림 띠)
    DrawAt(g, Hole(arena, ax, ay), cx, cy, ax, ay, s);     // 원래 크기의 바깥 띠·테두리만
    // 받침대: 작은 원 가운데 세로선 기준 좌우 대칭, 크기 기준 D = 금테 꼭대기 ~ 작은 원 가운데
    var ped = new Bitmap[5]; var anchor = new double[5, 3];
    string[] names = { "나무", "불", "흙", "쇠", "물" };
    for (int e = 0; e < 5; e++) {
      int axis = (int)Math.Round(pedSmall[e * 2]);
      ped[e] = Mirror(new Bitmap(pieceDir + "/" + pedFiles[e]), axis);
      int top = 0; while (ped[e].GetPixel(axis, top).A < 200) top++;
      double D = pedSmall[e * 2 + 1] - top;
      anchor[e, 0] = axis; anchor[e, 1] = top + 0.475 * D; anchor[e, 2] = D;
      if (pieceOutDir != null) ped[e].Save(pieceOutDir + "/조각-받침대-좌우대칭-" + names[e] + ".png", ImageFormat.Png);
    }
    var res = new double[26];
    for (int i = 0; i < 12; i++) {
      double a = (i * 30 + seatAngle[i]) * Math.PI / 180;
      res[i * 2] = cx + seatR * Math.Sin(a) + seatDx[i];
      res[i * 2 + 1] = cy - seatR * Math.Cos(a) + seatDy[i];
    }
    int[] order = { 0, 1, 11, 2, 10, 3, 9, 4, 8, 5, 7, 6 }; // 위에서 아래로 그림
    foreach (int i in order) { int e = SeatElement[i]; DrawAt(g, ped[e], res[i * 2], res[i * 2 + 1], anchor[e, 0], anchor[e, 1], pedSize * seatSize[i] / anchor[e, 2]); }
    g.Dispose(); outB.Save(outPath, ImageFormat.Png);
    res[24] = 310 * s * inner;
    res[25] = cy + 601 * s;
    return res;
  }
  // 반지름 380 안쪽을 부드럽게 비움
  static Bitmap Hole(Bitmap src, double ax, double ay) {
    var b = src.Clone(new Rectangle(0, 0, src.Width, src.Height), PixelFormat.Format32bppArgb);
    var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
    unsafe { byte* p = (byte*)d.Scan0; for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) {
      double r = Math.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay)); double f = Math.Min(1, Math.Max(0, (r - 372) / 24.0)); f = f * f * (3 - 2 * f);
      byte* q = p + y * d.Stride + x * 4; q[3] = (byte)(q[3] * f); } }
    b.UnlockBits(d); return b;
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
