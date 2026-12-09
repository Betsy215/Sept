import sys, re, os, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lab
D = os.path.dirname(os.path.abspath(__file__))
BASE = dict(DARK=0.55, ITEMDARK=0.75, RX=2.3, RY=1.9, CY=0.40, POW=2.0, WARM=0.22, BEAM=0, HALO=0.5, CUSTDIM=0, CUSTWARM=0, SHADOW=0, TOPGRAD=0, FLOOR=0, RESET=0, EDGE=2.0, KEEPLAMP=0, CORE=0, WR=1.0, WG=0.72, WB=0.40)
P = dict(KEEPLAMP=1, HALO=0, CUSTDIM=0.7, CUSTWARM=0.10)   # round 2: the lamp as the game draws it, only the table's light changes
V = {
 "0": dict(RESET=1),
 "1": dict(CUSTDIM=0.7, CUSTWARM=0.10),
 "2": dict(BEAM=0.30, EDGE=2.6, HALO=0.65, CUSTDIM=0.7, CUSTWARM=0.10),
 "3": dict(DARK=0.78, ITEMDARK=1.0, RX=1.75, RY=1.45, POW=2.4, WARM=0.30, BEAM=0.40, EDGE=3.2, HALO=0.8, CUSTDIM=0.95, CUSTWARM=0.08),
 "4": dict(DARK=0.62, ITEMDARK=0.85, TOPGRAD=1.0, RX=2.2, WARM=0.26, HALO=0.9, CUSTDIM=0.6, CUSTWARM=0.28, CY=0.1),
 "5": dict(BEAM=0.30, EDGE=2.6, HALO=0.65, CUSTDIM=0.7, CUSTWARM=0.10, SHADOW=0.85),
 "6": dict(P, RX=2.8, RY=2.3, POW=1.6, DARK=0.50, ITEMDARK=0.7, WARM=0.20),                       # soft and wide
 "7": dict(P, CORE=0.5, DARK=0.62, ITEMDARK=0.85, WARM=0.32, RX=2.5, RY=2.1),                      # bright heart, long soft fall-off
 "8": dict(P, WR=1.0, WG=0.60, WB=0.22, WARM=0.28, DARK=0.58),                                     # golden amber
 "9": dict(P, WR=1.0, WG=0.90, WB=0.70, WARM=0.20, DARK=0.64, ITEMDARK=0.85),                      # candle cream on a bluer night
 "10": dict(P, CY=0.24, RX=2.2, RY=2.5, POW=1.8, WARM=0.24, DARK=0.58),                            # under the lamp, long toward the player
 "11": dict(P, BEAM=0.16, EDGE=2.2),                                                               # 1 with a faint beam
 "13": dict(P),                                                                                    # 1 with the lamp unchanged
 "12": dict(P, DARK=0.72, ITEMDARK=0.92, RX=2.0, RY=1.65, POW=2.2, WARM=0.28),                     # deep night, strong pool
}
for k in sys.argv[1:]:
    p = dict(BASE); p.update(V[k]); src = open(D + "/lab.cs").read()
    for n, v in p.items(): src = src.replace("__%s__" % n, repr(float(v)))
    lab.log(k, lab.ex(src)[:300]); time.sleep(0.8); lab.log(lab.shot("L" + k))
