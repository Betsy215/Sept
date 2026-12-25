import json
ONE3=[.45,.45,.45,.45,.48,.50,.50,.52,.50,.54,.54,.54,.58,.54,.56]; new=[66,78,86,94,100,116,101,108,112,109,105,103,123,95,102]
L=json.load(open('lines15_final.json')); L['3']=[[t,int(round((t+round(t*o))/2+.01)),int(round(t*o))] for t,o in zip(new,ONE3)]
json.dump(L,open('lines15_final.json','w')); print(L)
