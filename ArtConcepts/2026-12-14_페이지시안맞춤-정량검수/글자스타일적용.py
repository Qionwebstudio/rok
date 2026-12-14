# -*- coding: utf-8 -*-
# 2026-12-14 Claude: 모든 바깥 페이지 글자를 시안에 가깝게. 저장소 루트에서 python -I 로 실행.
# 1) 기본 글꼴 주아체 > 나눔스퀘어라운드 ExtraBold(ui_bold, 시안의 굵은 둥근 고딕에 가장 가까움, Codex 2026-12-14 선택)
# 2) 글자 스타일: base(기본), title(큰 제목·버튼: 굵은 테두리 + 아래 그림자)
# 3) 주아체에 없어 바꿔 썼던 기호를 시안대로 되돌림: 두 칸 띄어쓰기 > " · ", x20 > ×20, 3,000원 > ₩3,000, " > " > " → "
import json, re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
P = ROOT / 'rok/Assets/Resources/Pages.json'
d = json.loads(P.read_text(encoding='utf-8-sig'))

d['font'] = 'Fonts/ui_bold'
d['textStyle'] = 'base'
d['styles'] = [
    {'name': 'base', 'font': 'Fonts/ui_bold'},
    {'name': 'title', 'font': 'Fonts/ui_bold', 'ow': 4, 'shadow': '#00000066', 'sy': 4},
]


def fix_text(s):
    if not s: return s
    s = re.sub(r'(?<=\S)  (?=\S)', ' · ', s)
    s = re.sub(r'(^|\s)x(?=\d)', lambda m: m.group(1) + '×', s)
    s = re.sub(r'(\d[\d,]*)원', r'₩\1', s)
    s = s.replace(' > ', ' → ')
    return s


changed = []
for pg in d['pages']:
    for nd in pg['nodes']:
        if nd.get('text'):
            new = fix_text(nd['text'])
            if new != nd['text']: changed.append((pg['name'], nd['text'], new)); nd['text'] = new
        if nd.get('texts'):
            new = [fix_text(t) for t in nd['texts']]
            if new != nd['texts']: changed.append((pg['name'], nd['texts'], new)); nd['texts'] = new
        has = nd.get('text') or any(nd.get('texts') or [])
        size = float(nd.get('size') or 36)
        if has and not nd.get('style') and (size >= 52 or (nd.get('outline') and size >= 42)):
            nd['style'] = 'title'

P.write_text(json.dumps(d, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
for c in changed: print(*c)
