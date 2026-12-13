from pathlib import Path
from PIL import Image
import json
W=Path(__file__).parent;R=W.parents[1];A=R/'rok/Assets/Resources/Art/ui/meta'
src=Image.open(R/'ArtConcepts/2026-12-12_페이지교체-홈상점/원본시안/자수정 석실의 쥐 도감·상세.png')
for name,box,old in [('특성목록',(50,65,716,1080),'traits'),('특성상세',(733,65,1398,1080),'trait_detail')]:
    ref=src.crop(box);ref.resize((540,round(ref.height*540/ref.width)),Image.Resampling.LANCZOS).save(W/('기준-'+name+'.png'))
    before=Image.open(R/('ArtConcepts/2026-12-12_전체페이지-시안맞춤/미리보기-'+old+'.png')).convert('RGB')
    after=Image.open(W/('미리보기-'+name+'.png')).convert('RGB')
    out=Image.new('RGB',(1620,960),'#292333');out.paste(Image.open(W/('기준-'+name+'.png')))
    out.paste(before.resize((540,960)),(540,0));out.paste(after.resize((540,960)),(1080,0));out.save(W/('비교-'+name+'-원본-이전-수정.png'))
    Image.blend(before,after,.5).save(W/('비교-'+name+'-이전겹침.png'))
d=json.loads((R/'rok/Assets/Resources/Pages.json').read_text(encoding='utf-8-sig'))
meta={p['name']:p for p in json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))['pieces']};errors=[];keys=set()
for pg in d['pages']:
    if pg['name'] not in ['traits','trait_detail']:continue
    for n in pg['nodes']:
        if n.get('piece'):keys.add(n['piece'])
        keys.update(n.get('pieces',[]))
    keys.add(pg['bg'])
for k in keys:
    p=A/(k+'.png')
    if not p.exists() or k not in meta:errors.append(k);continue
    if Image.open(p).size!=(meta[k]['w'],meta[k]['h']):errors.append(k+' 크기')
listpg=next(p for p in d['pages'] if p['name']=='traits')
assert len([n for n in listpg['nodes'] if n.get('piece')=='traits2/icon_puzzle_empty'])==12
assert len([n for n in listpg['nodes'] if n.get('go')=='trait_detail'])==12
report={'조각검사수':len(keys),'오류':errors,'목록퍼즐아이콘':12,'상세이동카드':12,'Unity실행확인':False}
(W/'검수결과.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
(W/'조각목록.json').write_text(json.dumps([meta[k] for k in sorted(keys)],ensure_ascii=False,indent=2),encoding='utf-8')
print(report)
