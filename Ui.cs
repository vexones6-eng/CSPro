namespace Cspro;

public static class Ui
{
    public const string Page = """
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>cspro</title>
<meta name="application-name" content="cspro 1.0">
<link rel="icon" href="data:image/png;base64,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">
<style>
*{box-sizing:border-box}
body{margin:0;display:flex;min-height:100vh;font:14px Inter,"Segoe UI",system-ui,sans-serif;background:#f4f7f8;color:#0f2a38}
nav{width:220px;flex:none;background:#0f2a38;padding:28px 16px;display:flex;flex-direction:column;gap:8px}
nav h1{margin:0 12px 24px;font-size:28px;color:#fff}
nav a{padding:11px 16px;border-radius:10px;color:#9db7c4;font-weight:600;text-decoration:none}
nav a.on,nav a:hover{background:#1d4356;color:#fff}
main{flex:1;min-width:0;padding:32px 36px}
section{display:none;flex-direction:column;gap:20px;max-width:960px}
section.on{display:flex}
h2{margin:0;font-size:30px}h3{margin:0 0 10px;font-size:17px}
p{margin:6px 0 0;color:#5b7280}
header,.actions{display:flex;align-items:center;gap:12px;flex-wrap:wrap}
header div{flex:1}
button{font-family:inherit;font-size:14px;font-weight:600;padding:12px 24px;border:0;border-radius:99px;background:#e3eaed;color:#0f2a38;cursor:pointer}
button:hover{filter:brightness(.95)}
button.primary{background:#f2b23e;color:#2b1d00}
:focus-visible{outline:3px solid #3ba99c;outline-offset:2px}
.hero{display:flex;flex-wrap:wrap;gap:24px;justify-content:space-between;background:#14384a;color:#fff;border-radius:24px;padding:30px 32px}
.hero p{color:#9db7c4;margin:0}
#library{display:block;font-size:40px;margin:6px 0;overflow-wrap:anywhere}
#why{color:#f2b23e;font-weight:600}
#drives{display:flex;align-items:flex-end;gap:36px;min-height:210px;padding:0 24px 34px;border-bottom:0;position:relative}
#drives::after{content:"";position:absolute;left:0;right:0;bottom:22px;height:12px;border-radius:4px;background:#c58b52}
.spine{display:flex;flex-direction:column;align-items:center;gap:8px;width:72px;position:relative;font-weight:600}
.spine i{width:100%;border-radius:8px 8px 0 0;background:#4d8fa3;transition:height .5s}
.spine.best i{background:#f2b23e}
.spine small{position:absolute;bottom:-32px;color:#c9dae2}
.card{background:#fff;border-radius:20px;padding:24px 32px}
.stats{display:grid;grid-template-columns:repeat(auto-fit,minmax(140px,1fr));gap:16px}
.stats b{display:block;font-size:30px}.stats span{color:#5b7280}
.card .actions{margin-top:16px}
.row{display:grid;grid-template-columns:1fr 1.6fr 96px;gap:14px;align-items:center;padding:11px 0;border-bottom:1px solid #eef2f3;overflow-wrap:anywhere}
.row span:first-child{font-weight:600}.row span:nth-child(2){color:#5b7280}
.row span:last-child{justify-self:end;background:#ddf1ee;border-radius:99px;padding:5px 14px;font-size:12px;font-weight:600}
.row span[data-kind=Duplicate]{background:#fdebcb}
.row span[data-kind=Empty]{background:#f6dcd8}
label{display:block;font-weight:600;margin-bottom:16px}
input,textarea{display:block;width:100%;margin-top:7px;padding:12px;border:1px solid #d5dfe3;border-radius:10px;font:inherit}
input[type=checkbox]{display:inline;width:auto;margin:0 8px 0 0;accent-color:#14384a}
@media(max-width:720px){body{flex-direction:column}nav{width:auto;flex-direction:row;flex-wrap:wrap;padding:16px}nav h1{margin:0 auto 0 0}main{padding:20px 16px}.row{grid-template-columns:1fr}.row span:last-child{justify-self:start}}
@media(prefers-reduced-motion:reduce){.spine i{transition:none}}
body{background:radial-gradient(1100px 500px at 85% -10%,#fdebcb 0,transparent 60%),radial-gradient(900px 600px at 10% 110%,#d5eee9 0,transparent 60%),#f4f7f8}
nav{background:linear-gradient(175deg,#173f54,#0b1f2b)}
.hero{background:linear-gradient(130deg,#1b4a61,#0f2a38);box-shadow:0 24px 48px -24px #0f2a3899}
.card{box-shadow:0 18px 40px -28px #0f2a3866}
.folders{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:26px 16px;padding-top:12px}
.folder{position:relative;display:flex;flex-direction:column;align-items:flex-start;gap:4px;padding:16px 18px;border-radius:0 16px 16px 16px;background:var(--c);color:#fff;text-align:left;box-shadow:0 14px 24px -14px var(--c),inset 0 2px 0 #ffffff44;transition:transform .15s}
.folder::before{content:"";position:absolute;left:0;top:-12px;width:44%;height:13px;border-radius:12px 12px 0 0;background:var(--c)}
.folder:hover{transform:translateY(-4px)}
.folder span{font-size:30px}.folder b{font-size:16px}.folder small{opacity:.85;font-weight:500}
.row span[data-kind=App],.row span[data-kind=Game]{background:#e4e0fb}
@media(prefers-reduced-motion:reduce){.folder{transition:none}}
:root{color-scheme:dark}
body{color:#eaf2ff;background:radial-gradient(900px 520px at 80% -10%,#4b2fa866,transparent 65%),radial-gradient(800px 600px at 0 100%,#0f8b8b55,transparent 65%),#090e1a;background-attachment:fixed}
nav{background:#ffffff0a;border-right:1px solid #ffffff14}
nav a.on,nav a:hover{background:linear-gradient(90deg,#6d4df2,#1fb6c9);color:#fff}
.card,.tile{background:#ffffff0d;border:1px solid #ffffff1a;box-shadow:0 20px 50px -30px #000}
.hero{background:linear-gradient(120deg,#33207a,#0e5566);border:1px solid #ffffff22;box-shadow:0 30px 70px -30px #6d4df2aa}
p,.stats span,.row span:nth-child(2){color:#9fb1cc}
.row{border-color:#ffffff14}
.row span:last-child,.row span[data-kind]{background:#ffffff1c;color:#eaf2ff}
button{background:#ffffff18;color:#eaf2ff}
button.primary{background:linear-gradient(90deg,#ffb52e,#ff6f61);color:#2a0f00;box-shadow:0 12px 30px -10px #ff8a48}
button:disabled{opacity:.4;cursor:default}
.folder{background:linear-gradient(145deg,var(--c),color-mix(in srgb,var(--c) 45%,#000));color:#fff}
.folder:hover{box-shadow:0 0 34px -4px var(--c)}
input,textarea{background:#00000040;border-color:#ffffff24;color:#eaf2ff}
.score{justify-content:space-around;align-items:center;text-align:center}
.score b{font-size:64px;line-height:1.1}.score i{font-size:36px;font-style:normal;color:#ffb52e}
.tiles{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:14px}
.tile{margin:0;padding:16px;border-radius:16px;overflow-wrap:anywhere;cursor:pointer}
.tile:has(:checked){border-color:#1fd6c9;box-shadow:0 0 26px -8px #1fd6c9}
.tile small{display:block;margin-top:8px;font-weight:500;color:#9fb1cc}
.tile.fragile small{color:#ffc36b}
#title{overflow-wrap:anywhere}
#crumbs a{color:#7fd8e6;text-decoration:none}
#items{padding:10px}
.item{display:grid;grid-template-columns:28px 1fr 90px 100px;gap:12px;align-items:center;width:100%;padding:11px 14px;border-radius:10px;background:none;text-align:left;font-weight:500}
.item:hover{background:#ffffff14}
.item b{font-weight:600;overflow-wrap:anywhere}
.item small{color:#9fb1cc;text-align:right}
@media(max-width:720px){.item{grid-template-columns:28px 1fr}.item small{display:none}}
nav h1{background:linear-gradient(90deg,#8f73ff,#27d3e6);-webkit-background-clip:text;background-clip:text;color:transparent}
nav a{transition:.15s}nav a:hover{transform:translateX(3px)}
#theme{margin-top:auto}
section.on{animation:in .25s ease}@keyframes in{from{opacity:0;transform:translateY(8px)}}
.card{backdrop-filter:blur(14px)}
select{font:inherit;padding:11px;border-radius:99px;border:0;background:#8883;color:inherit}
select option{color:#000}
.list{padding:10px}
.bar{display:grid;grid-template-columns:110px 1fr 90px;gap:12px;align-items:center;padding:7px 0}
.bar i{display:block;height:12px;border-radius:99px;background:linear-gradient(90deg,#6d4df2,#1fb6c9);min-width:4px}
:root[data-theme=light]{color-scheme:light}
[data-theme=light] body{color:#0f2a38;background:linear-gradient(160deg,#f7f5ff,#eef9fa)}
[data-theme=light] :is(.card,.tile){background:#fff;border-color:#0f2a3814;box-shadow:0 18px 40px -28px #0f2a3866}
[data-theme=light] nav{background:#14233a}[data-theme=light] nav button{color:#fff}
[data-theme=light] :is(p,.item small,.stats span,.row span:nth-child(2)){color:#526777}
[data-theme=light] .hero p{color:#cfe0ff}
[data-theme=light] :is(button,input,textarea){color:#0f2a38;background-color:#0f2a380f}
[data-theme=light] .row span:last-child{color:#0f2a38;background:#0f2a3812}
[data-theme=light] :is(.folder,.hero){color:#fff}
[data-theme=light] #crumbs a{color:#0b6d80}[data-theme=light] .item{background-color:transparent}
@media(prefers-reduced-motion:reduce){section.on{animation:none}}
body::before{content:"";position:fixed;inset:-20%;z-index:-1;pointer-events:none;filter:blur(60px);opacity:.45;
background:radial-gradient(circle at 20% 30%,#7c4dff 0,transparent 28%),radial-gradient(circle at 80% 20%,#00e5ff 0,transparent 24%),radial-gradient(circle at 60% 85%,#ff3d9a 0,transparent 26%);animation:aurora 18s ease-in-out infinite alternate}
@keyframes aurora{to{transform:translate(6%,-5%) rotate(12deg) scale(1.1)}}
button{transition:transform .15s,box-shadow .15s}button:not(:disabled,.item):hover{transform:translateY(-2px);box-shadow:0 8px 24px -8px #7c4dff}
.folder:hover{transform:perspective(500px) translateY(-6px) rotateX(8deg)}
#shelfgames{display:grid;grid-template-columns:repeat(auto-fill,minmax(160px,1fr));gap:20px}
.game{position:relative;aspect-ratio:2/3;padding:0;border-radius:18px;overflow:hidden;background:linear-gradient(160deg,#7c4dff,#0e5566 60%,#ff3d9a);color:#fff}
.game img{position:absolute;inset:0;width:100%;height:100%;object-fit:cover}
.game span{position:absolute;inset:auto 0 0;padding:34px 10px 12px;background:linear-gradient(transparent,#000e)}
.game:hover{transform:perspective(600px) rotateY(-8deg) scale(1.05)!important;box-shadow:0 0 40px -4px #00e5ff!important}
.pcrow{display:flex;gap:4px}.pcrow .item:last-child{display:block;width:auto}
#menu{position:fixed;display:none;flex-direction:column;gap:4px;padding:8px;border-radius:14px;background:#141a30;border:1px solid #7c4dff88;z-index:20;box-shadow:0 20px 40px #000a}
#menu button{color:#fff;text-align:left}
@media(prefers-reduced-motion:reduce){body::before{animation:none}}
nav h1{display:flex;align-items:center;gap:10px;-webkit-text-fill-color:#fff}
summary{cursor:pointer;font-size:17px;font-weight:700}
#plan{max-height:50vh;overflow:auto;margin-top:8px}
.card,.tile{transition:border-color .25s,box-shadow .25s}
.card:hover{border-color:#8f73ff66;box-shadow:0 24px 60px -30px #7c4dff}
.folder{animation:pop .4s backwards}@keyframes pop{from{opacity:0;transform:scale(.9)}}
::-webkit-scrollbar{width:11px;height:11px}
::-webkit-scrollbar-track{background:transparent}
::-webkit-scrollbar-thumb{border:3px solid transparent;border-radius:99px;background:linear-gradient(#8f73ff,#27d3e6) padding-box;min-height:48px}
::-webkit-scrollbar-thumb:hover{border-width:2px}
::-webkit-scrollbar-corner{background:transparent}
body{user-select:none;touch-action:pan-x pan-y}input,textarea{user-select:text}textarea{resize:none}
[hidden]{display:none!important}
#menu{min-width:190px;padding:6px;gap:2px;backdrop-filter:blur(20px);background:#141a30ee}
#menu button{background:none;padding:9px 14px;border-radius:9px}#menu button:hover{background:#7c4dff55;box-shadow:none;transform:none}
.pick{position:relative;margin-top:8px;max-width:280px}
.pick>button,.drop button{display:flex;align-items:center;gap:12px;width:100%;text-align:left}
.pick>button{border-radius:12px;border:1px solid #7c4dff66}.pick>button::after{content:"⌄";margin-left:auto}
.drop{position:absolute;z-index:15;left:0;right:0;top:calc(100% + 6px);padding:6px;border-radius:14px;background:#141a30;border:1px solid #7c4dff88;box-shadow:0 20px 40px #000a}
.drop button{background:none;color:#eaf2ff;padding:10px 12px;border-radius:9px}.drop button:hover,.drop .sel{background:#7c4dff44}
.screen{width:28px;height:18px;border:1.5px solid currentColor;border-radius:4px;position:relative;flex:none}
.screen::after{content:"";position:absolute;width:9px;height:5px;border-radius:2px;background:#27d3e6}
.top-left::after{top:2px;left:2px}.top-right::after{top:2px;right:2px}.bottom-left::after{bottom:2px;left:2px}.bottom-right::after{bottom:2px;right:2px}
dialog{border:1px solid #7c4dff88;border-radius:20px;padding:24px;width:min(400px,90vw);background:#141a30;color:#eaf2ff;box-shadow:0 30px 80px #000c}
dialog::backdrop{background:#050814aa;backdrop-filter:blur(6px)}dialog .actions{justify-content:flex-end;margin-top:18px}
.filter{max-width:360px;margin:0}.chips{display:flex;gap:8px;flex-wrap:wrap}.chips button{padding:7px 16px}.chips .sel{background:#7c4dff;color:#fff}
#toast{position:fixed;bottom:24px;left:50%;translate:-50% 0;padding:12px 22px;border-radius:99px;background:#6d4df2;color:#fff;z-index:30}
</style>
</head>
<body>
<nav>
  <h1><img src="data:image/png;base64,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" alt="" width="40" height="40">cspro</h1>
  <a href="#home">Home</a><a href="#tidy">Tidy drive</a><a href="#games">🎮 Games</a><a href="#pc">💻 This PC</a><a href="#search">Search</a><a href="#insights">Insights</a><a href="#activity">Activity</a><a href="#settings">Settings</a>
  <button id="theme">🌓 Theme</button>
</nav>
<main>
  <section id="home">
    <header><div><h2>Your library</h2><p id="status">Scanning your folders...</p></div>
      <button id="power">Pause</button><button class="primary" data-call="sort">Sort now</button></header>
    <div class="hero">
      <div><p>Everything goes to</p><b id="library">…</b><span id="why"></span></div>
      <div id="drives"></div>
    </div>
    <div class="folders" id="folders"></div>
    <div class="card stats">
      <div><b id="sorted">0</b><span>Files sorted</span></div>
      <div><b id="duplicates">0</b><span>Duplicates set aside</span></div>
      <div><b id="watched">0</b><span>Watched videos</span></div>
      <div><b id="games">0</b><span>Games filed</span></div>
    </div>
    <div class="card"><details><summary id="count">Planned changes</summary><div id="plan"></div></details>
      <div class="actions"><button class="primary" data-call="apply">Apply and turn on</button><button data-call="state">Refresh preview</button></div>
    </div>
  </section>
  <section id="folder">
    <header><button id="up">← Back</button><div><h2 id="title" dir="auto"></h2><p id="crumbs"></p></div>
      <select id="order" aria-label="Sort by"><option value="name">Name</option><option value="size">Size</option><option value="modified">Date</option></select><button id="refresh">Refresh</button><button id="explorer">Show in file manager</button></header>
    <p id="note"></p>
    <div class="card" id="items"></div>
  </section>
  <section id="games">
    <h2>Game room</h2><p>Steam, Epic and desktop game shortcuts. Click to play.</p>
    <div id="shelfgames"></div>
  </section>
  <section id="pc">
    <header><button id="pcup">↑ Up</button><div><input id="pcpath" placeholder="This PC" dir="ltr"></div>
      <button id="mkdir">＋ Folder</button><button id="mkfile">＋ File</button><button id="paste" disabled>Paste</button></header>
    <p id="pcnote">Right-click (or ⋯) for copy, cut, rename and delete.</p>
    <div class="card list" id="pcitems"></div>
  </section>
  <div id="menu"></div>
  <section id="search">
    <h2>Search your library</h2>
    <input id="q" type="search" placeholder="Type a file name…  (Ctrl+K)" dir="auto">
    <p id="found"></p><div class="card list" id="results"></div>
  </section>
  <section id="insights">
    <h2>Insights</h2><p id="total"></p>
    <div class="card" id="bars"></div>
    <h3>Largest files</h3><div class="card list" id="largest"></div>
    <h3>Newest files</h3><div class="card list" id="newest"></div>
  </section>
  <section id="tidy">
    <header><div><h2>Tidy your drive</h2><p>Chosen folders move whole into cspro\Folders. Nothing is deleted.</p></div>
      <button class="primary" id="gather">Move folders</button></header>
    <div class="hero score"><div><b id="before">0</b><p>loose folders now</p></div><i>➜</i><div><b id="after">0</b><p>after tidying</p></div></div>
    <div class="tiles" id="tiles"></div>
  </section>
  <section id="activity">
    <header><div><h2>Activity</h2><p>Every move is logged and can be undone. Undo also pauses organizing.</p></div>
      <button id="csv">Export CSV</button><button data-call="undo">Undo last run</button></header>
    <div class="card" id="log"></div>
  </section>
  <section id="settings">
    <h2>Settings</h2>
    <form class="card">
      <label>Library folder (leave empty to use the drive with the most videos)<input name="library"></label>
      <div class="actions" style="margin:-6px 0 18px"><button type="button" id="browse">Choose folder…</button></div>
      <label>Extra folders to scan (one per line)<textarea name="extra" rows="3"></textarea></label>
      <label>Never touch these folders (one per line)<textarea name="excluded" rows="3"></textarea></label>
      <label>Minutes to wait before moving new files<input name="delayMinutes" type="number" min="1" max="1440"></label>
      <label>Notification corner<br><select name="corner"><option value="top-right">Top right</option><option value="bottom-right">Bottom right</option><option value="top-left">Top left</option><option value="bottom-left">Bottom left</option></select></label>
      <label><input name="wholeDrives" type="checkbox">Sort files from every folder on all drives (Windows only; system, program and project folders are skipped)</label>
      <label><input name="cleanEmpty" type="checkbox">Delete empty folders (checked every minute; Windows and program folders are left alone)</label>
      <label><input name="autostart" type="checkbox">Start quietly when the computer starts</label>
      <div class="actions"><button class="primary">Save settings</button><button type="button" id="quit">Quit cspro</button></div>
    </form>
  </section>
</main>
<script>
const token = new URLSearchParams(location.search).get('t');
const $ = id => document.getElementById(id);
const form = document.querySelector('form');
let dirty = false;
form.oninput = () => dirty = true;

async function call(name, body) {
  $('status').textContent = 'Working...';
  try {
    const response = await fetch('/api/' + name, { method: 'POST', headers: { 'X-Token': token }, body: body && JSON.stringify(body) });
    render(await response.json());
  } catch {
    $('status').textContent = 'cspro is not running. Open the app again.';
  }
}

function rows(box, list, cells) {
  box.replaceChildren(...list.map(item => {
    const row = document.createElement('div');
    row.className = 'row';
    for (const text of cells(item)) {
      const span = document.createElement('span');
      span.textContent = text;
      row.append(span);
    }
    row.lastChild.dataset.kind = item.kind;
    return row;
  }));
  if (!list.length) box.textContent = 'Nothing to show.';
}

const fileName = path => path.split(/[\\/]/).pop();

function shelf(state) {
  const list = Object.entries(state.drives).sort((a, b) => a[0].localeCompare(b[0]));
  const max = Math.max(1, ...list.map(d => d[1]));
  const inUse = root => state.library.toLowerCase().startsWith(root.toLowerCase());
  $('library').textContent = state.library;
  const top = list.find(d => d[1] === max);
  $('why').textContent = !top ? 'No videos found yet.'
    : inUse(top[0]) ? `${top[0]} holds the most videos` : 'You chose this folder in Settings';
  $('drives').replaceChildren(...list.map(([root, count]) => {
    const spine = document.createElement('div');
    spine.className = 'spine' + (inUse(root) ? ' best' : '');
    const bar = document.createElement('i');
    bar.style.height = 24 + 120 * count / max + 'px';
    const name = document.createElement('small');
    name.textContent = root;
    spine.append(count.toLocaleString('en-US'), bar, name);
    return spine;
  }));
}

const looks = { Apps: ['🧩', '#5b5bd6'], Games: ['🎮', '#8b46c9'], Videos: ['🎬', '#d4553f'], Music: ['🎵', '#c93f7a'],
  Pictures: ['🖼️', '#1f8f7a'], Documents: ['📄', '#2f73c9'], '3D Models': ['🧊', '#0e7f9c'], Installers: ['💿', '#4f6472'],
  Archives: ['🗜️', '#a86a24'], Design: ['🎨', '#b5489f'], Code: ['💻', '#27455a'], Fonts: ['🔤', '#6b7a2a'],
  Torrents: ['🧲', '#2e8b4e'], Folders: ['🗂️', '#4b6cb7'], Other: ['📁', '#66747c'], Duplicates: ['🪞', '#8a6d5a'] };

function folders(state) {
  const make = (tag, text) => Object.assign(document.createElement(tag), { textContent: text });
  $('folders').replaceChildren(...Object.entries(state.folders).map(([name, count]) => {
    const [icon, color] = looks[name] || looks.Other;
    const button = make('button', '');
    button.className = 'folder';
    button.style.setProperty('--c', color);
    button.append(make('span', icon), make('b', name), make('small', count.toLocaleString('en-US') + ' items'));
    button.onclick = () => location.hash = folderLink(name);
    return button;
  }));
}

const folderLink = path => '#folder=' + encodeURIComponent(path);
const currentFolder = () => decodeURIComponent(location.hash.split('=')[1] || '');
const post = (name, body) => fetch('/api/' + name, { method: 'POST', headers: { 'X-Token': token }, body });

function size(bytes) {
  const units = ['B', 'KB', 'MB', 'GB', 'TB'];
  const i = bytes ? Math.min(units.length - 1, Math.floor(Math.log(bytes) / Math.log(1024))) : 0;
  return (bytes / 1024 ** i).toFixed(i ? 1 : 0) + ' ' + units[i];
}

const icons = [[/\.(mp4|mkv|avi|mov|wmv|webm|m4v)$/i, '🎬'], [/\.(mp3|flac|m4a|wav|ogg|aac)$/i, '🎵'],
  [/\.(jpe?g|png|gif|webp|bmp|heic|svg)$/i, '🖼️'], [/\.(zip|rar|7z|tar|gz)$/i, '🗜️'],
  [/\.(exe|msi|apk|iso|dmg|deb)$/i, '💿'], [/\.(lnk|url)$/i, '🚀']];

async function openFile(path) {
  try {
    const response = await post('open', path);
    $('note').textContent = response.ok ? '' : 'Could not open it. It may have been moved, or no app can open this type.';
  } catch {
    $('note').textContent = 'cspro is not running. Open the app again.';
  }
}

async function browse() {
  const path = currentFolder();
  const parts = path.split('/');
  $('title').textContent = parts.at(-1);
  $('crumbs').replaceChildren(...[['Home', '#home'], ...parts.slice(0, -1).map((p, i) => [p, folderLink(parts.slice(0, i + 1).join('/'))])]
    .flatMap(([text, href]) => [Object.assign(document.createElement('a'), { textContent: text, href }), ' / ']), parts.at(-1));
  $('up').onclick = () => location.hash = parts.length > 1 ? folderLink(parts.slice(0, -1).join('/')) : '#home';
  $('explorer').onclick = () => openFile(path);
  $('note').textContent = '';
  $('items').textContent = 'Loading...';
  let list;
  try {
    list = await (await post('list', path)).json();
  } catch {
    $('items').textContent = 'cspro is not running. Open the app again.';
    return;
  }
  if (path !== currentFolder()) return;
  const by = $('order').value;
  if (by !== 'name') list.items.sort((a, b) => b.folder - a.folder || (by === 'size' ? b.size - a.size : b.modified.localeCompare(a.modified)));
  $('items').replaceChildren(...list.items.map(item => {
    const make = (tag, text) => Object.assign(document.createElement(tag), { textContent: text });
    const row = make('button', '');
    row.className = 'item';
    const icon = item.folder ? '📁' : (icons.find(([type]) => type.test(item.name)) || [null, '📄'])[1];
    const name = make('b', item.name.replace(/\.(lnk|url)$/i, ''));
    name.dir = 'auto';
    row.append(make('span', icon), name, make('small', item.folder ? '' : size(item.size)),
      make('small', new Date(item.modified).toLocaleDateString('en-US')));
    const child = path + '/' + item.name;
    row.onclick = () => item.folder ? location.hash = folderLink(child) : openFile(child);
    return row;
  }));
  if (!list.items.length) $('items').textContent = 'This folder is empty.';
  if (list.more) $('note').textContent = 'Showing the first 2,000 items. Use "Show in file manager" to see the rest.';
}

let index = [], log = [], kind = '';
const el = (tag, text) => Object.assign(document.createElement(tag), { textContent: text });

function files(box, list, empty) {
  box.replaceChildren(...list.map(f => {
    const row = el('button', '');
    row.className = 'item';
    row.title = f.name;
    const name = el('b', f.name.split('/').pop());
    name.dir = 'auto';
    row.append(el('span', (icons.find(([type]) => type.test(f.name)) || [null, '📄'])[1]), name,
      el('small', size(f.size)), el('small', new Date(f.modified).toLocaleDateString('en-US')));
    row.onclick = () => openFile(f.name);
    return row;
  }));
  if (!list.length) box.textContent = empty;
}

function search() {
  const words = $('q').value.toLowerCase().split(' ').filter(Boolean);
  const hits = words.length || kind ? index.filter(f => (!kind || f.name.startsWith(kind + '/')) && words.every(w => f.name.toLowerCase().includes(w))) : [];
  $('found').textContent = words.length || kind ? `${hits.length} matches` + (hits.length > 200 ? ', showing 200' : '') : `${index.length} files in the library`;
  files($('results'), hits.slice(0, 200), words.length ? 'No file matches.' : 'Start typing to search.');
}

function insights() {
  const totals = {};
  for (const f of index) { const k = f.name.split('/')[0]; totals[k] = (totals[k] || 0) + f.size; }
  const list = Object.entries(totals).sort((a, b) => b[1] - a[1]);
  $('total').textContent = `${index.length} files, ${size(index.reduce((n, f) => n + f.size, 0))}`;
  $('bars').replaceChildren(...list.map(([name, bytes]) => {
    const row = el('div', '');
    row.className = 'bar';
    const bar = el('i', '');
    bar.style.width = 100 * bytes / (list[0][1] || 1) + '%';
    row.append(el('b', name), el('span', ''), el('small', size(bytes)));
    row.children[1].append(bar);
    return row;
  }));
  files($('largest'), [...index].sort((a, b) => b.size - a.size).slice(0, 10), 'No files yet.');
  files($('newest'), [...index].sort((a, b) => b.modified.localeCompare(a.modified)).slice(0, 10), 'No files yet.');
}

async function loadIndex() {
  try { index = (await (await post('index')).json()).items; }
  catch { $('status').textContent = 'cspro is not running. Open the app again.'; return; }
  search();
  insights();
}

function render(state) {
  log = state.log;
  folders(state);
  shelf(state);
  const config = state.config;
  $('status').textContent = config.enabled
    ? `Organizing is on. New files are moved after ${config.delayMinutes} minutes.`
    : 'Organizing is off. Check the preview, then turn it on.';
  $('power').textContent = config.enabled ? 'Pause' : '⚡ Turn on';
  $('power').onclick = () => {
    if (config.enabled) call('pause');
    else ask(`Turn on organizing and apply ${state.plan.length} planned changes now?`, undefined, 'Turn on').then(yes => yes && call('apply'));
  };
  for (const key of ['sorted', 'duplicates', 'watched', 'games']) $(key).textContent = state[key];
  $('count').textContent = `Planned changes (${state.plan.length}${state.plan.length === 5000 ? '+' : ''})`;
  rows($('plan'), state.plan, m => [fileName(m.from), m.to || m.from, m.kind]);
  rows($('log'), state.log, e => [new Date(e.time).toLocaleString('en-US') + '  ' + fileName(e.from), e.to || e.from, e.kind]);
  if (!dirty) {
    for (const key of ['library', 'extra', 'excluded', 'delayMinutes', 'corner']) form.elements[key].value = config[key];
    form.elements.autostart.checked = config.autostart;
    form.elements.cleanEmpty.checked = config.cleanEmpty;
    form.elements.wholeDrives.checked = config.wholeDrives;
  }
}

function tally() {
  const boxes = [...$('tiles').querySelectorAll('input')];
  const chosen = boxes.filter(b => b.checked).length;
  $('before').textContent = boxes.length;
  $('after').textContent = boxes.length - chosen;
  $('gather').textContent = `Move ${chosen} folders`;
  $('gather').disabled = !chosen;
}

async function loose() {
  const list = await (await fetch('/api/loose', { method: 'POST', headers: { 'X-Token': token } })).json();
  const make = (tag, props) => Object.assign(document.createElement(tag), props);
  $('tiles').replaceChildren(...list.map(f => {
    const tile = make('label', { className: f.fragile ? 'tile fragile' : 'tile' });
    const box = make('input', { type: 'checkbox', checked: !f.fragile, value: f.name, onchange: tally });
    tile.append(box, make('b', { textContent: '📁 ' + f.name }),
      make('small', { textContent: f.fragile ? '⚠️ Has programs or projects. Moving may break them.' : 'No programs or projects found' }));
    return tile;
  }));
  tally();
}

$('gather').onclick = async () => {
  await call('gather', [...$('tiles').querySelectorAll('input:checked')].map(b => b.value));
  loose();
};

function show() {
  const id = location.hash.slice(1).split('=')[0] || 'home';
  if (id === 'tidy') loose();
  if (id === 'search' || id === 'insights') loadIndex();
  if (id === 'folder') { browse(); scrollTo(0, 0); }
  document.querySelectorAll('section').forEach(s => s.classList.toggle('on', s.id === id));
  document.querySelectorAll('nav a').forEach(a => a.classList.toggle('on', a.hash === '#' + (id === 'folder' ? 'home' : id)));
}

document.querySelectorAll('[data-call]').forEach(b => b.onclick = () => call(b.dataset.call));
form.onsubmit = event => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form));
  data.delayMinutes = Number(data.delayMinutes) || 5;
  data.autostart = form.elements.autostart.checked;
  data.cleanEmpty = form.elements.cleanEmpty.checked;
  data.wholeDrives = form.elements.wholeDrives.checked;
  dirty = false;
  call('settings', data);
};
$('browse').onclick = async () => {
  const path = await (await fetch('/api/browse', { method: 'POST', headers: { 'X-Token': token } })).text();
  if (path) { form.elements.library.value = path; dirty = true; }
};
$('quit').onclick = async () => {
  await fetch('/api/quit', { method: 'POST', headers: { 'X-Token': token } });
  document.body.textContent = 'cspro has stopped. You can close this window.';
};
onhashchange = show;

let cwd = '', clip = null;
const leaf = p => p.split(/[\\/]/).filter(Boolean).pop() || p;

async function pc(op, path = cwd, arg = '') {
  const response = await post('pc', JSON.stringify([op, path, arg]));
  if (!response.ok) { notify(await response.text()); return false; }
  return op === 'list' ? response.json() : true;
}

async function go(path) {
  const list = await pc('list', path);
  if (!list) return;
  cwd = path;
  $('pcpath').value = path;
  for (const id of ['mkdir', 'mkfile']) $(id).disabled = !path;
  $('paste').disabled = !path || !clip;
  $('pcitems').replaceChildren(...list.items.map(f => {
    const line = el('div', ''), row = el('button', ''), more = el('button', '⋯');
    line.className = 'pcrow';
    row.className = more.className = 'item';
    const name = el('b', leaf(f.name));
    name.dir = 'auto';
    row.append(el('span', f.folder ? '📁' : (icons.find(([type]) => type.test(f.name)) || [null, '📄'])[1]), name,
      el('small', f.folder && path ? '' : size(f.size)), el('small', path ? new Date(f.modified).toLocaleDateString('en-US') : 'used'));
    row.onclick = () => f.folder ? go(f.name) : pc('open', f.name);
    line.oncontextmenu = more.onclick = e => { e.preventDefault(); e.stopPropagation(); if (path) menu(e, f); };
    line.append(row, more);
    return line;
  }));
  if (!list.items.length) $('pcitems').textContent = 'This folder is empty.';
  if (list.more) $('pcitems').append(el('p', 'Only the first 3,000 items are shown.'));
}

const act = async (...args) => { await pc(...args); go(cwd); };

function menu(e, f) {
  const choose = (text, run) => Object.assign(el('button', text), { onclick: run });
  const hold = op => { clip = { op, path: f.name }; $('paste').disabled = false; };
  $('menu').replaceChildren(
    choose('▶ Open', () => f.folder ? go(f.name) : pc('open', f.name)),
    choose('📋 Copy', () => hold('copy')), choose('✂️ Cut', () => hold('move')),
    choose('🔗 Copy path', () => navigator.clipboard.writeText(f.name).then(() => notify('Path copied'))),
    choose('✏️ Rename', async () => { const name = await ask('New name', leaf(f.name), 'Rename'); if (name) act('rename', f.name, name); }),
    choose('🗑️ Delete', async () => { if (await ask(`Send "${leaf(f.name)}" to the Recycle Bin?`, undefined, 'Delete')) act('delete', f.name); }));
  Object.assign($('menu').style, { display: 'flex', left: Math.min(e.clientX, innerWidth - 180) + 'px', top: Math.min(e.clientY, innerHeight - 300) + 'px' });
}

async function games() {
  $('shelfgames').textContent = 'Scanning games...';
  const list = await (await post('games')).json();
  $('shelfgames').replaceChildren(...list.map(g => {
    const card = el('button', '');
    card.className = 'game';
    card.append(el('span', g.name));
    if (g.id) card.prepend(Object.assign(el('img', ''), { src: `/cover?id=${g.id}&t=${token}`, alt: '', onerror() { this.remove(); } }));
    card.onclick = () => pc('open', g.path);
    return card;
  }));
  if (!list.length) $('shelfgames').textContent = 'No games found yet.';
}

const enter = () => { if (location.hash === '#pc') go(cwd); if (location.hash === '#games') games(); };
addEventListener('hashchange', enter);
addEventListener('click', () => $('menu').style.display = 'none');
$('pcup').onclick = () => {
  let up = cwd.replace(/[\\/]+$/, '').replace(/[^\\/]*$/, '');
  if (up.length > 3) up = up.replace(/[\\/]$/, '');
  go(up === cwd ? '' : up);
};
$('pcpath').onkeydown = e => { if (e.key === 'Enter') go($('pcpath').value); };
for (const [id, label] of [['mkdir', 'Folder name'], ['mkfile', 'File name, e.g. note.txt']])
  $(id).onclick = async () => { const name = await ask(label, '', 'Create'); if (name) act(id, cwd, name); };
$('paste').onclick = async () => {
  const { op, path } = clip;
  if (op === 'move') clip = null;
  $('paste').disabled = true;
  await act(op, path, cwd);
};
enter();
$('refresh').onclick = browse;
$('order').onchange = browse;
$('q').oninput = search;
onkeydown = e => {
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') { e.preventDefault(); location.hash = 'search'; $('q').focus(); }
};
const theme = name => { document.documentElement.dataset.theme = name; try { localStorage.theme = name; } catch {} };
try { theme(localStorage.theme || 'dark'); } catch { theme('dark'); }
$('theme').onclick = () => theme(document.documentElement.dataset.theme === 'light' ? 'dark' : 'light');
$('csv').onclick = () => {
  const text = [['Time', 'From', 'To', 'Action'], ...log.map(e => [e.time, e.from, e.to, e.kind])]
    .map(r => r.map(c => `"${String(c).replaceAll('"', '""')}"`).join(',')).join('\r\n');
  const link = el('a', '');
  link.href = URL.createObjectURL(new Blob(['\ufeff' + text], { type: 'text/csv' }));
  link.download = 'cspro-activity.csv';
  link.click();
};
show();
call('state');
let seenState = '';
setInterval(async () => {
  if (!['', '#home', '#activity'].includes(location.hash) || document.hidden) return;
  try {
    const text = await (await post('state')).text();
    if (text !== seenState) { seenState = text; render(JSON.parse(text)); }
  } catch {}
}, 1000);

addEventListener('contextmenu', e => e.preventDefault());
addEventListener('wheel', e => { if (e.ctrlKey) e.preventDefault(); }, { passive: false });
addEventListener('keydown', e => {
  if ((e.ctrlKey || e.metaKey) && ['+', '-', '=', '0'].includes(e.key)) e.preventDefault();
  if (location.hash !== '#pc' || e.target.matches('input,textarea') || document.querySelector('dialog')) return;
  if (e.key === 'Backspace') { e.preventDefault(); $('pcup').click(); }
  if (e.key === 'F5') { e.preventDefault(); go(cwd); }
  if (e.ctrlKey && e.key.toLowerCase() === 'v' && !$('paste').disabled) $('paste').click();
});

function ask(message, value, ok = 'OK') {
  return new Promise(done => {
    const box = el('dialog', ''), input = Object.assign(el('input', ''), { value: value ?? '', hidden: value === undefined });
    const actions = el('div', ''), no = el('button', 'Cancel'), yes = el('button', ok);
    actions.className = 'actions';
    yes.className = 'primary';
    let result = null;
    no.onclick = () => box.close();
    yes.onclick = () => { result = value === undefined ? true : input.value.trim(); box.close(); };
    input.onkeydown = e => { if (e.key === 'Enter') yes.click(); };
    box.onclose = () => { box.remove(); done(result); };
    actions.append(no, yes);
    box.append(el('b', message), input, actions);
    document.body.append(box);
    box.showModal();
  });
}

function notify(text) {
  $('toast')?.remove();
  const toast = Object.assign(el('div', text), { id: 'toast' });
  document.body.append(toast);
  setTimeout(() => toast.remove(), 2200);
}

const pickers = [...document.querySelectorAll('select')].map(select => {
  const wrap = el('div', ''), head = el('button', ''), drop = el('div', '');
  wrap.className = 'pick';
  drop.className = 'drop';
  head.type = 'button';
  drop.hidden = select.hidden = true;
  const face = (button, option) => {
    button.replaceChildren(option.text);
    if (select.name === 'corner') button.prepend(Object.assign(el('span', ''), { className: 'screen ' + option.value }));
  };
  const sync = () => face(head, select.selectedOptions[0] || select.options[0]);
  head.onclick = e => {
    e.stopPropagation();
    drop.replaceChildren(...[...select.options].map(option => {
      const item = el('button', '');
      item.type = 'button';
      item.className = option.selected ? 'sel' : '';
      face(item, option);
      item.onclick = event => {
        event.stopPropagation();
        select.value = option.value;
        drop.hidden = true;
        sync();
        if (select.form) dirty = true;
        select.dispatchEvent(new Event('change'));
      };
      return item;
    }));
    drop.hidden = !drop.hidden;
  };
  addEventListener('click', () => drop.hidden = true);
  wrap.append(head, drop);
  select.after(wrap);
  sync();
  return sync;
});
const draw = render;
render = state => { draw(state); pickers.forEach(sync => sync()); };

for (const [id, hint] of [['pcitems', 'Filter this folder'], ['shelfgames', 'Find a game'], ['log', 'Filter activity']]) {
  const input = Object.assign(el('input', ''), { type: 'search', placeholder: hint, className: 'filter' });
  const run = () => { for (const child of $(id).children) child.hidden = !child.textContent.toLowerCase().includes(input.value.toLowerCase()); };
  input.oninput = run;
  $(id).before(input);
  new MutationObserver(run).observe($(id), { childList: true });
}

const chips = el('div', '');
chips.className = 'chips';
chips.append(...['', 'Videos', 'Music', 'Pictures', 'Documents', 'Archives', 'Installers'].map(name => {
  const chip = el('button', name || 'All');
  chip.className = name ? '' : 'sel';
  chip.onclick = () => {
    kind = name;
    for (const other of chips.children) other.classList.toggle('sel', other === chip);
    search();
  };
  return chip;
}));
$('q').after(chips);
show();
</script>
</body>
</html>
""";
}
