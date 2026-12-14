# 쓰는 법: page_preview.ps1 -root <Unity 프로젝트 폴더> -page home -dst out.png [-mode all|notext|textonly]
param([string]$root, [string]$page, [string]$dst, [string]$mode = "all")
Add-Type -AssemblyName System.Drawing
if (-not ("PV" -as [type])) { Add-Type -ReferencedAssemblies System.Drawing -Path (Join-Path $PSScriptRoot "page_preview.cs") }
$res = Join-Path $root "Assets/Resources"
$d = Get-Content -Raw -Encoding UTF8 (Join-Path $res "Pages.json") | ConvertFrom-Json
$pi = @{}; (Get-Content -Raw -Encoding UTF8 (Join-Path $res "Art/ui/meta/pieces.json") | ConvertFrom-Json).pieces | % { $pi[$_.name] = $_ }
$pg = $d.pages | ? { $_.name -eq $page }
$styles = @{}; if ($d.styles) { $d.styles | % { $styles[$_.name] = $_ } }
function FontPath($fp) { if (-not $fp) { return $null }; foreach ($ext in @('.otf','.ttf')) { $c = Join-Path $res ($fp + $ext); if (Test-Path $c) { return $c } }; $null }
[PV]::Mode = $mode
$baseFont = FontPath $d.font; if (-not $baseFont) { $baseFont = Join-Path $res "Fonts/jua.ttf" }
[PV]::Begin((Join-Path $res ("Art/ui/meta/" + $pg.bg + ".png")), $baseFont)
function V($o, $n, $def) { if ($null -ne $o.$n) { $o.$n } else { $def } }
# 글자 스타일용: 비었거나 0이면 다음 값으로 넘어간다 (게임의 nd.size > 0 ? ... 과 같음)
function S($o, $n, $def) { if ($null -ne $o -and $null -ne $o.$n -and "$($o.$n)" -ne '' -and "$($o.$n)" -ne '0') { $o.$n } else { $def } }
function Draw($nodes) {
  foreach ($nd in $nodes) {
    [PV]::Unclip()
    if ($nd.in) {
      $window = $pg.scrolls | Where-Object { $_.id -eq $nd.in } | Select-Object -First 1
      if ($window) { [PV]::Clip($window.x, $window.y, $window.w, $window.h) }
    }
    $n = [Math]::Max(1, (V $nd 'n' 1))
    for ($i = 0; $i -lt $n; $i++) {
      $pn = $nd.piece; if ($nd.pieces) { $pn = $nd.pieces[$i] }
      $f = $null; $sl = @(0,0,0,0)
      if ($pn) { $f = Join-Path $res ("Art/ui/meta/" + $pn + ".png"); if ($pi[$pn].slice) { $sl = $pi[$pn].slice } }
      elseif ($nd.sprites) { $f = Join-Path $res ($nd.sprites[$i] + ".png") }
      elseif ($nd.sprite) { $f = Join-Path $res ($nd.sprite + ".png") }
      $w = [double](V $nd 'w' 0); $h = [double](V $nd 'h' 0); $sc = [double](V $nd 'scale' 1)
      if ($f) {
        $im = [System.Drawing.Image]::FromFile($f); $iw = $im.Width; $ih = $im.Height; $im.Dispose()
        if ($w -le 0 -and $h -le 0) { $w = $iw * $sc; $h = $ih * $sc } elseif ($w -le 0) { $w = $h * $iw / $ih } elseif ($h -le 0) { $h = $w * $ih / $iw }
      }
      $x = [double](V $nd 'x' 0) + [double](V $nd 'dx' 0) * $i; $y = [double](V $nd 'y' 0) + [double](V $nd 'dy' 0) * $i
      $fill = [double](V $nd 'fill' 1); $fw = $w * $fill; $x -= ($w - $fw) / 2; $w = $fw
      $py = [double](V $nd 'py' 0.5); if (-not $f) { $py = 0.5 }
      if ($f) { [PV]::Img($f, $x, $y, $w, $h, $py, [bool](V $nd 'flip' $false), $sl[0], $sl[1], $sl[2], $sl[3]) }
      $t = $nd.text; if ($nd.texts) { $t = $nd.texts[$i] }
      if ($t) {
        # \uac8c\uc784(RokPages.Label)\uacfc \uac19\uc740 \uc21c\uc11c: \ub178\ub4dc \uac12 > \uc2a4\ud0c0\uc77c \uac12 > \uae30\ubcf8\uac12. \uae00\uaf34\uc740 \ub178\ub4dc > \ud55c\uc790 > \uc2a4\ud0c0\uc77c > \uae30\ubcf8
        $sn = S $nd 'style' $d.textStyle; $st = $null; if ($sn) { $st = $styles[$sn] }
        $fp = $nd.font
        if (-not $fp -and $t -match '[\u4e00-\u9fff]') { $fp = V $d 'hanjaFont' 'Fonts/hanja' }
        if (-not $fp -and $st) { $fp = $st.font }
        [PV]::FontFile((FontPath $fp))
        $cy = $y - ($py - 0.5) * $h
        $size = [double](S $nd 'size' (S $st 'size' 36))
        $col = S $nd 'color' (S $st 'color' $d.textColor)
        $ol = S $nd 'outline' (S $st 'outline' $null)
        $ow = [double](S $nd 'ow' (S $st 'ow' 0))
        $sh = S $st 'shadow' $null
        [PV]::Text($t, $x + [double](V $nd 'tx' 0), $cy + [double](V $nd 'ty' 0), $size, $col, $ol, $ow, $sh, [double](S $st 'sx' 0), [double](S $st 'sy' 0), $nd.align, [double](V $nd 'tw' $w))
      }
    }
  }
  [PV]::Unclip()
}
$drawnScrolls = @{}
foreach ($node in $pg.nodes) {
  $window = $null
  if ($node.in) { $window = $pg.scrolls | Where-Object { $_.id -eq $node.in } | Select-Object -First 1 }
  if (-not $window) { Draw @($node); continue }
  if ($drawnScrolls.ContainsKey($window.id)) { continue }
  $drawnScrolls[$window.id] = $true
  Draw @($pg.nodes | Where-Object { $_.in -eq $window.id })
  if ($window.track -and $window.thumb) {
    $barW = V $window 'barW' 16
    $ratio = [Math]::Min(1, $window.h / [Math]::Max($window.h, $window.contentH))
    Draw @([pscustomobject]@{piece=$window.track; x=$window.barX; y=$window.y; w=$barW; h=$window.h})
    Draw @([pscustomobject]@{piece=$window.thumb; x=$window.barX; y=($window.y-$window.h/2+$window.h*$ratio/2); w=$barW; h=($window.h*$ratio)})
  }
}
if ((V $pg 'top' $true)) { Draw @($d.top | ? { -not ($pg.bareTop -and $_.id -like 'topBar*') }) }
if ((V $pg 'nav' $true)) {
  $np = $page; if ($pg.navAs) { $np = $pg.navAs }
  $k = [Array]::IndexOf($d.navPages, $np)
  foreach ($nd in $d.nav) { if ($nd.id -eq 'navGlow') { if ($k -ge 0) { $nd.x = $d.navX[$k] } else { continue } } ; Draw @($nd) }
}
[PV]::End($dst)
