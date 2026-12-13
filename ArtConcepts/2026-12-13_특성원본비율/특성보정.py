from pathlib import Path
import json,shutil
from PIL import Image
W=Path(__file__).parent;R=W.parents[1];A=R/'rok/Assets/Resources/Art/ui/meta'
def save(p,v):p.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
meta=json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))
def register(key,im,sl=None):
    p=A/(key+'.png');backup=W/'이전조각'/(key+'.png');backup.parent.mkdir(parents=True,exist_ok=True)
    if p.exists() and not backup.exists():shutil.copy2(p,backup)
    im.save(p);meta['pieces']=[v for v in meta['pieces'] if v['name']!=key]
    meta['pieces'].append(dict(name=key,w=im.width,h=im.height,slice=sl))
g=Path('C:/Users/ckdal/.codex/generated_images/01a26568-87d1-7c90-86dc-f91b96d704b1')
for key,id,label,limit,sl in [('traits2/icon_puzzle_empty','9f878061-9726-43f3-a74b-fdf552d3a23c','빈퍼즐',160,None),('traits2/nav_tray','51790904-953a-437c-90f9-9a30427f31a4','하단메뉴판',1080,[90,90,30,30])]:
    src=g/('exec-'+id+'.png');shutil.copy2(src,W/('원본-'+label+'.png'))
    im=Image.open(src).convert('RGBA');im=im.crop(im.getchannel('A').point(lambda a:255 if a>64 else 0).getbbox());im.thumbnail((limit,limit),Image.Resampling.LANCZOS)
    out=Image.new('RGBA',(im.width+8,im.height+8));out.alpha_composite(im,(4,4));register(key,out,sl)
# 원본 픽셀을 확대해 테두리 밖의 흰 캔버스를 화면 밖으로 보낸다.
for key in ['traits2/bg_traits_list','traits2/bg_traits_detail']:
    backup=W/'이전조각'/(key+'.png');src=backup if backup.exists() else A/(key+'.png')
    im=Image.open(src).convert('RGBA');register(key,im.crop((32,32,im.width-32,im.height-32)).resize((1080,1920),Image.Resampling.LANCZOS))
save(A/'pieces.json',meta)
d=json.loads((W/'이전-Pages.json').read_text(encoding='utf-8-sig'))
n=[]
def pic(key,x,y,w=0,h=0,**kw):
    z=dict(piece=key,x=x,y=y,**kw)
    if w:z['w']=w
    if h:z['h']=h
    n.append(z)
def txt(t,x,y,size=36,**kw):
    kw.setdefault('color','#17131d');n.append(dict(text=t,x=x,y=y,size=size,**kw))
def nav():
    pic('traits2/nav_tray',540,1815,1060,200,anchor='bottom')
    for i,(ic,label,go) in enumerate(zip(['codex','traits','home','shop','quest'],['도감','특성','홈','상점','임무'],['codex','traits','home','shop','quest'])):
        x=136+i*202
        pic('shared2/nav5_tile_on' if i==1 else 'shared2/nav5_tile_off',x,1814,198,174,anchor='bottom',go=go)
        pic('shared2/nav5_'+ic,x,1787,0,82,anchor='bottom')
        txt(label,x,1860,42,anchor='bottom')
for i,(ic,val) in enumerate([('heart','30/30'),('coin','2,480'),('droplet','120')]):
    x=260+i*260;pic('shared2/res_pill',x,76,244,64);pic('shared2/icon_droplet' if ic=='droplet' else 'shared2/icon_'+ic+'2',x-84,75,0,58)
    txt(val,x,78,35,color='#ffffff',outline='#17131d');pic('shared2/icon_plus_green',x+90,75,0,40,go='shop')
pic('shared2/btn_settings_round',1012,75,0,72,go='settings')
pic('traits2/title_cloud_deco',540,264,350)
# 글자 자체는 번역 가능한 노드로 유지하고 금색 면과 어두운 외곽을 겹친다.
for t,x,y,s in [('천',432,225,103),('명',535,219,111),('록',641,213,118)]:
    txt(t,x,y+5,s,color='#d78500',outline='#1a1010')
    txt(t,x,y,s-3,color='#ffce28',outline='#25110c')
pic('shared2/label_pill',540,332,400,66,text='특성',ty=10,size=46,color='#17131d')
pic('traits2/emblem_medallion',540,462,420)
pic('traits2/tab_tray',540,610,1000,116)
pic('traits2/tab_on',300,610,498,100,text='지지 동물',tx=42,size=44,color='#ffffff',outline='#20152d')
pic('traits2/tab_off',788,610,480,94,text='신수',tx=35,size=44,color='#17131d',go='guardian')
pic('traits2/icon_paw',154,607,70)
pic('traits2/icon_cloud_spirit',709,607,76)
animals=['rat','ox','tiger','rabbit','dragon','snake','horse','goat','monkey','rooster','dog','pig']
names=['쥐','소','호랑이','토끼','용','뱀','말','양','원숭이','닭','개','돼지']
counts=['32/50','9/50','70/70','12/50','91/70','3/50','11/50','68/70','7/50','50/50','0/50','18/50']
for i,(animal,label,count) in enumerate(zip(animals,names,counts)):
    x=154+i%4*257;y=850+i//4*334;group={'in':'animals'};locked=i in (6,10)
    pic('traits2/card_animal_locked' if locked else 'traits2/card_animal',x,y,242,310,go='trait_detail',**group)
    if i==0:pic('traits2/card_select_glow',x,y,260,328,**group)
    pic('traits2/animal_'+animal+'_card',x,y-49,204,**group)
    txt('Lv.'+('6' if i in (0,2,4,7,9) else '1'),x,y+43,31,**group)
    pic('home2/bar_frame_dark',x+10,y+83,178,30,**group)
    a,b=map(int,count.split('/'));pic('traits2/bar_fill_green' if a>=b else 'home2/bar_fill_cyan',x+10,y+83,170,24,fill=min(1,a/b),**group)
    pic('traits2/icon_puzzle_empty',x-80,y+82,42,**group)
    txt(count,x+16,y+86,26,color='#ffffff',outline='#17131d',**group)
    txt(label,x,y+128,35,**group)
    if locked:txt('미보유',x,y+5,30,color='#ffffff',outline='#17131d',**group)
    if i in (0,2,4,9):pic('traits2/icon_arrow_up',x+95,y+66,44,**group)
nav()
for pg in d['pages']:
    if pg['name']=='traits':pg.update(nodes=n,top=False,nav=False,scrolls=[dict(id='animals',x=540,y=1190,w=1050,h=1030,contentH=1050,track='traits2/pill_lv_grey',thumb='traits2/pill_lv_cyan',barX=1063,barW=9)])
    if pg['name']=='trait_detail':
        n=pg['nodes'];pg['nav']=False
        for z in n:
            if (z.get('text') or z.get('texts')) and z.get('color') in (None,'#4a2a12'):z['color']='#17131d'
        pic('traits2/icon_puzzle_empty',350,582,64)
        for x in [418,662]:pic('traits2/icon_cloud_spirit',x,891,68)
        nav()
save(R/'rok/Assets/Resources/Pages.json',d)

