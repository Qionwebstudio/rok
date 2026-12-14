# -*- coding: utf-8 -*-
# 2026-12-14 Claude: 첫 자동 보정(page_check --fix)에서 틀린 것으로 보이는 값을 되돌린다. 저장소 루트에서 python -I 로.
# - 특성 두 페이지: 노드 전체를 커밋 전 값으로(정답 시안이 옛것이라 보정 금지)
# - 다른 페이지: 0.85배 밑으로 줄인 크기(w·h·scale)와 위치, 0.85배 밑으로 줄였거나 원래 28 미만이던 글자 크기, 막대(fill·bar_)
import json, subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
P = ROOT / 'rok/Assets/Resources/Pages.json'
old = json.loads(subprocess.check_output(['git', 'show', 'HEAD:rok/Assets/Resources/Pages.json'], cwd=ROOT).decode('utf-8-sig'))
new = json.loads(P.read_text(encoding='utf-8-sig'))
log = []
for po, pn in zip(old['pages'], new['pages']):
    if pn['name'] in ('traits', 'trait_detail'):
        pn['nodes'] = po['nodes']; log.append(pn['name'] + ' 전체'); continue
    for k, (a, b) in enumerate(zip(po['nodes'], pn['nodes'])):
        bar = float(a.get('fill', 1)) != 1 or 'bar_' in str(a.get('piece', ''))
        shrink = any(a.get(key) and b.get(key) and b[key] / a[key] < 0.85 for key in ('w', 'h', 'scale'))
        if bar or shrink:
            for key in ('w', 'h', 'scale', 'x', 'y'):
                if key in a: b[key] = a[key]
                else: b.pop(key, None)
            log.append(f"{pn['name']} {k} 크기·위치")
        sa, sb = a.get('size'), b.get('size')
        if sb and sb != sa and ((sa or 36) < 28 or sb / (sa or 36) < 0.85):
            if sa: b['size'] = sa
            else: b.pop('size', None)
            log.append(f"{pn['name']} {k} 글자 크기")
P.write_text(json.dumps(new, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
(Path(__file__).parent / '보정되돌리기-기록.txt').write_text('\n'.join(log) + '\n', encoding='utf-8')
