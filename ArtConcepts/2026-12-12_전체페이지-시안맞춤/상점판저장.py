from 조립도구 import *
im=Image.open(WORK/'생성원본-상점판12.png').convert('RGBA')
names=['shop2/sign_shop','shop2/tab_pill_on','shop2/tab_pill_off','shop2/panel_package','shop2/ribbon_title_blue','shop2/card_slot','shared2/btn_blue_gold','shop2/card_shop_item','shop2/plaque_wood','shop2/tag_pill','shop2/pill_refresh','shop2/panel_cream_gold']
boxes=[(0,0,540,230),(550,0,1030,230),(1040,0,1536,230),(0,230,540,540),(550,230,1150,540),(1180,230,1536,540),(0,540,540,770),(550,540,880,770),(900,540,1536,770),(0,770,380,1024),(380,770,780,1024),(780,770,1536,1024)]
for name,box in zip(names,boxes):
    tile=im.crop(box);bounds=tile.getchannel('A').point(lambda a:255 if a>64 else 0).getbbox();tile=tile.crop(bounds)
    out=Image.new('RGBA',(tile.width+8,tile.height+8));out.alpha_composite(tile,(4,4))
    margin=55 if name in ('shop2/panel_package','shop2/panel_cream_gold') else 24
    register(name,out,[margin]*4)
