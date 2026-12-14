from pathlib import Path
import json, shutil
from PIL import Image, ImageDraw, ImageFont
from fontTools import subset

W=Path(__file__).parent; R=W.parents[1]; A=R/'rok/Assets/Resources/Art/ui/meta'
G=Path('C:/Users/ckdal/.codex/generated_images/01a26568-87d1-7c90-86dc-f91b96d704b1')
def save(p,d): p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
meta=json.loads((W/'이전-pieces.json').read_text(encoding='utf-8-sig'))
def register(key,im,sl=None):
    dest=A/(key+'.png'); backup=W/'이전조각'/(key+'.png')
    if dest.exists() and not backup.exists():
        backup.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(dest,backup)
    dest.parent.mkdir(parents=True,exist_ok=True);im.save(dest)
    meta['pieces']=[v for v in meta['pieces'] if v['name']!=key]
    meta['pieces'].append(dict(name=key,w=im.width,h=im.height,slice=sl))
def generated(uid,label,key,width=None,height=None,sl=None):
    src=G/('exec-'+uid+'.png');shutil.copy2(src,W/('생성원본-'+label+'.png'))
    im=Image.open(src).convert('RGBA')
    if im.getchannel('A').getextrema()[0]==0:
        im=im.crop(im.getchannel('A').point(lambda a:255 if a>20 else 0).getbbox())
    if width and height:im=im.resize((width,height),Image.Resampling.LANCZOS)
    elif width:im=im.resize((width,round(im.height*width/im.width)),Image.Resampling.LANCZOS)
    register(key,im,sl)

if __name__=='__main__':
    generated('c67c1f93-c789-4ce8-9cb7-f95b3f2abc84','천명록로고','traits2/logo_cheongmyeong',640)
    generated('b729a989-5d58-4289-bdee-db80fd1f6c5f','석실배경','traits2/bg_traits_list',1080,1920)
    # 상세도 같은 건축 배경을 공유하고 무대만 별도 조각으로 배치한다.
    register('traits2/bg_traits_detail',Image.open(A/'traits2/bg_traits_list.png'))
    save(A/'pieces.json',meta)
    chars=set(chr(c) for c in range(32,127))
    for a in range(0xB0,0xC9):
        for b in range(0xA1,0xFF):
            try:chars.add(bytes([a,b]).decode('euc_kr'))
            except UnicodeDecodeError:pass
    data=json.loads((W/'이전-Pages.json').read_text(encoding='utf-8-sig'))
    for p in data['pages']:
        for n in p['nodes']:
            chars.update(n.get('text',''))
            for t in n.get('texts',[]):chars.update(t)
    font=subset.load_font(str(W/'BlackHanSans-Regular.ttf'),subset.Options())
    options=subset.Options();options.name_IDs=['*'];options.name_legacy=True;options.name_languages=['*']
    sub=subset.Subsetter(options=options);sub.populate(text=''.join(chars));sub.subset(font)
    font.save(R/'rok/Assets/Resources/Fonts/ui_bold.ttf')
    shutil.copy2(W/'OFL-ui-bold.txt',R/'rok/Assets/Resources/Fonts/OFL-ui-bold.txt')
    out=Image.new('RGB',(1080,420),'#fff0d8');draw=ImageDraw.Draw(out)
    for y,fn,label in [(35,R/'rok/Assets/Resources/Fonts/jua.ttf','기존 주아체'),(220,W/'BlackHanSans-Regular.ttf','변경 검은고딕')]:
        f=ImageFont.truetype(str(fn),44);draw.text((30,y),label,fill='#2d2237',font=f)
        draw.text((30,y+64),'지지 동물   신수   공격력 120   32/50',fill='#151321',font=f)
    out.save(W/'비교-글꼴-주아체-검은고딕.png')
    print('로고·배경 등록, 글꼴 저장 완료')
