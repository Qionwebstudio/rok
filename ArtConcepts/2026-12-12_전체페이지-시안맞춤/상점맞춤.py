from 조립도구 import *
import copy
p=ROOT/'rok/Assets/Resources/Pages.json'
d=json.loads(p.read_text(encoding='utf-8-sig'))
base=json.loads((WORK/'이전-Pages.json').read_text(encoding='utf-8-sig'))
name=sys.argv[1]
pg=copy.deepcopy(next(v for v in base['pages'] if v['name']==name))
if name=='shop':
    scene=Image.open(ART/'shop2/shop_scene_tall.png').convert('RGBA')
    back=scene.copy();back.paste((0,0,0,0),(0,293,scene.width,scene.height))
    front=Image.new('RGBA',scene.size);front.paste(scene.crop((0,293,scene.width,scene.height)),(0,293))
    register('shop2/shop_scene_back',back);register('shop2/shop_scene_front',front)
    nodes=pg['nodes'];out=[]
    for n in nodes:
        sp=n.get('sprite','');piece=n.get('piece','');y=n.get('y',0)
        if piece=='shop2/shop_scene_tall':
            out.extend([dict(piece='shop2/shop_scene_back',x=540,y=500,w=1000),dict(piece='shop2/animal_pig_merchant',x=340,y=570,w=330,py=0),dict(piece='shop2/chest_animal_puzzles',x=650,y=550,w=200,py=0),dict(piece='shop2/shop_scene_front',x=540,y=500,w=1000)]);continue
        if sp and y<600:continue
        if sp:
            if 1300<y<1420:continue
            n.pop('sprite',None);n.pop('flip',None);n['py']=0
            if y==930:n.update(piece='shop2/puzzle_rat_face',w=92)
            elif y==1080:n.update(piece='shop2/animal_rat_package',w=220)
            elif y==1100:n.update(piece='shop2/animal_pig_package',w=230)
            elif y==1492:n.update(piece='shop2/animal_fox_spirit',w=280)
        if piece=='shop2/chest_paw_open':n.update(piece='shop2/chest_animal_puzzles',h=260)
        if piece=='shop2/panel_package':n['h']=400
        if n.get('y',0)>700:n['y']-=65
        out.append(n)
    pg['nodes']=out
    pg['scrolls']=[dict(id='products',x=540,y=1020,w=1080,h=1440,contentH=1950,anchor='top')]
    for n in out:
        if n.get('y',0)>295:n['in']='products'
    for i,animal in enumerate(['토끼','호랑이','청룡']):
        out.extend([dict(piece='shop2/card_shop_item',x=210+330*i,y=1790,w=310,h=340,**{'in':'products'}),dict(x=210+330*i,y=1730,text=animal+' 조각',size=34,**{'in':'products'}),dict(piece='shop2/puzzle_rat_face',x=210+330*i,y=1810,h=115,**{'in':'products'}),dict(piece='shared2/btn_blue_gold',x=210+330*i,y=1900,w=270,h=70,text='500',size=36,go='buy',**{'in':'products'})])
elif name=='shop_daily':
    pg['nodes']=[n for n in pg['nodes'] if not n.get('sprites')]
    pg['scrolls']=[dict(id='daily',x=540,y=1110,w=1080,h=1280,contentH=1850)]
    for n in pg['nodes']:
        if n.get('y',0)>470:n['in']='daily'
        if n.get('sprites'):
            n['pieces']=['traits2/animal_'+s.split('/')[-1]+'_card' for s in n.pop('sprites')]
            n.update(w=150,py=0)
        if n.get('pieces') and n['pieces'][0]=='shop2/puzzle_wood':n['pieces']=['shop2/puzzle_rabbit_face','shop2/puzzle_tiger_face','shop2/puzzle_dragon_face']
        if n.get('pieces') and n['pieces'][0]=='shop2/puzzle_water':n['pieces']=['shop2/puzzle_rat_face','shop2/puzzle_pig_face','shop2/icon_coin_three']
        if n.get('piece')=='shop2/chest_paw_open':n.update(piece='shop2/chest_animal_puzzles',h=260)
        if n.get('texts')==['토끼 조각 x5','호랑이 조각 x5','용 조각 x2']:n['texts'][2]='청룡 조각 x2'
    # 아래로 이어지는 뽑기 판에 버튼까지 둔다.
    pg['nodes'] += [dict(piece='shared2/btn_blue_gold',x=540,y=1950,w=500,h=90,text='1회 100',size=40,go='gacha',**{'in':'daily'})]
elif name=='shop_currency':
    nodes=pg['nodes'];out=[]
    for n in nodes:
        if n.get('sprites') and n.get('y',0)<700:continue
        if n.get('pieces') and str(n['pieces'][0]).startswith('shop2/puzzle_'):continue
        if n.get('piece')=='shop2/chest_paw_open':n.update(piece='shop2/chest_animal_puzzles',x=490,y=560,h=350)
        out.append(n)
    pg['nodes']=out
for n in pg['nodes']:
    if n.get('piece')=='shop2/sign_shop':n.update(w=420,h=110,ty=0)
for i,v in enumerate(d['pages']):
    if v['name']==name:d['pages'][i]=pg
save_json(p,d)
