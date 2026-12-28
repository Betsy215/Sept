"""Chapter 3 at 110 s a day (owner, 27 December 2026): the three-star lines at which the model's average and slow players keep the stars they had
at 150 s. Run in this folder: python3 c3_110s.py. Result: about 0.7 of each old line; stars average 41.1 -> 41.8 of 45, slow 26.7 -> 25.9;
a day pays careful $306 -> 276, average $262 -> 242, slow $191 -> 171 (two ovens, two tables from day 4, no second mug)."""
import c3sim as S, random, statistics as st, math
LINE=[50,55,55,60,70,70,65,70,75,75,75,75,80,80,80]; N=700
cfg=lambda d:dict(ovens=2,tables=1 if d<4 else 2,sheet=d>=3,board=d>=2,mug=False)
def tips(day,prof,D):
    S.DAY=float(D); o=[]
    for i in range(N):
        s=S.Sim(day,prof,rnd=random.Random(i*31+day),**cfg(day)); s.run(); o.append(s.tips+s.table_tips)
    return o
star=lambda t,l:3 if t>=l else 2 if t>=math.ceil(l*.7-1e-9) else 1 if t>=math.ceil(l*.55-1e-9) else 0
P=('careful','average','slow','veryslow'); new=[]
print('day line | share of 3 stars at 150 (car avg slow vslow) means | means at 110 -> line')
tot={(p,k):0 for p in P for k in (0,1)}; no={(p,k):0 for p in P for k in (0,1)}; inc={(p,k):0 for p in P for k in (0,1)}
for d in range(1,16):
    a={p:tips(d,p,150) for p in P}; b={p:tips(d,p,110) for p in P}
    # the line at 110 s where the average and the slow player get the same mean stars as now
    want=sum(st.mean(star(t,LINE[d-1]) for t in a[p]) for p in ('average','slow'))
    best=min(range(25,75),key=lambda l:(abs(sum(st.mean(star(t,l) for t in b[p]) for p in ('average','slow'))-want),l)); new.append(best)
    for p in P:
        for k,(x,l) in enumerate(((a[p],LINE[d-1]),(b[p],best))): 
            s=[star(t,l) for t in x]; tot[p,k]+=st.mean(s); no[p,k]+=sum(q==0 for q in s)/N; inc[p,k]+=st.mean(t+[0,100,150,200][q] for t,q in zip(x,s))
    print(d,LINE[d-1],[round(st.mean(a[p])) for p in P],[round(st.mean(b[p])) for p in P],best,round(best/LINE[d-1],2))
print(new)
for p in P: print(p,'stars',round(tot[p,0],1),'->',round(tot[p,1],1),'| no-star days',round(no[p,0],2),'->',round(no[p,1],2),'| a day $',round(inc[p,0]/15),'->',round(inc[p,1]/15))
