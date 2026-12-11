Add-Type -AssemblyName System.Drawing

$source = (Get-Location).Path + '/ArtConcepts/2026-12-11_화면별페이지 시안'
$target = (Get-Location).Path + '/rok/Assets/Resources/Art/ui/pages'
$screens = @{
  home = '천명록 황금 궁정 홈-1.png'
  traits = '천명록 물쥐의 수호동물 특성-2.png'
  element = '천명록 오행 특성_ 물결의 힘-3.png'
  shop = '천명록 상점의 성장 재료 장터-4.png'
  onboarding = '천명록의 첫 운명 기록-5.png'
  map = '푸른 숲 제2장 2-4 지도-6.png'
  journey = '푸른 숲 여정 기록-7.png'
  element_alt = '오행 특성 화면의 황금 두루마리-8.png'
}

# 화면 좌표는 원본 941×1672 기준. 같은 이름의 PNG를 개별 교체할 수 있다.
$parts = @'
shared|home|top_bar|0|0|941|91|rect
shared|home|heart_icon|244|22|52|47|ellipse
shared|home|coin_icon|459|21|52|50|ellipse
shared|home|essence_icon|688|19|46|51|ellipse
shared|home|settings_icon|854|17|63|64|ellipse
shared|home|nav_home|61|1494|204|141|round
shared|home|nav_traits|274|1494|200|141|round
shared|home|nav_map|489|1494|199|141|round
shared|home|nav_shop|689|1490|205|145|round
home|home|title_board|214|79|497|155|round
home|home|hero_mouse|309|447|303|340|ellipse
home|home|companion_ox|163|632|187|152|ellipse
home|home|companion_tiger|620|637|188|151|ellipse
home|home|companion_dragon|131|784|227|189|ellipse
home|home|companion_sheep|628|786|185|174|ellipse
home|home|battle_button|143|1067|662|187|round
home|home|chapter_button|203|954|535|122|round
home|home|mail_button|15|309|143|146|round
home|home|quest_button|786|308|137|145|round
traits|traits|title_board|234|72|467|142|round
traits|traits|animal_card_rat|57|222|126|146|round
traits|traits|animal_card_ox|188|222|126|146|round
traits|traits|animal_card_tiger|319|222|126|146|round
traits|traits|animal_card_rabbit|450|222|126|146|round
traits|traits|animal_card_dragon|581|222|126|146|round
traits|traits|animal_card_snake|712|222|126|146|round
traits|traits|animal_card_horse|57|373|126|146|round
traits|traits|animal_card_goat|188|373|126|146|round
traits|traits|animal_card_monkey|319|373|126|146|round
traits|traits|animal_card_rooster|450|373|126|146|round
traits|traits|animal_card_dog|581|373|126|146|round
traits|traits|animal_card_pig|712|373|126|146|round
traits|traits|hero_rat|258|524|422|325|ellipse
traits|traits|stat_attack|35|864|280|90|round
traits|traits|stat_health|327|864|285|90|round
traits|traits|stat_speed|625|864|282|90|round
traits|traits|skill_fang|76|994|807|80|round
traits|traits|skill_water|76|1078|807|79|round
traits|traits|skill_strength|76|1159|807|80|round
traits|traits|upgrade_button|588|1291|282|105|round
element|element|title_board|235|80|475|148|round
element|element|tab_all|65|236|159|91|round
element|element|tab_wood|225|236|129|91|round
element|element|tab_fire|354|236|129|91|round
element|element|tab_earth|483|236|129|91|round
element|element|tab_metal|612|236|129|91|round
element|element|tab_water|741|236|140|91|round
element|element|element_wheel|39|324|856|681|ellipse
element|element|detail_panel|21|1055|902|404|round
element|element|water_emblem|71|1105|170|174|ellipse
element|element|reset_button|43|1300|216|113|round
element|element|upgrade_button|568|1272|335|150|round
shop|shop|title_board|239|85|438|150|round
shop|shop|tab_featured|51|236|217|91|round
shop|shop|tab_currency|271|236|218|91|round
shop|shop|tab_growth|492|236|217|91|round
shop|shop|tab_decor|711|236|208|91|round
shop|shop|featured_panel|18|333|906|353|round
shop|shop|featured_chest|185|411|234|173|round
shop|shop|featured_buy|476|582|273|94|round
shop|shop|material_water|60|779|398|228|round
shop|shop|material_wood|482|779|398|228|round
shop|shop|material_fire|60|1014|398|229|round
shop|shop|material_earth|482|1014|398|229|round
shop|shop|gift_panel|24|1290|893|158|round
onboarding|onboarding|title_board|204|55|494|240|round
onboarding|onboarding|form_panel|19|297|904|558|round
onboarding|onboarding|name_field|285|401|570|62|round
onboarding|onboarding|year_field|285|469|188|66|round
onboarding|onboarding|month_field|487|469|177|66|round
onboarding|onboarding|day_field|672|469|181|66|round
onboarding|onboarding|region_field|287|686|401|62|round
onboarding|onboarding|preview_panel|19|906|904|430|round
onboarding|onboarding|pillar_card|100|995|180|236|round
onboarding|onboarding|confirm_button|143|1344|660|151|round
onboarding|onboarding|later_button|300|1485|352|79|round
map|map|title_board|268|88|430|154|round
map|map|stage_2_1|101|723|119|126|ellipse
map|map|stage_2_2|281|699|120|129|ellipse
map|map|stage_2_3|450|695|121|130|ellipse
map|map|stage_2_4|572|660|155|145|ellipse
map|map|stage_2_5|562|524|139|115|ellipse
map|map|stage_2_6|345|494|137|114|ellipse
map|map|stage_2_7|197|414|138|112|ellipse
map|map|stage_2_8|361|351|132|108|ellipse
map|map|stage_2_9|526|342|132|108|ellipse
map|map|stage_2_10|698|286|181|141|round
map|map|reward_chest|443|614|116|101|round
map|map|detail_book|15|947|909|524|round
map|map|challenge_button|230|1334|486|136|round
journey|journey|title_board|236|79|470|124|round
journey|journey|chapter_illustration|27|171|887|337|round
journey|journey|stage_grid|17|578|907|608|round
journey|journey|stage_card_open|91|635|261|114|round
journey|journey|stage_card_selected|90|749|263|116|round
journey|journey|stage_card_locked|355|749|263|116|round
journey|journey|boss_card|67|995|814|164|round
journey|journey|reward_track|18|1190|906|125|round
journey|journey|battle_button|578|1321|327|137|round
element_alt|element_alt|title_board|215|79|495|156|round
element_alt|element_alt|element_wheel|38|323|858|681|ellipse
element_alt|element_alt|detail_panel|20|1055|903|404|round
'@ -split "`n"

