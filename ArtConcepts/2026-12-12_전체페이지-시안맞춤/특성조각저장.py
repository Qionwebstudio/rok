from 조립도구 import *
source=Image.open(WORK/'생성원본-특성판16.png').convert('RGBA')
names=['card_animal','card_animal_locked','card_select_glow','tab_tray','tab_on','tab_off','card_stat','panel_skill','row_trait','row_trait_locked','pill_lv_cyan','pill_lv_grey','btn_grey','btn_teal','panel_grid','panel_bottom']
rows=[(0,380,[0,350,695,1000,1448]),(380,615,[0,345,690,1000,1448]),(615,800,[0,425,835,1135,1448]),(800,1086,[0,310,630,990,1448])]
for i,name in enumerate(names):
    top,bottom,xs=rows[i//4];j=i%4
    box=(round(xs[j]*source.width/1448),round(top*source.height/1086),round(xs[j+1]*source.width/1448),round(bottom*source.height/1086))
    tile=source.crop(box); bounds=tile.getchannel('A').point(lambda a:255 if a>64 else 0).getbbox();tile=tile.crop(bounds)
    out=Image.new('RGBA',(tile.width+8,tile.height+8));out.alpha_composite(tile,(4,4))
    register('traits2/'+name,out,[35,35,35,35])
bg=Image.open(WORK/'생성원본-특성배경.png').convert('RGBA').resize((1080,1920),Image.Resampling.LANCZOS)
register('traits2/bg_traits_list',bg);register('traits2/bg_traits_detail',bg)
icons=Image.open(WORK/'생성원본-특성아이콘12.png').convert('RGBA')
for name,box in [('emblem_medallion',(0,0,405,362)),('title_cloud_deco',(405,0,770,362))]:
    tile=icons.crop(box);bounds=tile.getchannel('A').point(lambda a:255 if a>64 else 0).getbbox();tile=tile.crop(bounds)
    out=Image.new('RGBA',(tile.width+8,tile.height+8));out.alpha_composite(tile,(4,4));register('traits2/'+name,out)
