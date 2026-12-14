from 준비 import *
import 준비 as util
util.meta=json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))
src=G/'exec-6174fc15-207c-4b03-b5c5-8fe55b40bdfd.png'
shutil.copy2(src,W/'생성원본-상세아이콘4.png');im=Image.open(src).convert('RGBA')
# 실제 조각 간 투명 구간으로 영역을 나눈 다음 알파 외곽으로 자른다.
zones=[('badge_water_round',(0,0,700,460)),('icon_lock_simple',(700,0,im.width,460)),('icon_back_chevron',(0,460,650,im.height)),('cloud_stage',(650,460,im.width,im.height))]
measure=[]
for name,zone in zones:
    tile=im.crop(zone);b=tile.getchannel('A').point(lambda a:255 if a>64 else 0).getbbox();assert b
    tile=tile.crop((b[0]-3,b[1]-3,b[2]+3,b[3]+3))
    limit=500 if name=='cloud_stage' else 160
    tile.thumbnail((limit,limit),Image.Resampling.LANCZOS)
    register('traits2/'+name,tile)
    measure.append(dict(name=name,box=[zone[0]+b[0],zone[1]+b[1],zone[0]+b[2],zone[1]+b[3]]))
save(A/'pieces.json',util.meta);save(W/'측정-상세아이콘4.json',measure)
print('4 detail icons complete')
