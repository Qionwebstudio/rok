from 조립도구 import *
p=ROOT/'rok/Assets/Resources/Pages.json'
backup=WORK/'이전-Pages.json'
if not backup.exists():shutil.copy2(p,backup)
d=json.loads(p.read_text(encoding='utf-8-sig'))
page=next(v for v in d['pages'] if v['name']=='home')
nodes=page['nodes']
for n in nodes:
    if n.get('sprite')=='Art/animals/adult/dragon':n.pop('sprite');n.update(piece='home2/animal_dragon_banner',x=365,y=282,w=200,py=0)
    if n.get('id')=='프로필': n.update(x=168,y=88,w=304,h=138)
    if n.get('id')=='초상화': n.pop('sprite',None);n.update(piece='home2/animal_rat_spirit',x=90,y=86,w=96)
    if n.get('id')=='이름':n.update(x=230,y=85,text='청운\nLv.12',size=30,align='left',tw=110,color='#ffffff',outline='#191025')
    if n.get('id')=='쥐': n.pop('sprite',None);n.update(piece='home2/animal_rat_spirit',x=550,y=825,w=325,py=0)
    if n.get('id')=='호랑이': n.pop('sprite',None);n.update(piece='home2/animal_tiger_cloud',x=404,y=867,w=190,py=0,flip=False)
    if n.get('id')=='돼지': n.pop('sprite',None);n.update(piece='home2/animal_pig_cloud',x=674,y=870,w=190,py=0)
    if n.get('id')=='명식 글자':n.update(texts=['甲','午'],size=43,y=614)
    if n.get('texts')==['무','진']:n.update(texts=['戊','辰'],size=43,y=666)
    if n.get('id')=='오늘의 도전':n.update(w=600,h=132)
    if n.get('text')=='오늘의 도전':n.update(size=42,color='#fff3b3',outline='#19101f')
    if n.get('id')=='장 판':n.update(x=540,y=1260,w=964,h=204)
    if n.get('piece')=='home2/pedestal_statue':n.update(w=340,y=1081)
    if n.get('piece')=='home2/statue_guardian':n.update(w=270,y=960)
    if n.get('text')=='전투 시작':n.update(y=1563,size=72,color='#ffffff',outline='#110d19')
    if n.get('piece')=='home2/btn_battle_gold':n.update(w=712,h=196,y=1573)
    if n.get('piece')=='shared2/label_pill_leaf':n['piece']='shared2/label_pill'
nodes[:]=[n for n in nodes if n.get('piece') not in ('home2/chapter_thumb_forest',) and not (n.get('piece') in ('home2/bar_frame_dark','home2/bar_fill_cyan') and n.get('y')==124)]
# 숲 그림은 왼쪽에 고정하고 글자 영역만 가로로 늘린다.
meta=json.loads((ART/'pieces.json').read_text(encoding='utf-8-sig'))
for v in meta['pieces']:
    if v['name']=='home2/chapter_panel':v['slice']=[round(v['w']*.61),28,28,28]
    elif v['name'] in ('shared2/label_pill','shared2/res_pill','home2/pill_dark','home2/pill_purple','home2/btn_mode_on','home2/btn_mode_off','shared2/nav5_tile_on','shared2/nav5_tile_off'):
        v['slice']=[30,30,30,30]
save_json(ART/'pieces.json',meta)
save_json(p,d)

