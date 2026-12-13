from 조립도구 import *
from PIL import ImageDraw
from fontTools.ttLib import TTFont
import subprocess

pages_path=ROOT/'rok/Assets/Resources/Pages.json'
d=json.loads(pages_path.read_text(encoding='utf-8-sig'))
pi=json.loads((ART/'pieces.json').read_text(encoding='utf-8-sig'))
lookup={v['name']:v for v in pi['pieces']}
changed=subprocess.check_output(['git','diff','--name-only','c9b14f4','--','rok/Assets/Resources/Art/ui/meta'],cwd=ROOT).decode().splitlines()
changed=[s for s in changed if s.endswith('.png')]
used={};errors=[];external=set();hanja=set()
for pg in d['pages']:
    scrolls={s['id'] for s in pg.get('scrolls',[])}
    for n in pg['nodes']:
        if n.get('in') and n['in'] not in scrolls:errors.append(pg['name']+' 스크롤 없음 '+n['in'])
        for key in ([n['piece']] if n.get('piece') else n.get('pieces',[])):
            used.setdefault(key,set()).add(pg['name'])
        for t in ([n['text']] if n.get('text') else n.get('texts',[])):
            hanja.update(c for c in t if '\u4e00'<=c<='\u9fff')
        if n.get('go') not in [None,'back','battle']+[v['name'] for v in d['pages']]:external.add(n['go'])
    used.setdefault(pg['bg'],set()).add(pg['name'])
for group in ('top','nav'):
    for n in d[group]:
        for key in ([n['piece']] if n.get('piece') else n.get('pieces',[])):used.setdefault(key,set()).add('공통')

# 페이지 전용 캐릭터도 모바일용 긴 변 512px 이내로 보관한다.
for path in changed:
    p=ROOT/path
    if not p.exists():continue
    key=p.relative_to(ART).with_suffix('').as_posix()
    im=Image.open(p).convert('RGBA')
    if p.name.startswith('animal_') and max(im.size)>512:
        old=WORK/'이전조각'/p.relative_to(ART);old.parent.mkdir(parents=True,exist_ok=True)
        if not old.exists():shutil.copy2(p,old)
        im.thumbnail((512,512),Image.Resampling.LANCZOS);im.save(p)
    if key in lookup:lookup[key].update(w=im.width,h=im.height)
save_json(ART/'pieces.json',pi)

manifest=[]
for key,where in sorted(used.items()):
    p=ART/(key+'.png')
    if not p.exists():errors.append('조각 없음 '+key);continue
    if key not in lookup:errors.append('메타데이터 없음 '+key);continue
    v=lookup[key];im=Image.open(p)
    if im.size!=(v['w'],v['h']):errors.append('크기 불일치 '+key)
    sl=v.get('slice') or [0,0,0,0]
    if sl[0]+sl[1]>=im.width or sl[2]+sl[3]>=im.height:errors.append('9분할 범위 오류 '+key)
    manifest.append(dict(file='rok/Assets/Resources/Art/ui/meta/'+key+'.png',name=key,w=im.width,h=im.height,slice=sl,pages=sorted(where)))
cmap=TTFont(ROOT/'rok/Assets/Resources/Fonts/hanja.otf').getBestCmap()
missing=[c for c in sorted(hanja) if ord(c) not in cmap]
if missing:errors.append('한자 누락 '+''.join(missing))
save_json(WORK/'조각목록.json',dict(기준크기=[1080,1920],조각=manifest))
save_json(WORK/'검수결과.json',dict(페이지수=len(d['pages']),참조조각수=len(manifest),한자=''.join(sorted(hanja)),오류=errors,기능미구현이동=sorted(external),Unity실행검증=False))

chars=[p for p in changed if Path(p).name.startswith('animal_')]
sheet=Image.new('RGBA',(1280,200*((len(chars)+7)//8)),(69,78,95,255));draw=ImageDraw.Draw(sheet)
for i,path in enumerate(chars):
    im=Image.open(ROOT/path).convert('RGBA');im.thumbnail((150,166),Image.Resampling.LANCZOS)
    x=i%8*160;y=i//8*200;sheet.alpha_composite(im,(x+(160-im.width)//2,y+166-im.height));draw.text((x+3,y+174),Path(path).stem.replace('animal_','')[:24],fill='white')
sheet.convert('RGB').save(WORK/'확인용-페이지동물.png')
print(json.dumps(dict(페이지=len(d['pages']),조각=len(manifest),오류=errors),ensure_ascii=False))
