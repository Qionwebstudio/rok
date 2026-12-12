from pathlib import Path
from fontTools import subset
root = Path(__file__).resolve().parents[2]
folder = Path(__file__).parent
target = root / 'rok/Assets/Resources/Fonts/hanja.otf'
original = folder / '원본-본명조Black.otf'
if not original.exists():
    original.write_bytes(target.read_bytes())
chars = set(chr(n) for n in range(32, 127))
for a in range(0xB0, 0xC9):
    for b in range(0xA1, 0xFF):
        chars.update(bytes([a,b]).decode('euc_kr'))
chars.update('甲乙丙丁戊己庚辛壬癸子丑寅卯辰巳午未申酉戌亥木火土金水陰陽年月日時天命錄★♥%+~')
for path in [root/'rok/Assets/Resources/Pages.json']:
    chars.update(c for c in path.read_text(encoding='utf-8-sig') if 0x4E00 <= ord(c) <= 0x9FFF)
options = subset.Options()
options.name_IDs = ['*']
options.name_legacy = True
options.name_languages = ['*']
font = subset.load_font(str(original), options)
worker = subset.Subsetter(options=options)
worker.populate(text=''.join(sorted(chars)))
worker.subset(font)
subset.save_font(font, str(target), options)
print(f'글꼴 {original.stat().st_size} → {target.stat().st_size} 바이트, 요청 문자 {len(chars)}개')
