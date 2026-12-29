// The workshop: a 3D room where every tool is a part of cspro.
// Rebuild room.js after editing:  npx esbuild web/room.src.js --bundle --minify --format=iife --outfile=web/room.js
import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/examples/jsm/geometries/RoundedBoxGeometry.js';

const PALETTES = {
  aurora:    { wall: '#34336b', wall2: '#2a2959', floor: '#6a4a63', floor2: '#5d4058', wood: '#9a6b55', dark: '#1b1c36', metal: '#8e93b8', accent: '#9283ff', accent2: '#3fd9e6', rug: '#4b3fa8', sky: '#c9c6ff', ground: '#2a2440', hemi: 1.5, sun: 1.7, lamp: 14 },
  paper:     { wall: '#f1ece2', wall2: '#e4ded1', floor: '#d3ac7e', floor2: '#c99f70', wood: '#b98558', dark: '#3a4560', metal: '#aeb6c6', accent: '#2d55dd', accent2: '#0d857d', rug: '#8fb1e8', sky: '#ffffff', ground: '#c8b89c', hemi: 1.8, sun: 1.6, lamp: 3 },
  blueprint: { wall: '#12397c', wall2: '#103470', floor: '#0e2f68', floor2: '#0d2b60', wood: '#1a4a94', dark: '#0a2455', metal: '#2b62ad', accent: '#ffd45c', accent2: '#86e2ff', rug: '#1b4f9e', sky: '#cfe2ff', ground: '#123a7a', hemi: 2.3, sun: 0.7, lamp: 2, edges: '#cfe4ff' },
  arcade:    { wall: '#3a1f78', wall2: '#2e1862', floor: '#241552', floor2: '#4a2a8c', wood: '#7b3fb8', dark: '#120a2c', metal: '#8f7ad0', accent: '#ff62b0', accent2: '#5cf2c2', rug: '#ff62b0', sky: '#ffd0f0', ground: '#2b1b61', hemi: 1.5, sun: 1.4, lamp: 18, checker: true },
  graphite:  { wall: '#2b2e33', wall2: '#24272b', floor: '#3a3d42', floor2: '#35383d', wood: '#6b625a', dark: '#141517', metal: '#8c939d', accent: '#5bd6a8', accent2: '#5bd6a8', rug: '#26463c', sky: '#e8ecf0', ground: '#1a1c1f', hemi: 1.6, sun: 1.6, lamp: 7 },
};

const reduced = matchMedia('(prefers-reduced-motion: reduce)');
const ease = t => t < .5 ? 4 * t * t * t : 1 - (-2 * t + 2) ** 3 / 2;

