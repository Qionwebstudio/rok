# -*- coding: utf-8 -*-
"""시안에서 조각을 오려 글자만 지우기 (2026-12-14 Claude).

판·버튼·이름표를 이미지 생성으로 다시 그리면 모양·색·장식이 시안과 조금씩 달라진다.
이 도구는 시안 그림에서 그 부분을 그대로 잘라 내고, 글자 자리만 주변 색으로 메운다(인페인팅).
결과는 시안과 모양이 같고 글자만 없는 조각이다. 글자는 게임에서 코드로 얹는다.

쓰는 법 (저장소 루트에서):
  python -I tools/art/text_erase.py <시안.png> <결과.png> --box l,t,r,b [--text l,t,r,b ...] [--alpha 배경색거리] [--feather 2]
    --box    잘라 낼 영역 (시안을 1080x1920으로 맞춘 좌표)
    --text   글자 영역(여러 개). 이 안에서 글자 획(주변 판 색과 다른 픽셀)만 골라 지운다
    --key    잘라 낸 조각의 바깥 배경을 투명하게: 'auto'(가장자리 색과 가까운 곳을 바깥으로 보고 지움, 단색 바탕),
             'grabcut'(풍경처럼 복잡한 바탕: 상자 안쪽을 물체로 보고 분할), 생략(사각형 그대로)
    --fg/--bg grabcut에서 반드시 물체 / 반드시 바깥인 사각형(여러 개, 시안 좌표). 구멍이 나면 --fg, 하늘이 남으면 --bg
    --pad    글자 획 마스크를 넓히는 px (기본 3, 테두리·그림자까지 지우려면 4~6)
  예: python -I tools/art/text_erase.py 시안.png 조각.png --box 40,820,1040,960 --text 260,840,820,940 --key auto

확인: 결과와 같은 이름의 '-확인.png'(시안 조각 / 마스크 / 결과 나란히)를 함께 저장한다. 판 무늬가 큰 곳은 흐려질 수 있으니 눈으로 본다.
"""
import argparse
from pathlib import Path

import cv2
import numpy as np
from PIL import Image


def box(s):
    return tuple(int(float(v)) for v in s.split(','))


def text_mask(rgb, rect, pad):
    """글자 영역 안에서 '판 색'과 다른 픽셀을 글자 획으로 본다. 판 색 = 영역 테두리 픽셀의 가운데값."""
    l, t, r, b = rect
    sub = rgb[t:b, l:r].astype(np.float32)
    ring = np.concatenate([sub[0], sub[-1], sub[:, 0], sub[:, -1]])
    base = np.median(ring, axis=0)
    dist = np.linalg.norm(sub - base, axis=2)
    # 판 자체의 결(질감)은 테두리 픽셀 거리의 90% 분위까지로 보고, 그보다 뚜렷이 다른 곳만 글자
    ring_d = np.linalg.norm(ring - base, axis=1)
    thr = max(28.0, float(np.percentile(ring_d, 90)) * 1.3)
    m = (dist > thr).astype(np.uint8) * 255
    m = cv2.morphologyEx(m, cv2.MORPH_OPEN, np.ones((2, 2), np.uint8))
    if pad > 0: m = cv2.dilate(m, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (pad * 2 + 1, pad * 2 + 1)))
    out = np.zeros(rgb.shape[:2], np.uint8); out[t:b, l:r] = m
    return out


def key_alpha(rgba, tol=38):
    """잘라 낸 조각의 바깥(가장자리와 이어진, 가장자리 색과 비슷한 영역)을 투명하게."""
    rgb = rgba[:, :, :3].astype(np.float32)
    h, w = rgb.shape[:2]
    edge = np.concatenate([rgb[0], rgb[-1], rgb[:, 0], rgb[:, -1]])
    base = np.median(edge, axis=0)
    near = (np.linalg.norm(rgb - base, axis=2) < tol).astype(np.uint8)
    # 가장자리에서 시작해 비슷한 색으로 이어진 곳을 2로 칠한다(그 곳이 바깥)
    seeds = [(x, y) for x in range(w) for y in (0, h - 1)] + [(x, y) for y in range(h) for x in (0, w - 1)]
    for x, y in seeds:
        if near[y, x] == 1:
            cv2.floodFill(near, None, (x, y), 2, loDiff=0, upDiff=0)
    a = np.where(near == 2, 0, 255).astype(np.uint8)
    a = cv2.GaussianBlur(a, (0, 0), 0.8)
    rgba[:, :, 3] = np.minimum(rgba[:, :, 3], a)
    return rgba


