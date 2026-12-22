"""The shop's one-time coin prices up a fifth for chapters of twelve days (21 December 2026).

Owner, 21 December 2026: "let's make each cahpter longer, chapter 1 and 2 to be 10 days by default and each has 2 bonus
days ... we increased the days so adjust the prices if you need". A chapter pays about a fifth more (12 days of about
220 in place of 10), so every one-time card in Assets/Scenes/Shop.unity costs about a fifth more, rounded to tens, in all
its places (price, price text, popup's first line, button text), as Docs/tools/shop_prices.py did. Candies (35, used up),
the coin-to-star card (700) and the coin ad (50) stay: they are priced by the day. Kitchen decorations are in
KitchenDecor.cs. Run ONCE on the 20 December prices.

Usage: python3 Docs/tools/shop_prices_12days.py"""
import os, re
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
P = REPO + '/Assets/Scenes/Shop.unity'
NEW = {110: 130, 130: 160, 150: 180, 200: 240, 220: 260, 240: 290, 300: 360, 450: 540}
lines = open(P).read().split('\n'); n = 0; after_price = False
for i, l in enumerate(lines):
    m = re.match(r"^(\s*(?:value|m_text|popupInfoText|purchaseButtonText): '?\$ )(\d+)(\s*)$", l)
    if m and int(m.group(2)) in NEW:
        lines[i] = m.group(1) + str(NEW[int(m.group(2))]) + m.group(3); n += 1; print(i + 1, l.strip(), '->', NEW[int(m.group(2))])
    m = re.match(r"^(\s*(?:value|price): )(\d+)(\s*)$", l)
    if m and int(m.group(2)) in NEW and (after_price or l.lstrip().startswith('price:')):
        lines[i] = m.group(1) + str(NEW[int(m.group(2))]) + m.group(3); n += 1; print(i + 1, l.strip(), '->', NEW[int(m.group(2))])
    after_price = l.strip() == 'propertyPath: price'
open(P, 'w').write('\n'.join(lines)); print(n, 'prices changed')
