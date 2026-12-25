from tablesim import *
from concurrent.futures import ProcessPoolExecutor
F1=foods_of(1,15,[(2,'Juice'),(5,'Choux'),(8,'Cake')]); F2=foods_of(2,15,[(3,'Coconut'),(6,'Cookies')])
big={'Bread':6,'Apple':6}; 
C={1:[('nothing',{}),('coffee machine + cup',dict(cups=2)),('+ plant',dict(cups=2,pots=1)),('+ 2 plants',dict(cups=2,pots=2)),('+ yoga lady hired',dict(cups=2,pots=1,yoga=True)),
      ('+ big fruit+bread baskets (6)',dict(cups=2,pots=1,caps=big)),('+ big juice jug (8)',dict(cups=2,pots=1,caps={'Juice':8})),('+ baskets, jug',dict(cups=2,pots=1,caps={**big,'Juice':8})),('+ all stock x1.5 (6/6/8/6/9)',dict(cups=2,pots=1,caps={**big,'Juice':8,'Choux':6,'Cake':9}))],
   2:[('nothing but 1 plant',dict(pots=1)),('2 plants',dict(pots=2)),('2 plants + yoga',dict(pots=2,yoga=True)),('+ four bowls a bake',dict(pots=2,yoga=True,bowlbake=4,spare=2)),('+ big coconut tray (6)',dict(pots=2,yoga=True,caps={'Coconut':6})),('+ big juice jug (8)',dict(pots=2,yoga=True,caps={'Juice':8})),('+ choux tray (6)',dict(pots=2,yoga=True,caps={'Choux':6})),('+ deep wells (6 scoops)',dict(pots=2,yoga=True,wellcap=6)),('+ all of these',dict(pots=2,yoga=True,bowlbake=4,spare=2,wellcap=6,caps={'Coconut':6,'Juice':8,'Choux':6}))]}
def cell(a):
    p,ch,k=a; k=dict(k); D,g,pa,lo,hi=(65,4,6,3,4) if ch==1 else (75,5,5,3,4)
    r=many(400,p,ch,D,g,pa,lo,hi,F1 if ch==1 else F2,cone=0.6 if ch==2 else 0,scoops=4 if ch==2 else 3,**k)
    return st.mean(x['tips'] for x in r),st.mean(x['lost'] for x in r)
if __name__=='__main__':
    PL=('fast','careful','typical','good','average')
    with ProcessPoolExecutor(6) as ex:
        for ch in (1,2):
            print('chapter',ch,'a late day, orders of 3-4:  ',PL)
            for n,k in C[ch]:
                print('  %-32s'%n,' | '.join('%4.1f$ lost %.1f'%x for x in ex.map(cell,[(p,ch,k) for p in PL])))
