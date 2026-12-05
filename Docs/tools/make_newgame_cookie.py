"""NEW GAME cookie (owner, 5 Dec 2026: "change play to new game on menu"): the NEW cookie (Assets/Images/new.png) with its
letters painted out (OpenCV inpaint over the letter mask) and NEW GAME drawn in the same icing: orange-brown fill
sampled from the old letters, a cream rim, a soft light top edge and a faint shadow under it.
run: artkit venv python make_newgame.py [font]  ->  newgame.png + check.png"""
import sys, numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont, ImageFilter
SRC='/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Assets/Images/new.png'
FONT=sys.argv[1] if len(sys.argv)>1 else '/System/Library/Fonts/Supplemental/Arial Rounded Bold.ttf'
im=Image.open(SRC).convert('RGBA'); a=np.array(im).astype(np.float32)
rgb=a[:,:,:3]; al=a[:,:,3]
h,w=al.shape
# letters: orange-brown (r high, g mid, b low) or the cream rim inside the glaze box around the text
r,g,b=rgb[:,:,0],rgb[:,:,1],rgb[:,:,2]
box=np.zeros_like(al,bool); box[110:240,215:470]=True
letters=box&(((r-b)>80)&(g<170))
fill=np.median(rgb[letters],axis=0); print('letter colour',fill)
mask=cv2.dilate(letters.astype(np.uint8)*255,np.ones((9,9),np.uint8),iterations=4)
# include the cream rim: light pixels next to letters
rim=box&(r>235)&(g>220)&(b>170)
mask=np.maximum(mask,cv2.dilate((rim&(cv2.dilate(letters.astype(np.uint8),np.ones((25,25),np.uint8))>0)).astype(np.uint8)*255,np.ones((11,11),np.uint8)))
bgr=cv2.cvtColor(rgb.astype(np.uint8),cv2.COLOR_RGB2BGR)
clean=cv2.inpaint(bgr,mask,9,cv2.INPAINT_TELEA)
clean=cv2.cvtColor(clean,cv2.COLOR_BGR2RGB)
base=Image.fromarray(np.dstack([clean,al.astype(np.uint8)]),'RGBA')
# text
text='NEW GAME'; size=80
font=ImageFont.truetype(FONT,size)
while True:
    bb=ImageDraw.Draw(Image.new('L',(1,1))).textbbox((0,0),text,font=font,stroke_width=0)
    if bb[2]-bb[0]<=372: break
    size-=2; font=ImageFont.truetype(FONT,size)
tw,th=bb[2]-bb[0],bb[3]-bb[1]
cx,cy=353,176   # centre of the old NEW letters
x=cx-tw//2-bb[0]; y=cy-th//2-bb[1]
def layer(stroke,colour,dx=0,dy=0,blur=0):
    L=Image.new('L',base.size,0); ImageDraw.Draw(L).text((x+dx,y+dy),text,font=font,fill=255,stroke_width=stroke,stroke_fill=255)
    if blur: L=L.filter(ImageFilter.GaussianBlur(blur))
    c=Image.new('RGBA',base.size,colour+(0,)); c.putalpha(L); return c
out=base.copy()
out.alpha_composite(layer(9,(150,95,40),2,4,3))                 # soft shadow under the icing
out.alpha_composite(layer(5,(255,240,205)))                      # cream rim
fc=tuple(int(v*0.9) for v in fill)
out.alpha_composite(layer(0,fc))                                  # orange-brown icing
hi=layer(0,(255,214,170),0,-2,1.2); lo=layer(0,fc)                # light along the top edge
m=np.array(hi)[:,:,3].astype(float)/255*np.array(lo)[:,:,3].astype(float)/255
hl=np.array(hi); hl[:,:,3]=(m*0.0).astype(np.uint8)
# inner highlight: letters shifted down, difference = top edge
A=np.array(layer(0,fc))[:,:,3].astype(float); B=np.array(layer(0,fc,0,3))[:,:,3].astype(float)
edge=np.clip(A-B,0,255)*0.35
top=np.zeros((h,w,4),np.uint8); top[:,:,:3]=(255,220,175); top[:,:,3]=edge.astype(np.uint8)
out.alpha_composite(Image.fromarray(top,'RGBA').filter(ImageFilter.GaussianBlur(0.8)))
out.save('newgame.png')
chk=Image.new('RGBA',(w,h*2+10),(70,70,70,255)); chk.alpha_composite(im,(0,0)); chk.alpha_composite(out,(0,h+10))
chk.convert('RGB').save('check.png'); print('size',size)
