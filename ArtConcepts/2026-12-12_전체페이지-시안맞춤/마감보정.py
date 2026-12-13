from 조립도구 import *

# 시트의 이웃 장식이 섞이지 않게 실제 아이콘 외곽 범위로 분리한다.
src=Image.open(WORK/'생성원본-특성아이콘12.png').convert('RGBA')
for name,box in [('skill_water_wave',(780,95,1090,365)),('skill_water_drop',(1120,95,1430,365))]:
    tile=src.crop(box);tile=tile.crop(tile.getchannel('A').point(lambda a:255 if a>12 else 0).getbbox())
    out=Image.new('RGBA',(tile.width+8,tile.height+8));out.alpha_composite(tile,(4,4));register('traits2/'+name,out)
data=json.loads((ART/'pieces.json').read_text(encoding='utf-8-sig'))
for v in data['pieces']:
    if v['name']=='traits2/row_trait_locked':v['slice']=[35,95,35,35]
    if v['name'] in ['home2/bar_frame_dark','home2/bar_fill_cyan','traits2/bar_fill_green']:
        k=min(v['h']//2-1,30);v['slice']=[k,k,k,k]
    if v['name']=='shared2/nav5_bar':v['slice']=[80,80,25,25]
save_json(ART/'pieces.json',data)
