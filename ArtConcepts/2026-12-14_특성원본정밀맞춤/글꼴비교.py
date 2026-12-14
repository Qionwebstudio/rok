from pathlib import Path
from PIL import Image,ImageFont,ImageDraw
import shutil
W=Path(__file__).parent;R=W.parents[1]
# 공식 파일을 수정하지 않고 그대로 넣어 글꼴 이름과 전체 글리프를 보존한다.
shutil.copy2(W/'NanumSquareRoundEB.ttf',R/'rok/Assets/Resources/Fonts/ui_bold.ttf')
ofl=(W/'OFL-ui-bold.txt').read_text(encoding='utf-8')
license_text=('출처: https://hangeul.naver.com/font\n'
    '공식 파일: https://hangeul.pstatic.net/hangeul_static/webfont/NanumSquareRound/NanumSquareRoundEB.ttf\n'
    '허가문: https://help.naver.com/service/30016/contents/18088?osType=PC&lang=ko\n\n'
    'Copyright (c) 2010, NAVER Corporation (https://www.navercorp.com/), with Reserved Font Name NanumSquareRound.\n'
    'This Font Software is licensed under the SIL Open Font License, Version 1.1.\n\n'
    +ofl[ofl.index('SIL OPEN FONT LICENSE'):])
(W/'OFL-나눔스퀘어라운드.txt').write_text(license_text,encoding='utf-8')
(R/'rok/Assets/Resources/Fonts/OFL-ui-bold.txt').write_text(license_text,encoding='utf-8')
out=Image.new('RGB',(1080,720),'#fff0d8');d=ImageDraw.Draw(out)
for y,p,label in [(20,R/'rok/Assets/Resources/Fonts/jua.ttf','기존 주아체'),(250,W/'BlackHanSans-Regular.ttf','비교 검은고딕'),(480,W/'NanumSquareRoundEB.ttf','적용 나눔스퀘어라운드 굵은체')]:
    f=ImageFont.truetype(str(p),44)
    d.text((30,y),label,fill='#17131d',font=f)
    d.text((30,y+80),'지지 동물   신수   공격력 120   32/50',fill='#17131d',font=f)
out.save(W/'비교-글꼴-세종류.png')
print('font complete')
