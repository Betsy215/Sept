// Unity SQL Data Explorer helper (paste into the page with the browser's JavaScript tool).
// 1. Open .../analytics/v2/sql-data-explorer, run PART A, click the page's own "Run" button once
//    (that request carries the headers the helper copies), then run PART B.
// 2. __go('name', sql) starts a query in the background; __f('name') returns its rows as tab-separated text
//    ('pending' while it runs). Never print __cap or the headers: they hold the session token.

// PART A: capture the page's own request
window.__cap = [];
(() => {
  const o = XMLHttpRequest.prototype.open, s = XMLHttpRequest.prototype.send, h = XMLHttpRequest.prototype.setRequestHeader;
  XMLHttpRequest.prototype.open = function (m, u) { this.__m = m; this.__u = u; this.__h = {}; return o.apply(this, arguments); };
  XMLHttpRequest.prototype.setRequestHeader = function (k, v) { this.__h[k] = v; return h.apply(this, arguments); };
  XMLHttpRequest.prototype.send = function (b) { if (/sql_de/.test(this.__u)) window.__cap.push({ m: this.__m, u: this.__u, h: this.__h, b }); return s.apply(this, arguments); };
})();

// PART B: after one click on "Run"
(() => {
  const c = window.__cap.find(x => x.m === 'POST');
  window.__q = async (name, sql) => {
    const H = {}; for (const k of ['Accept', 'Content-Type', 'X-Client-ID', 'Authorization']) if (c.h[k]) H[k] = c.h[k];
    let r = await fetch(c.u, { method: 'POST', headers: H, body: JSON.stringify({ sql }) }).then(r => r.json());
    const id = r.job.jobId, poll = c.u.replace('charts/sql_de', 'jobs/' + id);          // the job id sits in r.job
    for (let i = 0; i < 120; i++) {
      const j = r.job || r; if (/COMPLETE|FAIL|ERROR/.test(j.status || '') || r.status === 404) break;
      await new Promise(z => setTimeout(z, 1500)); r = await fetch(poll, { headers: H }).then(r => r.json());
    }
    window['__r_' + name] = r; return 'ok';
  };
  window.__go = (n, sql) => { window['__r_' + n] = undefined; window.__q(n, sql).catch(e => window['__r_' + n] = { err: String(e) }); return 'started'; };
  window.__f = n => {
    const r = window['__r_' + n]; if (!r) return 'pending';
    const j = r.results || (r.job && r.job.results); if (!j) return JSON.stringify(r).slice(0, 400);
    const mc = j.mainChart; return [mc.map(c => c.name).join('\t')].concat(mc[0].data.map((_, i) => mc.map(c => c.data[i][0]).join('\t'))).join('\n');
  };
})();
