"""Semi-clay (owner, 7 Dec 2026: "between clay and the current drawing so it's only semi clay"): today's painted sprite
kept, with soft clay volume and light added on top. Parts are found by colour (k-means), each part gets a rounded height
from its own edges (puffy like clay), lit from the upper left; strength s mixes the effect in. The face keeps its
drawing (only gentle shading there). run: venv python semiclay.py <sprite.png> <out_prefix>"""
import sys, numpy as np, cv2
from PIL import Image
src=sys.argv[1]; pre=sys.argv[2]
im=np.array(Image.open(src).convert('RGBA')).astype(np.float32)/255
rgb=im[:,:,:3]; a=im[:,:,3]; m=a>0.5
H,W=a.shape
# colour parts
pix=rgb[m].reshape(-1,3).astype(np.float32)
K=9; crit=(cv2.TERM_CRITERIA_EPS+cv2.TERM_CRITERIA_MAX_ITER,30,0.5)
_,lab,cent=cv2.kmeans(cv2.cvtColor((pix[None]*255).astype(np.uint8),cv2.COLOR_RGB2LAB)[0].astype(np.float32),K,None,crit,3,cv2.KMEANS_PP_CENTERS)
L=np.full((H,W),-1,np.int32); L[m]=lab.ravel()
L=cv2.medianBlur((L+1).astype(np.uint8),5).astype(np.int32)-1
height=np.zeros((H,W),np.float32)
for k in range(K):
    reg=(L==k).astype(np.uint8)
    n,cc=cv2.connectedComponents(reg)
    for i in range(1,n):
        r=(cc==i).astype(np.uint8)
        if r.sum()<60: continue
        dt=cv2.distanceTransform(r,cv2.DIST_L2,5)
        h=np.sqrt(np.clip(dt/ max(dt.max(),1),0,1))*min(dt.max(),40)/40
        height=np.maximum(height,h*r)
# whole-figure volume too
dtw=cv2.distanceTransform(m.astype(np.uint8),cv2.DIST_L2,5); hw=np.sqrt(np.clip(dtw/max(dtw.max(),1),0,1))
hgt=cv2.GaussianBlur(0.6*height+0.4*hw,(0,0),3)
gy,gx=np.gradient(hgt*45)
n=np.dstack([-gx,-gy,np.ones_like(gx)]); n/=np.linalg.norm(n,axis=2,keepdims=True)
Ld=np.array([-0.45,-0.6,0.66]); Ld/=np.linalg.norm(Ld)
lam=np.clip((n*Ld).sum(2),0,1)
Hh=Ld+np.array([0,0,1.0]); Hh/=np.linalg.norm(Hh)
spec=np.clip((n*Hh).sum(2),0,1)**8
edge=cv2.GaussianBlur(height,(0,0),1.5); ao=np.clip(0.45+0.55*np.sqrt(np.clip(edge,0,1)),0,1)*0.6+0.4*np.clip(0.55+0.45*hgt/max(hgt.max(),1e-3),0,1)
for s,tag in ((0.35,'1_light'),(0.6,'2_half'),(0.85,'3_more')):
    base=rgb.copy()
    sm=cv2.bilateralFilter((rgb*255).astype(np.uint8),11,55,9).astype(np.float32)/255
    sm=cv2.bilateralFilter((sm*255).astype(np.uint8),11,55,9).astype(np.float32)/255
    k=min(1,0.25+s*0.75)
    hsv=cv2.cvtColor((rgb*255).astype(np.uint8),cv2.COLOR_RGB2HSV).astype(np.float32)
    skin=((hsv[:,:,0]>4)&(hsv[:,:,0]<22)&(hsv[:,:,1]>40)&(hsv[:,:,1]<150)&(hsv[:,:,2]>170)).astype(np.float32)
    skin=cv2.GaussianBlur(cv2.dilate(skin,np.ones((7,7),np.uint8)),(0,0),3)   # face and hands keep their drawing
    kk=(k*(1-skin))[...,None]; base=rgb*(1-kk)+sm*kk
    ss=(s*(1-0.8*skin))[...,None]
    shade=(0.42+0.75*lam)*ao
    out=base*(1-ss+ss*shade[...,None]) + ss*0.45*spec[...,None]
    o=np.dstack([np.clip(out,0,1),a])
    Image.fromarray((o*255).astype(np.uint8)).save(f'{pre}_{tag}.png')
print('ok')
