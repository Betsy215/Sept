import sys
from PIL import Image
o,h=sys.argv[1],int(sys.argv[2]); a=[Image.open(n).convert('RGB') for n in sys.argv[3:]]; a=[i.resize((int(i.width*h/i.height),h),Image.LANCZOS) for i in a]
c=min(6,len(a)); r=(len(a)+c-1)//c; w=a[0].width+8; S=Image.new('RGB',(w*c,(h+8)*r),'white')
for k,i in enumerate(a): S.paste(i,((k%c)*w,(k//c)*(h+8)))
S.save(o,quality=88)
