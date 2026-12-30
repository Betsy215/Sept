"""What one card adds to a day (30 December 2026): tips a day and days without a star with only that card, against none; average and slow pace.
  python3 card_worth.py [-n 60]"""
import sys, random, statistics as st
from concurrent.futures import ProcessPoolExecutor
import econ20 as E, days20 as D
CARDS = {1: ['Green plant', 'Flower pot', 'Coffee machine', 'Chef'], 2: ['Green plant', 'Flower pot', 'Chef', 'Faster waffles', 'Bigger batch'], 3: ['Second oven', 'Big tray', 'Extra mug', 'Baking sheet']}
def one(a):
    pace, ch, own, n = a; line = D.LINE[ch] if ch < 3 else E.LINE3; t = []; z = []; s = []
    for d in range(1, 21):
        for i in range(n):
            x = E.tips(pace, ch, d, set(own), random.Random(7000 * d + i), line); L = line[d - 1]; t.append(x); z.append(x < round(L * (E.ONE3 if ch == 3 else .55))); s.append(3 if x >= L else 2 if x >= round(L * .7) else 0 if z[-1] else 1)
    return st.mean(t), 100 * st.mean(z), st.mean(s)
if __name__ == '__main__':
    n = int(sys.argv[2]) if len(sys.argv) > 2 else 60
    J = [(p, ch, own, n) for p in ('quick', 'real', 'slow') for ch in (1, 2, 3) for own in [()] + [(c,) for c in CARDS[ch]] + [tuple(CARDS[ch])]]
    with ProcessPoolExecutor(8) as ex: R = dict(zip([j[:3] for j in J], ex.map(one, J)))
    for p, ch, own, _ in J:
        b = R[p, ch, ()]; r = R[p, ch, own]; print('%-6s ch %d %-16s tips %5.1f (%+.1f)  no star %3.0f%% (%+.0f)  stars %.2f (%+.2f)' % (p, ch, own[0] if len(own) == 1 else 'all' if own else 'none', r[0], r[0] - b[0], r[1], r[1] - b[1], r[2], r[2] - b[2]))
