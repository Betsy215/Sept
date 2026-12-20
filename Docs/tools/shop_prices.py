"""The shop scene's coin prices for the new money rule (20 Dec 2026): about a third of the old ones.

Owner, 20 December 2026: money comes from tips and a day's pay ("Build it this way"), then "updating the prices on the
items and in the store shop description shop panel ... just change it". A day pays about 200 now (it was 300 to 800),
so every coin price in Assets/Scenes/Shop.unity goes to about a third, in all its places: the card's price, its price
text, the first line of its description and its button text. Prices in code (kitchen decorations, the coin-to-star
card) are changed in the scripts themselves. The Chef's words gain "tips double" (ChefCustomer.TipMultiplier).

Usage: python3 Docs/tools/shop_prices.py          (run ONCE on the old prices; prints every change)"""
import os, re
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
P = REPO + '/Assets/Scenes/Shop.unity'
NEW = {100: 35, 210: 70, 300: 100, 320: 110, 380: 130, 450: 150, 580: 200, 600: 200, 650: 220, 700: 240, 800: 270, 900: 300, 1000: 330, 1400: 450}
lines = open(P).read().split('\n'); n = 0; after_price = False
for i, l in enumerate(lines):
    m = re.match(r"^(\s*(?:value|m_text|popupInfoText|purchaseButtonText): '?\$ )(\d+)(\s*)$", l)
    if m and int(m.group(2)) in NEW:
        lines[i] = m.group(1) + str(NEW[int(m.group(2))]) + m.group(3); n += 1; print(i + 1, l.strip(), '->', NEW[int(m.group(2))])
    m = re.match(r"^(\s*(?:value|price): )(\d+)(\s*)$", l)
    if m and int(m.group(2)) in NEW and (after_price or l.lstrip().startswith('price:')):
        lines[i] = m.group(1) + str(NEW[int(m.group(2))]) + m.group(3); n += 1; print(i + 1, l.strip(), '->', NEW[int(m.group(2))])
    after_price = l.strip() == 'propertyPath: price'
s = '\n'.join(lines)
old = "\n\n        A big eater'"
assert s.count(old) == 1, s.count(old)
s = s.replace(old, "\n\n        A big eater,\n\n        tips double'")
open(P, 'w').write(s); print(n, 'prices changed; Chef: A big eater, tips double')
