from 조립도구 import *
src=Path('C:/Users/ckdal/.codex/generated_images/01a26568-87d1-7c90-86dc-f91b96d704b1/exec-af387217-695e-493f-829f-1f3bd632206e.png')
shutil.copy2(src,WORK/'생성원본-지도책.png')
im=Image.open(src).convert('RGBA');im=im.crop(im.getchannel('A').getbbox())
im.thumbnail((1080,700),Image.Resampling.LANCZOS)
out=Image.new('RGBA',(im.width+8,im.height+8));out.alpha_composite(im,(4,4))
register('map2/book_detail',out,[140,130,100,140])
