"""Lines of the four rush days corrected after the robots (they made $3 to $10 less there than the model says): final.json, lines15_final.json"""
import json
from plan15 import ONE
F = json.load(open('final.json')); L = F['lines']
for ch, d, t in ((1, 5, 57), (1, 13, 79), (2, 4, 51), (2, 13, 72)):
    o = int(round(t * ONE[ch][d-1])); L[str(ch)][d-1] = [t, int(round((t + o) / 2 + .01)), o]; print(ch, d, L[str(ch)][d-1])
json.dump(F, open('final.json', 'w')); json.dump(L, open('lines15_final.json', 'w'))
