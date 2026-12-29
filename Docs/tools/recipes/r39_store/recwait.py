"""Waits on the rec37.cs recorder (reads files only, never calls the editor).
  python3 recwait.py PART            until PART/done.txt says done or failed; prints it
  python3 recwait.py PART FRAME      until the recorder has written FRAME frames of PART (game time = FRAME / 30 s);
                                     use it to time a tap by the film's own clock: while recording, game time runs
                                     slower than the wall clock (each frame is rendered and saved as a PNG)
Exit code 0 when reached, 1 on a failure or after 300 s."""
import sys, os, time
R = '/private/tmp/claude-501/s/505996376642/scratchpad/st38/rec38/'
part = sys.argv[1]; frame = int(sys.argv[2]) if len(sys.argv) > 2 else None
t0 = time.time()
while time.time() - t0 < 300:
    done = ''
    try: done = open(R + part + '/done.txt').read().strip()
    except OSError: pass
    if done.startswith('failed'): print(done); sys.exit(1)
    if done.startswith('done'):
        print(done); sys.exit(0)
    if frame is not None:
        try: w = open(R + 'state.txt').read().split()
        except OSError: w = []
        if len(w) == 3 and w[0] == 'recording' and w[1] == part and int(w[2].split('/')[0]) >= frame:
            print(' '.join(w)); sys.exit(0)
    time.sleep(0.05)
print('timeout; done.txt:', done); sys.exit(1)
