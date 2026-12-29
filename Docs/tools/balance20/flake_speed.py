"""Chapter 3 with faster and slower snowflakes: tips, stars, days without a star and lost customers by pace (28 December 2026).

python3 flake_speed.py     results: Docs/balance-20-days.md, "The snowflakes' speed"
"""
import os, sys, random, math, statistics as st
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cabin_flakes as F, econ20 as E, c3x
from concurrent.futures import ProcessPoolExecutor
SP=[(24,36),(30,45),(36,55),(40,62),(45,70),(55,85),(70,105)]
def job(a):
    p,(one,two)=a; full=lambda n: one+(two-one)*(n-1)
    def tip(took,n):
        f=full(n); left=min(4,max(1,math.ceil(max(0.0,f-took)/f*4-0.02))); return round(1+4*(left-1)/3)
    c3x.tip_counter=tip; F.Flake.full=lambda s,n: full(n)
    def fin(self,t):   # an order that ends after the last flake: the customer is gone, nothing paid
        c=self.cust
        if t-c['visible']-c.get('back',0.0) >= full(c['n']): self.lost+=1; self.cust=None; self.next_spawn=max(self.last_spawn+self.gap,t); return
        c['visible']+=c.get('back',0.0); c3x.Plan.finish_order(self,t)
    F.Flake.finish_order=fin
    _,cp,off=E.PACE[p]; out=[]; lost=n=0; flakes=[]
    for d in range(1,21):
        for i in range(150):
            s=F.Flake(d,cp,two=E.TWO3[d-1],rnd=random.Random(i*31+d*7),**F.kit(d)); r=s.run(); t=r['tips']+r['table']+off*.73
            out.append((d,t)); lost+=s.lost; n+=s.served+s.lost; flakes.append(r['tips']/max(1,s.served))
    S=[F.stars(t,F.LINE3[d-1]) for d,t in out]
    return p,(one,two),st.mean(t for _,t in out),st.mean(S),100*S.count(3)/len(S),100*S.count(0)/len(S),lost/150,n/len(out),st.mean(flakes)
if __name__=='__main__':
    with ProcessPoolExecutor(5) as ex: Z=list(ex.map(job,[(p,s) for s in SP for p in ('quick','steady','real','slow')]))
    print('pace   one/two   tips  stars  3-star%  0-star%  lost in 20 days  served a day  counter tip each')
    for z in Z: print('%-6s %3d/%3d  %5.1f  %4.2f   %3.0f     %3.0f       %5.1f          %4.1f         %.2f'%(z[0],*z[1],*z[2:]))
