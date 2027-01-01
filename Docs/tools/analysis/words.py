#!/usr/bin/env python3
"""Which search words a small game can win (29 December 2026; the watch week, Docs/watch-week.md).

  python3 -I Docs/tools/analysis/words.py hints "cozy ca" [us]        what Apple suggests while somebody types: a suggestion is a sign that people type it
  python3 -I Docs/tools/analysis/words.py read words.txt out.json us ph   for every word (one a line) and country: our place, and who stands in the first ten
  python3 -I Docs/tools/analysis/words.py show out.json us            the words, the easiest first

"Easy" = small games stand high: `small` counts the games with fewer than 100 ratings in that country among the first ten, `half` is the
middle number of ratings of the first ten. Source: Apple's public search (as ranks.py: at most 200 apps a word, about 20 calls a minute, close to the
App Store's own order but not the same) and the suggestion list behind the App Store's search field. No sign-in; only the word and the country are sent.
How often a word is typed is NOT in here: Apple gives that only in Apple Ads (an account; ask the owner first)."""
import json, plistlib, statistics, sys, time, urllib.parse, urllib.request

APP = 6755611355
FRONT = {"us": "143441-1,29", "gb": "143444-2,29", "ph": "143474-2,29"}


def get(url, headers={}):
    for wait in (0, 20, 60):
        time.sleep(wait)
        try:
            return urllib.request.urlopen(urllib.request.Request(url, headers=headers), timeout=30).read()
        except Exception as e:
            err = e
    raise SystemExit(f"Apple does not answer: {err}")


def hints(typed, country="us"):
    u = "https://search.itunes.apple.com/WebObjects/MZSearchHints.woa/wa/hints?" + urllib.parse.urlencode(dict(clientApplication="Software", term=typed))
    return [h["term"] for h in plistlib.loads(get(u, {"X-Apple-Store-Front": FRONT[country]})).get("hints", [])]


def read(word, country):
    u = "https://itunes.apple.com/search?" + urllib.parse.urlencode(dict(term=word, country=country, entity="software", limit=200))
    r = json.loads(get(u))["results"]
    ids = [x["trackId"] for x in r]
    top = [dict(name=x["trackName"], ratings=x.get("userRatingCount", 0), id=x["trackId"], game="6014" in x.get("genreIds", []), since=x["releaseDate"][:10]) for x in r[:10]]
    n = [x["ratings"] for x in top]
    return dict(ours=ids.index(APP) + 1 if APP in ids else None, found=len(r), half=statistics.median(n) if n else 0,
                small=sum(1 for x in top if x["ratings"] < 100 and x["game"]), games=sum(x["game"] for x in top), top=top)


if __name__ == "__main__":
    what = sys.argv[1]
    if what == "hints":
        print("\n".join(hints(sys.argv[2], *(sys.argv[3:4]))))
    elif what == "read":
        words = [w.strip() for w in open(sys.argv[2]) if w.strip()]; out = {}
        for w in words:
            out[w] = {}
            for c in sys.argv[4:]:
                out[w][c] = read(w, c); time.sleep(3.1)
            json.dump(out, open(sys.argv[3], "w"), indent=0)
        print("saved", len(out), "words")
    elif what == "show":
        d = json.load(open(sys.argv[2])); c = sys.argv[3]
        for w, x in sorted(d.items(), key=lambda t: (-t[1][c]["small"], t[1][c]["half"])):
            x = x[c]; print(f"{w:30} ours {str(x['ours'] or '-'):>4}  small {x['small']:2}  half {int(x['half']):>7}  games {x['games']:2}  | " + ", ".join(f"{t['name'][:24]} {t['ratings']}" for t in x["top"][:3]))
