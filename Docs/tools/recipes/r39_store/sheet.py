import sys; from PIL import Image, ImageDraw
D='/private/tmp/claude-501/s/505996376642/scratchpad/st38/'; dev=sys.argv[1]; out=sys.argv[2]; names=sys.argv[3:]
w,h=(470,1021) if dev=='iphone' else (640,853); per=4 if dev=='iphone' else 3
rows=(len(names)+per-1)//per; o=Image.new('RGB',(per*(w+8),rows*(h+30)),'white'); d=ImageDraw.Draw(o)
for i,n in enumerate(names):
    x,y=(i%per)*(w+8),(i//per)*(h+30); o.paste(Image.open(D+dev+'/'+n+'.png').convert('RGB').resize((w,h),Image.LANCZOS),(x,y+26)); d.text((x+6,y+6),n,fill=(0,0,0))
o.save(D+out,quality=88)
