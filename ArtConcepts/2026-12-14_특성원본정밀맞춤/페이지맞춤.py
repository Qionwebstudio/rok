from pathlib import Path
import json
W=Path(__file__).parent;R=W.parents[1]
d=json.loads((W/'이전-Pages.json').read_text(encoding='utf-8-sig'))
FONT='Fonts/ui_bold';INK='#17131d'
def text_style(n):
    if n.get('text') or n.get('texts'):
        t=n.get('text','')+''.join(n.get('texts',[]))
        if not any('\u4e00'<=c<='\u9fff' for c in t):n['font']=FONT
        n.setdefault('color',INK)
        # 어두운 본문은 글꼴 본래의 획을 사용한다. 외곽선은 흰 글자에만 남긴다.
        if n.get('color') in (INK,'#191622','#ef1818'):n.pop('outline',None)
    return n
def pic(k,x,y,w=0,h=0,**kw):
    n=dict(piece=k,x=x,y=y,**kw)
    if w:n['w']=w
    if h:n['h']=h
    nodes.append(text_style(n))
def txt(t,x,y,s=36,**kw):nodes.append(text_style(dict(text=t,x=x,y=y,size=s,**kw)))
def nav():
    pic('traits2/nav_tray',540,1818,1040,172,anchor='bottom')
    for i,(label,ic,go) in enumerate(zip(['도감','특성','홈','상점','임무'],['codex','traits','home','shop','quest'],['codex','traits','home','shop','quest'])):
        x=142+199*i
        pic('traits2/nav_tile_on' if i==1 else 'traits2/nav_tile_off',x,1820,196,146,anchor='bottom',go=go)
        pic('shared2/nav5_'+ic,x,1795,h=65,anchor='bottom')
        txt(label,x,1864,34,anchor='bottom')
def frame():pic('traits2/screen_frame',540,960,1080,1920)
def strengthen_labels(items):
    out=[]
    for n in items:
        out.append(n)
        if n.get('text') and n.get('color') in (INK,'#191622') and n.get('font')==FONT:
            # 기존 배치 기능으로 0.8px만 보강한다. 굵은 외곽선을 쓰지 않아 한글 속 공간을 보존한다.
            q={k:v for k,v in n.items() if k in ('text','x','y','w','h','tx','ty','size','font','color','align','tw','anchor','in')}
            q['x']+=0.8;q['y']+=0.4;out.append(q)
    return out

