from 조립도구 import *
folder=Path('C:/Users/ckdal/.codex/generated_images/01a26568-87d1-7c90-86dc-f91b96d704b1')
items=[('ab51236b-04aa-477d-b9d7-d3c7026afa74','chapter_art','풍경',1080),('cf327055-f14b-44fa-8393-9c76283f9058','boss_card','보스두루마리',1080),('c92f8f9d-e696-4e7f-90ad-3c3defc05f75','card_stage_open','열린단계',512),('53cf2140-48eb-42d8-ad96-af9f27f4c6fd','card_stage_locked','잠긴단계',512)]
for id,name,label,size in items:
    src=folder/('exec-'+id+'.png');shutil.copy2(src,WORK/('생성원본-여정'+label+'.png'))
    im=Image.open(src).convert('RGBA');im=im.crop(im.getchannel('A').point(lambda a:255 if a>32 else 0).getbbox());im.thumbnail((size,size),Image.Resampling.LANCZOS)
    out=Image.new('RGBA',(im.width+8,im.height+8));out.alpha_composite(im,(4,4));register('journey/'+name,out)
    if name=='card_stage_open':register('journey/card_stage_selected',out)
