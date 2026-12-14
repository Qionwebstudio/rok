# -*- coding: utf-8 -*-
"""바깥 페이지 시안 맞춤 정량 검수 (2026-12-14 Claude).

페이지 미리보기(page_preview.ps1)와 정답 시안(page_refs.json)을 요소마다 비교해
위치 차이(px), 모양 닮음(0~1), 글자 크기 비를 재고, 기준을 넘는 요소를 빨간 상자로 표시한다.

쓰는 법 (저장소 루트에서):
  python -I tools/art/page_check.py home            재기만: 검수표(md·json)와 표시 그림
  python -I tools/art/page_check.py home --fix      위치·글자 크기를 시안에 맞춰 Pages.json을 고친 뒤 다시 잰다
  python -I tools/art/page_check.py home --map      조각 지도: 시안 위에 모든 요소 상자 + 시안과 크게 다른 곳(분홍)
  python -I tools/art/page_check.py all --fix --map 모든 페이지
  --out <폴더>   결과 폴더 (기본 ArtConcepts/<오늘>_페이지시안맞춤-정량검수/)

합격 기준 (AGENTS.md "바깥 페이지 시안 맞춤"):
  그림 요소: 위치 차이 10px 이하, 닮음 0.60 이상
  글자: 크기 비 0.90~1.10, 위치 차이 10px 이하
닮음은 흐린 회색 그림의 정규화 상관값(1이면 같은 그림). 다시 그린 조각은 0.6~0.8, 시안에서 오려 낸 조각은 0.9 이상이 나온다.
위·아래 공통 메뉴(top·nav)는 여러 페이지가 같이 쓰므로 재기만 하고 --fix로 고치지 않는다.
"""
import argparse, datetime, json, math, subprocess, sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
UNITY = ROOT / 'rok'
RES = UNITY / 'Assets/Resources'
PAGES = RES / 'Pages.json'
REFS = ROOT / 'tools/art/page_refs.json'
FONT = RES / 'Fonts/ui_bold.ttf'

SEARCH = 48                 # 위치를 찾는 범위 px
POS_OK, SIM_OK = 10, 0.60   # 그림 요소 합격
TXT_LO, TXT_HI = 0.90, 1.10 # 글자 크기 비 합격
SCALES = np.round(np.arange(0.70, 1.651, 0.05), 2)


def load(p):
    return json.loads(Path(p).read_text(encoding='utf-8-sig'))


