import json
from report15 import *
def main():
    L=json.load(open('lines15_final.json'), object_hook=lambda o: {int(k): v for k, v in o.items()}); n=200
    out=table(L,n,quiet=True); R={}
    for p in PL:
        G=out[p]; R[p]=dict(three=[round(100*sum(g[i][3]==3 for g in G)/n) for i in range(45)],zero=[round(100*sum(g[i][3]==0 for g in G)/n) for i in range(45)],tips=[round(st.mean(g[i][2] for g in G)) for i in range(45)],tries=[round(st.mean(g[i][5] for g in G),2) for i in range(45)],
          ch=[dict(stars=round(st.mean(sum(x[4] for x in g[s:s+15]) for g in G)),earned=round(st.mean(g[s+14][7]-(g[s-1][7] if s else 0) for g in G)),wallet=round(st.mean(g[s+14][6] for g in G)),cards=round(st.mean(g[s+14][11] for g in G),1),again=round(st.mean(sum(x[5]-1 for x in g[s:s+15]) for g in G),1),worst=max(max(x[5] for x in g[s:s+15]) for g in G)) for s in (0,15,30)],
          buy={nme:(lambda r: r if r[0]<9 else None)(sorted(next(((x[0],x[1]) for x in g if nme in x[10]),(9,9)) for g in G)[n//2]) for nme in [x[0] for x in SHELF]+[x[0]+' *' for x in STARS]})
    json.dump(dict(lines=L,players=R),open('final.json','w'))
    for p in PL:
        print(p,R[p]['ch']); 
        for c in range(3): print('   3*',R[p]['three'][c*15:c*15+15],'\n   0*',R[p]['zero'][c*15:c*15+15])
if __name__ == '__main__': main()