function init({ canvas, labels, icons, colors, pick }) {
  let renderer;
  try {
    renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true });
  } catch {
    return null;
  }
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.autoUpdate = false;
  renderer.setPixelRatio(Math.min(devicePixelRatio, 2));

  const camera = new THREE.PerspectiveCamera(36, 1, .1, 80);
  let scene, P, spots = [], books = [], parcels = [], flights = [], robot, clockHands, dynamic, screens = {};
  let themeName = 'aurora', data = { folders: {}, plan: [], planCount: 0, enabled: false, games: 0 };
  let page = 'home', hover = null, width = 1, height = 1;
  const look = { yaw: 0, pitch: 0, zoom: 1, px: 0, py: 0 };
  const view = { pos: new THREE.Vector3(0, 5, 13), target: new THREE.Vector3(0, 1.7, -.6), shift: 0 };
  let tween = null, dirty = true, last = 0, running = false;

  /* ---------- building blocks ---------- */
  const cache = new Map();
  function mat(color, extra = {}) {
    const key = color + JSON.stringify(extra);
    if (!cache.has(key)) cache.set(key, new THREE.MeshStandardMaterial({ color, roughness: .72, metalness: .05, ...extra }));
    return cache.get(key);
  }
  const lineMats = new Map();
  function solid(geometry, material, parent, x = 0, y = 0, z = 0, outline = true) {
    const mesh = new THREE.Mesh(geometry, material);
    mesh.position.set(x, y, z);
    mesh.castShadow = mesh.receiveShadow = true;
    parent.add(mesh);
    if (P.edges && outline) {
      if (!lineMats.has(P.edges)) lineMats.set(P.edges, new THREE.LineBasicMaterial({ color: P.edges, transparent: true, opacity: .55 }));
      mesh.add(new THREE.LineSegments(new THREE.EdgesGeometry(geometry, 35), lineMats.get(P.edges)));
    }
    return mesh;
  }
  const box = (parent, w, h, d, color, x, y, z, r = .04, extra) =>
    solid(r ? new RoundedBoxGeometry(w, h, d, 2, Math.min(r, w / 2.1, h / 2.1, d / 2.1)) : new THREE.BoxGeometry(w, h, d), mat(color, extra), parent, x, y, z);
  const cyl = (parent, top, bottom, h, color, x, y, z, extra, seg = 24) =>
    solid(new THREE.CylinderGeometry(top, bottom, h, seg), mat(color, extra), parent, x, y, z);
  const ball = (parent, r, color, x, y, z, extra) => solid(new THREE.SphereGeometry(r, 24, 16), mat(color, extra), parent, x, y, z, false);
  const group = (parent, x = 0, y = 0, z = 0, turn = 0) => {
    const g = new THREE.Group();
    g.position.set(x, y, z);
    g.rotation.y = turn;
    parent.add(g);
    return g;
  };
  function texture(w, h, draw) {
    const c = document.createElement('canvas');
    c.width = w; c.height = h;
    const ctx = c.getContext('2d');
    draw(ctx, w, h);
    const t = new THREE.CanvasTexture(c);
    t.colorSpace = THREE.SRGBColorSpace;
    t.anisotropy = 4;
    return t;
  }
  function panel(parent, w, h, tex, x, y, z, glow = false) {
    const material = glow ? new THREE.MeshBasicMaterial({ map: tex, transparent: true }) : new THREE.MeshStandardMaterial({ map: tex, transparent: true, roughness: .9 });
    const mesh = new THREE.Mesh(new THREE.PlaneGeometry(w, h), material);
    mesh.position.set(x, y, z);
    parent.add(mesh);
    return mesh;
  }
  function glyph(ctx, name, x, y, size, color) {
    const [soft, line] = icons[name] || icons.file;
    ctx.save();
    ctx.translate(x - size / 2, y - size / 2);
    ctx.scale(size / 24, size / 24);
    if (soft) { ctx.globalAlpha = .28; ctx.fillStyle = color; ctx.fill(new Path2D(soft)); ctx.globalAlpha = 1; }
    ctx.strokeStyle = color; ctx.lineWidth = 1.8; ctx.lineCap = ctx.lineJoin = 'round';
    ctx.stroke(new Path2D(line));
    ctx.restore();
  }

  // A clickable tool: its meshes, the floating tag above it, and where the camera goes.
  function spot(id, g, { title, icon, color, anchor, from, at, distance }) {
    const tag = document.createElement('button');
    tag.type = 'button';
    tag.className = 'tag';
    tag.style.setProperty('--c', color);
    tag.innerHTML = `<i><svg viewBox="0 0 24 24" class="i">${icons[icon][0] ? `<path class="soft" d="${icons[icon][0]}"/>` : ''}<path d="${icons[icon][1]}"/></svg></i><span><b></b><small></small></span>`;
    tag.querySelector('b').textContent = title;
    labels.append(tag);
    const s = { id, g, tag, anchor: new THREE.Vector3(...anchor), target: new THREE.Vector3(...at), dir: new THREE.Vector3(...from).normalize(), distance, lift: 0, baseY: g.position.y };
    tag.onclick = () => choose(s);
    tag.onmouseenter = tag.onfocus = () => setHover({ spot: s });
    tag.onmouseleave = tag.onblur = () => setHover(null);
    g.traverse(o => o.userData.spot = s);
    spots.push(s);
    return s;
  }

  /* ---------- the room ---------- */
  function shell() {
    const planks = texture(1024, 768, (c, w, h) => {
      if (P.checker) {
        for (let x = 0; x < 12; x++) for (let y = 0; y < 9; y++) { c.fillStyle = (x + y) % 2 ? P.floor2 : P.floor; c.fillRect(x * w / 12, y * h / 9, w / 12 + 1, h / 9 + 1); }
        return;
      }
      for (let y = 0, row = 0; y < h; y += 64, row++) {
        for (let x = -((row * 137) % 260); x < w; x += 260) {
          c.fillStyle = (row + Math.round(x / 260)) % 2 ? P.floor : P.floor2;
          c.fillRect(x, y, 258, 62);
        }
      }
      if (P.edges) { c.strokeStyle = '#ffffff30'; for (let x = 0; x <= w; x += 64) { c.beginPath(); c.moveTo(x, 0); c.lineTo(x, h); c.stroke(); } for (let y = 0; y <= h; y += 64) { c.beginPath(); c.moveTo(0, y); c.lineTo(w, y); c.stroke(); } }
    });
    const floor = new THREE.Mesh(new THREE.BoxGeometry(12.6, .4, 9), [mat(P.wall2), mat(P.wall2), new THREE.MeshStandardMaterial({ map: planks, roughness: .8 }), mat(P.wall2), mat(P.wood), mat(P.wall2)]);
    floor.position.set(0, -.2, .2);
    floor.receiveShadow = true;
    scene.add(floor);
    box(scene, 12.6, 5.4, .3, P.wall, 0, 2.7, -4.3, 0);
    box(scene, .3, 5.4, 6.2, P.wall2, -6.15, 2.7, -1.2, 0);
    box(scene, .3, 5.4, 6.2, P.wall2, 6.15, 2.7, -1.2, 0);
    for (const [w, d, x, z] of [[12, .08, 0, -4.11], [.08, 6, -5.96, -1.2], [.08, 6, 5.96, -1.2]]) box(scene, w, .22, d, P.wood, x, .11, z, 0);

    const rug = new THREE.Mesh(new THREE.CircleGeometry(2.3, 48), mat(P.rug, { roughness: 1 }));
    rug.rotation.x = -Math.PI / 2;
    rug.position.set(0, .012, .7);
    rug.scale.y = .68;
    rug.receiveShadow = true;
    scene.add(rug);
    const ring = new THREE.Mesh(new THREE.RingGeometry(1.85, 1.98, 48), mat(P.sky, { roughness: 1, transparent: true, opacity: .35 }));
    ring.rotation.x = -Math.PI / 2;
    ring.position.set(0, .016, .7);
    ring.scale.y = .68;
    scene.add(ring);

    // window showing the sky at the current hour
    const hour = new Date().getHours();
    const day = hour >= 7 && hour < 18;
    const sky = texture(256, 220, (c, w, h) => {
      const g = c.createLinearGradient(0, 0, 0, h);
      g.addColorStop(0, day ? '#5fa8f5' : '#0a1038'); g.addColorStop(1, day ? '#cfe9ff' : '#3a2f7a');
      c.fillStyle = g; c.fillRect(0, 0, w, h);
      c.fillStyle = day ? '#ffe27a' : '#f4f1ff';
      c.beginPath(); c.arc(188, 56, 24, 0, 7); c.fill();
      if (!day) { c.fillStyle = '#0f1644'; c.beginPath(); c.arc(177, 48, 21, 0, 7); c.fill(); c.fillStyle = '#fff'; for (let i = 0; i < 40; i++) c.fillRect((i * 97) % 256, (i * 53) % 130, 2, 2); }
      c.fillStyle = day ? '#6fbf7a' : '#161a45';
      c.beginPath(); c.moveTo(0, h); c.lineTo(0, 170); c.quadraticCurveTo(70, 120, 130, 172); c.quadraticCurveTo(200, 140, 256, 165); c.lineTo(256, h); c.fill();
    });
    const win = group(scene, 2.35, 3.35, -4.12);
    box(win, 2.06, 1.66, .08, P.wood, 0, 0, 0);
    panel(win, 1.86, 1.46, sky, 0, 0, .05, true);
    box(win, .06, 1.46, .05, P.wood, 0, 0, .075, 0);
    box(win, 1.86, .06, .05, P.wood, 0, 0, .075, 0);
    box(win, 2.3, .09, .24, P.wood, 0, -.87, .08);

    // hanging lamp
    cyl(scene, .012, .012, 1.3, P.dark, .5, 5.1, -1);
    cyl(scene, .14, .44, .34, P.accent, .5, 4.35, -1);
    ball(scene, .13, '#fff3c4', .5, 4.17, -1, { emissive: '#ffd978', emissiveIntensity: 1.6 });
    const lamp = new THREE.PointLight('#ffd9a0', P.lamp, 11, 1.6);
    lamp.position.set(.5, 3.9, -.8);
    scene.add(lamp);

    // a plant, because every workshop has one
    const plant = group(scene, 5.3, 0, -3.5);
    cyl(plant, .28, .2, .5, P.accent2, 0, .25, 0);
    for (let i = 0; i < 9; i++) {
      const leaf = ball(plant, .2, i % 2 ? '#3fae6a' : '#2f9158', Math.cos(i * 2.4) * .22, .68 + i * .07, Math.sin(i * 2.4) * .2);
      leaf.scale.set(1, .55, .7);
      leaf.rotation.set(i * .4, i * 2.4, .5);
    }
  }

  function bookcase() {
    const g = group(scene, -1.25, 0, -3.72);
    box(g, .12, 3.55, .66, P.wood, -2.02, 1.78, 0);
    box(g, .12, 3.55, .66, P.wood, 2.02, 1.78, 0);
    box(g, 4.16, 3.55, .06, P.dark, 0, 1.78, -.31, 0);
    for (const y of [.18, 1.28, 2.38, 3.49]) box(g, 4.04, .11, .66, P.wood, 0, y, 0, .02);
    spot('home-list', g, { title: 'Library', icon: 'folder', color: P.accent, anchor: [-2.55, 3.75, -3.4], from: [0, .12, 1], at: [-1.25, 1.85, -3.6], distance: 7.2 });
  }

  function arcade() {
    const g = group(scene, -4.75, 0, -2.75, .55);
    box(g, 1.15, 1.2, 1, P.accent, 0, .6, 0, .08);
    box(g, 1.15, 1.25, .6, P.accent, 0, 1.82, -.2, .08);
    box(g, 1.2, .14, .62, P.dark, 0, 1.24, .3).rotation.x = .18;
    box(g, 1.2, .42, .72, P.accent2, 0, 2.66, -.14, .08);
    const screen = texture(256, 200, (c, w, h) => {
      c.fillStyle = '#0b0620'; c.fillRect(0, 0, w, h);
      const px = (rows, x, y, s, color) => { c.fillStyle = color; rows.forEach((r, j) => [...r].forEach((v, i) => v === '1' && c.fillRect(x + i * s, y + j * s, s, s))); };
      const alien = ['00100000100', '00010001000', '00111111100', '01101110110', '11111111111', '10111111101', '10100000101', '00011011000'];
      for (let i = 0; i < 3; i++) px(alien, 28 + i * 74, 34, 5, ['#5cf2c2', '#ff62b0', '#ffd45c'][i]);
      px(['0001000', '0011100', '1111111'], 104, 146, 7, '#fff');
      c.fillStyle = '#fff'; c.fillRect(126, 100, 4, 22);
    });
    panel(g, .9, .7, screen, 0, 1.86, .105, true);
    const marquee = texture(256, 90, (c, w, h) => {
      c.fillStyle = '#120a2c'; c.fillRect(0, 0, w, h);
      c.font = '800 52px Bricolage, sans-serif'; c.textAlign = 'center'; c.textBaseline = 'middle'; c.fillStyle = '#fff';
      c.fillText('GAMES', w / 2, h / 2 + 3);
    });
    panel(g, 1, .32, marquee, 0, 2.66, .225, true);
    cyl(g, .025, .025, .2, P.metal, -.25, 1.4, .35);
    ball(g, .085, '#ff4d6d', -.25, 1.52, .35);
    for (const [i, col] of ['#ffd45c', '#5cf2c2', '#86a8ff'].entries()) cyl(g, .065, .065, .05, col, .08 + i * .19, 1.33, .36 - i % 2 * .07);
    screens.games = spot('games', g, { title: 'Games', icon: 'Games', color: '#a557e8', anchor: [-4.75, 3.25, -2.6], from: [.55, .15, 1], at: [-4.75, 1.6, -2.7], distance: 5 });
  }

  function cleaning() {
    const g = group(scene, -4.55, 0, .15, .35);
    const broom = group(g, -.55, 0, -.35);
    broom.rotation.z = -.14;
    cyl(broom, .035, .035, 2.1, P.wood, 0, 1.45, 0);
    box(broom, .5, .16, .2, P.accent2, 0, .42, 0);
    for (let i = 0; i < 9; i++) box(broom, .045, .34, .14, '#e3b65a', -.2 + i * .05, .18, 0, .01).rotation.z = (i - 4) * .045;
    const card = ['#c99763', '#b98756', '#d4a572'];
    for (const [i, [w, h, x, y, z, t]] of [[.82, .6, .2, .3, 0, .1], [.66, .5, .26, .86, .02, -.22], [.55, .44, .85, .22, .45, .5]].entries()) {
      const b = box(g, w, h, w * .82, card[i], x, y, z, .025);
      b.rotation.y = t;
      box(b, .11, .012, w * .84, '#e9d7b4', 0, h / 2 + .004, 0, 0);
    }
    cyl(g, .26, .19, .42, P.metal, -.55, .21, .5, { metalness: .5, roughness: .4 });
    spot('tidy', g, { title: 'Tidy drive', icon: 'tidy', color: '#e2a33a', anchor: [-4.45, -.05, 1.05], from: [.6, .45, 1], at: [-4.5, .85, .1], distance: 5 });
  }

  function desk() {
    const g = group(scene, 2.55, 0, -3.32);
    box(g, 2.95, .14, 1.15, P.wood, 0, 1.12, 0);
    for (const x of [-1.32, 1.32]) for (const z of [-.42, .42]) box(g, .11, 1.06, .11, P.dark, x, .53, z, .02);
    box(g, .8, .7, .95, P.wall2, .95, .68, 0);
    box(g, .26, .04, .04, P.metal, .95, .82, .5);
    // chair
    box(g, .75, .12, .72, P.accent, -.45, .68, 1.02, .06);
    box(g, .72, .8, .12, P.accent, -.45, 1.18, 1.38, .08);
    cyl(g, .05, .05, .55, P.metal, -.45, .36, 1.05);
    cyl(g, .34, .34, .06, P.dark, -.45, .07, 1.05);

    const pc = group(g, -.42, 1.19, -.2);
    box(pc, .5, .05, .3, P.metal, 0, .025, 0);
    box(pc, .1, .26, .06, P.metal, 0, .17, -.04);
    box(pc, 1.32, .84, .08, P.dark, 0, .7, 0);
    const screen = texture(384, 240, (c, w, h) => {
      const gr = c.createLinearGradient(0, 0, w, h); gr.addColorStop(0, '#2b2580'); gr.addColorStop(1, '#0f6f8a');
      c.fillStyle = gr; c.fillRect(0, 0, w, h);
      Object.values(colors).slice(0, 8).forEach((col, i) => {
        const x = 32 + (i % 4) * 86, y = 46 + Math.floor(i / 4) * 80;
        c.fillStyle = col; c.beginPath(); c.roundRect(x, y - 8, 28, 16, 6); c.fill(); c.beginPath(); c.roundRect(x, y, 62, 46, 8); c.fill();
      });
      c.fillStyle = '#0008'; c.fillRect(0, h - 26, w, 26);
    });
    panel(pc, 1.22, .74, screen, 0, .7, .045, true);
    box(g, .8, .045, .28, P.metal, -.42, 1.215, .33, .015);
    box(g, .15, .06, .22, P.metal, .17, 1.22, .34, .03);
    spot('pc', pc, { title: 'This PC', icon: 'pc', color: '#3b86f0', anchor: [1.85, 2.55, -3.4], from: [0, .2, 1], at: [2.15, 1.85, -3.45], distance: 3.8 });

    const glass = group(g, .72, 1.19, .12, -.3);
    cyl(glass, .2, .24, .07, P.dark, 0, .035, 0);
    const lens = group(glass, 0, .52, 0);
    lens.rotation.z = -.35;
    solid(new THREE.TorusGeometry(.3, .055, 14, 40), mat('#d8b25a', { metalness: .7, roughness: .3 }), lens, 0, 0, 0, false);
    solid(new THREE.CircleGeometry(.28, 40), mat('#bfe9ff', { transparent: true, opacity: .38, roughness: .05, side: THREE.DoubleSide }), lens, 0, 0, 0, false);
    cyl(lens, .05, .062, .4, P.wood, 0, -.54, 0);
    spot('search', glass, { title: 'Search', icon: 'search', color: '#14a98b', anchor: [3.1, .55, -2.7], from: [0, .25, 1], at: [3.27, 1.65, -3.2], distance: 3.2 });

    // mug and desk lamp
    cyl(g, .09, .08, .2, '#f4f1ff', 1.22, 1.29, .25);
    cyl(g, .13, .13, .04, P.dark, -1.24, 1.21, -.25);
    cyl(g, .022, .022, .62, P.metal, -1.24, 1.52, -.25);
    const shade = cyl(g, .08, .17, .22, P.accent2, -1.14, 1.87, -.18);
    shade.rotation.z = .6;
  }

  function insights() {
    const g = group(scene, 4.75, 2.85, -4.08);
    box(g, 1.86, 1.42, .07, P.metal, 0, 0, 0);
    screens.board = panel(g, 1.74, 1.3, chartTexture(), 0, 0, .045);
    box(g, .7, .06, .12, P.metal, 0, -.77, .07);
    box(g, .2, .05, .06, '#ef5350', -.12, -.72, .09);
    box(g, .2, .05, .06, '#3b86f0', .16, -.72, .09);
    spot('insights', g, { title: 'Insights', icon: 'insights', color: '#ec4f8b', anchor: [4.75, 3.9, -3.9], from: [-.1, .05, 1], at: [4.75, 2.8, -4], distance: 3.8 });
  }

  function chartTexture() {
    return texture(512, 384, (c, w, h) => {
      c.fillStyle = '#fbfcff'; c.fillRect(0, 0, w, h);
      const list = Object.entries(data.folders).filter(f => f[1] > 0).sort((a, b) => b[1] - a[1]);
      const sum = list.reduce((n, f) => n + f[1], 0);
      let at = -Math.PI / 2;
      for (const [name, n] of sum ? list : [['', 1]]) {
        const next = at + Math.PI * 2 * n / (sum || 1);
        c.beginPath(); c.moveTo(150, 170); c.arc(150, 170, 112, at, next); c.closePath();
        c.fillStyle = colors[name] || '#d9deea'; c.fill();
        c.strokeStyle = '#fbfcff'; c.lineWidth = 4; c.stroke();
        at = next;
      }
      c.fillStyle = '#fbfcff'; c.beginPath(); c.arc(150, 170, 54, 0, 7); c.fill();
      c.fillStyle = '#17213b'; c.textAlign = 'center'; c.textBaseline = 'middle'; c.font = '800 44px Bricolage, sans-serif';
      c.fillText(String(sum), 150, 172);
      list.slice(0, 5).forEach(([name, n], i) => {
        const y = 74 + i * 48;
        c.fillStyle = colors[name]; c.beginPath(); c.roundRect(290, y, Math.max(14, 180 * n / list[0][1]), 22, 7); c.fill();
      });
      c.fillStyle = '#8b94ad'; c.fillRect(40, 330, 432, 4);
    });
  }

  function clock() {
    const g = group(scene, -1.25, 4.45, -4.08);
    cyl(g, .55, .55, .1, P.wood, 0, 0, 0, {}, 40).rotation.x = Math.PI / 2;
    const face = texture(256, 256, c => {
      c.fillStyle = '#fbfcff'; c.beginPath(); c.arc(128, 128, 126, 0, 7); c.fill();
      c.translate(128, 128); c.fillStyle = '#17213b';
      for (let i = 0; i < 12; i++) { c.fillRect(-3, -112, i % 3 ? 4 : 8, i % 3 ? 14 : 24); c.rotate(Math.PI / 6); }
    });
    panel(g, .96, .96, face, 0, 0, .056);
    const hand = (len, wide, color, z) => {
      const pivot = group(g, 0, 0, z);
      box(pivot, wide, len, .012, color, 0, len / 2 - .05, 0, 0);
      return pivot;
    };
    clockHands = [hand(.27, .045, '#17213b', .07), hand(.4, .032, '#17213b', .083), hand(.43, .014, '#ef5350', .096)];
    ball(g, .04, P.accent, 0, 0, .1);
    spot('activity', g, { title: 'Activity', icon: 'activity', color: '#f0654a', anchor: [.1, 4.45, -3.9], from: [0, -.05, 1], at: [-1.25, 4.4, -4], distance: 3.4 });
  }

  function workbench() {
    const g = group(scene, 4.75, 0, -1.25, -.62);
    box(g, 1.85, .14, .85, P.wood, 0, 1, 0);
    for (const x of [-.82, .82]) for (const z of [-.3, .3]) box(g, .1, .94, .1, P.metal, x, .47, z, .02);
    box(g, 1.7, .06, .7, P.dark, 0, .34, 0);
    const kit = group(g, .25, 1.07, .08, .12);
    box(kit, .9, .38, .46, '#e0453f', 0, .19, 0, .05);
    box(kit, .92, .12, .48, '#c63a35', 0, .43, 0, .05);
    box(kit, .08, .16, .08, P.metal, -.2, .55, 0);
    box(kit, .08, .16, .08, P.metal, .2, .55, 0);
    box(kit, .5, .07, .09, P.metal, 0, .65, 0, .03);
    box(kit, .12, .1, .04, '#ffd45c', 0, .36, .25, .01);
    // pegboard with tools
    box(g, .09, 2.5, .09, P.metal, -.85, 1.25, -.4, .02);
    box(g, .09, 2.5, .09, P.metal, .85, 1.25, -.4, .02);
    box(g, 1.85, 1.1, .08, P.wall, 0, 2.02, -.4);
    const steel = { metalness: .65, roughness: .32 };
    const hammer = group(g, -.55, 2.05, -.31);
    box(hammer, .07, .6, .06, P.wood, 0, -.08, 0);
    box(hammer, .32, .13, .1, P.metal, 0, .27, 0, .03, steel);
    const wrench = group(g, -.12, 2.03, -.31);
    box(wrench, .08, .55, .05, P.metal, 0, -.04, 0, .02, steel);
    for (const y of [.29, -.35]) solid(new THREE.TorusGeometry(.095, .038, 10, 24, Math.PI * 1.55), mat(P.metal, steel), wrench, 0, y, 0, false).rotation.z = y > 0 ? Math.PI * .72 : -Math.PI * .28;
    const driver = group(g, .25, 2.03, -.31);
    box(driver, .12, .27, .1, P.accent2, 0, .18, 0, .05);
    cyl(driver, .022, .022, .4, P.metal, 0, -.15, 0, steel);
    const saw = group(g, .63, 2.05, -.31);
    box(saw, .24, .2, .06, P.accent, 0, .22, 0, .06);
    box(saw, .15, .55, .015, P.metal, 0, -.14, 0, .005, steel);
    spot('settings', g, { title: 'Settings', icon: 'settings', color: '#6b86a8', anchor: [4.75, -.05, -.75], from: [-.6, .28, 1], at: [4.7, 1.55, -1.3], distance: 4.6 });
  }

  function sorter() {
    const g = group(scene, 1.15, 0, .55, -.25);
    const body = group(g, 0, 0, 0);
    cyl(body, .14, .14, .16, P.dark, -.34, .15, 0).rotation.z = Math.PI / 2;
    cyl(body, .14, .14, .16, P.dark, .34, .15, 0).rotation.z = Math.PI / 2;
    box(body, .68, .62, .5, '#eef1fb', 0, .55, 0, .17);
    box(body, .3, .2, .03, P.accent, 0, .56, .26, .02);
    box(body, .82, .56, .56, '#eef1fb', 0, 1.2, 0, .2);
    cyl(body, .018, .018, .22, P.metal, 0, 1.57, 0);
    const bulb = ball(body, .065, '#888', 0, 1.71, 0);
    for (const x of [-.44, .44]) box(body, .12, .4, .16, P.metal, x, .6, .02, .06).rotation.z = x < 0 ? -.18 : .18;
    const face = panel(body, .62, .36, faceTexture(), 0, 1.2, .287, true);
    robot = { g, body, bulb, face, home: g.position.clone() };
    screens.robot = spot('power', g, { title: 'Sorter', icon: 'bolt', color: '#35a862', anchor: [1.15, -.12, 1.15], from: [-.2, .3, 1], at: [1.15, .9, .55], distance: 4 });
  }

  function faceTexture() {
    return texture(248, 144, (c, w, h) => {
      c.fillStyle = '#10142b'; c.beginPath(); c.roundRect(0, 0, w, h, 40); c.fill();
      c.strokeStyle = c.fillStyle = data.enabled ? '#4fdca4' : '#8b94ad';
      c.lineWidth = 12; c.lineCap = 'round';
      for (const x of [76, 172]) {
        c.beginPath();
        if (data.enabled) { c.arc(x, 66, 19, 0, 7); c.fill(); }
        else { c.moveTo(x - 22, 70); c.quadraticCurveTo(x, 84, x + 22, 70); c.stroke(); }
      }
      c.beginPath(); c.lineWidth = 8;
      c.moveTo(102, 108); c.quadraticCurveTo(124, data.enabled ? 126 : 108, 146, 108); c.stroke();
    });
  }

  /* ---------- the parts that follow your files ---------- */
  function contents() {
    if (dynamic) {
      dynamic.traverse(o => { o.geometry?.dispose(); if (o.material?.map?.isTexture) { o.material.map.dispose(); o.material.dispose(); } });
      scene.remove(dynamic);
    }
    dynamic = group(scene);
    books = []; parcels = [];
    const list = Object.entries(data.folders);
    const most = Math.log1p(Math.max(1, ...list.map(f => f[1])));
    list.slice(0, 18).forEach(([name, n], i) => {
      const row = Math.floor(i / 6), col = i % 6;
      const h = .62 + .34 * Math.log1p(n) / most;
      const w = n ? .46 + .14 * Math.log1p(n) / most : .42;
      const color = colors[name] || colors.Other;
      const g = group(dynamic, -1.25 - 1.6 + col * .64, [2.43, 1.33, .23][row] + .005, -3.62);
      const body = box(g, w, h, .46, color, 0, h / 2, 0, .035, n ? {} : { transparent: true, opacity: .4 });
      body.castShadow = n > 0;
      const spine = texture(128, 256, (c, tw, th) => {
        c.fillStyle = '#ffffffe8'; c.beginPath(); c.roundRect(12, 18, tw - 24, th - 96, 14); c.fill();
        c.save(); c.translate(tw / 2, (th - 96) / 2 + 18); c.rotate(-Math.PI / 2);
        c.fillStyle = '#17213b'; c.textAlign = 'center'; c.textBaseline = 'middle';
        let size = 34; do { c.font = `700 ${size--}px Instrument, "Segoe UI", sans-serif`; } while (c.measureText(name).width > th - 116 && size > 12);
        c.fillText(name, 0, 0); c.restore();
        glyph(c, name, tw / 2, th - 40, 52, '#fff');
      });
      panel(g, w * .82, h * .92, spine, 0, h / 2, .232);
      const book = { name, n, g, z: g.position.z, color, top: new THREE.Vector3(g.position.x, g.position.y + h + .18, -3.3) };
      g.traverse(o => o.userData.book = book);
      books.push(book);
    });

    const waiting = data.plan.slice(0, 14);
    waiting.forEach((name, i) => {
      const level = i < 8 ? 0 : i < 12 ? 1 : 2;
      const k = i < 8 ? i : i < 12 ? i - 8 : i - 12;
      const x = level === 0 ? -2.35 + (k % 4) * .46 : level === 1 ? -2.12 + (k % 2) * .5 + .2 * Math.floor(k / 2) : -1.75 + k * .42;
      const z = level === 0 ? .75 + Math.floor(k / 4) * .48 : .98;
      const g = group(dynamic, x, .19 + level * .36, z, ((i * 37) % 11 - 5) * .06);
      box(g, .38, .34, .38, '#d2a06a', 0, 0, 0, .025);
      box(g, .39, .1, .39, colors[name] || colors.Other, 0, .02, 0, .012);
      g.userData.parcel = true;
      g.traverse(o => o.userData.plan = true);
      parcels.push(g);
    });
    spots.find(s => s.id === 'plan')?.tag.remove();
    spots = spots.filter(s => s.id !== 'plan');
    if (data.planCount) {
      const pile = group(dynamic);
      for (const p of parcels) pile.attach(p);
      spot('plan', pile, { title: 'Waiting', icon: 'list', color: '#e2a33a', anchor: [-1.65, -.12, 1.65], from: [0, .5, 1], at: [-1.6, .4, .9], distance: 4.4 });
    }
    screens.board.material.map.dispose();
    screens.board.material.map = chartTexture();
    robot.face.material.map.dispose();
    robot.face.material.map = faceTexture();
    robot.bulb.material = mat(data.enabled ? '#4fdca4' : '#8b94ad', { emissive: data.enabled ? '#2fbf86' : '#000', emissiveIntensity: 1.3 });
    tags();
  }

  function tags() {
    const files = Object.values(data.folders).reduce((a, b) => a + b, 0);
    const say = {
      'home-list': `${files.toLocaleString('en-US')} item${files === 1 ? '' : 's'}`,
      games: data.games ? `${data.games} filed` : 'Play',
      tidy: 'Loose folders', pc: 'Your files', search: 'Find a file', insights: 'Space used', activity: 'What moved',
      settings: 'Themes and folders', power: data.enabled ? 'On. Click to pause' : 'Off. Click to turn on',
      plan: `${data.planCount.toLocaleString('en-US')} file${data.planCount === 1 ? '' : 's'} to sort`,
    };
    for (const s of spots) s.tag.querySelector('small').textContent = say[s.id];
  }

  function build() {
    labels.replaceChildren();
    if (scene) scene.traverse(o => { o.geometry?.dispose(); for (const m of [o.material].flat()) m?.map?.dispose(); });
    cache.clear();
    P = PALETTES[themeName] || PALETTES.aurora;
    scene = new THREE.Scene();
    spots = []; books = []; parcels = []; flights = []; dynamic = null; screens = {}; hover = null;
    scene.add(new THREE.HemisphereLight(P.sky, P.ground, P.hemi));
    const sun = new THREE.DirectionalLight('#fff4e6', P.sun);
    sun.position.set(4, 9, 7);
    sun.castShadow = true;
    sun.shadow.mapSize.set(2048, 2048);
    sun.shadow.radius = 4;
    sun.shadow.bias = -.0004;
    sun.shadow.normalBias = .02;
    Object.assign(sun.shadow.camera, { left: -9, right: 9, top: 9, bottom: -9, near: 1, far: 30 });
    scene.add(sun);
    const bubble = document.createElement('div');
    bubble.className = 'bubble';
    bubble.hidden = true;
    labels.append(bubble);
    screens.bubble = bubble;
    shell(); bookcase(); arcade(); cleaning(); desk(); insights(); clock(); workbench(); sorter();
    contents();
    wake();
  }

  /* ---------- camera ---------- */
  // Where the camera wants to be for the current page.
  function goal() {
    const id = page.startsWith('folder') || page === 'home' ? (page === 'home' ? null : 'home-list') : page;
    const s = spots.find(x => x.id === id);
    const aspect = width / height;
    if (!s) {
      const fit = Math.max(1, 1.34 / aspect);
      const target = new THREE.Vector3(0, 1.8, -.9);
      const distance = 13.2 * fit * look.zoom;
      const yaw = look.yaw + look.px * .045, pitch = .24 + look.pitch - look.py * .025;
      return { target, pos: new THREE.Vector3(Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)).multiplyScalar(distance).add(target), shift: 0 };
    }
    // On a page, the tool sits in the strip left of the panel.
    const strip = width > 900 ? Math.min(width - 720, Math.max(260, width - 940)) : 0;
    const narrow = strip ? Math.max(1, .62 * height / strip) : Math.max(1, 1 / aspect);
    return { target: s.target.clone(), pos: s.dir.clone().multiplyScalar(s.distance * Math.min(narrow, 2)).add(s.target), shift: strip ? width / 2 - strip / 2 : 0 };
  }

  function fly(ms = 850) {
    const to = goal();
    if (reduced.matches) ms = 0;
    tween = { from: { pos: view.pos.clone(), target: view.target.clone(), shift: view.shift }, to, start: performance.now(), ms };
    wake();
  }

  function focus(next) {
    if (next === page) return;
    page = next;
    setHover(null);
    labels.hidden = page !== 'home';
    fly();
  }

  function choose(s) {
    if (s.id === 'power' || s.id === 'plan' || s.id === 'home-list') return pick(s.id);
    pick(s.id);
  }

  /* ---------- pointer ---------- */
  const ray = new THREE.Raycaster(), mouse = new THREE.Vector2();
  function under(e) {
    const r = canvas.getBoundingClientRect();
    mouse.set((e.clientX - r.left) / r.width * 2 - 1, -(e.clientY - r.top) / r.height * 2 + 1);
    ray.setFromCamera(mouse, camera);
    for (const hit of ray.intersectObjects(scene.children, true)) {
      if (hit.object.isLineSegments) continue;
      const d = hit.object.userData;
      if (d.book) return { book: d.book };
      if (d.plan) return { spot: spots.find(s => s.id === 'plan') };
      if (d.spot) return { spot: d.spot };
      return null;
    }
    return null;
  }

  function setHover(next) {
    if (hover?.spot === next?.spot && hover?.book === next?.book) return;
    hover?.spot?.tag.classList.remove('on');
    hover = next;
    next?.spot?.tag.classList.add('on');
    canvas.style.cursor = next ? 'pointer' : 'grab';
    const bubble = screens.bubble;
    bubble.hidden = !next?.book;
    if (next?.book) bubble.textContent = `${next.book.name}: ${next.book.n.toLocaleString('en-US')} item${next.book.n === 1 ? '' : 's'}`;
    wake();
  }

  let drag = null;
  canvas.addEventListener('pointerdown', e => { if (page === 'home') { drag = { x: e.clientX, y: e.clientY, yaw: look.yaw, pitch: look.pitch, moved: false }; canvas.setPointerCapture(e.pointerId); } });
  canvas.addEventListener('pointermove', e => {
    if (page !== 'home') return;
    const r = canvas.getBoundingClientRect();
    look.px = (e.clientX - r.left) / r.width - .5;
    look.py = (e.clientY - r.top) / r.height - .5;
    if (drag) {
      const dx = e.clientX - drag.x, dy = e.clientY - drag.y;
      if (Math.abs(dx) + Math.abs(dy) > 6) drag.moved = true;
      if (drag.moved) {
        look.yaw = Math.max(-.42, Math.min(.42, drag.yaw - dx * .0032));
        look.pitch = Math.max(-.14, Math.min(.3, drag.pitch + dy * .0022));
      }
    } else setHover(under(e));
    wake();
  });
  canvas.addEventListener('pointerup', e => {
    const was = drag;
    drag = null;
    if (!was || was.moved) return;
    const hit = under(e);
    if (hit?.book) pick('folder:' + hit.book.name);
    else if (hit?.spot) choose(hit.spot);
  });
  canvas.addEventListener('pointercancel', () => drag = null);
  canvas.addEventListener('pointerleave', () => { look.px = look.py = 0; setHover(null); wake(); });
  canvas.addEventListener('dblclick', () => { look.yaw = look.pitch = 0; look.zoom = 1; wake(); });
  canvas.addEventListener('wheel', e => {
    if (page !== 'home' || e.ctrlKey) return;
    look.zoom = Math.max(.72, Math.min(1.12, look.zoom * (1 + Math.sign(e.deltaY) * .06)));
    wake();
  }, { passive: true });

  /* ---------- sorting show ---------- */
  // Parcels fly from the pile to their binder while the sorter hops.
  function sorted(categories) {
    if (reduced.matches || document.hidden || page !== 'home') return;
    categories.slice(0, 8).forEach((name, i) => {
      const book = books.find(b => b.name === name);
      if (!book) return;
      const g = group(scene, -1.8 + i * .1, .5, 1);
      box(g, .32, .29, .32, '#d2a06a', 0, 0, 0, .025);
      box(g, .33, .09, .33, book.color, 0, .02, 0, .012);
      flights.push({ g, from: g.position.clone(), to: book.top.clone(), start: performance.now() + i * 170, book });
    });
    wake();
  }

  /* ---------- loop ---------- */
  function frame(now) {
    if (!running) return;
    const moving = tween || flights.length || drag;
    // Idle life runs at half rate; on other pages the picture simply stays still.
    if (!moving && now - last < 30) return requestAnimationFrame(frame);
    last = now;
    let busy = !!moving;

    const want = goal();
    if (tween) {
      const t = tween.ms ? Math.min(1, (now - tween.start) / tween.ms) : 1, k = ease(t);
      view.pos.lerpVectors(tween.from.pos, want.pos, k);
      view.target.lerpVectors(tween.from.target, want.target, k);
      view.shift = tween.from.shift + (want.shift - tween.from.shift) * k;
      if (t === 1) tween = null;
    } else {
      busy ||= view.pos.distanceTo(want.pos) > .004;
      view.pos.lerp(want.pos, .12);
      view.target.lerp(want.target, .12);
      view.shift += (want.shift - view.shift) * .12;
    }
    camera.position.copy(view.pos);
    camera.lookAt(view.target);
    if (Math.abs(view.shift) > 1) camera.setViewOffset(width, height, view.shift, 0, width, height);
    else camera.clearViewOffset();

    const alive = page === 'home' && !reduced.matches;
    for (const s of spots) {
      const goalLift = hover?.spot === s ? 1 : 0;
      if (Math.abs(goalLift - s.lift) > .01) { s.lift += (goalLift - s.lift) * .22; busy = true; }
      if (s.id !== 'power') s.g.position.y = s.baseY + s.lift * .09;
    }
    for (const b of books) {
      const z = b.z + (hover?.book === b ? .2 : 0);
      if (Math.abs(z - b.g.position.z) > .002) { b.g.position.z += (z - b.g.position.z) * .25; busy = true; }
    }
    if (alive) {
      robot.body.position.y = data.enabled ? Math.abs(Math.sin(now / 420)) * .035 : Math.sin(now / 1100) * .008;
      robot.body.rotation.y = Math.sin(now / 1600) * (data.enabled ? .16 : .04);
    }
    const d = new Date();
    clockHands[0].rotation.z = -(d.getHours() % 12 + d.getMinutes() / 60) * Math.PI / 6;
    clockHands[1].rotation.z = -(d.getMinutes() + d.getSeconds() / 60) * Math.PI / 30;
    clockHands[2].rotation.z = -d.getSeconds() * Math.PI / 30;

    flights = flights.filter(f => {
      const t = Math.min(1, Math.max(0, (now - f.start) / 900)), k = ease(t);
      f.g.position.lerpVectors(f.from, f.to, k);
      f.g.position.y += Math.sin(t * Math.PI) * 1.6;
      f.g.rotation.set(t * 4, t * 5, 0);
      f.g.scale.setScalar(1 - .45 * t);
      if (t < 1) return true;
      scene.remove(f.g);
      return false;
    });

    // Shadows are the costly part, so they are redrawn only when something really moved.
    renderer.shadowMap.needsUpdate = busy || dirty;
    dirty = false;
    renderer.render(scene, camera);
    if (page === 'home') place();
    if (busy || alive) requestAnimationFrame(frame);
    else running = false;
  }

  const point = new THREE.Vector3();
  function project(v) {
    point.copy(v).project(camera);
    return [(point.x + 1) / 2 * width, (1 - point.y) / 2 * height];
  }
  function place() {
    for (const s of spots) {
      const [x, y] = project(s.anchor);
      const w = s.tag.offsetWidth, h = s.tag.offsetHeight;
      s.tag.style.transform = `translate(${Math.max(6, Math.min(width - w - 6, x - w / 2))}px, ${Math.max(6, Math.min(height - h - 6, y - h / 2))}px)`;
    }
    if (hover?.book) {
      const [x, y] = project(hover.book.top);
      screens.bubble.style.transform = `translate(${x}px, ${y}px) translate(-50%, -100%)`;
    }
  }

  function wake() {
    dirty = true;
    if (running || document.hidden || !scene || canvas.clientWidth === 0) return;
    running = true;
    requestAnimationFrame(frame);
  }
  document.addEventListener('visibilitychange', () => { if (document.hidden) running = false; else wake(); });

  new ResizeObserver(() => {
    width = canvas.clientWidth; height = canvas.clientHeight;
    if (!width || !height) { running = false; return; }
    renderer.setSize(width, height, false);
    camera.aspect = width / height;
    camera.updateProjectionMatrix();
    const want = goal();
    view.pos.copy(want.pos); view.target.copy(want.target); view.shift = want.shift;
    wake();
  }).observe(canvas);

  setInterval(() => { if (page === 'home') wake(); }, 1000);
  build();
  // Canvas text is drawn once, so wait for the embedded fonts and redraw.
  document.fonts.load('700 30px Instrument').then(() => document.fonts.load('800 40px Bricolage')).then(build, () => {});

  return {
    theme(name) { if (name !== themeName) { themeName = name; build(); } },
    update(next) {
      const changed = JSON.stringify(next) !== JSON.stringify(data);
      data = next;
      if (changed) { contents(); wake(); }
    },
    focus,
    sorted,
  };
}

window.Room = { init };
