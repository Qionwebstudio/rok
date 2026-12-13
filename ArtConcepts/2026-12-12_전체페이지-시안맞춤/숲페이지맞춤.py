from 조립도구 import *
import copy
p=ROOT/'rok/Assets/Resources/Pages.json';d=json.loads(p.read_text(encoding='utf-8-sig'))
base=json.loads((WORK/'이전-Pages.json').read_text(encoding='utf-8-sig'))
name=sys.argv[1];pg=copy.deepcopy(next(v for v in base['pages'] if v['name']==name));nodes=pg['nodes']
S=1080/941
def pic(key,x,y,w=0,h=0,**kw):
    n=dict(piece=key,x=round(x*S),y=round(y*S));n.update(kw)
    if w:n['w']=round(w*S)
    if h:n['h']=round(h*S)
    nodes.append(n)
def txt(t,x,y,size=32,**kw):nodes.append(dict(text=t,x=round(x*S),y=round(y*S),size=size,**kw))
if name=='element':
    nodes[:]=[n for n in nodes if n.get('y',0)<390 or n.get('y',0)>=1230]
    # 원판 뒤에 해당 구획의 동물과 스킬을 순서대로 얹는다.
    details=nodes[8:];nodes[8:]=[]
    pic('element/element_wheel',470,672,900,690,anchor='mid')
    for key,x,y,w in [('deer_wood',470,357,100),('phoenix_fire',749,475,170),('goat_earth',735,799,140),('tiger_metal',213,802,140),('dragon_water',210,485,130)]:pic('element2/animal_'+key,x,y,w,anchor='mid')
    coords={'wood':[(470,430),(470,500),(470,565)],'fire':[(689,562),(660,634),(646,706)],'earth':[(600,785),(611,857),(622,933)],'metal':[(344,785),(326,857),(314,933)],'water':[(251,562),(280,634),(293,706)]}
    for el,points in coords.items():
        for j,(x,y) in enumerate(points):pic('shared/icon_lock' if j==2 else 'element/emblem_'+el,x,y,0,62,anchor='mid')
    for t,x,y in [('木',382,433),('火',779,569),('土',737,885),('金',215,887),('水',165,566)]:txt(t,x,y,42,color='#fff3d6',outline='#3a200c',anchor='mid')
    txt('특성 포인트',470,696,28,color='#fff3d6',outline='#3a200c',anchor='mid');txt('3',470,742,60,color='#ffe14d',outline='#3a200c',anchor='mid')
    nodes.extend(details)
    for n in nodes:
        if n.get('piece')=='shared/panel_paper_pinned':n['h']=430
        if n.get('y')==1236:n['y']=1175
elif name=='map':
    nodes[:]=[n for n in nodes if not n.get('sprite') and not n.get('sprites')]
    mapping={(175,1040):(163,800),(330,925):(335,790),(560,915):(500,770),(800,880):(663,730),(820,740):(630,590),(560,680):(396,550),(330,620):(250,470),(360,505):(396,414),(640,465):(587,386),(880,470):(770,330)}
    for n in nodes:
        pos=(n.get('x'),n.get('y'))
        if pos in mapping:n['x'],n['y']=[round(v*S) for v in mapping[pos]]
        if n.get('text','').startswith('2-') and n['text'] in ['2-'+str(i) for i in range(1,11)]:
            k=int(n['text'].split('-')[1]);xy=list(mapping.values())[k-1];n.update(x=round(xy[0]*S),y=round((xy[1]+(8 if k<4 else 0))*S))
        if n.get('piece')=='map/icon_chest_reward':n.update(x=round(505*S),y=round(653*S),h=110)
        if n.get('piece')=='shared/tab_leaf_on' and n.get('text')=='일반':n.update(x=390,y=1060)
        if n.get('piece')=='shared/tab_leaf_off' and n.get('text')=='도전':n.update(x=710,y=1068)
        if n.get('piece')=='shared/panel_paper' and n.get('w')==1040:n.update(piece='map2/book_detail',y=1380,h=620)
        if n.get('piece','').startswith('map/node_'):
            n['w']=145 if n['piece']!='map/node_boss' else 170
        if n.get('piece')=='shared/btn_wood_arrow':n.update(w=565,h=175)
    insert=[]
    for key,x,y,w in [('dragon',125,356,110),('boar',498,344,110),('tiger',651,498,125),('rabbit',833,479,100),('goat',80,677,130),('phoenix',266,632,140),('monkey',838,631,120),('ox',847,784,140)]:
        insert.append(dict(piece='map2/animal_'+key+'_scene',x=round(x*S),y=round(y*S),w=round(w*S),anchor='mid'))
    nodes[8:8]=insert
    for n in list(nodes):
        if n.get('piece') in ['map/node_clear','map/node_locked']:
            nodes.append(dict(piece='shared/icon_check' if n['piece']=='map/node_clear' else 'shared/icon_lock',x=n['x'],y=n['y']-42,h=44,anchor='mid'))
    for i,key in enumerate(['boar','snake','goat']):
        path='traits2/animal_snake_card' if key=='snake' else 'map2/animal_'+key+'_scene'
        pic(path,130+135*i,1240,115,anchor='bottom')
        pic('element/emblem_'+['fire','water','earth'][i],165+135*i,1170,0,40,anchor='bottom')
