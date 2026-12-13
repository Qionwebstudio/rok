from 조립도구 import *
src=Path('C:/Users/ckdal/.codex/generated_images/01a26568-87d1-7c90-86dc-f91b96d704b1/exec-2750fe48-e192-4e68-9efe-a3e40731bff9.png')
shutil.copy2(src,WORK/'생성원본-명식빈카드.png')
im=Image.open(src).convert('RGBA');im=im.crop(im.getchannel('A').point(lambda a:255 if a>32 else 0).getbbox());im.thumbnail((512,512),Image.Resampling.LANCZOS)
out=Image.new('RGBA',(im.width+8,im.height+8));out.alpha_composite(im,(4,4));register('onboarding/pillar_card_empty',out,[42,90,35,75])