foreach ($line in $parts) {
  $f = $line.Trim().Split('|')
  if ($f.Count -ne 8) { continue }
  $category,$screen,$name,$x,$y,$w,$h,$shape = $f
  $src = Join-Path $source $screens[$screen]
  $dir = Join-Path $target $category
  New-Item -ItemType Directory -Path $dir -Force | Out-Null
  $dst = Join-Path $dir ($name + '.png')
  $image = [System.Drawing.Bitmap]::FromFile($src)
  $crop = New-Object System.Drawing.Bitmap([int]$w,[int]$h,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($crop)
  $g.Clear([System.Drawing.Color]::Transparent)
  if ($shape -eq 'ellipse') {
    $g.SetClip((New-Object System.Drawing.Rectangle(0,0,[int]$w,[int]$h)))
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddEllipse(0,0,[int]$w,[int]$h)
    $g.SetClip($path)
    $path.Dispose()
  } elseif ($shape -eq 'round') {
    $radius = [Math]::Min(22,[Math]::Min([int]$w,[int]$h)/5)
    $d = $radius*2
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc(0,0,$d,$d,180,90); $path.AddArc([int]$w-$d,0,$d,$d,270,90)
    $path.AddArc([int]$w-$d,[int]$h-$d,$d,$d,0,90); $path.AddArc(0,[int]$h-$d,$d,$d,90,90)
    $path.CloseFigure(); $g.SetClip($path); $path.Dispose()
  }
  $g.DrawImage($image,(New-Object System.Drawing.Rectangle(0,0,[int]$w,[int]$h)),(New-Object System.Drawing.Rectangle([int]$x,[int]$y,[int]$w,[int]$h)),[System.Drawing.GraphicsUnit]::Pixel)
  $crop.Save($dst,[System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $crop.Dispose(); $image.Dispose()
}

$files = @(Get-ChildItem $target -Recurse -Filter *.png | Sort-Object FullName)
$preview = New-Object System.Drawing.Bitmap(1200,([int][Math]::Ceiling($files.Count/8)*124),[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$pg = [System.Drawing.Graphics]::FromImage($preview)
$pg.Clear([System.Drawing.Color]::FromArgb(42,46,38))
$font = New-Object System.Drawing.Font('Arial',8)
$brush = [System.Drawing.Brushes]::White
for ($n=0; $n -lt $files.Count; $n++) {
  $col=$n%8; $row=[int][Math]::Floor($n/8)
  $item=[System.Drawing.Image]::FromFile($files[$n].FullName)
  $scale=[Math]::Min(140/$item.Width,95/$item.Height)
  $dw=[int]($item.Width*$scale); $dh=[int]($item.Height*$scale)
  $pg.DrawImage($item,(New-Object System.Drawing.Rectangle(($col*150+[int]((150-$dw)/2)),($row*124),$dw,$dh)))
  $pg.DrawString(($files[$n].Directory.Name+'/'+$files[$n].BaseName),$font,$brush,($col*150+3),($row*124+98))
  $item.Dispose()
}
$preview.Save((Join-Path $source '확인용-페이지에셋-분리모음.png'),[System.Drawing.Imaging.ImageFormat]::Png)
$font.Dispose(); $pg.Dispose(); $preview.Dispose()
