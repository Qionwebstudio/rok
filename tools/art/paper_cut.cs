using System; using System.Drawing; using System.Drawing.Imaging; using System.Runtime.InteropServices; using System.Collections.Generic; using System.Text;
// 종이 배경 시트에서 캐릭터를 떼어 내는 도구 (신수 5마리).
// 1) 종이색을 위치마다 2차식으로 맞춘다(가장자리로 갈수록 어두워지는 종이).
// 2) 종이와 같은 색이거나 종이를 어둡게 한 색(바닥 그림자)이면 "종이 같음".
// 3) 바깥에서 이어진 종이 같은 칸 + 안쪽에 갇힌 큰 종이 칸을 지운다.
// 4) 남은 덩어리를 칸 경계(x)로 5마리에 나누고, 같은 배율(1:1) 그대로 같은 크기 캔버스 가운데에 놓는다.
public static class C {
  static int W,H; static byte[] P; static double[][] coef=new double[3][];
  static void Load(string f){ var b=new Bitmap(f); W=b.Width; H=b.Height; var d=b.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb); P=new byte[W*H*4]; Marshal.Copy(d.Scan0,P,0,P.Length); b.UnlockBits(d); b.Dispose(); }
  static double Ch(int x,int y,int c){return P[(y*W+x)*4+2-c];} // c 0=R 1=G 2=B
  static double[] Terms(double x,double y){ x/=W; y/=H; return new[]{1,x,y,x*x,x*y,y*y}; }
  static double Paper(int x,int y,int c){ var t=Terms(x,y); double s=0; for(int k=0;k<6;k++) s+=coef[c][k]*t[k]; return s; }
  static double[] Solve(double[,] A,double[] b){ int n=b.Length; var M=new double[n,n+1]; for(int i=0;i<n;i++){for(int j=0;j<n;j++)M[i,j]=A[i,j];M[i,n]=b[i];}
    for(int i=0;i<n;i++){int p=i;for(int r=i+1;r<n;r++)if(Math.Abs(M[r,i])>Math.Abs(M[p,i]))p=r; for(int j=0;j<=n;j++){var t=M[i,j];M[i,j]=M[p,j];M[p,j]=t;}
      for(int r=0;r<n;r++){ if(r==i)continue; double f=M[r,i]/M[i,i]; for(int j=i;j<=n;j++)M[r,j]-=f*M[i,j]; } }
    var x=new double[n]; for(int i=0;i<n;i++)x[i]=M[i,n]/M[i,i]; return x; }
  static bool Sample(int x,int y,int[] gaps){ if(y<110||y>H-70)return true; foreach(var g in gaps) if(Math.Abs(x-g)<18) return true; return x<20||x>W-20; }
  static void Fit(int[] gaps){ for(int c=0;c<3;c++){ var A=new double[6,6]; var b=new double[6];
      for(int y=2;y<H-2;y+=4)for(int x=2;x<W-2;x+=4){ if(!Sample(x,y,gaps))continue; var t=Terms(x,y); double v=Ch(x,y,c); for(int i=0;i<6;i++){b[i]+=t[i]*v; for(int j=0;j<6;j++)A[i,j]+=t[i]*t[j];} }
      coef[c]=Solve(A,b);} }
  public static string Px(string src,string pts){ Load(src); var sb=new StringBuilder(); foreach(var p in pts.Split(';')){ var a=p.Split(','); int x=int.Parse(a[0]),y=int.Parse(a[1]); double r=Ch(x,y,0),g=Ch(x,y,1),b=Ch(x,y,2); double mx=Math.Max(r,Math.Max(g,b)),mn=Math.Min(r,Math.Min(g,b)); sb.Append(p+"="+r+"/"+g+"/"+b+" sat "+((mx-mn)/mx).ToString("0.00")+" lum "+(.3*r+.59*g+.11*b).ToString("0")+"  "); } return sb.ToString(); }
  // 종이 + 흰 번짐 섞임: I = P + t(255-P), 세 채널의 t가 같고 0~0.85
  public static double GlowMax=.85, GlowTol=.09;
  static bool GlowPaper(int x,int y){ double[] t=new double[3]; for(int c=0;c<3;c++){ double p=Paper(x,y,c); double den=Math.Max(18,255-p); t[c]=(Ch(x,y,c)-p)/den; }
    double s=0; int n=0; bool[] use=new bool[3]; for(int c=0;c<3;c++){ use[c]=255-Paper(x,y,c)>=25; if(use[c]){s+=t[c];n++;} else if(Ch(x,y,c)<Paper(x,y,c)-14) return false; }
    if(n==0) return false; double m=s/n; if(m<-.08||m>GlowMax) return false; for(int c=0;c<3;c++) if(use[c]&&Math.Abs(t[c]-m)>GlowTol) return false; return true; }
  public static double InkLum=100, SatMax=.64; public static string HoleIds=""; public static bool UseLoose=true;
  static bool BgLike(int x,int y){
    double r=Ch(x,y,0),g=Ch(x,y,1),b=Ch(x,y,2); double lum=.3*r+.59*g+.11*b; if(lum<InkLum) return false;
    double mx=Math.Max(r,Math.Max(g,b)), mn=Math.Min(r,Math.Min(g,b)); double sat=mx<=0?0:(mx-mn)/mx;
    if(sat<.12) return true;                         // 흰 번짐·회색빛 종이
    double h; if(mx==r) h=60*((g-b)/(mx-mn)); else if(mx==g) h=60*((b-r)/(mx-mn))+120; else h=60*((r-g)/(mx-mn))+240; if(h<0)h+=360;
    return h>=15 && h<=50 && sat<SatMax;              // 종이·그림자 갈색 계열 (금색은 더 진해서 빠짐)
  }
  // 종이 같음: 종이와 비슷하거나, 종이를 고르게 어둡게 한 색(그림자)
  static bool PaperLike(int x,int y,double tol,double minLum){
    double r0=Ch(x,y,0)/Paper(x,y,0), r1=Ch(x,y,1)/Paper(x,y,1), r2=Ch(x,y,2)/Paper(x,y,2);
    double m=(r0+r1+r2)/3; return m>minLum && m<1.07 && Math.Abs(r0-m)<tol && Math.Abs(r1-m)<tol && Math.Abs(r2-m)<tol; }
  public static string Run(string src,string outDir,string gapsCsv,string names,int canvas,double tol,double minLum,int holeMin){
    Load(src); var gp=gapsCsv.Split(','); var gaps=new int[gp.Length]; for(int i=0;i<gp.Length;i++)gaps[i]=int.Parse(gp[i]); Fit(gaps);
    var sb=new StringBuilder(); sb.AppendLine("종이 가운데 RGB "+(int)Paper(W/2,H/2,0)+","+(int)Paper(W/2,H/2,1)+","+(int)Paper(W/2,H/2,2)+" / 구석 "+(int)Paper(5,5,0)+","+(int)Paper(5,5,1)+","+(int)Paper(5,5,2));
    // 바깥에서 퍼지는 칸: 짙은 외곽선(먹)도, 진한 색(파랑·빨강·금)도 아닌 칸 = 종이·그림자·흰 번짐
    var like=new bool[W*H]; for(int y=0;y<H;y++)for(int x=0;x<W;x++) like[y*W+x]=BgLike(x,y);
    var strict=new bool[W*H]; for(int y=0;y<H;y++)for(int x=0;x<W;x++) strict[y*W+x]=PaperLike(x,y,tol,minLum)||GlowPaper(x,y);
    var bg=new bool[W*H]; var q=new Queue<int>();
    for(int x=0;x<W;x++){ if(like[x]){bg[x]=true;q.Enqueue(x);} int i2=(H-1)*W+x; if(like[i2]){bg[i2]=true;q.Enqueue(i2);} }
    for(int y=0;y<H;y++){ int i1=y*W; if(like[i1]&&!bg[i1]){bg[i1]=true;q.Enqueue(i1);} int i2=y*W+W-1; if(like[i2]&&!bg[i2]){bg[i2]=true;q.Enqueue(i2);} }
    Flood(q,like,bg);
    // 안에 갇힌 종이 칸: 크면 지운다
    var seen=new bool[W*H]; int holes=0; var holeList=new List<int[]>(); var keepHole=new int[W*H];
    for(int i=0;i<W*H;i++){ if(!(UseLoose?like[i]:strict[i])||bg[i]||seen[i])continue; var comp=new List<int>(); var qq=new Queue<int>(); qq.Enqueue(i); seen[i]=true;
      while(qq.Count>0){int k=qq.Dequeue(); comp.Add(k); int x=k%W,y=k/W; for(int d=0;d<4;d++){int nx=x+(d==0?1:d==1?-1:0), ny=y+(d==2?1:d==3?-1:0); if(nx<0||ny<0||nx>=W||ny>=H)continue; int n=ny*W+nx; if((UseLoose?like[n]:strict[n])&&!bg[n]&&!seen[n]){seen[n]=true;qq.Enqueue(n);}}}
      if(comp.Count>=holeMin){ holes++; int hx0=W,hx1=0,hy0=H,hy1=0; foreach(var k in comp){int x=k%W,y=k/W; if(x<hx0)hx0=x;if(x>hx1)hx1=x;if(y<hy0)hy0=y;if(y>hy1)hy1=y;}
        holeList.Add(new int[]{hx0,hy0,hx1,hy1,comp.Count}); bool del=HoleIds=="all"||(","+HoleIds+",").Contains(","+(holes)+",");
        if(del) foreach(var k in comp)bg[k]=true; else foreach(var k in comp) keepHole[k]=holes; } }
    // 구멍 번호 지도
    { var hb=new Bitmap(src); using(var g=Graphics.FromImage(hb)){ var f=new Font("Arial",16,FontStyle.Bold);
        for(int i=0;i<W*H;i++) if(keepHole[i]>0 && (i%W+i/W)%2==0) hb.SetPixel(i%W,i/W,Color.Magenta);
        for(int i=0;i<holeList.Count;i++){ var h=holeList[i]; g.FillRectangle(Brushes.White,(h[0]+h[2])/2-10,(h[1]+h[3])/2-10,26,20); g.DrawString((i+1).ToString(),f,Brushes.Blue,(h[0]+h[2])/2-10,(h[1]+h[3])/2-10); } }
      hb.Save(outDir+"\\구멍번호.png",ImageFormat.Png); hb.Dispose(); }
    sb.AppendLine("갇힌 종이 칸 지움 "+holes);
    // 가장자리 30px는 모두 배경(종이 테두리), 아주 작은 점(25px 미만)도 지운다
    for(int y=0;y<H;y++)for(int x=0;x<W;x++) if(x<30||y<30||x>=W-30||y>=H-30) bg[y*W+x]=true;
    { var sn=new bool[W*H]; for(int i=0;i<W*H;i++){ if(bg[i]||sn[i])continue; var comp=new List<int>(); var qq=new Queue<int>(); qq.Enqueue(i); sn[i]=true;
        while(qq.Count>0){int k=qq.Dequeue(); comp.Add(k); int x=k%W,y=k/W; for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int nx=x+dx,ny=y+dy; if(nx<0||ny<0||nx>=W||ny>=H)continue; int n=ny*W+nx; if(!bg[n]&&!sn[n]){sn[n]=true;qq.Enqueue(n);}}}
        if(comp.Count<25) foreach(var k in comp) bg[k]=true; } }
    // 투명 시트 저장 + 5마리 나누기
    var nm=names.Split(','); int n5=nm.Length; var bounds=new int[n5+1]; bounds[0]=0; bounds[n5]=W; for(int i=0;i<gaps.Length;i++)bounds[i+1]=gaps[i];
    var outP=new byte[W*H*4];
    for(int y=0;y<H;y++)for(int x=0;x<W;x++){ int i=y*W+x; if(bg[i])continue; int a=255;
      // 가장자리 한 칸은 반투명(계단 줄이기)
      if((x>0&&bg[i-1])||(x<W-1&&bg[i+1])||(y>0&&bg[i-W])||(y<H-1&&bg[i+W])) a=150;
      for(int c=0;c<3;c++) outP[i*4+c]=P[i*4+c]; outP[i*4+3]=(byte)a; }
    Save(outDir+"\\투명시트.png",outP,W,H);
    for(int s=0;s<n5;s++){
      int x0=W,x1=-1,y0=H,y1=-1; for(int y=0;y<H;y++)for(int x=bounds[s];x<bounds[s+1];x++){ if(outP[(y*W+x)*4+3]==0)continue; if(x<x0)x0=x;if(x>x1)x1=x;if(y<y0)y0=y;if(y>y1)y1=y; }
      int bw=x1-x0+1,bh=y1-y0+1; sb.AppendLine(nm[s]+" 범위 x "+x0+"~"+x1+" y "+y0+"~"+y1+" ("+bw+"x"+bh+")");
      var cv=new byte[canvas*canvas*4]; int ox=(canvas-bw)/2-x0, oy=(canvas-bh)/2-y0;
      for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){ int cx=x+ox,cy=y+oy; if(cx<0||cy<0||cx>=canvas||cy>=canvas)continue; for(int c=0;c<4;c++) cv[(cy*canvas+cx)*4+c]=outP[(y*W+x)*4+c]; }
      Save(outDir+"\\"+nm[s]+".png",cv,canvas,canvas); }
    return sb.ToString(); }
  static void Flood(Queue<int> q,bool[] like,bool[] bg){ while(q.Count>0){int k=q.Dequeue(); int x=k%W,y=k/W; for(int d=0;d<4;d++){int nx=x+(d==0?1:d==1?-1:0), ny=y+(d==2?1:d==3?-1:0); if(nx<0||ny<0||nx>=W||ny>=H)continue; int n=ny*W+nx; if(like[n]&&!bg[n]){bg[n]=true;q.Enqueue(n);}}} }
  static void Save(string f,byte[] p,int w,int h){ var b=new Bitmap(w,h,PixelFormat.Format32bppArgb); var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb); Marshal.Copy(p,0,d.Scan0,p.Length); b.UnlockBits(d); b.Save(f,ImageFormat.Png); b.Dispose(); }
  public static void OnGreen(string src,string dst,double scale){ var im=Image.FromFile(src); int w=(int)(im.Width*scale),h=(int)(im.Height*scale); var b=new Bitmap(w,h); using(var g=Graphics.FromImage(b)){ g.Clear(Color.FromArgb(62,96,52)); g.DrawImage(im,0,0,w,h);} im.Dispose(); b.Save(dst,ImageFormat.Png); b.Dispose(); }
  // 확인용: 어두운 초록 위에 나란히
  public static void Sheet(string dir,string names,int canvas,string dst){ var nm=names.Split(','); var b=new Bitmap(canvas*nm.Length+(nm.Length+1)*10,canvas+20); using(var g=Graphics.FromImage(b)){ g.Clear(Color.FromArgb(62,96,52)); var pen=new Pen(Color.Yellow,1);
      for(int i=0;i<nm.Length;i++){ var im=Image.FromFile(dir+"\\"+nm[i]+".png"); int x=10+i*(canvas+10); g.DrawImage(im,x,10,canvas,canvas); g.DrawRectangle(pen,x,10,canvas-1,canvas-1); im.Dispose(); } } b.Save(dst,ImageFormat.Png); b.Dispose(); }
}




