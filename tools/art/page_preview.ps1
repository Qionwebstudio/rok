param([string]$root, [string]$page, [string]$dst)
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -Path (Join-Path $PSScriptRoot "page_preview.cs")
$res = Join-Path $root "Assets/Resources"
$d = Get-Content -Raw -Encoding UTF8 (Join-Path $res "Pages.json") | ConvertFrom-Json
$pi = @{}; (Get-Content -Raw -Encoding UTF8 (Join-Path $res "Art/ui/meta/pieces.json") | ConvertFrom-Json).pieces | % { $pi[$_.name] = $_ }
$pg = $d.pages | ? { $_.name -eq $page }
[PV]::Begin((Join-Path $res ("Art/ui/meta/" + $pg.bg + ".png")), (Join-Path $res "Fonts/jua.ttf"))
function V($o, $n, $def) { if ($null -ne $o.$n) { $o.$n } else { $def } }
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
        $fp = $nd.font
        if (-not $fp -and $t -match '[\u4e00-\u9fff]') { $fp = V $d 'hanjaFont' 'Fonts/hanja' }
        $fontFile = $null
        if ($fp) {
          foreach ($ext in @('.otf','.ttf')) { $candidate = Join-Path $res ($fp + $ext); if (Test-Path $candidate) { $fontFile = $candidate; break } }
        }
        [PV]::FontFile($fontFile)
        $cy = $y - ($py - 0.5) * $h
        [PV]::Text($t, $x + [double](V $nd 'tx' 0), $cy + [double](V $nd 'ty' 0), [double](V $nd 'size' 36) * 1.0, (V $nd 'color' $d.textColor), $nd.outline, $nd.align, [double](V $nd 'tw' $w))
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
