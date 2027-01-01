#!/usr/bin/env python3
"""Checks the report's pages before an update: python3 -I Docs/tools/report_check.py
For each page: tags left open or closed in the wrong order, ids used twice, links to a place or file that is not there; then media files no page uses.
Everything should be empty. Writes nothing."""
import os, re, sys
from html.parser import HTMLParser
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'report_page')
VOID = set('area base br col embed hr img input link meta source track wbr path rect circle line ellipse polygon polyline use'.split())
OPTIONAL = {'html', 'body', 'p', 'li', 'tr', 'td', 'th', 'main'}      # may stay open in HTML; main is closed by the page's script part


class Page(HTMLParser):
    def __init__(self):
        super().__init__(); self.stack = []; self.bad = []; self.ids = []; self.ticks = []; self.refs = []

    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if a.get('id'): self.ids.append(a['id'])
        for k in ('data-id', 'data-fb'):
            if a.get(k): self.ticks.append(a[k])
        for k in ('src', 'href', 'poster'):
            if a.get(k): self.refs.append(a[k])
        if tag not in VOID: self.stack.append((tag, self.getpos()[0]))

    def handle_startendtag(self, tag, attrs):
        self.handle_starttag(tag, attrs)
        if tag not in VOID: self.stack.pop()

    def handle_endtag(self, tag):
        if tag in VOID: return
        if self.stack and self.stack[-1][0] == tag: self.stack.pop(); return
        while self.stack and self.stack[-1][0] in OPTIONAL and self.stack[-1][0] != tag and any(t == tag for t, _ in self.stack): self.stack.pop()
        if self.stack and self.stack[-1][0] == tag: self.stack.pop()
        else: self.bad.append((tag, self.getpos()[0], self.stack[-1:]))


pages = {f: open(os.path.join(ROOT, f), encoding='utf-8').read() for f in sorted(os.listdir(ROOT)) if f.endswith('.html')}
ids, used, wrong = {}, set(), 0
parsed = {}
for f, t in pages.items(): parsed[f] = Page(); parsed[f].feed(t); ids[f] = set(parsed[f].ids)
for f, p in parsed.items():
    left = [x for x in p.stack if x[0] not in OPTIONAL]
    twice = sorted({x for x in p.ids if p.ids.count(x) > 1} | {x for x in p.ticks if p.ticks.count(x) > 1})
    dead = []
    for r in p.refs:
        if re.match(r'(https?:|data:|mailto:|javascript:)', r): continue
        path, _, hash_ = r.partition('#'); path = path.split('?')[0]
        if path: used.add(os.path.normpath(path))
        if path and not os.path.exists(os.path.join(ROOT, path)): dead.append(r)
        elif hash_ and hash_ not in ids.get(path or f, {hash_}): dead.append(r)
    wrong += bool(left or p.bad or twice or dead)
    print(f, '| open', left, '| wrong', p.bad, '| twice', twice, '| dead', dead)
text = ' '.join(pages.values())
spare = [os.path.relpath(os.path.join(d, x), ROOT) for d, _, fs in os.walk(ROOT) for x in fs if not x.endswith(('.html', '.md')) and not x.startswith('.')]
spare = sorted(x for x in spare if x not in used and x not in text)
print('unused', spare); print('ALL CLEAR' if not wrong and not spare else 'LOOK ABOVE')
