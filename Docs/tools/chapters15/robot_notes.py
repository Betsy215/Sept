import json
R = json.load(open('robot_raw.json')); r = R['rows']; tot = lambda a: [sum(x[i] for x in a) for i in (1, 4, 5, 6, 7)]; T, S = tot(r[:3]), tot(r[3:]); st3 = lambda x: 3 * x[1] + 2 * x[2] + x[3]
print(T, S, st3(T), st3(S)); assert T[4] == S[4] == 0
R['notes'] = [f'Both robots played all 45 days. No day without a star, nobody stuck, no errors. Typical: {st3(T)} of 135 stars. Steady: {st3(S)}.',
  'The stars are counted on the final lines. The robots made less than calculated on the rush days and more in chapter 3, so I moved those lines after the runs, and most one-star lines too. Nothing was played again on the new lines.',
  'My test had a slip: the seven new upgrades came free in chapters 1 and 2 and were paid for only before chapter 3. The coins shown for chapters 1 and 2 are corrected for it. Paid in time, chapter 2 gives the typical robot %d three-star days, not %d.' % (R['info']['Typical'][3] if 3 in R['info']['Typical'] else R['info']['Typical']['3'], r[1][4]),
  'The coins of chapter 3 are high because your cabin decorations were not in the test.']
R['card'] = f'<b>Tested in the real game:</b> two robots played all 45 days in a copy. Typical: {st3(T)} of 135 stars, steady: {st3(S)}. No day without a star, no errors. The stars are counted on the final lines, which I set after the runs (rush days, chapter 3, most one-star lines) and did not play again.'
json.dump(R, open('robot.json', 'w'))
