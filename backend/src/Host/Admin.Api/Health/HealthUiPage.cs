namespace Admin.Api.Health;

/// <summary>Self-contained dashboard that renders GET /health (no external assets).</summary>
internal static class HealthUiPage
{
    public const string Html = """
<!doctype html>
<html lang="fa" dir="rtl">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>وضعیت سرویس‌ها</title>
<style>
  :root { --bg:#f6f7f9; --card:#fff; --text:#1c2330; --muted:#667085; --line:#e4e7ec;
          --ok:#067647; --ok-bg:#ecfdf3; --warn:#b54708; --warn-bg:#fffaeb; --bad:#b42318; --bad-bg:#fef3f2; }
  @media (prefers-color-scheme: dark) {
    :root { --bg:#0f141b; --card:#171e29; --text:#e6eaf0; --muted:#98a2b3; --line:#2a3342;
            --ok:#47cd89; --ok-bg:#0b2a1c; --warn:#fdb022; --warn-bg:#2e2008; --bad:#f97066; --bad-bg:#2f1210; }
  }
  * { box-sizing:border-box; }
  body { margin:0; background:var(--bg); color:var(--text); font:15px/1.7 system-ui,"Segoe UI",Tahoma,sans-serif; }
  main { max-width:860px; margin:0 auto; padding:24px 16px 48px; }
  header { display:flex; align-items:center; justify-content:space-between; gap:12px; flex-wrap:wrap; margin-bottom:20px; }
  h1 { font-size:20px; margin:0; }
  .muted { color:var(--muted); font-size:13px; }
  button { font:inherit; padding:6px 14px; border-radius:8px; border:1px solid var(--line); background:var(--card); color:var(--text); cursor:pointer; }
  button:hover { border-color:var(--muted); }
  .summary { display:flex; align-items:center; gap:12px; padding:16px; border-radius:12px; border:1px solid var(--line); background:var(--card); margin-bottom:16px; }
  .badge { display:inline-flex; align-items:center; gap:6px; padding:2px 10px; border-radius:999px; font-size:13px; font-weight:600; }
  .badge::before { content:""; width:8px; height:8px; border-radius:50%; background:currentColor; }
  .Healthy { color:var(--ok); background:var(--ok-bg); }
  .Degraded { color:var(--warn); background:var(--warn-bg); }
  .Unhealthy { color:var(--bad); background:var(--bad-bg); }
  .card { background:var(--card); border:1px solid var(--line); border-radius:12px; padding:14px 16px; margin-bottom:12px; }
  .row { display:flex; justify-content:space-between; align-items:center; gap:8px; flex-wrap:wrap; }
  .name { font-weight:600; direction:ltr; unicode-bidi:plaintext; }
  .desc { margin:6px 0 0; }
  dl { display:grid; grid-template-columns:max-content 1fr; gap:2px 14px; margin:10px 0 0; font-size:13px; }
  dt { color:var(--muted); direction:ltr; text-align:right; }
  dd { margin:0; direction:ltr; text-align:right; }
  .tag { font-size:12px; color:var(--muted); border:1px solid var(--line); border-radius:6px; padding:0 6px; margin-inline-start:4px; direction:ltr; display:inline-block; }
</style>
</head>
<body>
<main>
  <header>
    <h1>وضعیت سرویس‌ها</h1>
    <div><span class="muted" id="stamp"></span> <button id="refresh" type="button">بررسی مجدد</button></div>
  </header>
  <div class="summary" id="summary"></div>
  <div id="checks"></div>
</main>
<script>
const LABEL = { Healthy: 'سالم', Degraded: 'هشدار', Unhealthy: 'ناسالم' };
const $ = id => document.getElementById(id);
function el(tag, cls, text) { const e = document.createElement(tag); if (cls) e.className = cls; if (text !== undefined) e.textContent = text; return e; }
function badge(status) { return el('span', 'badge ' + status, LABEL[status] || status); }

function render(r) {
  const s = $('summary'); s.replaceChildren(badge(r.status), el('span', null, 'وضعیت کلی'), el('span', 'muted', `(${r.totalDurationMs} میلی‌ثانیه)`));
  $('stamp').textContent = 'آخرین بررسی: ' + new Date(r.checkedAt).toLocaleTimeString('fa-IR');
  const box = $('checks'); box.replaceChildren();
  for (const c of r.checks) {
    const card = el('div', 'card'), row = el('div', 'row');
    const left = el('div'); left.append(el('span', 'name', c.name)); (c.tags || []).forEach(t => left.append(el('span', 'tag', t)));
    row.append(left, badge(c.status)); card.append(row);
    if (c.description) card.append(el('p', 'desc', c.description));
    const keys = Object.keys(c.data || {});
    if (keys.length) { const dl = el('dl'); keys.forEach(k => { dl.append(el('dt', null, k), el('dd', null, String(c.data[k]))); }); card.append(dl); }
    card.append(el('div', 'muted', `زمان پاسخ: ${c.durationMs} میلی‌ثانیه`));
    box.append(card);
  }
}

async function load() {
  try {
    const res = await fetch('/health', { cache: 'no-store' });
    if (res.status === 401 || res.status === 403) throw new Error('دسترسی به گزارش سلامت مجاز نیست.');
    render(await res.json());   // 503 still carries the JSON report
  } catch (e) {
    $('summary').replaceChildren(badge('Unhealthy'), el('span', null, e.message || 'دریافت گزارش ممکن نبود.'));
    $('checks').replaceChildren();
  }
}
$('refresh').addEventListener('click', load);
load(); setInterval(load, 10000);
</script>
</body>
</html>
""";
}
