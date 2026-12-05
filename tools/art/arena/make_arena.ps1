# 원형 전장 만들기: arena.json 값으로 battlefield.png를 다시 합성하고 Layout.json의 길·자리 좌표를 맞춘다.
# 실행: make_arena.bat 두 번 누르기 (또는 powershell -ExecutionPolicy Bypass -File make_arena.ps1)
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = (Resolve-Path "$here/../../..").Path
$c = Get-Content "$here/arena.json" -Raw -Encoding utf8 | ConvertFrom-Json

$cp = New-Object CodeDom.Compiler.CompilerParameters
$cp.ReferencedAssemblies.Add('System.Drawing.dll') | Out-Null
$cp.CompilerOptions = '/unsafe'
Add-Type -Path "$here/ArenaCompose.cs" -CompilerParameters $cp

$out = "$root/rok/Assets/Resources/Art/field/battlefield.png"
$pieceOut = "$root/ArtConcepts/2026-12-05_전장합성"
$r = [ArenaCompose]::Run("$root/$($c.pieceDir)", $out, $pieceOut, $c.background, $c.arena, [string[]]$c.pedestals, [double[]]$c.pedestalSmallCircle,
  [double]$c.center[0], [double]$c.center[1], [double]$c.arenaRadius, [double]$c.innerScale, [double]$c.seatRadius, [double]$c.pedestalSize,
  [double[]]$c.seatDx, [double[]]$c.seatDy, [double[]]$c.seatSize, [double[]]$c.seatAngle)

# Layout.json: 숫자만 바꾸고 나머지 형식은 그대로 둔다
$lp = "$root/rok/Assets/Resources/Layout.json"
$t = [IO.File]::ReadAllText($lp)
function Set-Num($text, $key, $val) { [regex]::Replace($text, "(`"$key`":\s*)[-0-9.]+", "`${1}$val") }
$seats = (0..11 | ForEach-Object { "$([Math]::Round($r[$_ * 2])),$([Math]::Round($r[$_ * 2 + 1]))" }) -join ', '
$t = [regex]::Replace($t, '("seats":\s*)\[[^\]]*\]', "`${1}[$seats]")
$t = Set-Num $t 'pathCx' ([Math]::Round($c.center[0]))
$t = Set-Num $t 'pathCy' ([Math]::Round($c.center[1]))
$t = Set-Num $t 'pathRx' ([Math]::Round($r[24]))
$t = Set-Num $t 'pathRy' ([Math]::Round($r[24]))
$t = Set-Num $t 'arenaBottom' ([Math]::Round($r[25]))
$t = Set-Num $t 'levelOffset' ([Math]::Round($c.pedestalSize * 0.525))
[IO.File]::WriteAllText($lp, $t, (New-Object Text.UTF8Encoding $false))

Write-Host "전장 그림: $out"
Write-Host "자리 좌표: [$seats]"
Write-Host "길 반지름 $([Math]::Round($r[24])), 전장 아래끝 $([Math]::Round($r[25])) → Layout.json에 넣음"
