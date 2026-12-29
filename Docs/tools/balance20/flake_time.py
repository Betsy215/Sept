"""How long a customer waits at chapter 3's counter, by pace, and how many of the four snowflakes are left (28 December 2026).

python3 flake_time.py      results: Docs/balance-20-days.md, "The snowflakes' speed"
"""
import os, sys, random, statistics as st
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import cabin_flakes as F, econ20 as E
class R(F.Flake):
    log=None
    def counter_action(self,t):
        c=self.cust
        r=super().counter_action(t)
        return r
    def finish_order(self,t):
        c=self.cust; self.log.append((c['n'], t-c['visible'], c.get('back',0.0))); super().finish_order(t)
for p in ('quick','steady','real','slow'):
    cp=E.PACE[p][1]; L=[]; lost=0
    for d in range(1,21):
        for i in range(120):
            s=R(d,cp,two=E.TWO3[d-1],rnd=random.Random(i*31+d*7),**F.kit(d)); s.log=[]; s.run(); L+=s.log; lost+=s.lost
    for n in (1,2):
        x=sorted(a[1] for a in L if a[0]==n); full=45+25*(n-1); left=[1-max(0,a[1]-a[2])/full for a in L if a[0]==n]
        print(p,n,'orders',len(x),'median %.0f s, 90%% under %.0f s, longest %.0f'%(x[len(x)//2],x[int(len(x)*.9)],x[-1]),'flakes left %.1f of 4'%(4*st.mean(left)))
    print('  lost',lost,'of',len(L))
