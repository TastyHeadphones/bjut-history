"""Make static UI fonts from Google Fonts. Run again after adding text."""
import pathlib, urllib.request, tempfile, string
from fontTools import subset
from fontTools.ttLib import TTFont
from fontTools.varLib.instancer import instantiateVariableFont

here = pathlib.Path(__file__).resolve().parents[1]
out = here / 'Assets/Resources'
chars = string.printable + '·〈〉「」〇一二三四五六七八九十。—…，、：／　（）・【】'
chars += ''.join(p.read_text() for p in (here/'Assets/Scripts').glob('*.cs'))
chars += (out/'Archive.json').read_text() + (out/'Present.json').read_text()
for kind, weight in [('Serif', 650), ('Sans', 500)]:
    for language in ['SC', 'JP']:
        name = f'Noto{kind}{language}'
        base = 'https://raw.githubusercontent.com/google/fonts/main/ofl/' + name.lower() + '/'
        cache = pathlib.Path(tempfile.gettempdir()) / 'bjut60'
        cache.mkdir(exist_ok=True)
        ttf = cache/(name+'.ttf')
        if not ttf.exists():
            urllib.request.urlretrieve(base+name+'%5Bwght%5D.ttf', ttf)
        ofl = cache/(name+'-LICENSE.txt')
        if not ofl.exists():
            urllib.request.urlretrieve(base+'OFL.txt', ofl)
        (here/'Documentation'/ofl.name).write_bytes(ofl.read_bytes())
        font = TTFont(ttf)
        s = subset.Subsetter()
        s.populate(text=chars)
        s.subset(font)
        instantiateVariableFont(font, {'wght': weight}, inplace=True)
        font.save(out/(name+'.ttf'))
