from tablesim import *
from concurrent.futures import ProcessPoolExecutor
F1=foods_of(1,12,[(2,'Juice'),(5,'Choux'),(8,'Cake')]); F2=foods_of(2,12,[(3,'Coconut'),(6,'Cookies')])
def cell(a):
    p,ch,D,g,pa,lo,hi,pots,yoga=a
    r=many(250,p,ch,D,g,pa,lo,hi,F1 if ch==1 else F2,pots=pots,cups=2,yoga=yoga,scoops=3)
    t=[x['tips'] for x in r]; return st.mean(t),st.mean(x['served'] for x in r),st.mean(x['lost'] for x in r),sorted(t)[len(t)//10],sorted(t)[9*len(t)//10]
if __name__=='__main__':
    rows=[]
    for ch,base in ((1,(58,4,6,2,4,1,False)),(2,(75,5,5,2,4,2,True))):
        D,g,pa,lo,hi,po,yo=base
        V=[('today',base)]+[('orders 3-4',(D,g,pa,3,4,po,yo)),('orders 4',(D,g,pa,4,4,po,yo)),('gap -1',(D,g-1,pa,lo,hi,po,yo)),('gap -1, small 1-2',(D,g-1,pa,1,2,po,yo)),
           ('patience -1',(D,g,pa-1,lo,hi,po,yo)),('patience +1',(D,g,pa+1,lo,hi,po,yo)),('patience -1, 3-4',(D,g,pa-1,3,4,po,yo)),('day +10 s',(D+10,g,pa,lo,hi,po,yo)),('no pots',(D,g,pa,lo,hi,0,yo)),('no pots no yoga',(D,g,pa,lo,hi,0,False)),('all help',(D,g,pa,lo,hi,2,True)),('5, 3-4, all help',(D,g,5,3,4,2,True)),('4, 4, all help',(D,g,4,4,4,2,True)),('orders 3-4 patience +1',(D,g,pa+1,3,4,po,yo))]
        for n,v in V: rows.append((n,ch,v))
    with ProcessPoolExecutor(6) as ex:
        res=list(ex.map(cell,[(p,ch)+v for n,ch,v in rows for p in ('careful','good','average')]))
    for i,(n,ch,v) in enumerate(rows):
        print(ch,'%-24s'%n,' | '.join('%4.1f$ (%2d-%2d) %4.1f/%3.1f'%(r[0],r[3],r[4],r[1],r[2]) for r in res[3*i:3*i+3]))
