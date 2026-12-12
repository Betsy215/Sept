"""Candy effect demo clips (11 Dec 2026): frames in scratchpad/candyclips/<name> -> report_page/candy1211/<out>.mp4 + .jpg, with the sounds mixed in."""
import glob, os, wave, subprocess, shutil
import numpy as np
from PIL import Image
SP = "/private/tmp/claude-501/s/037478117434/scratchpad"; RES = "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Assets/Resources/"
REPORT = "/Users/betzthebest/Desktop/Sept/FoodTruckCafe/Docs/tools/report_page/candy1211/"; os.makedirs(REPORT, exist_ok=True); SR = 44100; FPS = 30
def load(path, pitch=1.0):
    for ext in (".wav", ".mp3", ".ogg"):
        f = RES + path + ext
        if os.path.exists(f):
            tmp = SP + "/_snd.wav"; subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", f, "-ac", "1", "-ar", str(SR), tmp], check=True)
            with wave.open(tmp) as w: s = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(np.float32) / 32767
            if pitch != 1.0: s = np.interp(np.arange(0, len(s), pitch), np.arange(len(s)), s).astype(np.float32)
            return s
    print("missing sound", path); return np.zeros(1, np.float32)
chew = "Decor/candy_chew" if any(os.path.exists(RES + "Decor/candy_chew" + e) for e in (".wav", ".mp3", ".ogg")) else "Decor/candy_give"
T0 = 16 / FPS; POP = "Audio/flower_pop"
climb = lambda at: [(POP, at + 0.17 * i, 1 + 0.18 * i) for i in range(3)]
CLIPS = {   # scratch name: (report name, sounds (clip, at, pitch))
    "now":   ("c0_now",   [(chew, T0, 1), (POP, T0, 1)]),
    "fly":   ("c1_fly",   [(chew, T0, 1), (POP, T0 + 0.5, 1)]),
    "react": ("c2_react", [(chew, T0, 1), (POP, T0, 1)]),
    "bloom": ("c3_bloom", [(chew, T0, 1)] + climb(T0)),
    "burst": ("c4_burst", [(chew, T0, 1), (POP, T0, 1)]),
    "combo": ("c5_123",   [(chew, T0, 1)] + climb(T0 + 0.5)),
    "all":   ("c6_all",   [(chew, T0, 1)] + climb(T0 + 0.5)),
}
# the picked effect as built (5, shortened: fly 0.35 s, a flower every 0.1 s); `python candy_effect_videos.py final` makes only this one
FINAL = {"final": ("c7_final", [(chew, T0, 1)] + [(POP, T0 + 0.35 + 0.1 * i, 1 + 0.18 * i) for i in range(3)])}
import sys
if len(sys.argv) > 1 and sys.argv[1] == "final": CLIPS = FINAL
for name, (out, sounds) in CLIPS.items():
    fr = sorted(glob.glob(f"{SP}/candyclips/{name}/f*.png"));
    first = int(os.path.basename(fr[0])[1:6]); sounds = [(snd, at - first / FPS, pitch) for snd, at, pitch in sounds]   # the recorder can miss its first frames
    d = f"{SP}/candyframes/{name}"; shutil.rmtree(d, ignore_errors=True); os.makedirs(d)
    for i, f in enumerate(fr): Image.open(f).convert("RGB").crop((0, 240, 1320, 1800)).resize((528, 624), Image.LANCZOS).save(f"{d}/{i:03d}.png")
    audio = np.zeros(int(SR * (len(fr) / FPS + 0.6)), np.float32)
    for snd, at, pitch in sounds:
        s = load(snd, pitch) * 0.8; i0 = int(at * SR); s = s[:len(audio) - i0]; audio[i0:i0 + len(s)] += s
    with wave.open(f"{d}/audio.wav", "wb") as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(audio, -1, 1) * 32767).astype(np.int16).tobytes())
    mp4 = REPORT + out + ".mp4"
    subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-framerate", str(FPS), "-i", f"{d}/%03d.png", "-i", f"{d}/audio.wav", "-vf", "tpad=stop_mode=clone:stop_duration=0.6",
                    "-c:v", "libx264", "-pix_fmt", "yuv420p", "-crf", "25", "-preset", "slow", "-c:a", "aac", "-b:a", "96k", "-movflags", "+faststart", "-shortest", mp4], check=True)
    Image.open(f"{d}/{26 if name == 'final' else 34 if name in ('now', 'react', 'burst', 'bloom') else 42:03d}.png").save(REPORT + out + ".jpg", quality=82)
    print(out, len(fr), os.path.getsize(mp4) // 1024, "KB")
