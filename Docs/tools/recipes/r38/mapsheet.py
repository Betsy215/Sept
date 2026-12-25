import numpy as np, sys
from PIL import Image
d='rec37/%s/'%sys.argv[1]; st=int(sys.argv[2]); import glob; N=len(glob.glob(d+'f*.jpg'))
a=np.fromfile(d+'sound.f32',dtype='<f4').reshape(-1,2).mean(1); print(N,len(a)//1600,[round(float(np.sqrt((a[f*1600:(f+15)*1600]**2).mean())),3) for f in range(0,N,15)])
fs=list(range(0,N,st)); rows=(len(fs)+9)//10
S=Image.new('RGB',(10*182,rows*396),'white')
for k,f in enumerate(fs): S.paste(Image.open(d+'f%05d.jpg'%f).resize((180,391)),((k%10)*182,(k//10)*396))
S.save('c.jpg',quality=88)
