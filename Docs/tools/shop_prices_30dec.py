"""The coin shop's prices for chapters of 20 days (30 December 2026).

Owner, 30 December 2026, after a test play of the live 2026.12.29: "the price in shop is too low, so I was able to get one shop item every level
... we want player to be able to purchase, but not too fast ... I want you to increase the shop item by quite a lot ... I don't want to break the
game balance"; then "raise the price in everything , first day too", "not just decoration, upgrades item also gets more expensive". How they were found: Docs/balance-20-days.md, round 6. The cards of Assets/Scenes/Shop.unity (price, price text, first line of the
description, button text) and the cards made in code. Run ONCE on the old prices; prints every change; stops when a place is not as expected."""
import os, re
REPO = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); P = REPO + '/Assets/Scenes/Shop.unity'
SCENE = {('Yoga', 130): 280, ('Upgrade', 260): 500, ('Chef', 290): 600, ('PotFlowers', 360): 480, ('PotGreen', 180): 320, ('Upgrade', 160): 300, ('OvenUpgrade', 240): 500, ('Candies', 90): 130}
CODE = {'Shop/Chapter2Shop.cs': [('name = Waffle, price = 240', 'name = Waffle, price = 500'), ('name = Batch,  price = 280', 'name = Batch,  price = 420')],
        'Shop/ShopManager.cs': [('IceCupPrices = { 100, 160, 220 }', 'IceCupPrices = { 180, 280, 380 }'),
                                ('CoinStarPrice = 700;   // 2000', 'CoinStarPrice = 1000;   // 700 until 30 December 2026 (every coin price up, Docs/balance-20-days.md round 6); 2000')],
        'Kitchen/KitchenDecor.cs': [('art = "set_top",   price = 230', 'art = "set_top",   price = 650'), ('art = "set_rail",  price = 260', 'art = "set_rail",  price = 750'),
                                    ('art = "set_shelf", price = 300', 'art = "set_shelf", price = 850'), ('art = "rug",       price = 140', 'art = "rug",       price = 350')],
        'Chapter3/CabinDecor.cs': [('art = "globe", price = 160', 'art = "globe", price = 800'), ('art = "dolls", price = 140', 'art = "dolls", price = 650')],
        'Chapter3/Chapter3Proto.cs': [('name = Board, price = 150', 'name = Board, price = 350'), ('name = Oven,  price = 240', 'name = Oven,  price = 600'),
                                      ('name = Sheet, price = 150', 'name = Sheet, price = 400'), ('name = Mug,   price = 100', 'name = Mug,   price = 300')],
        'Customer/YogaCustomer.cs': [('Shop customer ($130)', 'Shop customer ($ 280)')]}
s = open(P).read(); blocks = re.split(r'(?m)^(?=--- !u!)', s); done = set()
for i, b in enumerate(blocks):
    m = re.search(r'propertyPath: itemName\n\s+value: (\S+)', b) or re.search(r'(?m)^  itemName: (\S+)', b)
    p = re.search(r'propertyPath: price\n\s+value: (\d+)', b) or re.search(r'(?m)^  price: (\d+)', b)
    if not m or not p or (m.group(1), int(p.group(1))) not in SCENE: continue
    key = (m.group(1), int(p.group(1))); old, new = key[1], SCENE[key]; assert key not in done, key
    b, a = re.subn(r"(?m)^(\s*(?:value|m_text|popupInfoText|purchaseButtonText): '?\$ )%d(?=['\s]*$)" % old, r'\g<1>%d' % new, b)
    b, c = re.subn(r'(propertyPath: price\n\s+value: )%d\b' % old, r'\g<1>%d' % new, b)
    if not c: b, c = re.subn(r'(?m)^(  price: )%d$' % old, r'\g<1>%d' % new, b)
    print(key, '->', new, '| texts', a, '| price', c); assert c == 1 and a in (2, 3), (a, c); blocks[i] = b; done.add(key)
assert done == set(SCENE), set(SCENE) - done
oven = [i for i, b in enumerate(blocks) if re.match(r'--- !u!114 &1481516030\b', b)]; assert len(oven) == 1 and '  m_text: $ 240\n' in blocks[oven[0]]   # the oven's price tag is an object of its own (found on the shop's picture)
blocks[oven[0]] = blocks[oven[0]].replace('  m_text: $ 240\n', '  m_text: $ 500\n')
out = {}
for f, pairs in CODE.items():
    q = REPO + '/Assets/Scripts/' + f; t = open(q).read()
    for a, b in pairs: assert t.count(a) == 1, (f, a, t.count(a)); t = t.replace(a, b); print(f, a, '->', b.split('= ')[-1])
    out[q] = t
open(P, 'w').write(''.join(blocks))
for q, t in out.items(): open(q, 'w').write(t)
