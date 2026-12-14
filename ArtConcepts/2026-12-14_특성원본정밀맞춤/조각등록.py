from 준비 import *
from collections import deque
import 준비 as util
util.meta=json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))

def components(path):
    im=Image.open(path).convert('RGBA'); w,h=im.size
    mask=bytearray(im.getchannel('A').point(lambda a:1 if a>64 else 0).tobytes()); found=[]
    for start in range(w*h):
        if not mask[start]:continue
        mask[start]=0;q=deque([start]);area=0;x0=w;y0=h;x1=y1=0
        while q:
            k=q.popleft();x=k%w;y=k//w;area+=1
            x0=min(x0,x);x1=max(x1,x);y0=min(y0,y);y1=max(y1,y)
            for n in (k-1 if x else -1,k+1 if x<w-1 else -1,k-w if y else -1,k+w if y<h-1 else -1):
                if n>=0 and mask[n]:mask[n]=0;q.append(n)
        if area>1000:found.append((x0,y0,x1+1,y1+1,area))
    assert len(found)==12,(path,len(found))
    found.sort(key=lambda b:(int(((b[1]+b[3])/2)/h*3),b[0]))
    return im,found

generated('194e0da3-77df-4d9d-83aa-67d04baaed0e','외곽프레임','traits2/screen_frame',1080,1920)
generated('46bfcfc5-5dd3-4fee-90ff-b2c200d74ca9','연금색문장','traits2/emblem_medallion',600)
generated('b99017d1-9fb4-4ffe-8252-762b66ca88c6','돌무대','traits2/stage_stone',800)

src=G/'exec-7602802d-4258-4b9e-b01b-4529600c9cbb.png'
shutil.copy2(src,W/'생성원본-빈판12-투명.png')
shutil.copy2(G/'exec-01b7098e-bc7a-4bf1-bea6-49434eb884e1.png',W/'생성원본-빈판12-초안.png')
im,boxes=components(src)
names=['card_animal','card_animal_locked','nav_tile_off','nav_tile_on','tab_on','tab_off','tab_tray','label_leaf','card_stat','row_trait','row_trait_locked','nav_tray']
for name,box in zip(names,boxes):
    x0,y0,x1,y1,_=box;tile=im.crop((x0-4,y0-4,x1+4,y1+4))
    # 모서리를 고정하여 늘일 때 곡률과 선 두께가 같이 커지지 않게 한다.
    corner=min(42,tile.height//2-2)
    sl=[corner]*4
    if name=='label_leaf':sl=[65,65,20,20]
    register('traits2/'+name,tile,sl)
save(W/'측정-빈판12.json',dict(alpha=64,component_count=12,items=[dict(name=n,box=b[:4],area=b[4]) for n,b in zip(names,boxes)]))

# 새 동물 후보는 원본과 비교 후 채택 여부를 결정할 수 있게 보관한다.
src=G/'exec-2b159e84-ea7f-47b0-97c8-a859bd25d9ac.png';shutil.copy2(src,W/'생성원본-동물12-비교후보.png')
im,boxes=components(src)
animals=['rat','ox','tiger','rabbit','dragon','snake','horse','goat','monkey','rooster','dog','pig']
folder=W/'동물후보-분리';folder.mkdir(exist_ok=True)
for name,b in zip(animals,boxes):im.crop((max(0,b[0]-4),max(0,b[1]-4),min(im.width,b[2]+4),min(im.height,b[3]+4))).save(folder/(name+'.png'))
save(W/'측정-동물후보12.json',dict(alpha=64,component_count=12,items=[dict(name=n,box=b[:4],area=b[4]) for n,b in zip(animals,boxes)]))
save(A/'pieces.json',util.meta)
print('12 panels, 12 animal candidates, frame, medallion, stage registered')
