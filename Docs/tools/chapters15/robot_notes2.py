import json
R = json.load(open('robot_raw2.json')); t, a, w, cut = R['tot'], R['again'], R['worst'], R['cut']; s3 = R['rows'][5][7]
assert a['Typical'] == 0 and w['Slow'] == 4
R['notes'] = [f"Played on the final star lines, with every upgrade paid for. Both robots finished all 45 days without an error. Typical: {t['Typical']} of 135 stars (the calculation said 119), no day played again. Slow: {t['Slow']}.",
  f"The slow robot had {a['Slow']} tries without a star and never needed more than {w['Slow']} for one day, so nobody gets stuck. {s3} of them are in chapter 3, mostly from day 8 on.",
  f"My pick if you build it: from day 8 on, chapter 3's one-star line $ 6 lower. The same days would then give the slow robot about {cut['6']} tries without a star there, not {s3}.",
  "An earlier run on 24 December, before the lines were final, had a typical and a steady player: 120 and 103 of 135 stars."]
R['card'] = f"<b>Tested in the real game, on the final star lines:</b> two robots played all 45 days in a copy, no errors. Typical player: {t['Typical']} of 135 stars, never a day without one. Slow player: {t['Slow']} stars, {a['Slow']} tries without a star, at most {w['Slow']} for one day: stuck now and then, never for good. My pick: chapter 3's one-star line $ 6 lower from day 8 on, it is the hardest part for them."
json.dump(R, open('robot.json', 'w'))
