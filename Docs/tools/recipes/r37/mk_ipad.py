# iPad variants of the store take scripts (24 December 2026): setres_ipad.cs, rtshot_ipad.cs, ip111.sh, ip112.sh, ip113.sh.
import io
T = '/Users/betzthebest/.claude/jobs/fbb0e258/tmp/'
s = io.open(T + 'setres.cs').read()
assert '1320, 2868, "Phone 1320x2868"' in s
io.open(T + 'setres_ipad.cs', 'w').write(s.replace('1320, 2868, "Phone 1320x2868"', '2064, 2752, "iPad 2064x2752"'))
s = io.open(T + 'rtshot2.cs').read()
assert 'int W = 1320, H = 2868;' in s
io.open(T + 'rtshot_ipad.cs', 'w').write(s.replace('int W = 1320, H = 2868;', 'int W = 2064, H = 2752;'))
for n in ('111', '112', '113'):
    s = io.open(T + 't' + n + '.sh').read()
    assert s.count('rtshot2.cs') >= 1 and s.count('$T/setres.cs') >= 1, n
    s = s.replace('rtshot2.cs', 'rtshot_ipad.cs').replace('$T/setres.cs', '$T/setres_ipad.cs')
    s = s.replace('P=${P:-st}', 'P=ip')
    io.open(T + 'ip' + n + '.sh', 'w').write(s)
    print(n, 'P=ip' in s, [l for l in s.split('\n') if l.startswith('P=') or 'rm -f' in l][:4])