elif name=='journey':
    nodes[:]=[n for n in nodes if not n.get('sprite')]
    for key,x,y,w in [('rabbit',214,329,90),('tiger',743,389,110),('goat',119,408,90),('dragon',803,310,110)]:pic('map2/animal_'+key+'_scene',x,y,w)
    for n in list(nodes):
        if n.get('piece')=='journey/chapter_art':n.update(y=402,h=390,w=1060)
        if n.get('piece')=='shared/panel_paper' and n.get('w')==1040:n.update(piece='map2/book_detail',h=730)
        if n.get('piece')=='journey/boss_card':n.update(w=940,h=170)
        if n.get('piece')=='journey/card_stage_selected':
            nodes.insert(nodes.index(n),dict(piece='shared/nav_glow',x=n['x'],y=n['y'],w=300,h=150,anchor='mid'))
elif name=='onboarding':
    nodes[:]=[n for n in nodes if not n.get('sprite') and n.get('piece')!='onboarding/mascot_scribe']
    arrows=[n for n in nodes if n.get('piece')=='onboarding/dropdown_arrow']
    nodes[:]=[n for n in nodes if n not in arrows]
    for n in nodes:
        if n.get('piece')=='onboarding/pillar_card_empty':n.update(w=200,h=132)
    nodes.extend(arrows)
    pic('onboarding2/animal_rat_scribe',824,760,210)
    txt('子',781,798,36)
if name!='onboarding':
    pg.update(top=False,nav=False)
    # 숲 시안의 나무 정보줄과 네 칸 메뉴를 페이지별로 복원한다.
    pic('shared/top_bar',470,43,941,85)
    txt('천명록',112,43,46,color='#fff3d6',outline='#3a200c')
    for i,(icon,value) in enumerate([('heart','30/30'),('coin','2,480'),('essence','120')]):
        pic('shared/icon_'+icon,265+220*i,43,0,40);txt(value,330+220*i,43,32,color='#fff3d6',outline='#3a200c');pic('shared/icon_plus',395+210*i,43,0,36,go='shop')
    pic('shared/icon_settings',885,43,0,55,go='settings')
    pic('shared/nav_bar',470,1604,941,120,anchor='bottom')
    active=2 if name in ('map','journey') else 1
    pic('shared/nav_glow',150+215*active,1585,200,160,anchor='bottom')
    for i,(key,label,go) in enumerate([('home','홈','home'),('traits','특성','traits'),('map','맵','map'),('shop','상점','shop')]):
        pic('shared/nav_'+key,150+215*i,1547,150,anchor='bottom',go=go)
        pic('shared/nav_label',150+215*i,1610,150,58,anchor='bottom',text=label,size=40,go=go)
for i,v in enumerate(d['pages']):
    if v['name']==name:d['pages'][i]=pg
save_json(p,d)
