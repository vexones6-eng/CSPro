namespace Cspro;

// The whole interface: one page, served from memory. Fonts and the app mark live in Assets.cs.
public static partial class Ui
{
    public static readonly string Html = Page
        .Replace("__FONT_DISPLAY__", DisplayFont)
        .Replace("__FONT_BODY__", BodyFont)
        .Replace("__APPICON__", AppIcon);

    const string Page = """
<!doctype html>
<html lang="en" data-theme="aurora">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>cspro</title>
<meta name="application-name" content="cspro 1.0">
<link rel="icon" href="data:image/png;base64,__APPICON__">
<style>
@font-face{font-family:"Bricolage";src:url(data:font/woff2;base64,__FONT_DISPLAY__) format("woff2");font-weight:200 800}
@font-face{font-family:"Instrument";src:url(data:font/woff2;base64,__FONT_BODY__) format("woff2");font-weight:400 700}

/* ---------- themes: colour, shape and material all change together ---------- */
:root{
  color-scheme:dark;
  --bg:#0b0d1c;--bg-art:radial-gradient(900px 520px at 88% -12%,#5b3fd655,transparent 68%),radial-gradient(760px 560px at -8% 108%,#12a7a044,transparent 68%),radial-gradient(520px 420px at 62% 118%,#e0508533,transparent 70%);
  --bg-size:auto;--surface:#ffffff0c;--surface-2:#ffffff17;--solid:#181c33;--line:#ffffff1c;--text:#eef0ff;--muted:#9ea6ca;
  --accent:#9283ff;--accent-2:#3fd9e6;--cta:linear-gradient(100deg,#ffbe4d,#ff7a78);--on-cta:#2b1004;--danger:#ff6b7d;--ok:#4fdca4;
  --r-l:24px;--r-m:16px;--r-s:11px;--bw:1px;--shadow:0 26px 50px -34px #000;--side:#ffffff08;--plank:linear-gradient(#8e7bf0,#4a3aa8);
}
:root[data-theme=paper]{
  color-scheme:light;
  --bg:#e8ecf3;--bg-art:none;--surface:#fff;--surface-2:#eef1f7;--solid:#fff;--line:#d3dae7;--text:#17213b;--muted:#566280;
  --accent:#2d55dd;--accent-2:#0d857d;--cta:#2d55dd;--on-cta:#fff;--danger:#c72c43;--ok:#137a52;
  --r-l:12px;--r-m:9px;--r-s:7px;--shadow:0 1px 2px #17213b12,0 12px 24px -20px #17213b66;--side:#f7f9fc;--plank:linear-gradient(#c9975f,#a7743f);
}
:root[data-theme=blueprint]{
  --bg:#103672;--bg-art:linear-gradient(#ffffff14 1px,transparent 1px),linear-gradient(90deg,#ffffff14 1px,transparent 1px),linear-gradient(#ffffff0a 1px,transparent 1px),linear-gradient(90deg,#ffffff0a 1px,transparent 1px);
  --bg-size:120px 120px,120px 120px,24px 24px,24px 24px;
  --surface:#0a2a5ecc;--surface-2:#ffffff17;--solid:#0b2a5c;--line:#bcd8ff57;--text:#ecf4ff;--muted:#afc9ef;
  --accent:#ffd45c;--accent-2:#86e2ff;--cta:#ffd45c;--on-cta:#10264f;--danger:#ff9aa4;--ok:#8ff0c4;
  --r-l:3px;--r-m:2px;--r-s:2px;--shadow:none;--side:#0a2756e6;--plank:linear-gradient(#cfe2ff,#cfe2ff);
}
:root[data-theme=arcade]{
  --bg:#1c1042;--bg-art:radial-gradient(#ffffff17 1.4px,transparent 1.5px);--bg-size:18px 18px;
  --surface:#2b1b61;--surface-2:#3c2884;--solid:#2b1b61;--line:#0b0620;--text:#fff7ff;--muted:#c9b8f4;
  --accent:#ff62b0;--accent-2:#5cf2c2;--cta:#5cf2c2;--on-cta:#0b0620;--danger:#ff7a85;--ok:#5cf2c2;
  --r-l:18px;--r-m:13px;--r-s:10px;--bw:3px;--shadow:6px 6px 0 #0b0620;--side:#24154f;--plank:linear-gradient(#ff62b0,#c22e7a);
}
:root[data-theme=graphite]{
  --bg:#121315;--bg-art:none;--surface:#1a1c1f;--surface-2:#25282d;--solid:#1f2125;--line:#2f3339;--text:#e9ebee;--muted:#959da9;
  --accent:#5bd6a8;--accent-2:#5bd6a8;--cta:#5bd6a8;--on-cta:#06241a;--danger:#ff7b7b;--ok:#5bd6a8;
  --r-l:10px;--r-m:8px;--r-s:6px;--shadow:none;--side:#17181b;--plank:linear-gradient(#4a4f57,#33373d);
}

/* ---------- base ---------- */
*{box-sizing:border-box}
[hidden]{display:none!important}
body{margin:0;display:flex;min-height:100vh;font:14px/1.5 "Instrument","Segoe UI",Tahoma,system-ui,sans-serif;color:var(--text);background:var(--bg);user-select:none;touch-action:pan-x pan-y}
body::before{content:"";position:fixed;inset:0;z-index:-1;background:var(--bg-art);background-size:var(--bg-size);pointer-events:none}
input,textarea{user-select:text}
h1,h2,h3,.display{font-family:"Bricolage","Segoe UI",system-ui,sans-serif;font-weight:700;letter-spacing:-.015em;line-height:1.15}
h2{margin:0;font-size:32px}h3{margin:0;font-size:18px}
p{margin:6px 0 0;color:var(--muted)}
a{color:var(--accent-2)}
.i{width:18px;height:18px;flex:none;fill:none;stroke:currentColor;stroke-width:1.75;stroke-linecap:round;stroke-linejoin:round}
.i .soft{fill:currentColor;stroke:none;opacity:.22}
:focus-visible{outline:3px solid var(--accent-2);outline-offset:2px}
::-webkit-scrollbar{width:12px;height:10px}
::-webkit-scrollbar-thumb{border:3px solid transparent;border-radius:99px;background:color-mix(in srgb,var(--muted) 45%,transparent) padding-box;min-height:48px}

/* ---------- controls ---------- */
button{font:inherit;font-weight:600;display:inline-flex;align-items:center;justify-content:center;gap:9px;padding:10px 18px;border:var(--bw) solid var(--line);border-radius:var(--r-s);background:var(--surface-2);color:inherit;cursor:pointer;transition:background-color .15s,border-color .15s,transform .1s}
button:hover:not(:disabled){border-color:color-mix(in srgb,var(--accent) 65%,var(--line))}
button:active:not(:disabled){transform:translateY(1px)}
button:disabled{opacity:.4;cursor:default}
button.primary{background:var(--cta);color:var(--on-cta);border-color:transparent}
button.primary:hover:not(:disabled){filter:brightness(1.07)}
button.danger{background:var(--danger);color:#1c0307;border-color:transparent}
button.ghost{background:transparent;border-color:transparent}
button.ghost:hover:not(:disabled){background:var(--surface-2)}
button.square{padding:10px;aspect-ratio:1}
[data-theme=paper] button.danger{color:#fff}
[data-theme=arcade] button{border-color:var(--line);box-shadow:3px 3px 0 var(--line)}
[data-theme=arcade] button:active:not(:disabled){transform:translate(3px,3px);box-shadow:none}
[data-theme=arcade] button.ghost,[data-theme=arcade] button.plain{box-shadow:none;border-color:transparent}
input:not([type=checkbox],[type=radio]),textarea{display:block;width:100%;padding:11px 14px;border:var(--bw) solid var(--line);border-radius:var(--r-s);background:color-mix(in srgb,var(--bg) 55%,transparent);color:inherit;font:inherit}
[data-theme=paper] :is(input,textarea){background:#fff}
textarea{resize:none}
input::placeholder{color:var(--muted);opacity:.8}

/* ---------- sidebar ---------- */
.side{width:236px;flex:none;position:sticky;top:0;height:100vh;overflow:auto;display:flex;flex-direction:column;gap:2px;padding:22px 14px 16px;background:var(--side);border-right:var(--bw) solid var(--line)}
.brand{display:flex;align-items:center;gap:11px;margin:0 8px 18px;font-size:27px}
.brand img{width:42px;height:42px}
.side .group{margin:16px 12px 6px;color:var(--muted);font-size:12px;font-weight:600}
.side a{display:flex;align-items:center;gap:12px;padding:9px 12px;border-radius:var(--r-s);color:var(--muted);font-weight:600;text-decoration:none;border:var(--bw) solid transparent}
.side a .i{width:20px;height:20px}
.side a:hover{background:var(--surface-2);color:var(--text)}
.side a.on{color:var(--text);background:linear-gradient(90deg,color-mix(in srgb,var(--accent) 32%,transparent),color-mix(in srgb,var(--accent) 8%,transparent))}
.side a.on .i{color:var(--accent)}
[data-theme=arcade] .side a.on{background:var(--accent);color:#1a0526;border-color:var(--line);box-shadow:3px 3px 0 var(--line)}
[data-theme=arcade] .side a.on .i{color:#1a0526}
[data-theme=blueprint] .side a.on{background:transparent;border-color:var(--accent)}
.side .foot{margin-top:auto;padding-top:16px;display:flex;flex-direction:column;gap:8px}
.state{display:flex;align-items:center;gap:10px;padding:10px 12px;border-radius:var(--r-m);border:var(--bw) solid var(--line);background:var(--surface);font-weight:600;font-size:13px}
.state i{width:9px;height:9px;border-radius:50%;background:var(--muted);flex:none}
.state.live i{background:var(--ok);box-shadow:0 0 0 4px color-mix(in srgb,var(--ok) 24%,transparent)}
#themebtn{justify-content:flex-start}

/* ---------- layout ---------- */
main{flex:1;min-width:0;padding:30px 36px 48px}
section{display:none;flex-direction:column;gap:20px;max-width:1080px;margin:0 auto}
section.on{display:flex}
header{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
header>div:first-of-type{flex:1;min-width:220px}
.actions{display:flex;align-items:center;gap:10px;flex-wrap:wrap}
.card{background:var(--surface);border:var(--bw) solid var(--line);border-radius:var(--r-l);box-shadow:var(--shadow);padding:22px 24px}
.card.list{padding:8px}

/* ---------- home: the shelf ---------- */
.cabinet{padding:24px 26px 18px;overflow:hidden}
.where{display:flex;gap:28px;justify-content:space-between;flex-wrap:wrap}
.where>div:first-child{flex:1;min-width:240px}
.where p{margin:0}
#library{display:block;font-size:34px;margin:2px 0 6px;overflow-wrap:anywhere}
#library.long{font-size:21px}
#why{color:var(--accent);font-weight:600}
#drives{min-width:230px;display:flex;flex-direction:column;gap:10px}
.drive{display:grid;grid-template-columns:auto 1fr auto;gap:4px 10px;align-items:center;font-weight:600}
.drive .meter{grid-column:1/-1;height:7px;border-radius:99px;background:var(--surface-2);overflow:hidden}
.drive .meter i{display:block;height:100%;background:var(--muted);border-radius:inherit}
.drive.best .meter i{background:var(--accent)}
.drive small{color:var(--muted);font-weight:500}
#shelf{display:flex;align-items:flex-end;gap:5px;height:236px;margin-top:6px;padding:0 12px;overflow-x:auto;overflow-y:hidden}
#shelf::-webkit-scrollbar{height:6px}
.spine{flex:1 0 34px;max-width:62px;height:var(--h);position:relative;display:flex;flex-direction:column;align-items:center;justify-content:space-between;padding:22px 0 8px;border:var(--bw) solid transparent;border-radius:calc(var(--r-s) * .8) calc(var(--r-s) * .8) 2px 2px;color:#fff;
  background:linear-gradient(90deg,#ffffff2e 0 3px,transparent 3px calc(100% - 6px),#00000038 calc(100% - 6px)),linear-gradient(var(--c),color-mix(in srgb,var(--c) 68%,#000))}
.spine::before{content:"";position:absolute;left:0;right:0;top:9px;height:6px;border-block:2px solid #ffffff80}
.spine:hover:not(:disabled){transform:translateY(-7px);border-color:transparent}
.spine:active:not(:disabled){transform:translateY(-3px)}
.spine span{writing-mode:vertical-rl;transform:rotate(180deg);white-space:nowrap;font-size:13px;overflow:hidden;min-height:0;flex:1;text-align:end;margin-block:6px}
.spine em{position:absolute;bottom:100%;margin-bottom:3px;font-style:normal;font-size:12px;color:var(--muted)}
.spine.ghost{background:var(--surface);border:1.5px dashed color-mix(in srgb,var(--muted) 55%,transparent);color:var(--muted);cursor:default;opacity:.8}
.spine.ghost:disabled{opacity:.8}
.spine.ghost::before{display:none}
.spine.ghost em{display:none}
.spine.tilt{transform:rotate(7deg);transform-origin:left bottom;margin-inline:2px 20px}
.spine.tilt:hover:not(:disabled){transform:rotate(3deg) translateY(-6px)}
.plank{height:13px;border-radius:3px;background:var(--plank);box-shadow:0 12px 18px -10px #000a}
#shelfnote{margin-top:12px;font-size:13px}
[data-theme=blueprint] .spine:not(.ghost){background:repeating-linear-gradient(135deg,color-mix(in srgb,var(--c) 45%,transparent) 0 6px,transparent 6px 12px);border-color:#d7e8ff}
[data-theme=blueprint] .plank{height:5px;border-radius:0;box-shadow:none}
[data-theme=arcade] .spine:not(.ghost){border-color:var(--line);background:var(--c)}
[data-theme=graphite] .spine:not(.ghost){background:color-mix(in srgb,var(--c) 58%,var(--surface))}

/* ---------- home: folders ---------- */
.folders{display:grid;grid-template-columns:repeat(auto-fill,minmax(158px,1fr));gap:18px 14px}
.folder{position:relative;display:block;height:128px;padding:0;border:0;background:none;text-align:left;color:#fff}
.folder:hover:not(:disabled){border-color:transparent}
.folder .back,.folder .front,.folder .sheet{position:absolute;display:block;left:0;right:0;bottom:0}
.folder .back{top:14px;border-radius:0 var(--r-m) var(--r-m) var(--r-m);background:color-mix(in srgb,var(--c) 62%,#000)}
.folder .back::before{content:"";position:absolute;left:0;bottom:100%;width:46%;height:12px;background:inherit;border-radius:var(--r-s) 0 0 0;clip-path:polygon(0 0,82% 0,100% 100%,0 100%)}
.folder .sheet{left:12px;right:12px;top:22px;height:40px;border-radius:5px;background:#fff;opacity:0;transition:transform .18s}
.folder .sheet+.sheet{left:20px;right:18px;top:27px;background:#dfe4f2}
.folder.full .sheet{opacity:.92}
.folder .front{top:36px;border-radius:var(--r-s) var(--r-s) var(--r-m) var(--r-m);background:linear-gradient(160deg,var(--c),color-mix(in srgb,var(--c) 64%,#000));box-shadow:inset 0 1px 0 #ffffff55,0 -6px 14px -8px #0008;padding:12px 14px;display:flex;flex-direction:column;justify-content:flex-end;transform-origin:bottom;transition:transform .18s}
.folder .front .i{position:absolute;right:12px;top:12px;width:28px;height:28px}
.folder b{font-size:15px}.folder small{opacity:.88;font-weight:500}
.folder:hover .front,.folder:focus-visible .front{transform:perspective(420px) rotateX(-16deg)}
.folder:hover .sheet{transform:translateY(-9px)}
[data-theme=paper] .folder{color:var(--text)}
[data-theme=paper] .folder .back{background:color-mix(in srgb,var(--c) 52%,#fff)}
[data-theme=paper] .folder .front{background:color-mix(in srgb,var(--c) 20%,#fff);box-shadow:0 0 0 1px color-mix(in srgb,var(--c) 45%,#fff),0 8px 14px -12px #17213b88}
[data-theme=paper] .folder .front .i{color:color-mix(in srgb,var(--c) 80%,#000)}
[data-theme=blueprint] .folder .back{background:color-mix(in srgb,var(--c) 40%,#103672);border:1px solid #bcd8ff80}
[data-theme=blueprint] .folder .back::before{display:none}
[data-theme=blueprint] .folder .front{background:#0b2a5ce8;border:1.5px solid color-mix(in srgb,var(--c) 45%,#fff);box-shadow:none}
[data-theme=arcade] .folder{box-shadow:none}
[data-theme=arcade] .folder .back,[data-theme=arcade] .folder .front{border:3px solid var(--line)}
[data-theme=arcade] .folder .front{background:var(--c);box-shadow:5px 5px 0 var(--line)}
[data-theme=graphite] .folder{color:var(--text)}
[data-theme=graphite] .folder .back{background:var(--c)}
[data-theme=graphite] .folder .back::before{height:8px}
[data-theme=graphite] .folder .front{background:var(--surface);box-shadow:inset 0 0 0 1px var(--line)}
[data-theme=graphite] .folder .front .i{color:var(--c)}

.stats{display:grid;grid-template-columns:repeat(auto-fit,minmax(180px,1fr));padding:6px}
.stats>div{display:flex;gap:14px;align-items:center;padding:14px 18px}
.stats .i{width:30px;height:30px;color:var(--accent)}
.stats b{display:block;font-size:27px;line-height:1.1}
.stats span span{color:var(--muted);font-size:13px}

summary{display:flex;align-items:center;gap:10px;cursor:pointer;list-style:none;font:700 18px "Bricolage","Segoe UI",sans-serif}
summary::-webkit-details-marker{display:none}
summary::after{content:"";width:8px;height:8px;border-right:2px solid;border-bottom:2px solid;transform:rotate(45deg);margin-left:auto;opacity:.6}
details[open] summary::after{transform:rotate(225deg)}
#plan{max-height:44vh;overflow:auto;margin-top:10px}
.card>.actions{margin-top:16px}

/* ---------- rows, lists, badges ---------- */
.chipicon{width:36px;height:36px;border-radius:var(--r-s);display:grid;place-items:center;flex:none;color:color-mix(in srgb,var(--c) 45%,var(--text));background:color-mix(in srgb,var(--c) 22%,transparent)}
.chipicon .i{width:20px;height:20px}
.row{display:grid;grid-template-columns:36px minmax(0,1fr) auto;gap:14px;align-items:center;padding:10px 4px;border-top:1px solid color-mix(in srgb,var(--line) 70%,transparent)}
.row:first-child{border-top:0}
.row b{display:block;overflow-wrap:anywhere;font-weight:600}
.row small{display:block;color:var(--muted);overflow-wrap:anywhere}
.row .meta{text-align:right;font-size:12px;color:var(--muted)}
.badge{display:inline-block;padding:2px 10px;border-radius:99px;font-size:12px;font-weight:600;color:color-mix(in srgb,var(--c) 40%,var(--text));background:color-mix(in srgb,var(--c) 22%,transparent)}
.day{margin:18px 0 4px;font-size:14px}
.day:first-child{margin-top:0}

.head,.item{display:grid;grid-template-columns:36px minmax(0,1fr) 90px 100px;gap:14px;align-items:center}
.head{padding:6px 12px 8px;color:var(--muted);font-size:12px;font-weight:600;border-bottom:1px solid var(--line);margin-bottom:4px}
.item{width:100%;padding:7px 12px;border:var(--bw) solid transparent;background:none;text-align:left;font-weight:500}
button.item:hover:not(:disabled){background:var(--surface-2);border-color:transparent}
[data-theme=arcade] button.item{box-shadow:none}
.item b{font-weight:600;overflow-wrap:anywhere}
.item small{color:var(--muted);text-align:right}
.pcrow{display:flex;gap:4px;align-items:center}
.pcrow>.item{flex:1}

.empty{display:flex;flex-direction:column;align-items:center;gap:6px;padding:38px 20px;text-align:center;grid-column:1/-1;width:100%}
.empty .art{width:84px;height:84px;border-radius:50%;display:grid;place-items:center;background:var(--surface-2);color:var(--accent);margin-bottom:6px}
.empty .art .i{width:40px;height:40px;stroke-width:1.4}
.empty p{margin:0;max-width:44ch}
.loading{padding:30px;display:flex;flex-direction:column;gap:12px}
.loading i{height:16px;border-radius:99px;background:linear-gradient(90deg,var(--surface-2),var(--surface),var(--surface-2));background-size:200% 100%;animation:shimmer 1.1s linear infinite}
.loading i:nth-child(2){width:78%}.loading i:nth-child(3){width:56%}
@keyframes shimmer{to{background-position:-200% 0}}

/* ---------- games ---------- */
#shelfgames{display:grid;grid-template-columns:repeat(auto-fill,minmax(166px,1fr));gap:20px}
.game{position:relative;display:block;aspect-ratio:2/3;padding:0;overflow:hidden;border-radius:var(--r-m);color:#fff;text-align:left;background:linear-gradient(155deg,hsl(var(--hue) 65% 52%),hsl(calc(var(--hue) + 55) 60% 18%))}
.game .i{position:absolute;left:50%;top:38%;width:96px;height:96px;translate:-50% -50%;opacity:.75;stroke-width:1}
.game img{position:absolute;inset:0;width:100%;height:100%;object-fit:cover}
.game span{position:absolute;inset:auto 0 0;padding:44px 14px 14px;font:700 16px/1.25 "Bricolage","Segoe UI",sans-serif;background:linear-gradient(transparent,#000d)}
.game .play{position:absolute;right:12px;top:12px;width:42px;height:42px;border-radius:50%;display:grid;place-items:center;background:#fff;color:#111;opacity:0;transform:scale(.7);transition:.15s}
.game .play .i{position:static;translate:none;width:18px;height:18px;opacity:1;stroke-width:2;fill:currentColor}
.game:hover .play,.game:focus-visible .play{opacity:1;transform:none}
.game:hover:not(:disabled){transform:translateY(-6px);box-shadow:0 22px 30px -18px #000}

/* ---------- this pc / search ---------- */
.toolbar{display:flex;gap:8px;flex-wrap:wrap;align-items:center}
.toolbar .path{flex:1;min-width:200px}
.field{position:relative;display:block}
.field>.i{position:absolute;left:14px;top:50%;translate:0 -50%;color:var(--muted);pointer-events:none}
.field>input{padding-left:44px!important}
.field.big>input{font-size:19px;padding-block:16px;padding-left:52px!important;border-radius:var(--r-m)}
.field.big>.i{width:24px;height:24px;left:16px}
.field kbd{position:absolute;right:14px;top:50%;translate:0 -50%;font:600 12px "Instrument",sans-serif;padding:3px 9px;border-radius:6px;border:1px solid var(--line);color:var(--muted)}
.filter{max-width:340px}
.field input:not(:placeholder-shown)~kbd{display:none}
.chips{display:flex;gap:8px;flex-wrap:wrap}
.chips button{padding:7px 14px;border-radius:99px}
.chips button.sel{background:var(--accent);color:var(--bg);border-color:transparent}

/* ---------- insights ---------- */
.overview{display:grid;grid-template-columns:230px minmax(0,1fr);gap:34px;align-items:center}
.donut{position:relative;width:220px;height:220px;margin:auto}
.donut svg{width:100%;height:100%;transform:rotate(-90deg)}
.donut div{position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center}
.donut b{font-size:27px}.donut small{color:var(--muted)}
.bar{display:grid;grid-template-columns:36px 100px minmax(0,1fr) 80px;gap:12px;align-items:center;padding:4px 0}
.bar .track{height:9px;border-radius:99px;background:var(--surface-2);overflow:hidden}
.bar .track i{display:block;height:100%;min-width:4px;background:var(--c);border-radius:inherit}
.bar small{text-align:right;color:var(--muted)}
.pair{display:grid;grid-template-columns:repeat(auto-fit,minmax(360px,1fr));gap:20px;align-items:start}
.pair>div{display:flex;flex-direction:column;gap:10px;min-width:0}
.pair .item{grid-template-columns:36px minmax(0,1fr) auto}
.pair .item small:last-child{display:none}

/* ---------- tidy ---------- */
.compare{display:grid;grid-template-columns:1fr auto 1fr;gap:20px;align-items:center;text-align:center}
.compare b{display:block;font-size:54px;line-height:1.05}
.compare .minis{display:flex;flex-wrap:wrap;justify-content:center;gap:5px;margin-top:12px;min-height:22px}
.compare .minis i{width:22px;height:17px;border-radius:0 4px 4px 4px;background:var(--muted);position:relative;margin-top:4px}
.compare .minis i::before{content:"";position:absolute;left:0;top:-4px;width:10px;height:4px;border-radius:3px 3px 0 0;background:inherit}
.compare>div:last-child .minis i{background:var(--accent)}
.compare>span .i{width:38px;height:38px;color:var(--accent);transform:rotate(180deg)}
.tiles{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:14px}
.tile{display:grid;grid-template-columns:36px minmax(0,1fr) 20px;gap:4px 12px;align-items:center;padding:14px 16px;border-radius:var(--r-m);border:var(--bw) solid var(--line);background:var(--surface);cursor:pointer}
.tile b{overflow-wrap:anywhere}
.tile small{grid-column:2/-1;color:var(--muted);font-size:12px}
.tile input{grid-column:3;grid-row:1;width:18px;height:18px;margin:0;accent-color:var(--accent)}
.tile:has(:checked){border-color:var(--accent);background:color-mix(in srgb,var(--accent) 13%,var(--surface))}
.tile.fragile small{color:color-mix(in srgb,#ff9f2e 70%,var(--text))}

/* ---------- settings ---------- */
.themes{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:12px;margin-top:14px}
.themecard{display:flex;flex-direction:column;align-items:stretch;gap:8px;padding:8px;border-radius:var(--r-m);text-align:left;background:var(--surface)}
.themecard[aria-pressed=true]{border-color:var(--accent);box-shadow:0 0 0 2px var(--accent)}
.themecard>svg{width:100%;height:auto;display:block;border-radius:8px}
.themecard span{display:flex;justify-content:space-between;align-items:center;padding:0 4px 2px}
.themecard .i{opacity:0}.themecard[aria-pressed=true] .i{opacity:1;color:var(--accent)}
form{display:flex;flex-direction:column;gap:20px}
form label.text{display:block;font-weight:600;margin-top:16px}
form label.text :is(input,textarea){margin-top:7px;font-weight:400}
.two{display:grid;grid-template-columns:repeat(auto-fit,minmax(260px,1fr));gap:0 16px}
.notify{display:grid;grid-template-columns:minmax(0,340px) minmax(0,1fr);gap:26px;align-items:center;margin-top:14px}
.monitor{position:relative;aspect-ratio:16/10;border-radius:var(--r-m);border:6px solid color-mix(in srgb,var(--muted) 45%,var(--solid));background:linear-gradient(140deg,color-mix(in srgb,var(--accent) 45%,var(--solid)),color-mix(in srgb,var(--accent-2) 30%,var(--solid)))}
.monitor::after{content:"";position:absolute;left:0;right:0;bottom:0;height:9px;background:#0007}
.monitor label{position:absolute;width:44%;height:30%;padding:7px;cursor:pointer;border-radius:8px;border:1.5px dashed #ffffff66;display:flex;gap:6px;align-items:center}
.monitor label:nth-child(1){left:8px;top:8px}.monitor label:nth-child(2){right:8px;top:8px}
.monitor label:nth-child(3){left:8px;bottom:17px}.monitor label:nth-child(4){right:8px;bottom:17px}
.monitor input{position:absolute;opacity:0}
.monitor label:has(:checked){border:0;background:var(--solid);box-shadow:0 8px 18px -6px #000a}
.monitor label:has(:focus-visible){outline:3px solid var(--accent-2)}
.monitor label:has(:checked)::before{content:"";width:22px;height:22px;border-radius:6px;background:var(--accent);flex:none}
.monitor label:has(:checked)::after{content:"";flex:1;height:14px;background:linear-gradient(var(--text) 0 5px,transparent 5px 9px,var(--muted) 9px 13px,transparent 13px)}
.switch{display:flex;align-items:center;gap:16px;padding:12px 0;border-top:1px solid color-mix(in srgb,var(--line) 70%,transparent);cursor:pointer}
.switch:first-of-type{border-top:0}
.switch span{flex:1}.switch b{display:block}.switch small{color:var(--muted)}
.switch input{appearance:none;width:44px;height:25px;margin:0;border-radius:99px;background:var(--surface-2);border:var(--bw) solid var(--line);position:relative;cursor:pointer;flex:none;transition:background .15s}
.switch input::after{content:"";position:absolute;width:17px;height:17px;border-radius:50%;background:var(--muted);top:50%;left:3px;translate:0 -50%;transition:left .15s}
.switch input:checked{background:var(--accent)}
.switch input:checked::after{left:calc(100% - 20px);background:#fff}
.savebar{position:sticky;bottom:14px;display:flex;gap:10px;justify-content:space-between;padding:10px;border-radius:var(--r-m);background:var(--solid);border:var(--bw) solid var(--line);box-shadow:0 18px 30px -18px #000a;z-index:5}

/* ---------- menus, pickers, dialogs, notifications ---------- */
.pop{position:fixed;z-index:20;display:flex;flex-direction:column;gap:2px;min-width:210px;padding:6px;border-radius:var(--r-m);background:var(--solid);border:var(--bw) solid var(--line);box-shadow:0 22px 44px -12px #000a}
.pop button,.drop button{justify-content:flex-start;gap:12px;background:none;border-color:transparent;padding:9px 12px;font-weight:500;box-shadow:none!important}
.pop button:hover,.drop button:hover{background:var(--surface-2);border-color:transparent!important}
.pop hr{border:0;border-top:1px solid var(--line);margin:4px 6px;width:auto}
.pop button.bad{color:var(--danger)}
.pop .dot{width:16px;height:16px;border-radius:50%;box-shadow:inset 0 0 0 1px #8888}
.pop button .check{margin-left:auto}
.pick{position:relative}
.pick>button{min-width:122px;justify-content:space-between}
.pick>button::after{content:"";width:7px;height:7px;border-right:2px solid;border-bottom:2px solid;transform:translateY(-2px) rotate(45deg);opacity:.6}
.drop{position:absolute;z-index:15;right:0;min-width:100%;top:calc(100% + 6px);display:flex;flex-direction:column;padding:6px;border-radius:var(--r-m);background:var(--solid);border:var(--bw) solid var(--line);box-shadow:0 22px 44px -12px #000a}
.drop button.sel{background:color-mix(in srgb,var(--accent) 24%,transparent)}
dialog{width:min(420px,92vw);padding:26px;border-radius:var(--r-l);border:var(--bw) solid var(--line);background:var(--solid);color:var(--text);box-shadow:0 40px 90px -20px #000c}
dialog[open]{animation:pop .18s ease-out}
dialog::backdrop{background:#06081499;backdrop-filter:blur(5px)}
dialog .chipicon{width:52px;height:52px;margin-bottom:14px}
dialog .chipicon .i{width:28px;height:28px}
dialog h3{overflow-wrap:anywhere}
dialog input{margin-top:14px}
dialog .actions{justify-content:flex-end;margin-top:22px}
@keyframes pop{from{opacity:0;transform:scale(.95)}}
#toasts{position:fixed;z-index:40;display:flex;flex-direction:column;gap:10px;width:min(360px,calc(100vw - 32px));pointer-events:none}
#toasts.top-right{top:18px;right:18px}#toasts.top-left{top:18px;left:18px}
#toasts.bottom-right{bottom:18px;right:18px;flex-direction:column-reverse}#toasts.bottom-left{bottom:18px;left:18px;flex-direction:column-reverse}
.toast{pointer-events:auto;position:relative;overflow:hidden;display:grid;grid-template-columns:auto minmax(0,1fr) auto;gap:13px;align-items:center;padding:13px 10px 15px 14px;border-radius:var(--r-m);background:var(--solid);border:var(--bw) solid var(--line);box-shadow:0 22px 40px -16px #000b;animation:slide .28s cubic-bezier(.2,.9,.3,1)}
.toast .chipicon{width:42px;height:42px}
.toast b,.toast small{display:block;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.toast small{color:var(--muted)}
.toast button{padding:6px;align-self:start}
.toast u{position:absolute;left:0;bottom:0;height:3px;width:100%;background:var(--c);transform-origin:left;animation:drain 4.5s linear forwards}
.toast:hover u{animation-play-state:paused}
@keyframes slide{from{opacity:0;transform:translateX(var(--from,30px))}}
@keyframes drain{to{transform:scaleX(0)}}
#toasts[class*=left] .toast{--from:-30px}

@media(max-width:760px){
  body{flex-direction:column}
  .side{width:auto;height:auto;position:static;flex-direction:row;flex-wrap:wrap;padding:12px}
  .brand{margin:0 auto 6px 4px}.side .group{display:none}.side a{padding:8px 10px}.side a span{display:none}
  .side .foot{margin:0;padding:0;flex-direction:row}.state,#themebtn span{display:none}
  main{padding:20px 14px 40px}
  .head,.item{grid-template-columns:36px minmax(0,1fr)}.head span:nth-child(n+3),.item small{display:none}
  .overview,.notify{grid-template-columns:1fr}.pair{grid-template-columns:1fr}
  .row{grid-template-columns:36px minmax(0,1fr)}.row .meta{grid-column:2;text-align:left}
  .bar{grid-template-columns:36px 84px minmax(0,1fr)}.bar small{display:none}
}
@media(prefers-reduced-motion:reduce){*,*::before,*::after{animation-duration:.01ms!important;animation-iteration-count:1!important;transition:none!important}.toast u{display:none}}

/* ---------- settings tabs ---------- */
.tabs{display:flex;gap:8px;flex-wrap:wrap}
.tabs button[aria-selected=true]{background:var(--accent);color:var(--bg);border-color:transparent}
#settings[data-tab=graphics] [data-pane]:not([data-pane=graphics]),#settings[data-tab=look] [data-pane]:not([data-pane=look]),
#settings[data-tab=notify] [data-pane]:not([data-pane=notify]),#settings[data-tab=files] [data-pane]:not([data-pane=files]){display:none}
.choice{display:flex;align-items:center;justify-content:space-between;gap:12px 24px;flex-wrap:wrap;padding:14px 0;border-bottom:1px solid color-mix(in srgb,var(--line) 70%,transparent)}
.choice>span{flex:1;min-width:150px}.choice b{display:block}.choice small{color:var(--muted)}.choice em{font-style:normal;color:var(--accent);font-weight:600}
.choice input[type=range]{width:min(260px,100%);padding:0;accent-color:var(--accent);background:none;border:0}
.segment{display:flex;gap:4px;padding:4px;border-radius:var(--r-m);background:var(--surface);border:var(--bw) solid var(--line);flex-wrap:wrap}
.segment button{padding:6px 14px;border-color:transparent;background:none;box-shadow:none!important}
.segment button[aria-pressed=true]{background:var(--accent);color:var(--bg)}

/* ---------- the house ---------- */
#world{position:fixed;inset:0;z-index:0;display:none;overflow:hidden}
#world canvas{position:absolute;inset:0;width:100%;height:100%;display:block;touch-action:none;cursor:grab;outline:0}
#labels{position:absolute;inset:0;pointer-events:none;transition:opacity .25s}
#labels.gone{opacity:0;visibility:hidden}
.tag{position:absolute;left:0;top:0;transform-origin:center;pointer-events:auto;gap:9px;padding:6px 13px 6px 6px;border-radius:99px;background:color-mix(in srgb,var(--solid) 90%,transparent);border:var(--bw) solid var(--line);box-shadow:0 10px 22px -10px #000b!important;text-align:left;line-height:1.2;white-space:nowrap;transition:opacity .22s,border-color .15s}
.tag:active:not(:disabled){translate:0 1px}
.tag.gone{opacity:0;pointer-events:none}
.tag i{width:30px;height:30px;border-radius:50%;display:grid;place-items:center;background:var(--c);color:#fff;font-style:normal}
.tag b{display:block;font-size:13px}.tag small{display:block;font-size:11px;color:var(--muted);font-weight:500}
.tag:hover:not(:disabled),.tag.on{border-color:var(--c);background:var(--solid);z-index:2}
.hud{position:absolute;inset:0;pointer-events:none}
.hud>*{position:absolute}
.hud button,.hud .state{pointer-events:auto;background:color-mix(in srgb,var(--solid) 88%,transparent)}
#hudstate{left:18px;top:18px}
.hudbuttons{right:18px;top:18px;display:flex;gap:10px}
#crosshair{left:50%;top:50%;width:6px;height:6px;margin:-3px;border-radius:50%;background:#fff;box-shadow:0 0 0 2px #0006;opacity:.75}
#prompt{left:50%;bottom:74px;translate:-50% 8px;display:flex;align-items:center;gap:10px;padding:9px 16px 9px 10px;border-radius:99px;background:var(--solid);border:var(--bw) solid var(--line);font-weight:600;white-space:nowrap;opacity:0;transition:opacity .18s,translate .18s;box-shadow:0 14px 28px -14px #000}
#prompt.on{opacity:1;translate:-50% 0}
.hud kbd{display:inline-grid;place-items:center;min-width:24px;height:24px;padding:0 6px;border-radius:6px;background:var(--surface-2);border:1px solid var(--line);border-bottom-width:3px;font:700 12px "Instrument",sans-serif}
#hint{left:50%;bottom:18px;translate:-50% 0;display:flex;gap:18px;padding:9px 18px;border-radius:99px;background:color-mix(in srgb,var(--solid) 80%,transparent);font-size:13px;color:var(--muted);white-space:nowrap;transition:opacity 1.2s}
#hint span{display:flex;gap:4px;align-items:center}
#hint.faded{opacity:0}
#meter{right:14px;bottom:12px;font:600 12px "Instrument",sans-serif;padding:3px 9px;border-radius:6px;background:#000a;color:#fff}

body.world{display:block;overflow:hidden}
body.world .side{display:none}
body.world #world{display:block}
body.world main{position:fixed;inset:0;z-index:1;padding:16px;pointer-events:none;display:flex;justify-content:flex-end}
body.world section.on{pointer-events:auto;width:min(860px,100vw - 32px);max-width:none;margin:0;height:calc(100vh - 32px);overflow:auto;overscroll-behavior:contain;padding:22px;border-radius:var(--r-l);border:var(--bw) solid var(--line);background:color-mix(in srgb,var(--bg) 90%,transparent);backdrop-filter:blur(16px);box-shadow:0 30px 70px -20px #000c;animation:arrive .42s cubic-bezier(.2,.8,.2,1)}
body.world section.on>*{animation:rise .5s cubic-bezier(.2,.8,.2,1) backwards;flex-shrink:0}
body.world section.on>:nth-child(2){animation-delay:.05s}body.world section.on>:nth-child(3){animation-delay:.1s}body.world section.on>:nth-child(n+4){animation-delay:.15s}
body.world section.on>.savebar{position:sticky}
body.world .pop,body.world dialog{pointer-events:auto}
body.world #toasts{z-index:40}
@keyframes arrive{from{opacity:0;transform:translateX(46px) scale(.98)}}
@keyframes rise{from{opacity:0;transform:translateY(12px)}}

#map{width:min(760px,94vw,max(360px,calc((100vh - 210px) * 1.26)));max-height:96vh}
#map .plan{position:relative;margin-top:14px}
#map svg{display:block;width:100%;height:auto}
#map .area{fill:var(--surface)}
#map line{stroke:var(--muted);stroke-width:.2;stroke-linecap:round}
#map text{fill:var(--muted);font:700 .5px "Bricolage",sans-serif;text-anchor:middle;opacity:.7}
#map .you{fill:var(--accent-2)}
#map .spots button{position:absolute;translate:-50% -50%;padding:5px 11px 5px 6px;gap:7px;border-radius:99px;font-size:12px;white-space:nowrap;background:var(--solid)}
#map .spots i{width:14px;height:14px;border-radius:50%;background:var(--c)}
#map .spots button:hover{border-color:var(--c);z-index:2}

@media(max-width:760px){.tag{padding:3px}.tag span{display:none}#hint{display:none}.hudbuttons button{font-size:0;gap:0}#hudstate{font-size:0;gap:0}#map .spots span{display:none}#map .spots button{padding:5px}}
</style>
</head>
<body>
<aside class="side">
  <h1 class="brand"><img src="data:image/png;base64,__APPICON__" alt="">cspro</h1>
  <div class="group">Library</div>
  <a href="#home" data-icon="home"><span>Home</span></a>
  <a href="#search" data-icon="search"><span>Search</span></a>
  <a href="#insights" data-icon="insights"><span>Insights</span></a>
  <a href="#activity" data-icon="activity"><span>Activity</span></a>
  <div class="group">Tools</div>
  <a href="#tidy" data-icon="tidy"><span>Tidy drive</span></a>
  <a href="#games" data-icon="Games"><span>Games</span></a>
  <a href="#pc" data-icon="pc"><span>This PC</span></a>
  <a href="#settings" data-icon="settings"><span>Settings</span></a>
  <div class="foot">
    <div class="state" id="state"><i></i><span id="statetext">Connecting…</span></div>
    <button id="themebtn" class="ghost" data-icon="palette" aria-haspopup="menu" title="Theme"><span>Theme</span></button>
  </div>
</aside>
<div id="world">
  <canvas aria-label="Your house in 3D. Walk with W A S D, or use the labelled buttons and the map."></canvas>
  <div id="labels"></div>
  <div class="hud">
    <div class="state" id="hudstate"><i></i><span>Connecting…</span></div>
    <div class="hudbuttons"><button id="mapbtn" data-icon="room" title="Map (M)">Map</button><button id="gearbtn" data-icon="settings" title="Settings">Settings</button></div>
    <div id="crosshair"></div>
    <div id="prompt"><kbd>E</kbd><span></span></div>
    <div id="hint"><span><kbd>W</kbd><kbd>A</kbd><kbd>S</kbd><kbd>D</kbd> walk</span><span>Drag to look</span><span>Click the floor or a thing to go there</span><span><kbd>Shift</kbd> run</span></div>
    <div id="meter" hidden></div>
  </div>
</div>
<main>
  <section id="home">
    <header><div><h2>Your library</h2><p id="status">Scanning your folders…</p></div>
      <button id="power">Pause</button><button class="primary" data-call="sort" data-icon="sparkles">Sort now</button></header>
    <div class="card cabinet">
      <div class="where">
        <div><p>Everything goes to</p><b id="library" class="display" dir="auto">…</b><span id="why"></span></div>
        <div id="drives"></div>
      </div>
      <div id="shelf"></div>
      <div class="plank"></div>
      <p id="shelfnote"></p>
    </div>
    <div class="folders" id="folders"></div>
    <div class="card stats">
      <div data-icon="check"><span><b id="sorted" class="display">0</b><span>Files sorted</span></span></div>
      <div data-icon="Duplicates"><span><b id="duplicates" class="display">0</b><span>Duplicates set aside</span></span></div>
      <div data-icon="Videos"><span><b id="watched" class="display">0</b><span>Watched videos</span></span></div>
      <div data-icon="Games"><span><b id="games-count" class="display">0</b><span>Games filed</span></span></div>
    </div>
    <div class="card"><details><summary data-icon="list"><span id="count">Planned changes</span></summary><div id="plan"></div></details>
      <div class="actions"><button class="primary" data-call="apply" data-icon="bolt">Apply and turn on</button><button data-call="state" data-icon="refresh">Refresh preview</button></div>
    </div>
  </section>
  <section id="folder">
    <header><button id="up" class="square" data-icon="back" title="Back" aria-label="Back"></button><div><h2 id="title" dir="auto"></h2><p id="crumbs"></p></div>
      <select id="order" aria-label="Sort by"><option value="name">Name</option><option value="size">Size</option><option value="modified">Date</option></select>
      <button id="refresh" class="square" data-icon="refresh" title="Refresh" aria-label="Refresh"></button><button id="explorer" data-icon="external">Show in file manager</button></header>
    <p id="note"></p>
    <div class="card list" id="items"></div>
  </section>
  <section id="games">
    <header><div><h2>Game room</h2><p>Steam, Epic and desktop game shortcuts. Click to play.</p></div></header>
    <div id="shelfgames"></div>
  </section>
  <section id="pc">
    <header><div><h2>This PC</h2><p id="pcnote">Right-click a file, or use ⋯, to copy, cut, rename or delete.</p></div></header>
    <div class="toolbar">
      <button id="pcup" class="square" data-icon="up" title="Up one folder" aria-label="Up one folder"></button>
      <label class="path field" data-icon="drive"><input id="pcpath" placeholder="This PC" dir="ltr" aria-label="Folder path"></label>
      <button id="mkdir" data-icon="folderplus">Folder</button><button id="mkfile" data-icon="fileplus">File</button><button id="paste" data-icon="paste" disabled>Paste</button>
    </div>
    <div class="card list" id="pcitems"></div>
  </section>
  <section id="search">
    <header><div><h2>Search your library</h2><p id="found"></p></div></header>
    <label class="field big" data-icon="search"><input id="q" type="search" placeholder="Type a file name" dir="auto" aria-label="Search"><kbd>Ctrl K</kbd></label>
    <div class="chips" id="chips"></div>
    <div class="card list" id="results"></div>
  </section>
  <section id="insights">
    <header><div><h2>Insights</h2><p id="total"></p></div></header>
    <div class="card overview"><div class="donut" id="donut"></div><div id="bars"></div></div>
    <div class="pair">
      <div><h3>Largest files</h3><div class="card list" id="largest"></div></div>
      <div><h3>Newest files</h3><div class="card list" id="newest"></div></div>
    </div>
  </section>
  <section id="tidy">
    <header><div><h2>Tidy your drive</h2><p>Chosen folders move whole into cspro\Folders. Nothing is deleted.</p></div>
      <button class="primary" id="gather" data-icon="tidy"><span>Move folders</span></button></header>
    <div class="card compare"><div><b id="before" class="display">0</b><p>loose folders now</p><div class="minis" id="minisbefore"></div></div>
      <span data-icon="back"></span>
      <div><b id="after" class="display">0</b><p>after tidying</p><div class="minis" id="minisafter"></div></div></div>
    <div class="tiles" id="tiles"></div>
  </section>
  <section id="activity">
    <header><div><h2>Activity</h2><p>Every move is logged. Undo reverses the last run and pauses organizing.</p></div>
      <button id="csv" data-icon="download">Export CSV</button><button data-call="undo" data-icon="undo">Undo last run</button></header>
    <label class="filter field" data-icon="search"><input id="logfilter" type="search" placeholder="Filter activity" aria-label="Filter activity"></label>
    <div class="card" id="log"></div>
  </section>
  <section id="settings">
    <header><div><h2>Settings</h2></div></header>
    <div class="tabs" role="tablist">
      <button role="tab" data-tab="graphics" data-icon="pc">Graphics</button>
      <button role="tab" data-tab="look" data-icon="palette">Theme</button>
      <button role="tab" data-tab="notify" data-icon="bell">Notifications</button>
      <button role="tab" data-tab="files" data-icon="folder">Folders</button>
    </div>
    <div class="card" data-pane="graphics" id="graphics"></div>
    <div class="card" data-pane="look">
      <h3>Theme</h3><p>Changes the app, the Windows notifications and the tray menu.</p>
      <div class="themes" id="themes"></div>
    </div>
    <form>
      <div class="card" data-pane="notify">
        <h3>Notifications</h3><p>Pick the corner of the screen where they appear. Pop-ups outside the app are Windows only.</p>
        <div class="notify">
          <div class="monitor">
            <label title="Top left"><input type="radio" name="corner" value="top-left" aria-label="Top left"></label>
            <label title="Top right"><input type="radio" name="corner" value="top-right" aria-label="Top right"></label>
            <label title="Bottom left"><input type="radio" name="corner" value="bottom-left" aria-label="Bottom left"></label>
            <label title="Bottom right"><input type="radio" name="corner" value="bottom-right" aria-label="Bottom right"></label>
          </div>
          <div><button type="button" id="testtoast" data-icon="bell">Show a test notification</button></div>
        </div>
      </div>
      <div class="card" data-pane="files">
        <h3>Folders</h3>
        <label class="text">Library folder (leave empty to use the drive with the most videos)<input name="library" dir="auto"></label>
        <div class="actions" style="margin-top:10px"><button type="button" id="browse" data-icon="folder">Choose folder…</button></div>
        <div class="two">
          <label class="text">Extra folders to scan, one per line<textarea name="extra" rows="4" dir="auto"></textarea></label>
          <label class="text">Never touch these folders, one per line<textarea name="excluded" rows="4" dir="auto"></textarea></label>
        </div>
        <label class="text">Minutes to wait before moving new files<input name="delayMinutes" type="number" min="1" max="1440" style="max-width:180px"></label>
      </div>
      <div class="card" data-pane="files">
        <h3>Behavior</h3>
        <label class="switch"><span><b>Sort files from every drive</b><small>Windows only. System, program and project folders are skipped.</small></span><input name="wholeDrives" type="checkbox"></label>
        <label class="switch"><span><b>Delete empty folders</b><small>Checked every minute. Windows and program folders are left alone.</small></span><input name="cleanEmpty" type="checkbox"></label>
        <label class="switch"><span><b>Start with the computer</b><small>Runs quietly in the background.</small></span><input name="autostart" type="checkbox"></label>
      </div>
      <div class="savebar"><button class="primary" data-icon="check">Save settings</button><button type="button" id="quit" data-icon="power">Quit cspro</button></div>
    </form>
  </section>
</main>
<div id="menu" class="pop" role="menu" hidden></div>
<div id="toasts" class="top-right" aria-live="polite"></div>
<script src="/room.js"></script>
<script>
const ICONS = {"Apps":["M 5.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 13.5 17 a 3.5 3.5 0 1 0 7 0 a 3.5 3.5 0 1 0 -7 0 Z","M 5.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 15.5 3.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 5.5 13.5 h 3 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -3 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 13.5 17 a 3.5 3.5 0 1 0 7 0 a 3.5 3.5 0 1 0 -7 0 Z"],"Games":["M 7.5 7 h 9 a 5 5 0 0 1 4.9 4.1 l 0.9 5 a 2.6 2.6 0 0 1 -4.4 2.2 L 15.5 16 h -7 l -2.4 2.3 a 2.6 2.6 0 0 1 -4.4 -2.2 l 0.9 -5 A 5 5 0 0 1 7.5 7 Z","M 7.5 7 h 9 a 5 5 0 0 1 4.9 4.1 l 0.9 5 a 2.6 2.6 0 0 1 -4.4 2.2 L 15.5 16 h -7 l -2.4 2.3 a 2.6 2.6 0 0 1 -4.4 -2.2 l 0.9 -5 A 5 5 0 0 1 7.5 7 Z M 8 10 v 4 M 6 12 h 4 M 15.5 11 h 0.01 M 17.5 13 h 0.01"],"Videos":["M 5 9 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z","M 5 9 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z M 3 9 l 1.2 -4.2 L 19.5 3 l 1 3.8 L 5 9 M 8.5 4.3 l 2.2 3.4 M 13.5 3.7 l 2.2 3.4 M 10.5 12.5 l 4 2.5 -4 2.5 Z"],"Music":["M 3.5 17.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 14.5 15.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z","M 3.5 17.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 14.5 15.5 a 3 3 0 1 0 6 0 a 3 3 0 1 0 -6 0 Z M 9.5 17.5 V 6 l 11 -2.5 v 12 M 9.5 9.5 l 11 -2.5"],"Pictures":["M 5 20 l 5 -6 3.5 4 2.5 -2.5 4 4.5 Z","M 5.5 4 h 13 a 2.5 2.5 0 0 1 2.5 2.5 v 11 a 2.5 2.5 0 0 1 -2.5 2.5 h -13 a 2.5 2.5 0 0 1 -2.5 -2.5 v -11 a 2.5 2.5 0 0 1 2.5 -2.5 Z M 6.9 9 a 1.6 1.6 0 1 0 3.2 0 a 1.6 1.6 0 1 0 -3.2 0 Z M 4.5 19.5 l 5.5 -6 4 4.5 2.5 -2.5 4 4"],"Documents":["M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z","M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5 M 8 12.5 h 8 M 8 16 h 5.5"],"3D Models":["M 12 12.2 L 4.5 8 v 8.2 L 12 20.8 Z","M 12 3 l 7.5 4.5 v 9 L 12 21 l -7.5 -4.5 v -9 Z M 4.5 7.5 L 12 12 l 7.5 -4.5 M 12 12 v 9"],"Installers":["M 5 13 h 14 a 2 2 0 0 1 2 2 v 4 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -4 a 2 2 0 0 1 2 -2 Z","M 12 3 v 11 M 7.5 10 l 4.5 4.5 L 16.5 10 M 3 15 v 3.5 a 2.5 2.5 0 0 0 2.5 2.5 h 13 a 2.5 2.5 0 0 0 2.5 -2.5 V 15"],"Archives":["M 4.5 4 h 15 a 1.5 1.5 0 0 1 1.5 1.5 v 2 a 1.5 1.5 0 0 1 -1.5 1.5 h -15 a 1.5 1.5 0 0 1 -1.5 -1.5 v -2 a 1.5 1.5 0 0 1 1.5 -1.5 Z","M 4.5 4 h 15 a 1.5 1.5 0 0 1 1.5 1.5 v 2 a 1.5 1.5 0 0 1 -1.5 1.5 h -15 a 1.5 1.5 0 0 1 -1.5 -1.5 v -2 a 1.5 1.5 0 0 1 1.5 -1.5 Z M 5 9 v 9 a 2 2 0 0 0 2 2 h 10 a 2 2 0 0 0 2 -2 V 9 M 9.5 13 h 5"],"Design":["M 12 3 l 7 9 -4 6 H 9 l -4 -6 Z","M 12 3 l 7 9 -4 6 H 9 l -4 -6 Z M 12 3 v 7.5 M 9 21 h 6 M 10.4 12.2 a 1.6 1.6 0 1 0 3.2 0 a 1.6 1.6 0 1 0 -3.2 0 Z"],"Code":["M 6 4 h 12 a 3 3 0 0 1 3 3 v 10 a 3 3 0 0 1 -3 3 h -12 a 3 3 0 0 1 -3 -3 v -10 a 3 3 0 0 1 3 -3 Z","M 6 4 h 12 a 3 3 0 0 1 3 3 v 10 a 3 3 0 0 1 -3 3 h -12 a 3 3 0 0 1 -3 -3 v -10 a 3 3 0 0 1 3 -3 Z M 9 9.5 L 6.5 12 9 14.5 M 15 9.5 l 2.5 2.5 -2.5 2.5 M 13 8.5 l -2 7"],"Fonts":["","M 3 19 L 8.5 5 14 19 M 5 14.5 h 7 M 14.3 15.5 a 3.2 3.2 0 1 0 6.4 0 a 3.2 3.2 0 1 0 -6.4 0 Z M 20.7 12 v 7"],"Torrents":["M 5 4 h 4.5 v 4 H 5 Z M 14.5 4 H 19 v 4 h -4.5 Z","M 5 4 h 4.5 v 8.5 a 2.5 2.5 0 0 0 5 0 V 4 H 19 v 8.5 a 7 7 0 0 1 -14 0 Z M 5 8 h 4.5 M 14.5 8 H 19"],"Folders":["M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z","M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z M 6 2.5 h 4 l 1.5 1.5 H 19"],"Other":["M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z","M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z M 8 13.5 h 0.01 M 12 13.5 h 0.01 M 16 13.5 h 0.01"],"Duplicates":["M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z","M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z M 5 15 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 h 8 a 2 2 0 0 1 2 2 M 13 15 h 4"],"home":["M 5 14 h 14 a 1.5 1.5 0 0 1 1.5 1.5 v 4 a 1.5 1.5 0 0 1 -1.5 1.5 h -14 a 1.5 1.5 0 0 1 -1.5 -1.5 v -4 a 1.5 1.5 0 0 1 1.5 -1.5 Z","M 3.5 3.5 v 17 h 17 v -17 M 3.5 12.5 h 17 M 7 12.5 V 7 h 3 v 5.5 M 10 12.5 V 8.5 h 3 v 4 M 14.5 12.5 l 2 -5 2.7 1 -2 5 M 8 16.5 h 8"],"tidy":["M 6 13 h 9 l 2 8 H 3 Z","M 19.5 3 L 12 10.5 M 9 9.5 l 6 6 M 9 9.5 L 6 13 h 9 v -4 M 6 13 l -3 8 h 14 l -2 -8 M 8 21 l 1 -3.5 M 12.5 21 v -3.5"],"pc":["M 5 4 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z","M 5 4 h 14 a 2 2 0 0 1 2 2 v 8 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -8 a 2 2 0 0 1 2 -2 Z M 9 20 h 6 M 12 16 v 4"],"search":["M 4 10.5 a 6.5 6.5 0 1 0 13 0 a 6.5 6.5 0 1 0 -13 0 Z","M 4 10.5 a 6.5 6.5 0 1 0 13 0 a 6.5 6.5 0 1 0 -13 0 Z M 15.5 15.5 L 21 21"],"insights":["M 11 4 a 8.5 8.5 0 1 0 9 9 h -9 Z","M 11 4 a 8.5 8.5 0 1 0 9 9 h -9 Z M 14 3 a 8 8 0 0 1 7 7 h -7 Z"],"activity":["M 4 12 a 8.5 8.5 0 1 0 17 0 a 8.5 8.5 0 1 0 -17 0 Z","M 4 12 a 8.5 8.5 0 1 0 2.5 -6 L 4 8.5 M 4 4 v 4.5 h 4.5 M 12.5 7.5 V 12 l 3 2"],"settings":["M 6.5 6 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z M 12.5 12 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z M 5.5 18 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z","M 3 6 h 3.5 M 11.5 6 H 21 M 3 12 h 9.5 M 17.5 12 H 21 M 3 18 h 2.5 M 10.5 18 H 21 M 6.5 6 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z M 12.5 12 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z M 5.5 18 a 2.5 2.5 0 1 0 5 0 a 2.5 2.5 0 1 0 -5 0 Z"],"palette":["M 12 3 a 9 9 0 1 0 0 18 c 1.5 0 2 -1 1.6 -2 -0.6 -1.5 0.2 -3 2 -3 H 18 a 3 3 0 0 0 3 -3 c 0 -5.5 -4 -10 -9 -10 Z","M 12 3 a 9 9 0 1 0 0 18 c 1.5 0 2 -1 1.6 -2 -0.6 -1.5 0.2 -3 2 -3 H 18 a 3 3 0 0 0 3 -3 c 0 -5.5 -4 -10 -9 -10 Z M 7.5 12 h 0.01 M 9.5 8 h 0.01 M 14.5 8 h 0.01"],"open":["M 7 4.5 l 12 7.5 -12 7.5 Z","M 7 4.5 l 12 7.5 -12 7.5 Z"],"copy":["M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z","M 11.5 9 h 7 a 2.5 2.5 0 0 1 2.5 2.5 v 7 a 2.5 2.5 0 0 1 -2.5 2.5 h -7 a 2.5 2.5 0 0 1 -2.5 -2.5 v -7 a 2.5 2.5 0 0 1 2.5 -2.5 Z M 5 15 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 h 8 a 2 2 0 0 1 2 2"],"cut":["","M 3.2 6 a 2.8 2.8 0 1 0 5.6 0 a 2.8 2.8 0 1 0 -5.6 0 Z M 3.2 18 a 2.8 2.8 0 1 0 5.6 0 a 2.8 2.8 0 1 0 -5.6 0 Z M 8 8 l 12 11 M 8 16 L 20 5"],"link":["","M 10 14 a 4 4 0 0 0 6 0.4 l 3 -3 a 4 4 0 0 0 -5.7 -5.7 l -1.5 1.5 M 14 10 a 4 4 0 0 0 -6 -0.4 l -3 3 a 4 4 0 0 0 5.7 5.7 l 1.5 -1.5"],"rename":["M 4 20 l 1 -4 L 16 5 l 3 3 L 8 19 Z","M 4 20 l 1 -4 L 16 5 l 3 3 L 8 19 Z M 14 7 l 3 3 M 12 20 h 9"],"trash":["M 6 7 h 12 l -1 13 a 1.5 1.5 0 0 1 -1.5 1 h -7 A 1.5 1.5 0 0 1 7 20 Z","M 4 7 h 16 M 9 7 V 4 h 6 v 3 M 6 7 l 1 13 a 1.5 1.5 0 0 0 1.5 1 h 7 a 1.5 1.5 0 0 0 1.5 -1 l 1 -13 M 10 11 v 6 M 14 11 v 6"],"folderplus":["M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z","M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z M 12 10.5 v 6 M 9 13.5 h 6"],"fileplus":["M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z","M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5 M 12 11.5 v 6 M 9 14.5 h 6"],"paste":["M 7 5 h 10 a 2 2 0 0 1 2 2 v 12 a 2 2 0 0 1 -2 2 h -10 a 2 2 0 0 1 -2 -2 v -12 a 2 2 0 0 1 2 -2 Z","M 9 5 H 7 a 2 2 0 0 0 -2 2 v 12 a 2 2 0 0 0 2 2 h 10 a 2 2 0 0 0 2 -2 V 7 a 2 2 0 0 0 -2 -2 h -2 M 10 3 h 4 a 1 1 0 0 1 1 1 v 2 a 1 1 0 0 1 -1 1 h -4 a 1 1 0 0 1 -1 -1 v -2 a 1 1 0 0 1 1 -1 Z M 9 12 h 6 M 9 16 h 4"],"up":["","M 12 19 V 5 M 6 11 l 6 -6 6 6"],"back":["","M 19 12 H 5 M 11 6 l -6 6 6 6"],"refresh":["","M 20 11 a 8 8 0 0 0 -14.5 -3.5 M 4 4 v 4.5 h 4.5 M 4 13 a 8 8 0 0 0 14.5 3.5 M 20 20 v -4.5 h -4.5"],"external":["","M 14 4 h 6 v 6 M 20 4 l -9 9 M 18 14 v 4 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 8 a 2 2 0 0 1 2 -2 h 4"],"undo":["","M 9 5 L 4 10 l 5 5 M 4 10 h 10 a 6 6 0 0 1 0 12 h -3"],"download":["","M 12 3 v 12 M 7 10.5 l 5 5 5 -5 M 4 20 h 16"],"pause":["M 7 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z M 15 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z","M 7 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z M 15 5 h 2 a 1 1 0 0 1 1 1 v 12 a 1 1 0 0 1 -1 1 h -2 a 1 1 0 0 1 -1 -1 v -12 a 1 1 0 0 1 1 -1 Z"],"bolt":["M 13 2 L 4 14 h 7 l -1 8 9 -12 h -7 Z","M 13 2 L 4 14 h 7 l -1 8 9 -12 h -7 Z"],"sparkles":["M 10 4 l 2 5 5 2 -5 2 -2 5 -2 -5 -5 -2 5 -2 Z","M 10 4 l 2 5 5 2 -5 2 -2 5 -2 -5 -5 -2 5 -2 Z M 18 3 v 5 M 15.5 5.5 h 5 M 18.5 16 v 4 M 16.5 18 h 4"],"check":["","M 4.5 12.5 l 5 5 10 -11"],"warn":["M 12 3.5 L 22 20 H 2 Z","M 12 3.5 L 22 20 H 2 Z M 12 10 v 4.5 M 12 17.5 h 0.01"],"info":["M 3 12 a 9 9 0 1 0 18 0 a 9 9 0 1 0 -18 0 Z","M 3 12 a 9 9 0 1 0 18 0 a 9 9 0 1 0 -18 0 Z M 12 11 v 6 M 12 7.5 h 0.01"],"x":["","M 6 6 l 12 12 M 18 6 L 6 18"],"more":["","M 5 12 h 0.01 M 12 12 h 0.01 M 19 12 h 0.01"],"bell":["M 6 10 a 6 6 0 0 1 12 0 c 0 5 2 6 2 7 H 4 c 0 -1 2 -2 2 -7 Z","M 6 10 a 6 6 0 0 1 12 0 c 0 5 2 6 2 7 H 4 c 0 -1 2 -2 2 -7 Z M 10 20.5 a 2.2 2.2 0 0 0 4 0"],"folder":["M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z","M 3 7 a 2 2 0 0 1 2 -2 h 4 l 2 2.5 h 8 a 2 2 0 0 1 2 2 V 17 a 2 2 0 0 1 -2 2 H 5 a 2 2 0 0 1 -2 -2 Z"],"file":["M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z","M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5"],"shortcut":["M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z","M 6 3 h 8 l 5 5 v 11 a 2 2 0 0 1 -2 2 H 6 a 2 2 0 0 1 -2 -2 V 5 a 2 2 0 0 1 2 -2 Z M 14 3 v 5 h 5 M 8.5 17 c 0 -3.5 2 -5 6 -5 M 12 9.5 l 2.5 2.5 -2.5 2.5"],"drive":["M 5 13 h 14 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z","M 3 15 l 3 -9.5 a 2 2 0 0 1 1.9 -1.5 h 8.2 a 2 2 0 0 1 1.9 1.5 l 3 9.5 M 5 13 h 14 a 2 2 0 0 1 2 2 v 3 a 2 2 0 0 1 -2 2 h -14 a 2 2 0 0 1 -2 -2 v -3 a 2 2 0 0 1 2 -2 Z M 7 16.5 h 0.01 M 10.5 16.5 h 0.01"],"power":["","M 12 3 v 8 M 6.5 6.5 a 8 8 0 1 0 11 0"],"room":["M 4 20 L 9 15 h 6 l 5 5 Z","M 4 4 h 16 v 16 H 4 Z M 4 4 l 5 4 h 6 l 5 -4 M 9 8 v 7 h 6 V 8 M 4 20 l 5 -5 M 20 20 l -5 -5"],"list":["","M 9 6 h 12 M 9 12 h 12 M 9 18 h 12 M 4 6 h 0.01 M 4 12 h 0.01 M 4 18 h 0.01"]};
const COLORS = {"Apps":"#6E6BF2","Games":"#A557E8","Videos":"#F0654A","Music":"#EC4F8B","Pictures":"#14A98B","Documents":"#3B86F0","3D Models":"#11A5C4","Installers":"#6B86A8","Archives":"#D08A2E","Design":"#D455B8","Code":"#4A7C96","Fonts":"#8E9E2F","Torrents":"#35A862","Folders":"#5872D6","Other":"#83909C","Duplicates":"#B08468"};
const token = new URLSearchParams(location.search).get('t');
const $ = id => document.getElementById(id);
const el = (tag, props = {}, ...kids) => {
  const node = document.createElement(tag);
  for (const [key, value] of Object.entries(props)) {
    if (key === 'style') node.style.cssText = value; else node[key] = value;
  }
  node.append(...kids.filter(k => k !== null && k !== undefined && k !== false));
  // A Persian file name keeps its extension on the right, as the file manager shows it.
  if (props.dir === 'auto' && /\.[a-z0-9]{1,5}$/i.test(node.textContent)) node.dir = 'ltr';
  return node;
};

function icon(name) {
  const [soft, line] = ICONS[name] || ICONS.file;
  const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  svg.setAttribute('viewBox', '0 0 24 24');
  svg.setAttribute('class', 'i');
  svg.setAttribute('aria-hidden', 'true');
  svg.innerHTML = (soft ? `<path class="soft" d="${soft}"/>` : '') + `<path d="${line}"/>`;
  return svg;
}
const chip = (name, color) => el('span', { className: 'chipicon', style: `--c:${color}` }, icon(name));
document.querySelectorAll('[data-icon]').forEach(n => n.prepend(icon(n.dataset.icon)));

const form = document.querySelector('form');
let dirty = false;
form.oninput = () => dirty = true;

const post = (name, body) => fetch('/api/' + name, { method: 'POST', headers: { 'X-Token': token }, body });
const GONE = 'cspro is not running. Open the app again.';

async function call(name, body) {
  $('status').textContent = 'Working…';
  try {
    const response = await post(name, body && JSON.stringify(body));
    render(await response.json());
    return true;
  } catch {
    offline();
    return false;
  }
}

function offline() {
  $('status').textContent = GONE;
  $('statetext').textContent = 'Not running';
  $('state').classList.remove('live');
  const hudState = $('hudstate');
  if (hudState) { hudState.lastChild.textContent = 'Not running'; hudState.classList.remove('live'); }
}

function empty(box, iconName, title, hint) {
  box.replaceChildren(el('div', { className: 'empty' },
    el('span', { className: 'art' }, icon(iconName)), el('h3', { textContent: title }), hint ? el('p', { textContent: hint }) : null));
}
const loading = box => box.replaceChildren(el('div', { className: 'loading' }, el('i'), el('i'), el('i')));

const fileName = path => path.split(/[\\/]/).pop();
const leaf = p => p.split(/[\\/]/).filter(Boolean).pop() || p;
const count = n => n.toLocaleString('en-US');
const plural = (n, word) => `${count(n)} ${word}${n === 1 ? '' : 's'}`;

function size(bytes) {
  const units = ['B', 'KB', 'MB', 'GB', 'TB'];
  const i = bytes ? Math.min(units.length - 1, Math.floor(Math.log(bytes) / Math.log(1024))) : 0;
  return (bytes / 1024 ** i).toFixed(i ? 1 : 0) + ' ' + units[i];
}

const types = [[/\.(mp4|mkv|avi|mov|wmv|webm|m4v)$/i, 'Videos'], [/\.(mp3|flac|m4a|wav|ogg|aac)$/i, 'Music'],
  [/\.(jpe?g|png|gif|webp|bmp|heic|svg)$/i, 'Pictures'], [/\.(zip|rar|7z|tar|gz)$/i, 'Archives'],
  [/\.(exe|msi|apk|iso|dmg|deb)$/i, 'Installers'], [/\.(pdf|docx?|xlsx?|pptx?|txt|md|epub)$/i, 'Documents'],
  [/\.(blend|fbx|obj|stl|glb|gltf|3mf)$/i, '3D Models'], [/\.(psd|ai|fig|xd|sketch)$/i, 'Design'],
  [/\.(ttf|otf|woff2?)$/i, 'Fonts'], [/\.torrent$/i, 'Torrents'], [/\.(cs|js|ts|py|html|css|json|cpp|java)$/i, 'Code']];

function fileChip(name, folder) {
  if (folder) return chip('folder', '#e2a33a');
  if (/\.(lnk|url)$/i.test(name)) return chip('shortcut', '#6E6BF2');
  const type = types.find(([test]) => test.test(name))?.[1];
  return type ? chip(type, COLORS[type]) : chip('file', COLORS.Other);
}

/* ---------- theme ---------- */
const THEMES = {
  aurora:    { name: 'Aurora',    bg: '#0b0d1c', side: '#171a30', card: '#1d2140', a: '#9283ff', b: '#3fd9e6', r: 7 },
  paper:     { name: 'Paper',     bg: '#e8ecf3', side: '#f7f9fc', card: '#ffffff', a: '#2d55dd', b: '#c9975f', r: 3 },
  blueprint: { name: 'Blueprint', bg: '#103672', side: '#0b2a5c', card: '#0b2a5c', a: '#ffd45c', b: '#86e2ff', r: 0, line: '#bcd8ff' },
  arcade:    { name: 'Arcade',    bg: '#1c1042', side: '#24154f', card: '#2b1b61', a: '#ff62b0', b: '#5cf2c2', r: 5, line: '#0b0620' },
  graphite:  { name: 'Graphite',  bg: '#121315', side: '#1a1c1f', card: '#25282d', a: '#5bd6a8', b: '#959da9', r: 2 },
  system:    { name: 'Match system', bg: '#0b0d1c', side: '#171a30', card: '#1d2140', a: '#9283ff', b: '#3fd9e6', r: 5 },
};
const lightQuery = matchMedia('(prefers-color-scheme: light)');
let choice = 'aurora';
let room = null;

function theme(name) {
  choice = THEMES[name] ? name : 'aurora';
  document.documentElement.dataset.theme = choice === 'system' ? (lightQuery.matches ? 'paper' : 'aurora') : choice;
  for (const card of $('themes').children) card.setAttribute('aria-pressed', card.dataset.name === choice);
  room?.theme(document.documentElement.dataset.theme);
  try { localStorage.theme = choice; } catch {}
}
lightQuery.onchange = () => theme(choice);

function preview(t) {
  const half = t === THEMES.system ? `<path d="M80 0H160V96H80Z" fill="#e8ecf3"/>` : '';
  const stroke = t.line ? `stroke="${t.line}" stroke-width="1.5"` : '';
  const box = (x, y, w, h, fill) => `<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${t.r}" fill="${fill}" ${stroke}/>`;
  return `<svg viewBox="0 0 160 96" aria-hidden="true"><rect width="160" height="96" fill="${t.bg}"/>${half}<rect width="36" height="96" fill="${t.side}"/>
    ${box(7, 12, 22, 7, t.a)}<rect x="7" y="26" width="18" height="4" rx="2" fill="${t.b}" opacity=".6"/><rect x="7" y="36" width="20" height="4" rx="2" fill="${t.b}" opacity=".35"/>
    ${box(44, 10, 108, 42, t.card)}<g>${[[52, 24, t.a], [63, 30, t.b], [74, 20, '#f0654a'], [85, 27, t.a]].map(([x, h, f]) => box(x, 46 - h, 9, h, f)).join('')}</g>
    ${box(44, 60, 32, 26, t.a)}${box(82, 60, 32, 26, t.b)}${box(120, 60, 32, 26, t.card)}</svg>`;
}

$('themes').replaceChildren(...Object.entries(THEMES).map(([key, t]) => {
  const card = el('button', { type: 'button', className: 'themecard' });
  card.dataset.name = key;
  card.innerHTML = preview(t);
  card.append(el('span', {}, t.name, icon('check')));
  card.onclick = () => setTheme(key);
  return card;
}));
function setTheme(name) {
  theme(name);
  post('theme', JSON.stringify([name])).catch(offline);
}
try { theme(localStorage.theme || 'aurora'); } catch { theme('aurora'); }

/* ---------- popup menu (right-click and theme) ---------- */
const closeMenu = () => $('menu').hidden = true;
function popup(x, y, entries) {
  const menu = $('menu');
  menu.replaceChildren(...entries.map(entry => {
    if (!entry) return el('hr');
    const [lead, text, run, extra] = entry;
    const button = el('button', { className: extra === 'bad' ? 'bad' : '', role: 'menuitem' }, lead, text);
    if (extra === 'on') { const tick = icon('check'); tick.classList.add('check'); button.append(tick); }
    button.onclick = () => { closeMenu(); run(); };
    return button;
  }));
  menu.hidden = false;
  menu.style.left = Math.max(8, Math.min(x, innerWidth - menu.offsetWidth - 8)) + 'px';
  menu.style.top = Math.max(8, Math.min(y, innerHeight - menu.offsetHeight - 8)) + 'px';
  menu.firstElementChild.focus();
}
$('themebtn').onclick = e => {
  e.stopPropagation();
  const at = $('themebtn').getBoundingClientRect();
  popup(at.left, at.top - 270, Object.entries(THEMES).map(([key, t]) =>
    [el('span', { className: 'dot', style: `background:linear-gradient(135deg,${t.bg} 50%,${t.a} 50%)` }), t.name, () => setTheme(key), key === choice ? 'on' : '']));
};
addEventListener('click', closeMenu);
// Only page scrolling closes it: text fields also scroll when they lose focus.
addEventListener('scroll', e => { if (e.target === document) closeMenu(); }, true);

/* ---------- notifications ---------- */
function toast({ title, text = '', glyph = 'info', color = '#9283ff', onclick }) {
  const box = $('toasts');
  while (box.children.length >= 4) box.firstChild.remove();
  const close = el('button', { type: 'button', className: 'ghost', title: 'Dismiss', ariaLabel: 'Dismiss' }, icon('x'));
  const bar = el('u');
  const node = el('div', { className: 'toast', style: `--c:${color}` }, chip(glyph, color),
    el('div', {}, el('b', { textContent: title, dir: 'auto' }), el('small', { textContent: text })), close, bar);
  close.onclick = e => { e.stopPropagation(); node.remove(); };
  if (onclick) { node.style.cursor = 'pointer'; node.onclick = () => { node.remove(); onclick(); }; }
  bar.onanimationend = () => node.remove();
  if (matchMedia('(prefers-reduced-motion: reduce)').matches) setTimeout(() => node.remove(), 4500);
  box.append(node);
}
const fail = text => toast({ title: 'That did not work', text, glyph: 'warn', color: '#ff6b7d' });

/* ---------- what happened to a file ---------- */
let library = '';
function categoryOf(path) {
  if (!library || !path.toLowerCase().startsWith(library.toLowerCase())) return null;
  const first = path.slice(library.length).split(/[\\/]/).filter(Boolean)[0];
  return COLORS[first] ? first : null;
}
function story(e) {
  const to = e.to || '';
  const category = categoryOf(to);
  if (e.kind === 'Empty') return { glyph: 'trash', color: '#83909C', label: 'Empty folder', text: 'Removed empty folder' };
  if (e.kind === 'Duplicate') return { glyph: 'Duplicates', color: COLORS.Duplicates, label: 'Duplicate', text: 'Identical copy set aside' };
  if (e.kind === 'Watched') return { glyph: 'check', color: '#35A862', label: 'Watched', text: 'Moved to Videos/Watched' };
  const name = category || (e.kind === 'Game' ? 'Games' : e.kind === 'App' ? 'Apps' : e.kind === 'Folder' ? 'Folders' : 'Other');
  return { glyph: name, color: COLORS[name], label: e.kind, text: category ? 'Moved to ' + category : to };
}

function eventRow(e, meta) {
  const s = story(e);
  return el('div', { className: 'row', title: e.to ? `${e.from}\n→ ${e.to}` : e.from }, chip(s.glyph, s.color),
    el('div', {}, el('b', { textContent: fileName(e.from), dir: 'auto' }), el('small', { textContent: e.to || e.from, dir: 'auto' })),
    el('div', { className: 'meta' }, el('span', { className: 'badge', style: `--c:${s.color}`, textContent: s.label }),
      meta ? el('div', { textContent: meta }) : null));
}

/* ---------- home ---------- */
function home(state) {
  library = state.library;
  const drives = Object.entries(state.drives).sort((a, b) => a[0].localeCompare(b[0]));
  const max = Math.max(1, ...drives.map(d => d[1]));
  const inUse = root => state.library.toLowerCase().startsWith(root.toLowerCase());
  $('library').textContent = state.library;
  $('library').classList.toggle('long', state.library.length > 24);
  const top = drives.find(d => d[1] === max);
  $('why').textContent = !top ? 'No videos found yet.'
    : inUse(top[0]) ? `${top[0]} holds the most videos` : 'You chose this folder in Settings';
  $('drives').replaceChildren(...drives.map(([root, n]) => el('div', { className: 'drive' + (inUse(root) ? ' best' : '') },
    icon('drive'), el('span', { textContent: root }), el('small', { textContent: plural(n, 'video') }),
    el('div', { className: 'meter' }, el('i', { style: `width:${100 * n / max}%` })))));

  const all = Object.entries(state.folders);
  const filled = all.filter(f => f[1] > 0).sort((a, b) => b[1] - a[1]);
  const most = Math.log1p(Math.max(1, ...filled.map(f => f[1])));
  if (filled.length) {
    $('shelf').replaceChildren(...filled.map(([name, n], i) => {
      const spine = el('button', { className: 'spine plain' + (i === filled.length - 1 && i > 2 ? ' tilt' : ''), title: `${name}: ${plural(n, 'item')}`,
        style: `--c:${COLORS[name] || COLORS.Other};--h:${Math.round(108 + 96 * Math.log1p(n) / most)}px` },
        el('em', { textContent: count(n) }), el('span', { textContent: name }), icon(name));
      spine.onclick = () => location.hash = folderLink(name);
      return spine;
    }));
  } else {
    $('shelf').replaceChildren(...all.slice(0, 14).map(([name], i) =>
      el('button', { className: 'spine ghost plain', disabled: true, style: `--h:${[168, 132, 190, 150, 120, 176, 142][i % 7]}px` },
        el('em'), el('span', { textContent: name }), icon(name))));
  }
  $('shelfnote').textContent = filled.length ? '' : 'The shelf is empty. Each folder gets a place here once it holds a file.';

  $('folders').replaceChildren(...all.map(([name, n]) => {
    const card = el('button', { className: 'folder plain' + (n ? ' full' : ''), style: `--c:${COLORS[name] || COLORS.Other}` },
      el('span', { className: 'back' }), el('span', { className: 'sheet' }), el('span', { className: 'sheet' }),
      el('span', { className: 'front' }, icon(name), el('b', { textContent: name }), el('small', { textContent: plural(n, 'item') })));
    card.onclick = () => location.hash = folderLink(name);
    return card;
  }));
}

function planned(state) {
  $('count').textContent = `Planned changes (${count(state.plan.length)}${state.plan.length === 5000 ? '+' : ''})`;
  if (!state.plan.length) return empty($('plan'), 'check', 'Nothing to move', 'Everything is already in its place.');
  $('plan').replaceChildren(...state.plan.slice(0, 500).map(m => eventRow(m)));
  if (state.plan.length > 500) $('plan').append(el('p', { textContent: `Showing the first 500 of ${count(state.plan.length)}.` }));
}

/* ---------- activity ---------- */
let log = [];
function activity() {
  const words = $('logfilter').value.toLowerCase();
  const list = log.filter(e => !words || `${e.from} ${e.to} ${e.kind}`.toLowerCase().includes(words));
  if (!list.length) return empty($('log'), 'activity', words ? 'No matching activity' : 'No activity yet',
    words ? 'Try another word.' : 'Moves show up here as soon as cspro sorts something.');
  let day = '';
  $('log').replaceChildren(...list.flatMap(e => {
    const when = new Date(e.time);
    const date = when.toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric' });
    const row = eventRow(e, when.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit' }));
    if (date === day) return [row];
    day = date;
    return [el('h3', { className: 'day', textContent: date }), row];
  }));
}
$('logfilter').oninput = activity;

/* ---------- state ---------- */
let lastSeen = null;
function announce(entries) {
  const newest = entries[0]?.time || '';
  if (lastSeen !== null) {
    const fresh = entries.filter(e => e.time > lastSeen && e.kind !== 'Empty');
    room?.sorted(fresh.map(e => story(e).glyph));
    fresh.slice(0, 3).forEach(e => { const s = story(e); toast({ title: fileName(e.from), text: s.text, glyph: s.glyph, color: s.color, onclick: () => location.hash = 'activity' }); });
    if (fresh.length > 3) toast({ title: `${fresh.length - 3} more files`, text: 'See Activity', glyph: 'list', onclick: () => location.hash = 'activity' });
  }
  if (newest > (lastSeen || '')) lastSeen = newest;
  else lastSeen ??= '';
}

function render(state) {
  log = state.log;
  home(state);
  room?.update({
    folders: state.folders, games: state.games, enabled: state.config.enabled, planCount: state.plan.length,
    plan: state.plan.slice(0, 14).map(e => story(e).glyph),
  });
  planned(state);
  activity();
  announce(state.log);
  const config = state.config;
  theme(config.theme);
  $('toasts').className = config.corner;
  $('status').textContent = config.enabled
    ? `Organizing is on. New files are moved after ${plural(config.delayMinutes, 'minute')}.`
    : 'Organizing is off. Check the preview, then turn it on.';
  $('statetext').textContent = config.enabled ? 'Organizing is on' : 'Organizing is off';
  const hudState = $('hudstate');
  if (hudState) { hudState.lastChild.textContent = $('statetext').textContent; hudState.classList.toggle('live', config.enabled); }
  $('state').classList.toggle('live', config.enabled);
  $('power').replaceChildren(icon(config.enabled ? 'pause' : 'bolt'), config.enabled ? 'Pause' : 'Turn on');
  $('power').onclick = async () => {
    if (config.enabled) {
      if (await call('pause')) toast({ title: 'Organizing paused', glyph: 'pause' });
    } else if (await ask({ title: `Turn on organizing and apply ${plural(state.plan.length, 'planned change')} now?`, ok: 'Turn on', glyph: 'bolt' })) {
      if (await call('apply')) toast({ title: 'Organizing is on', glyph: 'check', color: '#35A862' });
    }
  };
  for (const [id, key] of [['sorted', 'sorted'], ['duplicates', 'duplicates'], ['watched', 'watched'], ['games-count', 'games']]) $(id).textContent = count(state[key]);
  if (!dirty) {
    for (const key of ['library', 'extra', 'excluded', 'delayMinutes', 'corner']) form.elements[key].value = config[key];
    for (const key of ['autostart', 'cleanEmpty', 'wholeDrives']) form.elements[key].checked = config[key];
  }
}

/* ---------- library folders ---------- */
const folderLink = path => '#folder=' + encodeURIComponent(path);
const currentFolder = () => decodeURIComponent(location.hash.split('=')[1] || '');

async function openFile(path) {
  try {
    const response = await post('open', path);
    if (!response.ok) fail('It may have been moved, or no app can open this type.');
  } catch { fail(GONE); }
}

const headings = (...names) => el('div', { className: 'head' }, ...names.map((text, i) => el('span', { textContent: text, style: i > 1 ? 'text-align:right' : '' })));

async function browse() {
  const path = currentFolder();
  const parts = path.split('/');
  $('title').textContent = parts.at(-1);
  $('crumbs').replaceChildren(...[['Home', '#home'], ...parts.slice(0, -1).map((p, i) => [p, folderLink(parts.slice(0, i + 1).join('/'))])]
    .flatMap(([text, href]) => [el('a', { textContent: text, href }), ' / ']), parts.at(-1));
  $('up').onclick = () => location.hash = parts.length > 1 ? folderLink(parts.slice(0, -1).join('/')) : '#home';
  $('explorer').onclick = () => openFile(path);
  $('note').textContent = '';
  loading($('items'));
  let list;
  try {
    list = await (await post('list', path)).json();
  } catch {
    return empty($('items'), 'warn', 'cspro is not running', 'Open the app again.');
  }
  if (path !== currentFolder()) return;
  const by = $('order').value;
  if (by !== 'name') list.items.sort((a, b) => b.folder - a.folder || (by === 'size' ? b.size - a.size : b.modified.localeCompare(a.modified)));
  if (!list.items.length) return empty($('items'), parts[0], 'This folder is empty', 'Files appear here after cspro sorts them.');
  $('items').replaceChildren(headings('', 'Name', 'Size', 'Changed'), ...list.items.map(item => {
    const row = el('button', { className: 'item plain' }, fileChip(item.name, item.folder),
      el('b', { textContent: item.name.replace(/\.(lnk|url)$/i, ''), dir: 'auto' }),
      el('small', { textContent: item.folder ? '' : size(item.size) }),
      el('small', { textContent: new Date(item.modified).toLocaleDateString('en-US') }));
    const child = path + '/' + item.name;
    row.onclick = () => item.folder ? location.hash = folderLink(child) : openFile(child);
    return row;
  }));
  if (list.more) $('note').textContent = 'Showing the first 2,000 items. Use "Show in file manager" to see the rest.';
}

/* ---------- search and insights ---------- */
let index = [], kind = '';

function files(box, list, title, hint) {
  if (!list.length) return empty(box, 'search', title, hint);
  box.replaceChildren(...list.map(f => {
    const parts = f.name.split('/');
    const row = el('button', { className: 'item plain', title: f.name }, fileChip(f.name),
      el('b', { textContent: parts.pop(), dir: 'auto' }),
      el('small', { textContent: size(f.size) }), el('small', { textContent: new Date(f.modified).toLocaleDateString('en-US') }));
    row.onclick = () => openFile(f.name);
    return row;
  }));
}

function search() {
  const words = $('q').value.toLowerCase().split(' ').filter(Boolean);
  const active = words.length || kind;
  const hits = active ? index.filter(f => (!kind || f.name.startsWith(kind + '/')) && words.every(w => f.name.toLowerCase().includes(w))) : [];
  $('found').textContent = active ? `${plural(hits.length, 'match').replace('matchs', 'matches')}` + (hits.length > 200 ? ', showing 200' : '') : `${plural(index.length, 'file')} in the library`;
  files($('results'), hits.slice(0, 200), active ? 'No file matches' : 'Find any file in your library', active ? 'Try a shorter word or another filter.' : 'Type a name, or pick a kind above.');
}

$('chips').replaceChildren(...['', 'Videos', 'Music', 'Pictures', 'Documents', 'Archives', 'Installers'].map(name => {
  const button = el('button', { className: name ? '' : 'sel' }, icon(name || 'list'), name || 'All');
  button.onclick = () => {
    kind = name;
    for (const other of $('chips').children) other.classList.toggle('sel', other === button);
    search();
  };
  return button;
}));

function insights() {
  const totals = {};
  for (const f of index) { const k = f.name.split('/')[0]; totals[k] = (totals[k] || 0) + f.size; }
  const list = Object.entries(totals).sort((a, b) => b[1] - a[1]);
  const sum = index.reduce((n, f) => n + f.size, 0);
  $('total').textContent = `${plural(index.length, 'file')} in your library`;
  let at = 0;
  const rings = list.map(([name, bytes]) => {
    const part = 100 * bytes / (sum || 1);
    const ring = `<circle cx="60" cy="60" r="48" fill="none" stroke="${COLORS[name] || COLORS.Other}" stroke-width="17" pathLength="100" stroke-dasharray="${Math.max(0, part - .6)} 100" stroke-dashoffset="${-at}"/>`;
    at += part;
    return ring;
  }).join('');
  $('donut').innerHTML = `<svg viewBox="0 0 120 120" role="img" aria-label="Space used by folder"><circle cx="60" cy="60" r="48" fill="none" style="stroke:var(--surface-2)" stroke-width="17"/>${rings}</svg>`;
  $('donut').append(el('div', {}, el('b', { className: 'display', textContent: size(sum) }), el('small', { textContent: 'used' })));
  if (!list.length) empty($('bars'), 'insights', 'Nothing to measure yet', 'Space per folder shows here once files are sorted.');
  else $('bars').replaceChildren(...list.map(([name, bytes]) => el('div', { className: 'bar', style: `--c:${COLORS[name] || COLORS.Other}` },
    chip(name, COLORS[name] || COLORS.Other), el('b', { textContent: name }),
    el('div', { className: 'track' }, el('i', { style: `width:${100 * bytes / (list[0][1] || 1)}%` })),
    el('small', { textContent: size(bytes) }))));
  files($('largest'), [...index].sort((a, b) => b.size - a.size).slice(0, 8), 'No files yet');
  files($('newest'), [...index].sort((a, b) => b.modified.localeCompare(a.modified)).slice(0, 8), 'No files yet');
}

async function loadIndex() {
  try { index = (await (await post('index')).json()).items; }
  catch { return offline(); }
  search();
  insights();
}

/* ---------- tidy ---------- */
const minis = n => Array.from({ length: Math.min(n, 36) }, () => el('i'));
function tally() {
  const boxes = [...$('tiles').querySelectorAll('input')];
  const chosen = boxes.filter(b => b.checked).length;
  $('before').textContent = boxes.length;
  $('after').textContent = boxes.length - chosen;
  $('minisbefore').replaceChildren(...minis(boxes.length));
  $('minisafter').replaceChildren(...minis(boxes.length - chosen));
  $('gather').lastChild.textContent = `Move ${plural(chosen, 'folder')}`;
  $('gather').disabled = !chosen;
}

async function loose() {
  let list;
  try { list = await (await post('loose')).json(); }
  catch { return offline(); }
  $('tiles').replaceChildren(...list.map(f => {
    const box = el('input', { type: 'checkbox', checked: !f.fragile, value: f.name, onchange: tally });
    return el('label', { className: f.fragile ? 'tile fragile' : 'tile' }, chip(f.fragile ? 'warn' : 'folder', f.fragile ? '#ff9f2e' : '#e2a33a'),
      el('b', { textContent: f.name, dir: 'auto' }), box,
      el('small', { textContent: f.fragile ? 'Has programs or projects. Moving may break them.' : 'No programs or projects found' }));
  }));
  tally();
  if (!list.length) empty($('tiles'), 'sparkles', 'Your drive is tidy', 'There are no loose folders to move.');
}

$('gather').onclick = async () => {
  const chosen = [...$('tiles').querySelectorAll('input:checked')].map(b => b.value);
  if (await call('gather', chosen)) toast({ title: `Moved ${plural(chosen.length, 'folder')}`, text: 'You can undo this in Activity', glyph: 'Folders', color: COLORS.Folders });
  loose();
};

/* ---------- this pc ---------- */
let cwd = '', clip = null;

async function pc(op, path = cwd, arg = '') {
  try {
    const response = await post('pc', JSON.stringify([op, path, arg]));
    if (!response.ok) { fail(await response.text()); return false; }
    return op === 'list' ? await response.json() : true;
  } catch { fail(GONE); return false; }
}

async function go(path) {
  const list = await pc('list', path);
  if (!list) return;
  cwd = path;
  $('pcpath').value = path;
  for (const id of ['mkdir', 'mkfile']) $(id).disabled = !path;
  $('paste').disabled = !path || !clip;
  if (!list.items.length) return empty($('pcitems'), 'folder', 'This folder is empty', 'Add a folder or a file with the buttons above.');
  $('pcitems').replaceChildren(headings('', 'Name', 'Size', path ? 'Changed' : ''), ...list.items.map(f => {
    const row = el('button', { className: 'item plain' }, path ? fileChip(f.name, f.folder) : chip('drive', '#5872D6'),
      el('b', { textContent: leaf(f.name), dir: 'auto' }),
      el('small', { textContent: f.folder && path ? '' : size(f.size) }),
      el('small', { textContent: path ? new Date(f.modified).toLocaleDateString('en-US') : 'used' }));
    const more = el('button', { className: 'ghost square', title: 'More actions', ariaLabel: 'More actions', hidden: !path }, icon('more'));
    const line = el('div', { className: 'pcrow' }, row, more);
    row.onclick = () => f.folder ? go(f.name) : pc('open', f.name);
    line.oncontextmenu = more.onclick = e => { e.preventDefault(); e.stopPropagation(); if (path) fileMenu(e, f); };
    return line;
  }));
  if (list.more) $('pcitems').append(el('p', { textContent: 'Only the first 3,000 items are shown.' }));
  filterPc();
}

const act = async (...args) => { const done = await pc(...args); await go(cwd); return done; };
const note = (title, name, glyph) => toast({ title, text: name, glyph });

function fileMenu(e, f) {
  const hold = (op, word) => { clip = { op, path: f.name }; $('paste').disabled = false; note(word, leaf(f.name), op === 'copy' ? 'copy' : 'cut'); };
  popup(e.clientX, e.clientY, [
    [icon('open'), 'Open', () => f.folder ? go(f.name) : pc('open', f.name)],
    null,
    [icon('copy'), 'Copy', () => hold('copy', 'Ready to paste a copy')],
    [icon('cut'), 'Cut', () => hold('move', 'Ready to move')],
    [icon('link'), 'Copy path', () => navigator.clipboard.writeText(f.name).then(() => note('Path copied', f.name, 'link'))],
    [icon('rename'), 'Rename', async () => {
      const name = await ask({ title: `Rename ${leaf(f.name)}`, value: leaf(f.name), ok: 'Rename', glyph: 'rename' });
      if (name && await act('rename', f.name, name)) note('Renamed', name, 'rename');
    }],
    null,
    [icon('trash'), 'Delete', async () => {
      if (await ask({ title: `Send “${leaf(f.name)}” to the Recycle Bin?`, ok: 'Delete', glyph: 'trash', danger: true }) && await act('delete', f.name))
        note('Sent to the Recycle Bin', leaf(f.name), 'trash');
    }, 'bad'],
  ]);
}

const filterer = (input, box, selector) => () => {
  for (const child of $(box).querySelectorAll(selector)) child.hidden = !child.textContent.toLowerCase().includes(input.value.toLowerCase());
};
function addFilter(box, selector, hint) {
  const input = el('input', { type: 'search', placeholder: hint, ariaLabel: hint });
  $(box).before(el('label', { className: 'filter field' }, icon('search'), input));
  return input.oninput = filterer(input, box, selector);
}
const filterPc = addFilter('pcitems', '.pcrow', 'Filter this folder');
const filterGames = addFilter('shelfgames', '.game', 'Find a game');

/* ---------- games ---------- */
async function games() {
  loading($('shelfgames'));
  let list;
  try { list = await (await post('games')).json(); }
  catch { return offline(); }
  if (!list.length) return empty($('shelfgames'), 'Games', 'No games found yet', 'Install a Steam or Epic game, or put a game shortcut on the desktop.');
  $('shelfgames').replaceChildren(...list.map(g => {
    const hue = [...g.name].reduce((n, ch) => (n * 31 + ch.charCodeAt(0)) % 360, 7);
    const card = el('button', { className: 'game plain', style: `--hue:${hue}` }, icon('Games'));
    if (g.id) card.append(el('img', { src: `/cover?id=${g.id}&t=${token}`, alt: '', onerror() { this.remove(); } }));
    card.append(el('span', { textContent: g.name, dir: 'auto' }), el('div', { className: 'play' }, icon('open')));
    card.onclick = () => { pc('open', g.path); toast({ title: g.name, text: 'Starting the game', glyph: 'Games', color: COLORS.Games }); };
    return card;
  }));
  filterGames();
}

/* ---------- dialog ---------- */
function ask({ title, value, ok = 'OK', glyph = 'info', danger = false }) {
  return new Promise(done => {
    const input = el('input', { value: value ?? '', hidden: value === undefined, ariaLabel: title, dir: 'auto' });
    const no = el('button', { textContent: 'Cancel' }), yes = el('button', { textContent: ok, className: danger ? 'danger' : 'primary' });
    const box = el('dialog', {}, chip(glyph, danger ? '#ff6b7d' : '#9283ff'), el('h3', { textContent: title }), input, el('div', { className: 'actions' }, no, yes));
    let result = null;
    no.onclick = () => box.close();
    yes.onclick = () => { result = value === undefined ? true : input.value.trim(); box.close(); };
    input.onkeydown = e => { if (e.key === 'Enter') { e.preventDefault(); yes.click(); } };
    box.onclose = () => { box.remove(); done(result); };
    document.body.append(box);
    box.showModal();
    if (value !== undefined) input.select();
  });
}

/* ---------- sort picker ---------- */
{
  const select = $('order');
  const head = el('button', { type: 'button' }), drop = el('div', { className: 'drop', hidden: true });
  const sync = () => head.replaceChildren(select.selectedOptions[0].text);
  head.onclick = e => {
    e.stopPropagation();
    drop.replaceChildren(...[...select.options].map(option => {
      const item = el('button', { type: 'button', textContent: option.text, className: option.selected ? 'sel' : '' });
      item.onclick = () => { select.value = option.value; sync(); select.dispatchEvent(new Event('change')); };
      return item;
    }));
    drop.hidden = !drop.hidden;
  };
  addEventListener('click', () => drop.hidden = true);
  select.hidden = true;
  select.after(el('div', { className: 'pick' }, head, drop));
  sync();
}

/* ---------- navigation and wiring ---------- */
function show() {
  const id = location.hash.slice(1).split('=')[0] || (room ? '' : 'home');
  closeMenu();
  document.body.classList.toggle('open', !!id);
  room?.panel(id || null);
  if (id === 'settings') graphicsPanel();
  if (id === 'tidy') loose();
  if (id === 'search' || id === 'insights') loadIndex();
  if (id === 'folder') browse();
  if (id === 'pc') go(cwd);
  if (id === 'games') games();
  scrollTo(0, 0);
  document.querySelectorAll('section').forEach(s => s.classList.toggle('on', s.id === id));
  document.querySelectorAll('.side a').forEach(a => a.classList.toggle('on', a.hash === '#' + (id === 'folder' ? 'home' : id)));
}
onhashchange = show;

document.querySelectorAll('[data-call]').forEach(b => b.onclick = async () => {
  const name = b.dataset.call;
  const before = log[0]?.time;
  if (!await call(name)) return;
  if (name === 'sort' && log[0]?.time === before) toast({ title: 'Nothing new to sort', glyph: 'check', color: '#35A862' });
  if (name === 'undo') toast({ title: 'Last run undone', text: 'Organizing is paused', glyph: 'undo' });
  if (name === 'apply') toast({ title: 'Organizing is on', glyph: 'check', color: '#35A862' });
});
form.onsubmit = async event => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form));
  data.delayMinutes = Number(data.delayMinutes) || 5;
  for (const key of ['autostart', 'cleanEmpty', 'wholeDrives']) data[key] = form.elements[key].checked;
  dirty = false;
  if (await call('settings', data)) toast({ title: 'Settings saved', glyph: 'check', color: '#35A862' });
};
$('testtoast').onclick = async () => {
  try {
    const corner = form.elements.corner.value;
    $('toasts').className = corner;
    const where = await (await post('testtoast', JSON.stringify([corner]))).text();
    toast({ title: 'holiday-video.mp4', text: where === 'windows' ? 'Sent to your desktop too' : 'Moved to Videos', glyph: 'Videos', color: COLORS.Videos });
  } catch { fail(GONE); }
};
$('browse').onclick = async () => {
  const path = await (await post('browse')).text();
  if (path) { form.elements.library.value = path; dirty = true; }
};
$('quit').onclick = async () => {
  await post('quit');
  empty(document.body, 'power', 'cspro has stopped', 'You can close this window.');
};
$('pcup').onclick = () => {
  let up = cwd.replace(/[\\/]+$/, '').replace(/[^\\/]*$/, '');
  if (up.length > 3) up = up.replace(/[\\/]$/, '');
  go(up === cwd ? '' : up);
};
$('pcpath').onkeydown = e => { if (e.key === 'Enter') go($('pcpath').value); };
for (const [id, title, glyph] of [['mkdir', 'Folder name', 'folderplus'], ['mkfile', 'File name, e.g. note.txt', 'fileplus']])
  $(id).onclick = async () => {
    const name = await ask({ title, value: '', ok: 'Create', glyph });
    if (name && await act(id, cwd, name)) note('Created', name, glyph);
  };
$('paste').onclick = async () => {
  const { op, path } = clip;
  if (op === 'move') clip = null;
  $('paste').disabled = true;
  if (await act(op, path, cwd)) note(op === 'move' ? 'Moved' : 'Copied', leaf(path), 'paste');
};
$('refresh').onclick = browse;
$('order').onchange = browse;
$('q').oninput = search;
onkeydown = e => {
  if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') { e.preventDefault(); location.hash = 'search'; $('q').focus(); }
};
$('csv').onclick = () => {
  const text = [['Time', 'From', 'To', 'Action'], ...log.map(e => [e.time, e.from, e.to, e.kind])]
    .map(r => r.map(c => `"${String(c).replaceAll('"', '""')}"`).join(',')).join('\r\n');
  const link = el('a', { href: URL.createObjectURL(new Blob(['\ufeff' + text], { type: 'text/csv' })), download: 'cspro-activity.csv' });
  link.click();
};
addEventListener('contextmenu', e => e.preventDefault());
addEventListener('wheel', e => { if (e.ctrlKey) e.preventDefault(); }, { passive: false });
addEventListener('keydown', e => {
  if (e.key === 'Escape') closeMenu();
  if ((e.ctrlKey || e.metaKey) && ['+', '-', '=', '0'].includes(e.key)) e.preventDefault();
  if (location.hash !== '#pc' || e.target.matches('input,textarea') || document.querySelector('dialog')) return;
  if (e.key === 'Backspace') { e.preventDefault(); $('pcup').click(); }
  if (e.key === 'F5') { e.preventDefault(); go(cwd); }
  if (e.ctrlKey && e.key.toLowerCase() === 'v' && !$('paste').disabled) $('paste').click();
});

/* ---------- the house ---------- */
function enter(id) {
  if (id === 'power') {
    const on = $('state').classList.contains('live');
    return popup(innerWidth / 2 - 105, innerHeight / 2 - 80, [
      [icon(on ? 'pause' : 'bolt'), on ? 'Pause organizing' : 'Turn on organizing', () => $('power').click()],
      [icon('sparkles'), 'Sort now', () => document.querySelector('[data-call=sort]').click()],
      [icon('list'), 'See waiting files', () => enter('plan')],
    ]);
  }
  if (id === 'plan') {
    location.hash = 'home';
    const details = $('plan').closest('details');
    details.open = true;
    return setTimeout(() => details.scrollIntoView({ behavior: 'smooth', block: 'start' }), 350);
  }
  location.hash = id.startsWith('folder:') ? folderLink(id.slice(7)) : id;
}
try {
  room = window.Room?.init({
    canvas: document.querySelector('#world canvas'), labels: $('labels'), icons: ICONS, colors: COLORS, pick: enter,
    hud: { prompt: $('prompt'), meter: $('meter') }, onLevel: level => { graphicsPanel(); toast({ title: 'Graphics lowered to ' + level, text: 'To keep walking smooth', glyph: 'pc' }); },
  }) || null;
} catch (error) {
  console.warn('3D view is not available', error);
}
const close = () => { if (location.hash && location.hash !== '#') location.hash = ''; };
if (room) {
  document.body.classList.add('world');
  room.theme(document.documentElement.dataset.theme);
  // every page gets a way back into the house
  for (const header of document.querySelectorAll('section>header')) {
    const x = el('button', { type: 'button', className: 'ghost square back-home', title: 'Back to the house (Esc)', ariaLabel: 'Back to the house' }, icon('x'));
    x.onclick = close;
    header.append(x);
  }
  $('gearbtn').onclick = () => location.hash = 'settings';
  $('mapbtn').onclick = openMap;
  addEventListener('keydown', e => {
    if (document.querySelector('dialog[open]')) return;
    if (e.key === 'Escape') { if (!$('menu').hidden) closeMenu(); else close(); }
    else if (e.code === 'KeyM' && !e.ctrlKey && !e.target.matches('input,textarea') && !document.body.classList.contains('open')) openMap();
  });
  setTimeout(() => $('hint').classList.add('faded'), 12000);
} else $('world').remove();

// The floor plan: click a thing to walk to it.
function openMap() {
  if (document.querySelector('dialog[open]')) return;
  const NS = 'http://www.w3.org/2000/svg';
  const me = room.where();
  const svg = document.createElementNS(NS, 'svg');
  svg.setAttribute('viewBox', '-9.6 -7.6 19.2 15.2');
  svg.innerHTML = Room.rooms.map(r => `<rect x="${r.x}" y="${r.z}" width="${r.w}" height="${r.d}" class="area"/><text x="${r.x + r.w * (r.name === 'Hall' ? .5 : .45)}" y="${r.z + r.d * (r.name === 'Hall' ? .9 : .78)}">${r.name}</text>`).join('')
    + Room.walls.map(([a, b, c, d]) => `<line x1="${a}" y1="${b}" x2="${c}" y2="${d}"/>`).join('')
    + `<path class="you" d="M0 -.45 .3 .3 0 .15 -.3 .3Z" transform="translate(${me.x} ${me.z}) rotate(${-me.yaw * 180 / Math.PI})"/>`;
  const box = el('dialog', { id: 'map' });
  const spots = el('div', { className: 'spots' });
  for (const tool of room.tools()) {
    const x = Math.max(-7.9, Math.min(7.9, tool.x)), z = Math.max(-6.4, Math.min(6.4, tool.z));
    const button = el('button', { type: 'button', title: tool.title, style: `--c:${tool.color};left:${(x + 9.6) / 19.2 * 100}%;top:${(z + 7.6) / 15.2 * 100}%` },
      el('i'), el('span', { textContent: tool.title }));
    button.onclick = () => { box.close(); room.goto(tool.id); };
    spots.append(button);
  }
  const done = el('button', { type: 'button', textContent: 'Close' });
  done.onclick = () => box.close();
  box.append(el('h3', { textContent: 'Where do you want to go?' }), el('div', { className: 'plan' }, svg, spots), el('div', { className: 'actions' }, done));
  box.onclose = () => box.remove();
  document.body.append(box);
  box.showModal();
}

/* ---------- settings tabs and graphics ---------- */
function tab(name) {
  $('settings').dataset.tab = name;
  for (const b of document.querySelectorAll('.tabs button')) b.setAttribute('aria-selected', b.dataset.tab === name);
}
for (const b of document.querySelectorAll('.tabs button')) b.onclick = () => tab(b.dataset.tab);

function graphicsPanel() {
  if (!room) return;
  const g = room.graphics();
  const set = patch => { room.set(patch); graphicsPanel(); };
  const choice = (title, hint, value, options, key) => el('div', { className: 'choice' }, el('span', {}, el('b', { textContent: title }), el('small', { textContent: hint })),
    el('div', { className: 'segment', role: 'group', ariaLabel: title }, ...options.map(([v, label]) => {
      const button = el('button', { type: 'button', textContent: label, ariaPressed: String(v === value) });
      button.onclick = () => set({ [key]: v });
      return button;
    })));
  const slider = (title, value, min, max, step, show, key, scale = 1) => {
    const out = el('em', { textContent: show(value) });
    const input = el('input', { type: 'range', min, max, step, value: value * scale, ariaLabel: title });
    input.oninput = () => out.textContent = show(input.value / scale);
    input.onchange = () => set({ [key]: input.value / scale });
    return el('label', { className: 'choice' }, el('span', {}, el('b', { textContent: title }), out), input);
  };
  const toggle = (title, hint, key) => {
    const input = el('input', { type: 'checkbox', checked: !!g[key] });
    input.onchange = () => set({ [key]: input.checked });
    return el('label', { className: 'switch' }, el('span', {}, el('b', { textContent: title }), el('small', { textContent: hint })), input);
  };
  $('graphics').replaceChildren(
    el('h3', { textContent: 'Graphics' }),
    choice('Quality', g.preset === 'auto' ? `Auto picked ${g.level} for this computer.` : g.preset === 'low' ? 'For old or weak computers.' : 'Choose Low if walking stutters.', g.preset,
      [['auto', 'Auto'], ['low', 'Low'], ['medium', 'Medium'], ['high', 'High'], ['ultra', 'Ultra']], 'preset'),
    slider('Sharpness', g.scale, 50, 200, 10, v => Math.round(v * 100) + '%', 'scale', 100),
    choice('Shadows', 'The heaviest effect.', g.shadows, [[0, 'Off'], [1024, 'Soft'], [2048, 'Crisp'], [4096, 'Finest']], 'shadows'),
    choice('Frame limit', 'Lower saves power.', g.fps, [[30, '30'], [60, '60'], [0, 'None']], 'fps'),
    toggle('Extra details', 'Rounded furniture, small objects and moving screens.', 'details'),
    el('h3', { textContent: 'Controls', className: 'day' }),
    slider('Field of view', g.fov, 55, 95, 1, v => Math.round(v) + '°', 'fov'),
    slider('Look speed', g.speed, 40, 200, 10, v => Math.round(v * 100) + '%', 'speed', 100),
    toggle('Head bob', 'A small step motion while walking. Turn off if it bothers you.', 'bob'),
    toggle('Game-style mouse', 'Click the floor to capture the mouse. Esc releases it.', 'lock'),
    toggle('Show frame rate', 'In the bottom corner of the house.', 'meter'),
  );
}
graphicsPanel();
tab(room ? 'graphics' : 'look');
if (!room) document.querySelector('.tabs [data-tab=graphics]').hidden = true;

show();
call('state');
let seenState = '';
setInterval(async () => {
  if (!['', '#', '#home', '#activity'].includes(location.hash) || document.hidden) return;
  try {
    const text = await (await post('state')).text();
    if (text !== seenState) { seenState = text; render(JSON.parse(text)); }
  } catch {}
}, 1000);
</script>
</body>
</html>
""";
}
