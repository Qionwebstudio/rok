from 조립도구 import *
import subprocess
new=ROOT/'ArtConcepts/2026-12-12_페이지교체-홈상점/원본시안'
old=ROOT/'ArtConcepts/2026-12-11_화면별페이지 시안'
refs={'home':new/'원본-홈.png','shop':new/'원본-상점추천.png','shop_daily':new/'원본-상점일일.png','shop_currency':new/'원본-상점재화.png','traits':WORK/'시안-특성목록-1080x1920.png','trait_detail':WORK/'시안-특성상세-1080x1920.png','element':old/'천명록 오행 특성_ 물결의 힘-3.png','map':old/'푸른 숲 제2장 2-4 지도-6.png','journey':old/'푸른 숲 여정 기록-7.png','onboarding':old/'천명록의 첫 운명 기록-5.png'}
all=Image.new('RGB',(2160,1536))
for i,(page,ref) in enumerate(refs.items()):
    dst=WORK/('미리보기-'+page+'.png')
    subprocess.run(['powershell','-ExecutionPolicy','Bypass','-File',str(ROOT/'tools/art/page_preview.ps1'),str(ROOT/'rok'),page,str(dst)],check=True)
    compare(page,ref)
    all.paste(Image.open(dst).convert('RGB').resize((432,768),Image.Resampling.LANCZOS),(i%5*432,i//5*768))
    print(page,flush=True)
all.save(WORK/'확인용-전체10페이지.png')
