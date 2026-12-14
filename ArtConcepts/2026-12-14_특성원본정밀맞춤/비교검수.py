from pathlib import Path
from PIL import Image,ImageDraw,ImageFont
from fontTools.ttLib import TTFont
import json
W=Path(__file__).parent;R=W.parents[1];A=R/'rok/Assets/Resources/Art/ui/meta'
font=ImageFont.truetype(str(R/'rok/Assets/Resources/Fonts/jua.ttf'),26)
src=Image.open(R/'ArtConcepts/2026-12-12_페이지교체-홈상점/원본시안/자수정 석실의 쥐 도감·상세.png').convert('RGB')
oldroot=R/'ArtConcepts/2026-12-13_특성원본비율'
for key,name,box in [('traits','특성목록',(50,65,716,1080)),('trait_detail','특성상세',(733,65,1398,1080))]:
    ref=src.crop(box);ref.save(W/('기준-'+name+'.png'))
    before=Image.open(oldroot/('미리보기-'+name+'.png')).convert('RGB');after=Image.open(W/('미리보기-'+key+'.png')).convert('RGB')
    out=Image.new('RGB',(1620,1030),'#292333');draw=ImageDraw.Draw(out)
    for i,(im,label) in enumerate([(ref,'원본  비율 유지'),(before,'수정 전'),(after,'수정 후  1080 x 1920')]):
        draw.text((i*540+16,14),label,font=font,fill='white')
        im=im.resize((540,round(im.height*540/im.width)),Image.Resampling.LANCZOS);out.paste(im,(i*540,60))
    out.save(W/('비교-'+name+'-원본-이전-수정.png'))
    Image.blend(before,after,.5).save(W/('겹침-'+name+'-이전-수정.png'))

# 같은 대상을 확대해 선·모서리·글꼴 차이를 본다. 각 칸 안에서는 비율을 유지한다.
old=Image.open(oldroot/'미리보기-특성목록.png').convert('RGB')
new=Image.open(W/'미리보기-traits.png').convert('RGB')
samples=[('로고',(280,119,502,205),(350,125,720,305),(335,115,745,295)),
 ('문장 장식',(239,249,529,328),(315,355,765,560),(280,385,800,560)),
 ('탭과 글꼴',(104,332,674,399),(40,560,1040,664),(40,560,1040,664)),
 ('동물 카드',(238,415,384,599),(290,695,533,1006),(290,695,533,998)),
 ('하단 메뉴',(66,974,693,1070),(16,1715,1064,1906),(20,1732,1060,1906)),
 ('모서리',(49,65,115,130),(0,0,105,105),(0,0,105,105))]
out=Image.new('RGB',(1260,220*len(samples)+50),'#342f44');dr=ImageDraw.Draw(out)
for i,label in enumerate(['원본 확대','수정 전 확대','수정 후 확대']):dr.text((420*i+20,8),label,font=font,fill='white')
for row,(name,b0,b1,b2) in enumerate(samples):
    for col,(im,b) in enumerate([(src,b0),(old,b1),(new,b2)]):
        tile=im.crop(b);tile.thumbnail((402,170),Image.Resampling.LANCZOS)
        x=col*420+(420-tile.width)//2;y=50+row*220
        dr.text((col*420+14,y),name,font=font,fill='#ffe4a8');out.paste(tile,(x,y+38))
out.save(W/'비교-주요차이-확대.png')

data=json.loads((R/'rok/Assets/Resources/Pages.json').read_text(encoding='utf-8-sig'))
baseline=json.loads((W/'이전-Pages.json').read_text(encoding='utf-8-sig'))
metadata=json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))['pieces'];meta={m['name']:m for m in metadata}
assert len(meta)==len(metadata),'중복 조각 이름'
keys=set();errors=[];font_missing=[]
cmap=TTFont(R/'rok/Assets/Resources/Fonts/ui_bold.ttf').getBestCmap()
for p in data['pages']:
    if p['name'] not in ('traits','trait_detail'):
        assert p==next(v for v in baseline['pages'] if v['name']==p['name']),p['name']+' 다른 페이지 변경'
        continue
    keys.add(p['bg'])
    for n in p['nodes']:
        if n.get('piece'):keys.add(n['piece'])
        if n.get('font')=='Fonts/ui_bold':font_missing += [c for c in n.get('text','') if not c.isspace() and ord(c) not in cmap]
for k in sorted(keys):
    path=A/(k+'.png')
    if k not in meta or not path.exists():errors.append(k+' 누락');continue
    im=Image.open(path);m=meta[k]
    if im.size!=(m['w'],m['h']):errors.append(k+' 크기 불일치')
    if m.get('slice'):
        l,r,t,b=m['slice']
        if l+r>=im.width or t+b>=im.height:errors.append(k+' 모서리 값 초과')
assert not errors,errors
assert not font_missing,font_missing
page=next(p for p in data['pages'] if p['name']=='traits')
assert sum(n.get('go')=='trait_detail' for n in page['nodes'])==12
assert sum(n.get('piece')=='traits2/icon_puzzle_empty' for n in page['nodes'])==12
assert sum(n.get('piece')=='traits2/logo_cheongmyeong' for n in page['nodes'])==1
report={'조각검사수':len(keys),'경로_크기_9slice오류':errors,'글꼴누락글자':font_missing,'다른페이지변경':0,'상세이동카드':12,'목록수량퍼즐':12,'이미지로고':1,'빈판분리덩어리':12,'동물후보분리덩어리':12,'Unity실행확인':False,'원본과픽셀동일':False}
(W/'검수결과.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
(W/'조각목록.json').write_text(json.dumps([meta[k] for k in sorted(keys)],ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(report,ensure_ascii=True))
