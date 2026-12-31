#!/usr/bin/env python3
"""Where Food Truck Cafe stands in Apple's search, word by word and country by country (29 December 2026).

  python3 -I Docs/tools/analysis/ranks.py                 one reading (about 26 minutes; run it in the background), added to Docs/player-data/ranks.json
  python3 -I Docs/tools/analysis/ranks.py show            the newest reading against the first and the one before
  python3 -I Docs/tools/analysis/ranks.py top <word> [us] the first ten games for a word: name, ratings, id

Source: Apple's public search service (itunes.apple.com/search, no sign-in, at most 200 results a word, about 20 calls a
minute). Its order is close to the App Store's own search but not the same: read changes and "found or not", not single places.
"-" = not among the results Apple gave. Nothing about us is sent: only the word and the country.
After a release Apple's search keeps old copies for a while, country by country: from 1 January 2027 on a reading also counts which version its answers
showed ("versions"). A country whose answers still show the version before says nothing yet about a new name."""
import datetime, json, os, sys, time, urllib.parse, urllib.request

APP = 6755611355
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "player-data", "ranks.json")
COUNTRIES = ["us", "gb", "ph", "id", "vn"]   # id and vn since 30 December 2026: the page for all countries but the US gets its own name
WORDS = ["food truck cafe", "food truck", "food truck game", "food truck chef", "cooking game", "cooking games", "cozy cooking", "cooking tycoon", "cooking simulator",
         "bakery", "bakery game", "bakery tycoon", "cozy bakery", "cafe game", "cafe tycoon", "cozy cafe", "coffee shop game", "coffee game", "restaurant game", "restaurant tycoon",
         "cozy game", "cozy games", "cute game", "time management", "time management games", "kitchen game", "chef game", "cake game", "dessert game", "pastry",
         "diner game", "ice cream game", "waffle", "baking game",
         "cozy cooking games", "cozy kitchen", "cozy coffee shop", "cozy food truck", "food truck tycoon", "barista game", "waffle game", "cookie maker",
         "food truck simulator", "cafe simulator", "bakery simulator", "coffee shop simulator", "barista simulator", "cozy sim", "cute bakery", "cute cooking", "cute cafe",
         "relaxing cooking", "relaxing bakery", "waffle maker", "ice cream maker", "cake maker"]   # the last fourteen since 30 December 2026, before the names change: the pairs the two new names aim at   # the last eight since 30 December 2026: words a small game can win (words.py)


def search(word, country):
    u = "https://itunes.apple.com/search?" + urllib.parse.urlencode(dict(term=word, country=country, entity="software", limit=200))
    for wait in (0, 20, 60):
        time.sleep(wait)
        try:
            return json.load(urllib.request.urlopen(u, timeout=30))["results"]
        except Exception as e:
            err = e
    raise SystemExit(f"Apple's search does not answer: {err}")


def load():
    return json.load(open(OUT)) if os.path.exists(OUT) else []


if __name__ == "__main__":
    what = sys.argv[1] if len(sys.argv) > 1 else "read"
    if what == "top":
        for i, x in enumerate(search(sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else "us")[:10], 1):
            print(i, x["trackName"], "|", x.get("userRatingCount"), "ratings |", x["trackId"])
    elif what == "show":
        d = load(); new, old, first = d[-1], d[-2] if len(d) > 1 else None, d[0]
        print("newest", new["read"], "| before", old and old["read"], "| first", first["read"])
        if new.get("versions"): print("versions in the answers:", new["versions"])
        for w in new["ranks"]:
            print(f"{w:24}", "  ".join(f"{c} {str(new['ranks'][w][c] or '-'):>4}" + (f" ({(old['ranks'].get(w) or {}).get(c) or '-'}; {(first['ranks'].get(w) or {}).get(c) or '-'})" if old else "") for c in new["ranks"][w]))
    else:
        r = {}; seen = {c: {} for c in COUNTRIES}
        for w in WORDS:
            r[w] = {}
            for c in COUNTRIES:
                found = search(w, c)
                ids = [x["trackId"] for x in found]
                for x in found:
                    if x["trackId"] == APP: v = x.get("version") or "?"; seen[c][v] = seen[c].get(v, 0) + 1
                r[w][c] = ids.index(APP) + 1 if APP in ids else None
                time.sleep(3.1)
        d = load(); d.append({"read": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%d %H:%M UTC"), "ranks": r, "versions": seen})
        json.dump(d, open(OUT, "w"), indent=0); print("saved", len(r), "words,", sum(1 for w in r for c in r[w] if r[w][c]), "places found")