def save_pages(d):
    PAGES.write_text(json.dumps(d, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')


def render(page, dst, mode='all'):
    subprocess.run(['powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File',
                    str(ROOT / 'tools/art/page_preview.ps1'), '-root', str(UNITY), '-page', page,
                    '-dst', str(dst), '-mode', mode], check=True)
    return Image.open(dst).convert('RGBA')


_sizes = {}
def img_size(f):
    if f not in _sizes:
        with Image.open(f) as im:
            _sizes[f] = im.size
    return _sizes[f]


def items(d, pg):
    """미리보기(page_preview.ps1)와 같은 계산으로 요소마다 화면 상자를 낸다."""
    styles = {s['name']: s for s in d.get('styles', [])}
    groups = [('p', k, nd) for k, nd in enumerate(pg['nodes'])]
    if pg.get('top', True):
        groups += [('top', k, nd) for k, nd in enumerate(d['top'])
                   if not (pg.get('bareTop') and str(nd.get('id', '')).startswith('topBar'))]
    if pg.get('nav', True):
        groups += [('nav', k, nd) for k, nd in enumerate(d['nav']) if nd.get('id') != 'navGlow']
    scrolls = {s['id']: s for s in pg.get('scrolls', [])}
    out = []
    for g, k, nd in groups:
        n = max(1, int(nd.get('n', 1)))
        for i in range(n):
            pn = nd['pieces'][i] if nd.get('pieces') else nd.get('piece')
            f = None
            if pn: f = RES / 'Art/ui/meta' / (pn + '.png')
            elif nd.get('sprites'): f = RES / (nd['sprites'][i] + '.png')
            elif nd.get('sprite'): f = RES / (nd['sprite'] + '.png')
            if f is not None and not f.exists(): f = None
            w, h, sc = float(nd.get('w', 0)), float(nd.get('h', 0)), float(nd.get('scale', 1))
            if f is not None:
                iw, ih = img_size(f)
                if w <= 0 and h <= 0: w, h = iw * sc, ih * sc
                elif w <= 0: w = h * iw / ih
                elif h <= 0: h = w * ih / iw
            x = float(nd.get('x', 0)) + float(nd.get('dx', 0)) * i
            y = float(nd.get('y', 0)) + float(nd.get('dy', 0)) * i
            fill = float(nd.get('fill', 1)); fw = w * fill; x -= (w - fw) / 2; w = fw
            py = float(nd.get('py', .5)) if f is not None else .5
            top = y - (1 - py) * h
            t = nd['texts'][i] if nd.get('texts') and i < len(nd['texts']) else nd.get('text')
            name = nd.get('id') or (pn.split('/')[-1] if pn else '') or (t or '')[:10]
            it = dict(g=g, k=k, i=i, name=name, piece=f is not None, box=(x - w / 2, top, x + w / 2, top + h))
            if t:
                st = styles.get(nd.get('style') or d.get('textStyle') or '') or {}
                size = float(nd.get('size') or st.get('size') or 36)
                it.update(text=t, size=size, tc=(x + float(nd.get('tx', 0)), y - (py - .5) * h + float(nd.get('ty', 0))),
                          tw=float(nd['tw']) if nd.get('tw') else w)
            win = scrolls.get(nd.get('in'))
            if win:  # 스크롤 창 밖(처음 화면에 안 보이는) 요소는 뺀다
                cx, cy = (it['box'][0] + it['box'][2]) / 2, (it['box'][1] + it['box'][3]) / 2
                if not (abs(cx - win['x']) <= win['w'] / 2 and abs(cy - win['y']) <= win['h'] / 2): continue
            out.append(it)
    return out


def gray(im):
    a = np.asarray(im.convert('RGB'), dtype=np.float32)
    return cv2.GaussianBlur(cv2.cvtColor(a, cv2.COLOR_RGB2GRAY), (0, 0), 1.2)


def edges(g):
    gx = cv2.Sobel(g, cv2.CV_32F, 1, 0, ksize=3); gy = cv2.Sobel(g, cv2.CV_32F, 0, 1, ksize=3)
    return cv2.GaussianBlur(cv2.magnitude(gx, gy), (0, 0), 1.5)


def match(tpl, img, l, t, r=SEARCH):
    """tpl(템플릿)을 img의 (l,t) 둘레 ±r에서 찾는다. 돌려주는 dx,dy = 시안 위치 - 지금 위치."""
    th, tw = tpl.shape; H, W = img.shape
    x0, y0 = max(0, l - r), max(0, t - r)
    x1, y1 = min(W, l + tw + r), min(H, t + th + r)
    win = img[y0:y1, x0:x1]
    if th < 8 or tw < 8 or win.shape[0] < th or win.shape[1] < tw or float(tpl.std()) < 2: return None
    res = cv2.matchTemplate(win, tpl, cv2.TM_CCOEFF_NORMED)
    _, best, _, loc = cv2.minMaxLoc(res)
    zx, zy = l - x0, t - y0
    zero = float(res[zy, zx]) if 0 <= zy < res.shape[0] and 0 <= zx < res.shape[1] else -1.0
    return dict(dx=int(loc[0] + x0 - l), dy=int(loc[1] + y0 - t), sim=round(float(best), 3), sim0=round(zero, 3))


PIECE_SCALES = (0.80, 0.85, 0.90, 0.95, 1.0, 1.05, 1.10, 1.15, 1.20, 1.25)


def measure_piece(it, rg, mg):
    """그림 요소를 배율 0.8~1.25로 바꿔 가며 찾는다. dx,dy는 가운데 기준 차이, scale은 시안 크기 / 지금 크기."""
    l, t, r, b = [int(round(v)) for v in it['box']]
    l, t, r, b = max(0, l), max(0, t), min(1080, r), min(1920, b)
    if r - l < 12 or b - t < 12 or (r - l) * (b - t) > 0.45 * 1080 * 1920: return None
    f = 2 if (r - l) * (b - t) > 250000 else 1
    tpl0, img = rg[t:b, l:r], mg
    if f == 2:
        rs = lambda a: cv2.resize(a, (a.shape[1] // 2, a.shape[0] // 2), interpolation=cv2.INTER_AREA)
        tpl0, img = rs(tpl0), rs(mg)
    cx, cy = (l + r) / 2 / f, (t + b) / 2 / f
    best = one = None
    for sc in PIECE_SCALES:
        tw_, th_ = int(round(tpl0.shape[1] * sc)), int(round(tpl0.shape[0] * sc))
        tpl = tpl0 if sc == 1.0 else cv2.resize(tpl0, (tw_, th_), interpolation=cv2.INTER_LINEAR)
        l0, t0 = int(round(cx - tw_ / 2)), int(round(cy - th_ / 2))
        m = match(tpl, img, l0, t0, SEARCH // f)
        if not m: continue
        m['dx'] = int((m['dx'] + l0 - (cx - tw_ / 2)) * f); m['dy'] = int((m['dy'] + t0 - (cy - th_ / 2)) * f)
        m['scale'] = sc; m['score'] = m['sim'] - 0.10 * abs(math.log(sc))
        if sc == 1.0: one = m
        if best is None or m['score'] > best['score']: best = m
    if best is None: return None
    best['sim1'] = one['sim'] if one else -1.0
    best['sim0'] = one['sim0'] if one else -1.0
    return best


def measure_text(it, ta, te, me):
    """글자만 그린 그림(ta: 투명도, te: 테두리 강도)에서 이 글자를 잘라, 시안 테두리 강도 me에서 배율별로 찾는다."""
    cx, cy = it['tc']; s = it['size']
    hw = (it['tw'] if it['tw'] > 0 else 600) / 2 + 10
    l, r = int(max(0, cx - hw)), int(min(1080, cx + hw))
    t, b = int(max(0, cy - s)), int(min(1920, cy + s))
    a = ta[t:b, l:r]
    ys, xs = np.nonzero(a > 60)
    if len(xs) < 10: return None
    il, ir, it_, ib = xs.min() + l - 3, xs.max() + l + 4, ys.min() + t - 3, ys.max() + t + 4
    il, it_ = max(0, il), max(0, it_)
    tpl0 = te[it_:ib, il:ir]
    icx, icy = (il + ir) / 2, (it_ + ib) / 2
    best = None; one = None
    for sc in SCALES:
        tw_, th_ = int(round((ir - il) * sc)), int(round((ib - it_) * sc))
        if tw_ < 8 or th_ < 6: continue
        tpl = cv2.resize(tpl0, (tw_, th_), interpolation=cv2.INTER_LINEAR)
        l0, t0 = int(round(icx - tw_ / 2)), int(round(icy - th_ / 2))
        m = match(tpl, me, l0, t0, SEARCH)
        if not m: continue
        # 작은 템플릿이 우연히 맞는 것을 막으려고 배율이 1에서 멀수록 조금 깎는다
        m['score'] = m['sim'] - 0.12 * abs(math.log(sc)); m['scale'] = float(sc)
        if abs(sc - 1) < 1e-6: one = m
        if best is None or m['score'] > best['score']: best = m
    if best is None: return None
    best['sim1'] = one['sim'] if one else -1.0
    best['ink'] = (int(il), int(it_), int(ir), int(ib))
    return best


def status(it):
    p, tx = it.get('m'), it.get('tm')
    bad = []
    if it['piece'] and p:
        d = math.hypot(p['dx'], p['dy'])
        if d > POS_OK: bad.append(f"위치 {d:.0f}px")
        if p['sim'] >= 0.45 and abs(p['scale'] - 1) >= 0.1: bad.append(f"크기 x{p['scale']:.2f}")
        if p['sim'] < SIM_OK: bad.append(f"닮음 {p['sim']:.2f}")
    if 'text' in it and tx:
        if tx['sim'] < 0.30: bad.append("글자 못 찾음")
        else:
            if not (TXT_LO <= tx['scale'] <= TXT_HI): bad.append(f"글자 크기 x{tx['scale']:.2f}")
            d = math.hypot(tx['dx'], tx['dy'])
            if d > POS_OK: bad.append(f"글자 위치 {d:.0f}px")
    return bad


def check(page, d, ref, out, tag):
    pg = next(p for p in d['pages'] if p['name'] == page)
    mock = Image.open(ROOT / ref).convert('RGB').resize((1080, 1920), Image.Resampling.LANCZOS)
    full = render(page, out / f'_tmp-{page}-full.png')
    txt = render(page, out / f'_tmp-{page}-text.png', 'textonly')
    mg, rg = gray(mock), gray(full)
    me = edges(mg)
    ta = np.asarray(txt)[:, :, 3].astype(np.float32)
    tblack = Image.new('RGB', txt.size, (0, 0, 0)); tblack.paste(txt, mask=txt.split()[3])
    te = edges(gray(tblack))
    its = items(d, pg)
    skip = load(REFS).get('제외', {}).get(page, [])
    for it in its:
        # 시안에 없는 요소(사용자가 따로 더하라고 한 것)는 page_refs.json "제외"에 이름·글자 일부를 적어 뺀다
        if any(s in it['name'] or s in it.get('text', '') for s in skip):
            it['skip'] = True; it['bad'] = []; continue
        if it['piece']: it['m'] = measure_piece(it, rg, mg)
        if 'text' in it: it['tm'] = measure_text(it, ta, te, me)
        it['bad'] = status(it)
    return pg, mock, full, its


def summary(its):
    pcs = [i for i in its if i['piece'] and i.get('m')]
    txs = [i for i in its if 'text' in i and i.get('tm')]
    okp = sum(1 for i in pcs if not [b for b in i['bad'] if not b.startswith('글자')])
    okt = sum(1 for i in txs if not [b for b in i['bad'] if b.startswith('글자')])
    sims = [i['m']['sim'] for i in pcs]
    return dict(그림요소=len(pcs), 그림합격=okp, 글자=len(txs), 글자합격=okt,
                평균닮음=round(float(np.mean(sims)), 3) if sims else None,
                합격률=round((okp + okt) / max(1, len(pcs) + len(txs)), 3))


def fix(d, pg, its):
    """페이지 노드만 고친다. 반복 노드는 칸마다 잰 값의 가운데값으로 한 번에 옮긴다."""
    by = {}
    for it in its:
        if it['g'] == 'p': by.setdefault(it['k'], []).append(it)
    changed = 0
    for k, lst in by.items():
        nd = pg['nodes'][k]
        if lst[0].get('skip'): continue
        # 막대(채움 fill·bar_)는 채운 정도가 시안과 달라 크기·위치를 잴 수 없다. 작은 조각(30px 미만)은 우연히 맞기 쉬워 크기를 안 바꾼다
        bar = float(nd.get('fill', 1)) != 1 or 'bar_' in str(nd.get('piece', ''))
        small = min(lst[0]['box'][2] - lst[0]['box'][0], lst[0]['box'][3] - lst[0]['box'][1]) < 30
        ms = [i['m'] for i in lst if not bar and i.get('m') and i['m']['sim'] >= 0.45 and i['m']['sim'] - i['m']['sim0'] >= 0.03]
        moved = False
        if ms and len(ms) * 2 >= len(lst):
            dx, dy = int(np.median([m['dx'] for m in ms])), int(np.median([m['dy'] for m in ms]))
            sc = float(np.median([m['scale'] for m in ms]))
            gain = float(np.median([m['sim'] - m['sim1'] for m in ms]))
            h0 = lst[0]['box'][3] - lst[0]['box'][1]; py = float(nd.get('py', .5))
            dh = 0.0
            # 줄이는 쪽은 빈 조각이 시안의 글자 든 조각보다 작게 맞는 일이 많아 0.85배까지만 믿는다
            if abs(sc - 1) >= 0.05 and gain >= 0.03 and not small and sc >= 0.85:
                if nd.get('w') or nd.get('h'):
                    for key in ('w', 'h'):
                        if nd.get(key): nd[key] = round(float(nd[key]) * sc, 1)
                else:
                    nd['scale'] = round(float(nd.get('scale', 1)) * sc, 3)
                dh = h0 * (sc - 1); moved = True
            # 크기가 바뀌면 기준점(py) 때문에 가운데가 움직이므로 그만큼 빼서 가운데를 시안에 맞춘다
            ady = dy - (py - .5) * dh
            # 멀리(40px 넘게) 찾은 곳은 닮음이 높을 때(0.6 이상)만 믿는다. 별·월계수처럼 비슷한 무늬를 잘못 찾는 일이 있었다
            far = math.hypot(dx, dy) > 40 and float(np.median([m['sim'] for m in ms])) < 0.6
            if far: moved = False
            elif moved or abs(dx) >= 3 or abs(dy) >= 3:
                nd['x'] = round(float(nd.get('x', 0)) + dx, 1); nd['y'] = round(float(nd.get('y', 0)) + ady, 1)
                moved = True; changed += 1
        ts = [i['tm'] for i in lst if i.get('tm') and i['tm']['sim'] >= 0.45]
        if ts and len(ts) * 2 >= len(lst):
            sc = float(np.median([t['scale'] for t in ts]))
            gain = float(np.median([t['sim'] - t['sim1'] for t in ts]))
            base_size = float(lst[0].get('size', 36))
            # 작은 글자(28 미만)와 0.85배 밑으로 줄이는 값은 측정이 자주 틀려 고치지 않고 검수표에만 남긴다(눈으로 확인)
            if abs(sc - 1) >= 0.06 and gain >= 0.03 and sc >= 0.85 and base_size >= 28:
                st = {s['name']: s for s in d.get('styles', [])}.get(nd.get('style') or d.get('textStyle') or '') or {}
                base = float(nd.get('size') or st.get('size') or 36)
                nd['size'] = int(round(base * sc)); changed += 1
            if not moved:
                tdx, tdy = int(np.median([t['dx'] for t in ts])), int(np.median([t['dy'] for t in ts]))
                # 30px 넘게 떨어진 곳에서 찾은 글자는 다른 글자일 때가 많아 옮기지 않는다(검수표에만 남김)
                if (abs(tdx) >= 4 or abs(tdy) >= 4) and math.hypot(tdx, tdy) <= 30:
                    if lst[0]['piece']:
                        nd['tx'] = round(float(nd.get('tx', 0)) + tdx, 1); nd['ty'] = round(float(nd.get('ty', 0)) + tdy, 1)
                    else:
                        nd['x'] = round(float(nd.get('x', 0)) + tdx, 1); nd['y'] = round(float(nd.get('y', 0)) + tdy, 1)
                    changed += 1
    return changed


def font(sz):
    return ImageFont.truetype(str(FONT), sz) if FONT.exists() else ImageFont.load_default()


def draw_report(page, mock, full, its, dst):
    W = 1080
    can = Image.new('RGB', (W * 2, 1920 + 60), (30, 26, 40))
    can.paste(mock, (0, 60)); can.paste(full.convert('RGB'), (W, 60))
    dr = ImageDraw.Draw(can); f = font(18)
    s = summary(its)
    dr.text((10, 14), f"{page}  시안(왼쪽) / 지금(오른쪽)   합격률 {s['합격률']*100:.0f}%  그림 {s['그림합격']}/{s['그림요소']}  글자 {s['글자합격']}/{s['글자']}  평균닮음 {s['평균닮음']}", fill='white', font=font(26))
    for n, it in enumerate(its, 1):
        it['no'] = n
        col = (230, 40, 40) if it['bad'] else (60, 200, 90)
        if it['piece'] and it.get('m'):
            l, t, r, b = it['box']
            dr.rectangle([W + l, 60 + t, W + r, 60 + b], outline=col, width=3 if it['bad'] else 1)
            m = it['m']
            dr.rectangle([l + m['dx'], 60 + t + m['dy'], r + m['dx'], 60 + b + m['dy']], outline=col, width=2 if it['bad'] else 1)
        if it.get('tm'):
            il, it_, ir, ib = it['tm']['ink']; tm = it['tm']; sc = tm['scale']
            dr.rectangle([W + il, 60 + it_, W + ir, 60 + ib], outline=(250, 200, 40) if it['bad'] else (60, 200, 90), width=2)
            cx, cy = (il + ir) / 2 + tm['dx'], (it_ + ib) / 2 + tm['dy']; hw, hh = (ir - il) * sc / 2, (ib - it_) * sc / 2
            dr.rectangle([cx - hw, 60 + cy - hh, cx + hw, 60 + cy + hh], outline=(250, 200, 40) if it['bad'] else (60, 200, 90), width=2)
        if it['bad']:
            l, t = it['box'][0], it['box'][1]
            if it.get('tm') and not it['piece']: l, t = it['tm']['ink'][0], it['tm']['ink'][1]
            dr.text((W + max(0, l) + 2, 60 + max(0, t) + 2), str(n), fill=(255, 255, 0), font=f, stroke_width=2, stroke_fill=(0, 0, 0))
    can.save(dst, quality=88)


def draw_map(page, mock, full, its, dst):
    """조각 지도: 시안 위에 모든 요소 상자. 시안과 지금 화면이 크게 다른 곳은 분홍으로 칠해 빠진 요소를 찾게 한다."""
    a = cv2.GaussianBlur(np.asarray(mock, dtype=np.float32), (0, 0), 4)
    b = cv2.GaussianBlur(np.asarray(full.convert('RGB'), dtype=np.float32), (0, 0), 4)
    diff = np.abs(a - b).mean(axis=2)
    base = np.asarray(mock, dtype=np.float32) * 0.75
    hot = diff > 45
    base[hot] = base[hot] * 0.4 + np.array([255, 60, 200]) * 0.6
    im = Image.fromarray(base.clip(0, 255).astype(np.uint8)); dr = ImageDraw.Draw(im); f = font(16)
    for n, it in enumerate(its, 1):
        if it['piece']:
            l, t, r, b2 = it['box']; dr.rectangle([l, t, r, b2], outline=(80, 220, 255), width=1)
            dr.text((max(0, l) + 2, max(0, t) + 1), f"{n} {it['name']}"[:22], fill=(255, 255, 255), font=f, stroke_width=2, stroke_fill=(0, 0, 0))
    im.save(dst, quality=88)


def write_md(page, its, dst, before=None):
    s = summary(its)
    L = [f"# {page} 정량 검수", "",
         f"- 합격 기준: 그림 위치 {POS_OK}px 이하·닮음 {SIM_OK} 이상, 글자 크기 비 {TXT_LO}~{TXT_HI}·위치 {POS_OK}px 이하",
         f"- 결과: 합격률 {s['합격률']*100:.0f}% (그림 {s['그림합격']}/{s['그림요소']}, 글자 {s['글자합격']}/{s['글자']}), 평균 닮음 {s['평균닮음']}"]
    if before: L.append(f"- 보정 전: 합격률 {before['합격률']*100:.0f}% (그림 {before['그림합격']}/{before['그림요소']}, 글자 {before['글자합격']}/{before['글자']}), 평균 닮음 {before['평균닮음']}")
    L += ["", "| 번호 | 묶음 | 요소 | 문제 |", "|---|---|---|---|"]
    for it in its:
        if it['bad']:
            L.append(f"| {it.get('no','')} | {it['g']}#{it['k']}.{it['i']} | {it['name']} | {', '.join(it['bad'])} |")
    L += ["", "닮음이 낮은 그림 요소는 위치가 아니라 **그림 자체가 시안과 다르다**는 뜻이다. 시안에서 오려 글자만 지운 조각(tools/art/text_erase.py)으로 바꾸는 것이 우선이다."]
    Path(dst).write_text('\n'.join(L) + '\n', encoding='utf-8')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('page'); ap.add_argument('--fix', action='store_true'); ap.add_argument('--map', action='store_true')
    ap.add_argument('--rounds', type=int, default=2); ap.add_argument('--out')
    a = ap.parse_args()
    refs = load(REFS)
    out = Path(a.out) if a.out else ROOT / 'ArtConcepts' / f"{datetime.date.today():%Y-%m-%d}_페이지시안맞춤-정량검수"
    out.mkdir(parents=True, exist_ok=True)
    pages = [k for k in refs if k not in ('설명', '제외', '보정금지')] if a.page == 'all' else [a.page]
    nofix = refs.get('보정금지', {}).get('pages', [])
    total = {}
    for page in pages:
        d = load(PAGES)
        pg, mock, full, its = check(page, d, refs[page], out, '')
        before = summary(its)
        if a.map: draw_map(page, mock, full, its, out / f'조각지도-{page}.jpg')
        if a.fix and page in nofix:
            print(page, 'page_refs.json "보정금지" 페이지라 재기만 한다', flush=True)
        elif a.fix:
            for _ in range(a.rounds):
                if fix(d, pg, its) == 0: break
                save_pages(d)
                d = load(PAGES)
                pg, mock, full, its = check(page, d, refs[page], out, '')
        draw_report(page, mock, full, its, out / f'검수-{page}.jpg')
        write_md(page, its, out / f'검수-{page}.md', before if a.fix else None)
        res = [dict(no=i.get('no'), g=i['g'], k=i['k'], i=i['i'], name=i['name'], bad=i['bad'], m=i.get('m'),
                    t=({k2: v for k2, v in i['tm'].items() if k2 != 'ink'} if i.get('tm') else None)) for i in its]
        (out / f'검수-{page}.json').write_text(json.dumps(dict(전=before, 후=summary(its), 요소=res), ensure_ascii=False, indent=1), encoding='utf-8')
        for tmp in out.glob(f'_tmp-{page}-*.png'): tmp.unlink()
        total[page] = dict(전=before, 후=summary(its))
        print(page, json.dumps(total[page], ensure_ascii=False), flush=True)
    if len(pages) > 1:
        (out / '검수-전체요약.json').write_text(json.dumps(total, ensure_ascii=False, indent=1), encoding='utf-8')


if __name__ == '__main__':
    sys.stdout.reconfigure(encoding='utf-8')
    main()
