from 조립도구 import *
from collections import deque

# 홈 배너 용에서 오른쪽에 묻은 이웃 조각을 덩어리 외곽으로 분리한다.
p=ART/'home2/animal_dragon_banner.png';im=Image.open(p).convert('RGBA')
w,h=im.size;mask=bytearray(1 if a>16 else 0 for a in im.getchannel('A').getdata());groups=[]
for pos in range(w*h):
    if not mask[pos]:continue
    q=deque([pos]);mask[pos]=0;count=0;left=w;top=h;right=bottom=0
    while q:
        k=q.popleft();x=k%w;y=k//w;count+=1;left=min(left,x);right=max(right,x);top=min(top,y);bottom=max(bottom,y)
        for j in ([k-1] if x else [])+([k+1] if x<w-1 else [])+([k-w] if y else [])+([k+w] if y<h-1 else []):
            if mask[j]:mask[j]=0;q.append(j)
    groups.append((count,(left,top,right+1,bottom+1)))
box=max(groups)[1];im=im.crop(box);out=Image.new('RGBA',(im.width+8,im.height+8));out.alpha_composite(im,(4,4));register('home2/animal_dragon_banner',out)
d=json.loads((ROOT/'rok/Assets/Resources/Pages.json').read_text(encoding='utf-8-sig'))
for pg in d['pages']:
    if pg['name']=='trait_detail':
        for n in pg['nodes']:
            if n.get('piece','').startswith('traits2/skill_water_'):n['y']=985
            if n.get('piece')=='traits2/icon_cloud_spirit':n.update(w=280,y=450)
    if pg['name']=='shop':
        i=0
        for n in pg['nodes']:
            if n.get('piece')=='shop2/puzzle_rat_face' and n.get('y',0)>1500:
                n['piece']='shop2/puzzle_'+['rat','tiger','rabbit'][i%3]+'_face';i+=1
save_json(ROOT/'rok/Assets/Resources/Pages.json',d)
