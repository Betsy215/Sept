import io
T = '/Users/betzthebest/.claude/jobs/fbb0e258/tmp/'
s = io.open(T + 'v_map.sh').read()
a = s.index('REC map 200'); b = s.index('END map')
s = s[:a] + '''X $T/mapwatch.cs CLOSE=1
REC map2 190
AT map2 48; X $T/gm.cs ACTION=2 DONE=0 STARS=0 ENTER=0 CHAPTER=3
END map2
''' + s[b + len('END map\n'):]
io.open(T + 'v_map2.sh', 'w').write(s); print(s[s.index('echo "== game map'):])