def grabcut_alpha(rgba, inset=3, iters=6, fgs=(), bgs=()):
    """배경이 복잡할 때(풍경 위 간판 등): 상자 안쪽을 물체로 보고 OpenCV GrabCut으로 바깥을 떼어 투명하게.
    fgs·bgs: 조각 안 좌표의 '반드시 물체'·'반드시 바깥' 사각형(구멍이 나거나 하늘이 남을 때 지정)."""
    bgr = cv2.cvtColor(np.ascontiguousarray(rgba[:, :, :3]), cv2.COLOR_RGB2BGR)
    h, w = bgr.shape[:2]
    mask = np.full((h, w), cv2.GC_BGD, np.uint8)
    mask[inset:h - inset, inset:w - inset] = cv2.GC_PR_FGD
    for l, t, r, b in bgs: mask[max(0, t):b, max(0, l):r] = cv2.GC_BGD
    for l, t, r, b in fgs: mask[max(0, t):b, max(0, l):r] = cv2.GC_FGD
    bg, fg = np.zeros((1, 65), np.float64), np.zeros((1, 65), np.float64)
    cv2.grabCut(bgr, mask, None, bg, fg, iters, cv2.GC_INIT_WITH_MASK)
    a = np.where((mask == cv2.GC_FGD) | (mask == cv2.GC_PR_FGD), 255, 0).astype(np.uint8)
    # 가장 큰 덩어리만 남기고 구멍을 메운다
    n, lab, st, _ = cv2.connectedComponentsWithStats(a)
    if n > 1:
        keep = 1 + int(np.argmax(st[1:, cv2.CC_STAT_AREA]))
        a = np.where(lab == keep, 255, 0).astype(np.uint8)
    a = cv2.morphologyEx(a, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))
    a = cv2.GaussianBlur(a, (0, 0), 0.8)
    rgba[:, :, 3] = a
    return rgba


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('src'); ap.add_argument('dst')
    ap.add_argument('--box', required=True, type=box)
    ap.add_argument('--text', type=box, action='append', default=[])
    ap.add_argument('--pad', type=int, default=3)
    ap.add_argument('--radius', type=int, default=6)
    ap.add_argument('--key')
    ap.add_argument('--fg', type=box, action='append', default=[], help='grabcut: 반드시 물체인 사각형(시안 좌표)')
    ap.add_argument('--bg', type=box, action='append', default=[], help='grabcut: 반드시 바깥인 사각형(시안 좌표)')
    a = ap.parse_args()
    im = Image.open(a.src).convert('RGB').resize((1080, 1920), Image.Resampling.LANCZOS)
    rgb = np.asarray(im).copy()
    mask = np.zeros(rgb.shape[:2], np.uint8)
    for r in a.text: mask |= text_mask(rgb, r, a.pad)
    bgr = cv2.cvtColor(rgb, cv2.COLOR_RGB2BGR)
    filled = cv2.inpaint(bgr, mask, a.radius, cv2.INPAINT_TELEA) if mask.any() else bgr
    filled = cv2.cvtColor(filled, cv2.COLOR_BGR2RGB)
    l, t, r, b = a.box
    piece = np.dstack([filled[t:b, l:r], np.full((b - t, r - l), 255, np.uint8)])
    if a.key == 'auto': piece = key_alpha(piece)
    elif a.key == 'grabcut':
        rel = lambda r: (r[0] - l, r[1] - t, r[2] - l, r[3] - t)
        piece = grabcut_alpha(piece, fgs=[rel(r) for r in a.fg], bgs=[rel(r) for r in a.bg])
    Image.fromarray(piece, 'RGBA').save(a.dst)
    # 확인용: 시안 조각 / 마스크 / 결과
    orig = rgb[t:b, l:r]; mk = np.dstack([mask[t:b, l:r]] * 3)
    chk = np.concatenate([orig, mk, filled[t:b, l:r]], axis=1)
    Image.fromarray(chk).save(str(Path(a.dst).with_name(Path(a.dst).stem + '-확인.png')))
    print('저장', a.dst, piece.shape[1], 'x', piece.shape[0], '지운 픽셀', int((mask[t:b, l:r] > 0).sum()))


if __name__ == '__main__':
    main()
