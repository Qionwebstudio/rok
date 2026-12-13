from 조립도구 import *
p=ROOT/'rok/Assets/Resources/Pages.json';d=json.loads(p.read_text(encoding='utf-8-sig'))
kind=sys.argv[1];nodes=[]
def piece(key,x,y,w=0,h=0,**kw):
    n=dict(piece=key,x=x,y=y);n.update(kw)
    if w:n['w']=w
    if h:n['h']=h
    nodes.append(n)
def text(t,x,y,size=36,**kw):
    kw.setdefault('color','#191622');nodes.append(dict(text=t,x=x,y=y,size=size,**kw))
if kind=='traits':
    pg=dict(name=kind,bg='traits2/bg_traits_list',bareTop=True,nodes=nodes,scrolls=[dict(id='animals',x=540,y=1250,w=1020,h=1000,contentH=1080,track='traits2/pill_lv_grey',thumb='traits2/pill_lv_cyan',barX=1035,barW=12)])
    piece('traits2/title_cloud_deco',540,280,350)
    text('천명록',540,250,78,color='#ffd12b',outline='#201323')
    piece('shared2/label_pill',540,360,370,64,text='특성',size=44)
    piece('traits2/emblem_medallion',540,510,400)
    piece('traits2/tab_tray',540,697,950,110)
    piece('traits2/tab_on',310,697,475,100,text='지지 동물',size=42,color='#ffffff',outline='#211752')
    piece('traits2/tab_off',782,697,450,90,text='신수',size=42,go='guardian')
    animals=['rat','ox','tiger','rabbit','dragon','snake','horse','goat','monkey','rooster','dog','pig']
    names=['쥐','소','호랑이','토끼','용','뱀','말','양','원숭이','닭','개','돼지']
    counts=['32/50','9/50','70/70','12/50','91/70','3/50','11/50','68/70','7/50','50/50','0/50','18/50']
    for i,(animal,name,count) in enumerate(zip(animals,names,counts)):
        x=168+(i%4)*247;y=930+(i//4)*304;locked=i in (6,10);group={'in':'animals'}
        piece('traits2/card_animal_locked' if locked else 'traits2/card_animal',x,y,228,285,go='trait_detail',**group)
        if i==0:piece('traits2/card_select_glow',x,y,246,303,**group)
        piece('traits2/animal_'+animal+'_card',x,y-45,190,**group)
        text('Lv.'+('6' if i in (0,2,4,7,9) else '1'),x,y+36,28,**group)
        piece('home2/bar_frame_dark',x,y+77,170,28,**group)
        a,b=map(int,count.split('/'));piece('home2/bar_fill_cyan',x,y+77,162,22,fill=min(1,a/b),**group)
        nodes.append(dict(text=count,x=x,y=y+78,size=23,color='#ffffff',outline='#1b1935',**group))
        text(name,x,y+115,30,**group)
        if locked:text('미보유',x,y-10,26,**group)
        if i in (0,2,4,9):piece('traits2/icon_arrow_up',x+86,y+65,35,**group)
else:
    pg=dict(name=kind,bg='traits2/bg_traits_detail',top=False,navAs='traits',nodes=nodes)
    piece('shared2/label_pill',180,76,250,66,text='< 목록으로',size=32,go='back')
    piece('shared2/label_pill',540,185,380,74,text='쥐  水',size=45)
    piece('traits2/icon_cloud_spirit',540,450,390)
    piece('traits2/animal_rat_card',540,415,230)
    piece('shared2/label_pill',540,525,190,55,text='Lv.6',size=32)
    piece('home2/bar_frame_dark',540,582,410,48)
    piece('home2/bar_fill_cyan',540,582,400,38,fill=.64)
    nodes.append(dict(text='32/50',x=540,y=582,size=30,color='#ffffff',outline='#151329'))
    piece('traits2/tab_tray',540,675,970,90)
    for i,t in enumerate(['새끼','성체','왕','영수']):
        piece('traits2/tab_on' if i==1 else 'traits2/tab_off',180+240*i,675,233,80,text=t,size=36,color='#ffffff' if i==1 else '#191622')
        if i>1:piece('shared2/icon_lock2',260+240*i,650,35)
    for i,(t,ic) in enumerate(zip(['공격력\n120','공격 속도\n0.8초','공격 범위\n원거리'],['sword','feather','target'])):
        piece('traits2/card_stat',210+i*330,805,315,125,text=t,size=32)
        piece('traits2/icon_'+ic,140+i*330,768,44)
    piece('traits2/panel_skill',540,1005,970,230)
    piece('shared2/label_pill',540,892,270,50,text='스킬',size=34)
    for i,(ic,t) in enumerate([('wave','물결 타격'),('drop','물방울 탄')]):
        piece('traits2/skill_water_'+ic,350+i*380,995,165)
        text(t,350+i*380,1080,30)
    piece('shared2/label_pill',540,1165,360,55,text='성장 특성',size=36)
    for i,t in enumerate(['공격력 +5%','물결 타격 강화','공격 속도 +5%','추가 타격 +1']):
        y=1230+i*70
        piece('traits2/row_trait_locked' if i>1 else 'traits2/row_trait',540,y,970,64)
        piece('traits2/icon_star4',112,y,35)
        nodes.append(dict(text=t,x=450,y=y,size=30,tw=580,align='left',color='#ffffff' if i>1 else '#191622'))
        piece('traits2/pill_lv_grey' if i>1 else 'traits2/pill_lv_cyan',894,y,160,46,text='Lv.'+str((i+1)*3),size=28)
    piece('traits2/panel_bottom',540,1590,990,170)
    piece('traits2/puzzle_rat_face',170,1590,135)
    piece('home2/bar_frame_dark',450,1555,310,38)
    piece('home2/bar_fill_cyan',450,1555,300,30,fill=.64)
    text('32/50',450,1555,28)
    nodes.append(dict(text='18개 부족',x=450,y=1610,size=28,color='#d71919'))
    piece('traits2/btn_grey',825,1548,330,66,text='업그레이드',size=32)
    piece('traits2/btn_teal',825,1620,330,66,text='조각 획득',size=32,go='shop_daily')
found=False
for i,v in enumerate(d['pages']):
    if v['name']==kind:d['pages'][i]=pg;found=True
if not found:d['pages'].append(pg)
save_json(p,d)
