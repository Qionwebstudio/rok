from 준비 import *
import 준비 as util
util.meta=json.loads((A/'pieces.json').read_text(encoding='utf-8-sig'))
generated('200420c9-9158-4c7e-bf61-990b957c2186','천명록로고-원본확대참조','traits2/logo_cheongmyeong',640)
generated('9243f932-1310-43ef-aa4a-31f0b479ab19','석실배경-잔돌질감','traits2/bg_traits_list',1080,1920)
register('traits2/bg_traits_detail',Image.open(A/'traits2/bg_traits_list.png'))
save(A/'pieces.json',util.meta)
print('background final complete')