for pg in d['pages']:
    if pg['name']=='traits':
        nodes=[]
        for n in pg['nodes']:
            if n.get('anchor')=='bottom':continue
            if n.get('text') in ('천','명','록'):continue
            if n.get('piece')=='traits2/title_cloud_deco':
                pic('traits2/logo_cheongmyeong',540,205,350);continue
            if n.get('text')=='특성':n.update(piece='traits2/label_leaf',w=430,h=70,size=43,ty=5)
            if n.get('piece')=='traits2/emblem_medallion':n.update(w=500,y=470)
            if n.get('piece')=='traits2/tab_tray':n.update(w=970,h=111)
            if n.get('piece')=='traits2/tab_on':n.update(x=305,w=475,h=88,size=42)
            if n.get('piece')=='traits2/tab_off':n.update(x=788,w=455,h=82,size=42)
            if n.get('in')=='animals':
                row=round((n['y']-850)/334)
                # 실제 동물 행은 카드 중심을 기준으로 다시 고정한다.
                row=max(0,min(2,row));n['y']-=row*14
                if n.get('piece') in ['traits2/card_animal','traits2/card_animal_locked']:n['h']=292
                if n.get('piece')=='traits2/card_select_glow':n.update(w=258,h=308)
                if n.get('size')==35:n.update(size=33,y=n['y']-6)
                if n.get('size')==31:n['size']=30
                if n.get('size')==26:n['size']=25
            nodes.append(text_style(n))
        for i in (6,10):
            x=154+i%4*257;y=850+i//4*320
            pic('traits2/icon_lock_simple',x+95,y-116,39,**{'in':'animals'})
        nav();frame()
        pg['nodes']=strengthen_labels(nodes)
        pg['scrolls']=[dict(id='animals',x=540,y=1186,w=1050,h=1010,contentH=1030)]
    elif pg['name']=='trait_detail':
        nodes=[]
        pic('shared2/label_pill',180,75,240,66,text='목록으로',tx=18,size=31,go='back')
        pic('traits2/icon_back_chevron',90,75,25)
        pic('traits2/label_leaf',625,75,470,74,text='쥐',tx=-20,size=49)
        pic('traits2/badge_water_round',760,75,64,64,text='수',size=32,color='#ffffff',outline=INK)
        pic('traits2/stage_stone',540,422,590)
        pic('traits2/cloud_stage',540,350,430)
        pic('traits2/animal_rat_card',540,325,286)
        pic('shared2/label_pill',540,466,194,58,text='Lv.6',size=33)
        pic('home2/bar_frame_dark',540,530,440,50)
        pic('home2/bar_fill_cyan',540,530,430,39,fill=.64)
        pic('traits2/icon_puzzle_empty',336,530,70)
        txt('32/50',552,532,33,color='#ffffff',outline=INK)
        pic('traits2/tab_tray',540,625,970,102)
        for i,label in enumerate(['새끼','성체','왕','영수']):
            x=180+240*i
            pic('traits2/tab_on' if i==1 else 'traits2/tab_off',x,625,233,80,text=label,size=35,color='#ffffff' if i==1 else INK,outline=INK)
            if i>=2:pic('traits2/icon_lock_simple',x+82,602,40)
        for x,label,value,icon in [(210,'공격력','120','sword'),(540,'공격 속도','0.8초','feather'),(870,'공격 범위','원거리','target')]:
            pic('traits2/card_stat',x,765,315,136)
            pic('traits2/icon_'+icon,x-98,738,44)
            txt(label,x+25,738,31)
            txt(value,x,792,37)
        pic('traits2/panel_skill',540,995,970,250)
        pic('shared2/label_pill',540,884,280,50,text='스킬',size=36)
        for x in [410,670]:pic('traits2/icon_cloud_spirit',x,884,65)
        for x,label,key in [(340,'물결 타격','wave'),(740,'물방울 탄','drop')]:
            pic('traits2/skill_water_'+key,x,978,164)
            txt(label,x,1080,32)
        pic('traits2/card_stat',540,1345,990,350)
        pic('traits2/label_leaf',540,1163,430,66,text='성장 특성',size=35)
        rows=[('공격력','+5%','Lv.3'),('물결 타격 강화','','Lv.6'),('공격 속도','+5%','Lv.9'),('추가 타격','+1','Lv.12')]
        for i,(label,bonus,lv) in enumerate(rows):
            y=1230+i*78;locked=i>=2
            pic('traits2/row_trait_locked' if locked else 'traits2/row_trait',540,y,950,66)
            pic('traits2/icon_star4',112,y,39)
            txt(label,352,y,31,tw=365,align='left',color='#ffffff' if locked else INK,outline=INK if locked else None)
            if bonus:txt(bonus,{0:330,2:375,3:367}[i],y,32,color='#9cff00',outline=INK)
            pic('traits2/pill_lv_grey' if locked else 'traits2/pill_lv_cyan',884,y,165,49,text=lv,size=30,color='#ffffff',outline=INK)
            if locked:pic('traits2/icon_lock_simple',981,y-15,39)
        pic('traits2/panel_bottom',540,1610,990,188)
        pic('traits2/puzzle_rat_face',165,1610,145)
        pic('home2/bar_frame_dark',445,1576,320,42)
        pic('home2/bar_fill_cyan',445,1576,310,34,fill=.64)
        txt('32/50',445,1576,30,color='#ffffff',outline=INK)
        txt('18개 부족',445,1636,31,color='#ef1818',outline='#ef1818')
        pic('traits2/btn_grey',825,1570,330,66,text='업그레이드',size=32)
        pic('traits2/btn_teal',825,1646,330,66,text='조각 획득',size=33,color='#ffffff',outline=INK,go='shop_daily')
        nav();frame();pg.update(nodes=strengthen_labels(nodes),nav=False,top=False)

(R/'rok/Assets/Resources/Pages.json').write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('traits and trait_detail layout complete')
