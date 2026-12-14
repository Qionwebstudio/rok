# 그림 분리·측정 도구

AGENTS.md "그림 분리·연결 기준"을 지키려고 쓰는 도구다. Windows PowerShell에서 System.Drawing으로 실행한다(C# 5 문법만, `=>` 멤버 금지).

```powershell
Add-Type -Path tools/art/Splitter.cs -ReferencedAssemblies System.Drawing
Add-Type -Path tools/art/Sheet.cs -ReferencedAssemblies System.Drawing
```

- `Splitter.Report(path, alphaMin, dilate, minArea)`: 투명 합본에서 붙은 덩어리(캐릭터) 수와 넓이를 센다. 마리 수와 다르면 alphaMin·dilate를 바꿔 다시 잰다.
- `Splitter.Split(path, outDir, prefix, alphaMin, dilate, minArea, rows, maxSide)`: 덩어리를 행 우선(왼쪽 위부터)으로 잘라, 합본마다 같은 캔버스·가로 가운데·발끝 아래 맞춤·여백 6px로 저장한다.
- `Sheet.Bands(path)`: 시트 전체의 가로줄 투영으로 내용 있는 띠(실제 줄 위치)를 찾는다. 줄 간격이 칸 높이와 다른지 확인한다.
- `Sheet.Columns(path, y0, y1)`: 한 줄 안의 실제 칸 가로 위치를 찾는다.
- `Repack.Run(src, dst, bottoms, cols, cellW, cellH, above, below, baseY, shiftX, frames)`: 줄마다 실제 바닥선(bottoms)을 기준으로 잘라 정확한 칸에 바닥 y=baseY, 가로 shiftX로 다시 놓는다.

장면별 위아래 범위 측정은 AGENTS.md 기준 5의 숫자 비교에 쓴다(원본 시트와 ±2px).

## 원형 전장 만들기 (`arena/`)

`arena/arena.json`의 숫자(전장 가운데·크기, 받침대 거리·크기, 자리마다 옮기기·크기·각도)를 고치고 `arena/make_arena.bat`을 두 번 누르면, `ArtConcepts/2026-12-04_원형전장시안/` 조각으로 `Resources/Art/field/battlefield.png`(1080×1920)를 다시 합성하고 `Layout.json`의 길·자리·전장 아래끝·레벨 글자 위치를 맞춘다. 받침대는 작은 원 세로선 기준 좌우 대칭, 돌리지 않는다.

(2026-12-05) 게임은 이제 전장을 조각으로 그린다(`Resources/Art/field/meadow·arena·arena_outer·pedestal_*`). 배치는 Unity에서 직접 조절하는 것이 기본이고(AGENTS.md 화면 항목), 이 도구가 만드는 `battlefield.png`는 게임에서 쓰지 않는다(한 장짜리 확인용).
- `paper_cut.cs` + `paper_cut_run.ps1`(2026-12-12, 신수 5마리): 투명도 없는 종이 배경 시트에서 캐릭터 떼기. 종이색을 위치마다 2차식으로 맞추고, 짙은 외곽선·진한 색을 벽으로 바깥 종이·그림자·흰 번짐을 지운 뒤, 안에 갇힌 종이 칸은 `구멍번호.png`를 보고 번호(`[C]::HoleIds`)로 골라 지운다. 칸 경계 x로 나눠 같은 배율(1:1) 그대로 같은 크기 캔버스 가운데에. 예: `powershell -File tools/art/paper_cut_run.ps1 "[C]::HoleIds='1,2'; [C]::Run(src,outDir,'445,870,1300,1745','a,b,c,d,e',440,0.06,0.45,600)"`
- `piece_clean.cs`(2026-12-12, 페이지 조각): `[C]::Report(폴더)`로 그림마다 떨어진 덩어리를 세고, `[C]::Clean(파일, 0.4, 12, true)`로 큰 덩어리의 40% 미만이면서 가장자리에 닿거나 12px 넘게 떨어진 덩어리를 지운다. `[C]::Trim(파일, 4)`는 투명 여백을 4px만 남기고 자른다(9-slice 값은 잘라 낸 만큼 빼서 `pieces.json`에). `[C]::Edges`로 가장자리 잘림을 찾는다.
- `page_preview.cs` + `page_preview.ps1`(2026-12-12): Unity 없이 `Pages.json` 한 페이지를 1080×1920 그림으로 합성(9-slice·주아체 글자 포함). 예: `powershell -File tools/art/page_preview.ps1 <rok 폴더> home out.png`

## hole_fix.cs (2026-12-12)
동물 그림 구멍 고치기. PowerShell `Add-Type -Path tools/art/hole_fix.cs -ReferencedAssemblies System.Drawing` 뒤 `[Holes]::Check`(몸 안 구멍 빨강 표시) · `[Holes]::Repair`(어두운 구멍 채움·칸 경계 이웃 조각 지움) · `[Holes]::Bucket`(씨앗에서 외곽선까지 원본 색으로 채움, BarR = 외곽선 두께 보강). 좌표는 `측정값.json`(common_scale·shadow_center)으로 원본 시트와 맞춘다.

## 페이지 시안 맞춤 (2026-12-14, AGENTS.md "바깥 페이지 시안 맞춤 기준")
파이썬 도구는 numpy·opencv-python-headless·Pillow가 필요하다(`python -m pip install numpy opencv-python-headless pillow`). 저장소 루트에서 `python -I`로 실행한다.
- `page_refs.json`: 페이지마다 정답 시안 경로, "제외"(시안에 없는데 사용자 결정으로 더한 요소 이름).
- `page_check.py <페이지|all> [--fix] [--map]`: 미리보기와 시안을 요소마다 비교한다. 그림 요소는 배율 0.8~1.25·위치 ±48px에서 시안과 가장 닮은 곳을 찾아 위치 차이·크기 비·닮음(0~1)을 내고, 글자는 글자만 그린 그림을 배율 0.7~1.65로 찾아 글자 크기 비를 낸다. `--fix`는 페이지 노드의 x·y·w·h·scale·size·tx·ty를 고쳐 `Pages.json`에 저장하고 다시 잰다(위·아래 공통 메뉴는 재기만). `--map`은 조각 지도(시안 위 모든 요소 상자 + 분홍 = 시안과 크게 다른 곳). 결과는 `ArtConcepts/<오늘>_페이지시안맞춤-정량검수/`의 `검수-<페이지>.md/.json/.jpg`(왼쪽 시안·오른쪽 지금, 빨간 번호 = 불합격).
  - 닮음이 낮은 요소는 위치가 아니라 그림 자체가 다르다는 뜻이다. 닮음 0.45 미만은 위치 측정도 믿을 수 없어 `--fix`가 건드리지 않는다. 그런 요소는 `text_erase.py`로 시안에서 다시 오린다.
- `text_erase.py <시안> <결과.png> --box l,t,r,b --text l,t,r,b [--key auto] [--pad 3~6]`: 시안(1080×1920 좌표)에서 조각을 오려 글자 획만 주변 색으로 메운다. `--key auto`는 조각 바깥 배경을 투명하게. 같은 이름 `-확인.png`(시안 / 지운 자리 / 결과)를 눈으로 본다. 글자 테두리가 얼룩으로 남으면 `--pad`를 5~6으로.
- `page_preview.ps1 -mode notext|textonly`: 글자 빼고 / 글자만(투명 바탕) 그린다. 글자 스타일(`Pages.json` `styles`: font·size·color·outline·ow·shadow·sx·sy)은 게임(`RokPages.Label`)과 같은 순서로 적용한다(노드 값 > 스타일 > 기본).
