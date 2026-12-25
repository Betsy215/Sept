import os, shutil, subprocess, glob, re
from PIL import Image
S='/private/tmp/claude-501/s/505996376642/scratchpad/r38/'; W='/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow/Docs/tools/report_page/'
D=W+'demos1224/'; os.makedirs(D,exist_ok=True)
C=[('juice','Juice','day 2',.45),('choux','Choux','day 5',.65),('cake','Strawberry cake','day 8',.72),
   ('coconut','Coconut','day 3',.5),('cookies','Cookies','day 6',.4),('blender','Chocolate and mint ice cream','day 8',.5),
   ('c3d1','Pink snowflake mitten, green tree','day 1',.3),('c3d2','Gingerbread in a red dress','day 2',.5),('c3d3','White tree','day 3',.5),('c3d4','Gingerbread in overalls, hot cocoa','day 4',.4),
   ('c3d5','Cabin with round windows','day 5',.5),('c3d7','Striped mitten','day 7',.5),('c3d9','Chocolate gingerbread','day 9',.5),('c3d11','Snowy cabin','day 11',.5)]
def fig(i,c):
    n,name,day,p=c; shutil.copy(S+'films/'+n+'.mp4',D+n+'.mp4'); N=len(glob.glob(S+'rec37/'+n+'/*.jpg')); Image.open(S+'rec37/%s/f%05d.jpg'%(n,int(N*p))).save(D+n+'.jpg',quality=82)
    return '<figure style="margin:0;flex:1 1 170px;max-width:230px"><video src="demos1224/%s.mp4" poster="demos1224/%s.jpg" controls playsinline preload="none" style="width:100%%;border-radius:8px"></video><figcaption><b class="pn">D%d</b> <b>%s,</b> %s</figcaption></figure>'%(n,n,i,name,day)
F=[fig(i+1,c) for i,c in enumerate(C)]
row=lambda x:'<div style="display:flex;flex-wrap:wrap;gap:14px;align-items:flex-start;margin-bottom:10px">'+''.join(x)+'</div>\n'
sec='<h2 id="demos"><span class="n">11</span>Recipe demos</h2>\n<div class="card">\n<p style="margin-top:0"><small>Filmed in the game on 24 December, with their words. No sound.</small></p>\n<h3>Chapter 1</h3>\n'+row(F[:3])+'<h3>Chapter 2</h3>\n'+row(F[3:6])+'<h3>Chapter 3</h3>\n'+row(F[6:])+'</div>\n\n'
p=W+'visuals.html'; s=open(p,encoding='utf8').read()
if 'id="demos"' in s: s=re.sub(r'<h2 id="demos">.*?(?=<div id="lightbox">)','',s,flags=re.S)
else:
    for a,b in (('<a href="#c3"><b>10</b>Chapter 3</a></nav>','<a href="#c3"><b>10</b>Chapter 3</a><a href="#demos"><b>11</b>Recipe demos</a></nav>'),('chapter 3 in section 10 (24 December).','chapter 3 in section 10, the recipe demos in section 11 (24 December).')):
        assert s.count(a)==1,a; s=s.replace(a,b)
a='<div id="lightbox">'; assert s.count(a)==1; s=s.replace(a,sec+a); open(p,'w',encoding='utf8').write(s)
print('div',len(re.findall(r'<div\b',s)),s.count('</div>'),sum(os.path.getsize(f) for f in glob.glob(D+'*'))/1e6,'MB')
