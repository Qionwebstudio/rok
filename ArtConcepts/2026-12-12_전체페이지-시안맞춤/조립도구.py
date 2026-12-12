import sys,json,shutil
from pathlib import Path
from PIL import Image,ImageChops
ROOT=Path(__file__).resolve().parents[2]
WORK=Path(__file__).parent
ART=ROOT/'rok/Assets/Resources/Art/ui/meta'
def save_json(p,d): p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def register(name,im,slice=None):
    p=ART/(name+'.png'); p.parent.mkdir(parents=True,exist_ok=True)
    if p.exists():
        old=WORK/'이전조각'/(name+'.png');old.parent.mkdir(parents=True,exist_ok=True)
        if not old.exists(): shutil.copy2(p,old)
    im.save(p)
    meta=ART/'pieces.json';data=json.loads(meta.read_text(encoding='utf-8-sig'))
    data['pieces']=[v for v in data['pieces'] if v['name']!=name]
    entry={'name':name,'w':im.width,'h':im.height}
    if slice: entry['slice']=slice
    data['pieces'].append(entry);save_json(meta,data)
def atlas(src,cols,rows,names):
    im=Image.open(src).convert('RGBA')
    for i,name in enumerate(names):
        x=i%cols;y=i//cols
        tile=im.crop((round(x*im.width/cols),round(y*im.height/rows),round((x+1)*im.width/cols),round((y+1)*im.height/rows)))
        box=tile.getchannel('A').point(lambda a:255 if a>12 else 0).getbbox()
        if not box: raise ValueError(name+' 빈 칸')
        tile=tile.crop(box);out=Image.new('RGBA',(tile.width+8,tile.height+8));out.alpha_composite(tile,(4,4))
        register(name,out)
def compare(page,reference):
    a=Image.open(reference).convert('RGB').resize((1080,1920),Image.Resampling.LANCZOS)
    b=Image.open(WORK/('미리보기-'+page+'.png')).convert('RGB')
    out=Image.new('RGB',(2160,1920));out.paste(a);out.paste(b,(1080,0));out.save(WORK/('비교-'+page+'-나란히.png'))
    Image.blend(a,b,.5).save(WORK/('비교-'+page+'-겹침.png'))
if __name__=='__main__':
    cmd=sys.argv[1]
    if cmd=='atlas':atlas(sys.argv[2],int(sys.argv[3]),int(sys.argv[4]),sys.argv[5:])
    elif cmd=='compare':compare(sys.argv[2],sys.argv[3])
    elif cmd=='normalize':Image.open(sys.argv[2]).resize((1080,1920),Image.Resampling.LANCZOS).save(sys.argv[3])
