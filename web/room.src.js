// The house: walk around it, every tool in it is a part of cspro.
// Rebuild room.js after editing:  npx esbuild web/room.src.js --bundle --minify --format=iife --outfile=web/room.js
import * as THREE from 'three';
import { RoundedBoxGeometry } from 'three/examples/jsm/geometries/RoundedBoxGeometry.js';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';

const PALETTES = {
  aurora:    { wall: '#3a3873', accentWall: '#4a3f92', trim: '#1d1c3d', ceiling: '#23224a', floor: ['#6a4a63', '#5d4058'], library: ['#7a4d4a', '#6d4442'], games: ['#2b2258', '#3d2f7a'], office: ['#3d4474', '#363c68'], shop: ['#4a4b5e', '#424356'], wood: '#9a6b55', dark: '#1b1c36', metal: '#8e93b8', accent: '#9283ff', accent2: '#3fd9e6', sofa: '#e0567f', sky: '#d6d2ff', ground: '#4a3f66', hemi: 1.5, sun: .9, lamp: 9, fog: '#15142c' },
  paper:     { wall: '#f1ece2', accentWall: '#d9e4f5', trim: '#b98558', ceiling: '#fbf8f2', floor: ['#d3ac7e', '#c99f70'], library: ['#b9835a', '#ad784f'], games: ['#8fa8e0', '#a9bdea'], office: ['#e3d5bf', '#dac9ae'], shop: ['#c3c4c2', '#b8b9b7'], wood: '#b98558', dark: '#3a4560', metal: '#aeb6c6', accent: '#2d55dd', accent2: '#0d857d', sofa: '#e2775f', sky: '#ffffff', ground: '#cbb99c', hemi: 1.7, sun: 1, lamp: 2.5, fog: '#e8ecf3' },
  blueprint: { wall: '#163f85', accentWall: '#1b4a96', trim: '#0a2455', ceiling: '#0f3274', floor: ['#0e2f68', '#0d2b60'], library: ['#12377a', '#103270'], games: ['#0f316e', '#17418a'], office: ['#133a80', '#113574'], shop: ['#0e2d63', '#0c295a'], wood: '#2257a8', dark: '#0a2455', metal: '#3a73c4', accent: '#ffd45c', accent2: '#86e2ff', sofa: '#2f68b8', sky: '#d6e6ff', ground: '#1b4a92', hemi: 2.2, sun: .5, lamp: 2, fog: '#0b2a5e', edges: '#cfe4ff' },
  arcade:    { wall: '#43248c', accentWall: '#5a2a9e', trim: '#120a2c', ceiling: '#1f1248', floor: ['#241552', '#4a2a8c'], library: ['#3b1f73', '#522c94'], games: ['#150c36', '#ff62b0'], office: ['#2c1a66', '#38227c'], shop: ['#231650', '#2d1c62'], wood: '#8a46c4', dark: '#120a2c', metal: '#9d88e0', accent: '#ff62b0', accent2: '#5cf2c2', sofa: '#ff8a3d', sky: '#ffd8f4', ground: '#3b2484', hemi: 1.5, sun: .8, lamp: 12, fog: '#140b33', checker: true },
  graphite:  { wall: '#383c43', accentWall: '#2f4a42', trim: '#141517', ceiling: '#25282c', floor: ['#46494f', '#404349'], library: ['#5b4d40', '#534639'], games: ['#25282d', '#2f3339'], office: ['#4a4e55', '#43474e'], shop: ['#3b3d40', '#35373a'], wood: '#7a6a5c', dark: '#17181b', metal: '#98a0aa', accent: '#5bd6a8', accent2: '#5bd6a8', sofa: '#3f7a66', sky: '#eef1f4', ground: '#34373c', hemi: 1.6, sun: .9, lamp: 5, fog: '#121315' },
};

export const PRESETS = {
  low:    { scale: .7,  shadows: 0,    fps: 30, details: false, lights: 0 },
  medium: { scale: 1,   shadows: 1024, fps: 60, details: true,  lights: 3 },
  high:   { scale: 1.5, shadows: 2048, fps: 60, details: true,  lights: 6 },
  ultra:  { scale: 2,   shadows: 4096, fps: 0,  details: true,  lights: 8 },
};
const DEFAULTS = { preset: 'auto', bob: true, lock: false, meter: false, fov: 72, speed: 1 };

// Walls as segments on the floor plan. The gaps between them are the doorways.
const WALLS = [
  [-9, -7, 9, -7], [-9, 7, 9, 7], [-9, -7, -9, 7], [9, -7, 9, 7],
  [-3, -7, -3, -4.5], [-3, -2.5, -3, 2.5], [-3, 4.5, -3, 7],
  [3, -7, 3, -4.5], [3, -2.5, 3, 2.5], [3, 4.5, 3, 7],
  [-9, 0, -6.9, 0], [-5.1, 0, -3, 0], [3, 0, 5.1, 0], [6.9, 0, 9, 0],
];
const HEIGHT = 3.4, EYE = 1.62, BODY = .28, CELL = .25;
export const ROOMS = [
  { name: 'Library', x: -9, z: -7, w: 6, d: 7, floor: 'library' },
  { name: 'Game room', x: -9, z: 0, w: 6, d: 7, floor: 'games' },
  { name: 'Hall', x: -3, z: -7, w: 6, d: 14, floor: 'floor' },
  { name: 'Office', x: 3, z: -7, w: 6, d: 7, floor: 'office' },
  { name: 'Workshop', x: 3, z: 0, w: 6, d: 7, floor: 'shop' },
];

const calm = matchMedia('(prefers-reduced-motion: reduce)');
const ease = t => t < .5 ? 4 * t * t * t : 1 - (-2 * t + 2) ** 3 / 2;
const damp = (rate, dt) => 1 - Math.exp(-rate * dt);
const wrap = a => Math.atan2(Math.sin(a), Math.cos(a));
const clamp = (v, lo, hi) => Math.max(lo, Math.min(hi, v));

function crosses(ax, az, bx, bz, [cx, cz, dx, dz]) {
  const d = (bx - ax) * (dz - cz) - (bz - az) * (dx - cx);
  if (!d) return false;
  const t = ((cx - ax) * (dz - cz) - (cz - az) * (dx - cx)) / d;
  const u = ((cx - ax) * (bz - az) - (cz - az) * (bx - ax)) / d;
  return t > 0 && t < .97 && u >= 0 && u <= 1;
}
const walled = (ax, az, bx, bz) => WALLS.some(w => crosses(ax, az, bx, bz, w));

function saved() {
  try { return { ...DEFAULTS, ...JSON.parse(localStorage.gfx || '{}') }; } catch { return { ...DEFAULTS }; }
}

function init({ canvas, labels, hud, icons, colors, pick, onLevel }) {
  let gfx = saved();
  const smooth = gfx.preset !== 'low';
  let renderer;
  try {
    renderer = new THREE.WebGLRenderer({ canvas, antialias: smooth, powerPreference: smooth ? 'default' : 'low-power' });
  } catch {
    return null;
  }
  renderer.shadowMap.autoUpdate = false;

  // A first guess for "Auto" from the graphics chip; the frame timer corrects it downwards.
  function guess() {
    const gl = renderer.getContext();
    const info = gl.getExtension('WEBGL_debug_renderer_info');
    const chip = info ? gl.getParameter(info.UNMASKED_RENDERER_WEBGL) : '';
    if (/swiftshader|llvmpipe|software|basic render/i.test(chip)) return 'low';
    if (/uhd|hd graphics|mali|adreno|powervr|vega 3|radeon\(tm\) graphics/i.test(chip) || (navigator.hardwareConcurrency || 4) <= 4) return 'medium';
    return 'high';
  }
  let level = gfx.preset === 'auto' ? guess() : gfx.preset;
  const quality = () => ({ ...(PRESETS[level] || PRESETS.medium), ...(gfx.preset === 'custom' ? gfx.custom : {}) });
  let Q = quality();

  const camera = new THREE.PerspectiveCamera(gfx.fov, 1, .08, 60);
  camera.rotation.order = 'YXZ';
  let scene, P, sun, sunDirty = true;
  let themeName = 'aurora', data = { folders: {}, plan: [], planCount: 0, enabled: false, games: 0 };
  let width = 1, height = 1, panel = null, running = false, hover = null, aimed = null;
  let tools = [], books = [], blocks = [], doors = [], screens = [], flights = [], parcels = null, robot, clock, board, dust, marker, shelfGroup;
  const me = { x: 0, z: 5.9, yaw: 0, pitch: -.04, vx: 0, vz: 0, wantYaw: 0, wantPitch: -.04, step: 0, shift: 0 };
  const keys = new Set();
  let tour = null, last = 0, due = 0, frames = 0, meterAt = 0, slow = 0, idle = 0, touched = false;

  /* ---------- materials and shapes ---------- */
  const materials = new Map(), textures = [], buckets = new Map();
  function mat(color, extra = {}) {
    const key = color + JSON.stringify(extra);
    if (!materials.has(key)) {
      const { roughness = .78, metalness = .04, ...rest } = extra;
      materials.set(key, level === 'low'
        ? new THREE.MeshLambertMaterial({ color, ...rest })
        : new THREE.MeshStandardMaterial({ color, roughness, metalness, ...rest }));
    }
    return materials.get(key);
  }
  function texture(w, h, draw) {
    const c = document.createElement('canvas');
    c.width = w; c.height = h;
    const ctx = c.getContext('2d');
    draw(ctx, w, h);
    const t = new THREE.CanvasTexture(c);
    t.colorSpace = THREE.SRGBColorSpace;
    t.anisotropy = Q.details ? 8 : 1;
    t.redraw = next => { next(ctx, w, h); t.needsUpdate = true; };
    textures.push(t);
    return t;
  }
  const textured = (map, glow) => {
    const m = glow ? new THREE.MeshBasicMaterial({ map, transparent: true })
      : level === 'low' ? new THREE.MeshLambertMaterial({ map, transparent: true }) : new THREE.MeshStandardMaterial({ map, transparent: true, roughness: .85 });
    materials.set('map' + materials.size, m);
    return m;
  };
  const shapes = {
    box: (w, h, d, r = .03) => r && Q.details
      ? new RoundedBoxGeometry(w, h, d, 2, Math.min(r, w / 2.2, h / 2.2, d / 2.2))
      : new THREE.BoxGeometry(w, h, d),
    cyl: (top, bottom, h) => new THREE.CylinderGeometry(top, bottom, h, Q.details ? 24 : 10),
    ball: r => new THREE.SphereGeometry(r, Q.details ? 20 : 10, Q.details ? 14 : 8),
  };

  // A local coordinate system for one piece of furniture. Everything still is merged by material,
  // so a whole house costs only a few dozen draw calls.
  function place(x, y, z, turn = 0) {
    const base = new THREE.Matrix4().makeRotationY(turn).setPosition(x, y, z);
    const at = new THREE.Object3D();
    const put = (geometry, material, px, py, pz, rx = 0, ry = 0, rz = 0, cast = true, outline = true) => {
      at.position.set(px, py, pz);
      at.rotation.set(rx, ry, rz);
      at.updateMatrix();
      const flat = geometry.index ? geometry.toNonIndexed() : geometry;
      flat.applyMatrix4(new THREE.Matrix4().multiplyMatrices(base, at.matrix));
      const key = material.uuid + (cast ? 'c' : '');
      if (!buckets.has(key)) buckets.set(key, { material, cast, parts: [], lines: [] });
      buckets.get(key).parts.push(flat);
      if (P.edges && Q.details && outline) buckets.get(key).lines.push(new THREE.EdgesGeometry(flat, 35));
    };
    return {
      box: (w, h, d, color, px, py, pz, { r, rx, ry, rz, cast, ...extra } = {}) => put(shapes.box(w, h, d, r), mat(color, extra), px, py, pz, rx, ry, rz, cast),
      cyl: (top, bottom, h, color, px, py, pz, { rx, ry, rz, cast, ...extra } = {}) => put(shapes.cyl(top, bottom, h), mat(color, extra), px, py, pz, rx, ry, rz, cast),
      ball: (r, color, px, py, pz, extra, sx = 1, sy = 1, sz = 1) => {
        const g = shapes.ball(r);
        g.scale(sx, sy, sz);
        put(g, mat(color, extra), px, py, pz, 0, 0, 0, true, false);
      },
      ring: (r, tube, color, px, py, pz, extra, { arc = Math.PI * 2, rx = 0, ry = 0, rz = 0 } = {}) =>
        put(new THREE.TorusGeometry(r, tube, 10, Q.details ? 36 : 16, arc), mat(color, extra), px, py, pz, rx, ry, rz, true, false),
      // flat textured picture, added as its own mesh
      art: (w, h, map, px, py, pz, ry = 0, glow = false, rx = 0) => {
        const mesh = new THREE.Mesh(new THREE.PlaneGeometry(w, h), textured(map, glow));
        mesh.position.set(px, py, pz).applyMatrix4(base);
        mesh.rotation.set(rx, turn + ry, 0, 'YXZ');
        scene.add(mesh);
        return mesh;
      },
    };
  }
  function flush() {
    for (const { material, cast, parts, lines } of buckets.values()) {
      const mesh = new THREE.Mesh(mergeGeometries(parts), material);
      mesh.castShadow = cast;
      mesh.receiveShadow = true;
      scene.add(mesh);
      if (lines.length) {
        const m = new THREE.LineBasicMaterial({ color: P.edges, transparent: true, opacity: .5 });
        materials.set('line' + materials.size, m);
        scene.add(new THREE.LineSegments(mergeGeometries(lines), m));
      }
      parts.forEach(g => g.dispose());
      lines.forEach(g => g.dispose());
    }
    buckets.clear();
  }
  // a mesh that moves on its own
  function part(parent, geometry, material, x = 0, y = 0, z = 0) {
    const mesh = new THREE.Mesh(geometry, material);
    mesh.position.set(x, y, z);
    mesh.castShadow = mesh.receiveShadow = true;
    parent.add(mesh);
    return mesh;
  }
  const group = (parent, x = 0, y = 0, z = 0, turn = 0) => {
    const g = new THREE.Group();
    g.position.set(x, y, z);
    g.rotation.y = turn;
    parent.add(g);
    return g;
  };
  const solidArea = (x, z, w, d) => blocks.push([x - w / 2, z - d / 2, x + w / 2, z + d / 2]);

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
  const words = (ctx, text, x, y, size, color, max, font = 'Bricolage') => {
    ctx.fillStyle = color; ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
    do ctx.font = `800 ${size--}px ${font}, "Segoe UI", sans-serif`; while (ctx.measureText(text).width > max && size > 10);
    ctx.fillText(text, x, y);
  };

  // Something you can use: where its tag floats, what to hit, where you stand to use it.
  function tool(id, { title, icon, color, tag, min, max, stand, look }) {
    const button = document.createElement('button');
    button.type = 'button';
    button.className = 'tag';
    button.style.setProperty('--c', color);
    button.innerHTML = `<i><svg viewBox="0 0 24 24" class="i">${icons[icon][0] ? `<path class="soft" d="${icons[icon][0]}"/>` : ''}<path d="${icons[icon][1]}"/></svg></i><span><b></b><small></small></span>`;
    button.querySelector('b').textContent = title;
    labels.append(button);
    const t = { id, title, color, el: button, at: new THREE.Vector3(...tag), box: new THREE.Box3(new THREE.Vector3(...min), new THREE.Vector3(...max)), stand, look: new THREE.Vector3(...look), seen: false };
    button.onclick = () => use(t);
    button.onfocus = button.onmouseenter = () => hover = t;
    button.onblur = button.onmouseleave = () => hover = null;
    tools.push(t);
    return t;
  }

  /* ---------- the shell of the house ---------- */
  function shell() {
    for (const room of ROOMS) {
      const [a, b] = P[room.floor];
      const map = texture(512, 512, (c, w, h) => {
        c.fillStyle = a; c.fillRect(0, 0, w, h);
        c.fillStyle = b;
        if (room.floor === 'games' || (P.checker && room.floor !== 'library')) {
          for (let x = 0; x < 8; x++) for (let y = 0; y < 8; y++) if ((x + y) % 2) c.fillRect(x * 64, y * 64, 64, 64);
        } else if (room.floor === 'office' || room.floor === 'shop') {
          for (let x = 0; x < 4; x++) for (let y = 0; y < 4; y++) if ((x + y) % 2) c.fillRect(x * 128, y * 128, 128, 128);
          c.strokeStyle = '#0003'; c.lineWidth = 3;
          for (let i = 0; i <= 512; i += 128) { c.strokeRect(i, -2, 0, 516); c.strokeRect(-2, i, 516, 0); }
        } else {
          for (let row = 0; row < 8; row++) for (let x = -((row * 137) % 250); x < w; x += 250) { if ((row + Math.round(x / 250)) % 2) c.fillRect(x, row * 64, 248, 62); c.fillStyle = '#0004'; c.fillRect(x, row * 64, 3, 64); c.fillRect(x, row * 64, 250, 2); c.fillStyle = b; }
        }
        if (P.edges) { c.strokeStyle = '#ffffff38'; c.lineWidth = 2; for (let i = 0; i <= 512; i += 64) { c.strokeRect(i, -2, 0, 516); c.strokeRect(-2, i, 516, 0); } }
      });
      map.wrapS = map.wrapT = THREE.RepeatWrapping;
      map.repeat.set(room.w / 3, room.d / 3);
      const floor = new THREE.Mesh(new THREE.PlaneGeometry(room.w, room.d), textured(map, false));
      floor.rotation.x = -Math.PI / 2;
      floor.position.set(room.x + room.w / 2, 0, room.z + room.d / 2);
      floor.receiveShadow = true;
      scene.add(floor);
    }
    const h = place(0, 0, 0);
    h.box(18.4, .1, 14.4, P.ceiling, 0, HEIGHT + .05, 0, { r: 0, cast: false });
    for (const [x1, z1, x2, z2] of WALLS) {
      const along = x1 !== x2;
      const len = Math.hypot(x2 - x1, z2 - z1) + .18;
      const size = t => along ? [len, t] : [t, len];
      const cx = (x1 + x2) / 2, cz = (z1 + z2) / 2;
      const [w, d] = size(.18);
      h.box(w, HEIGHT, d, P.wall, cx, HEIGHT / 2, cz, { r: 0, cast: false });
      const [sw, sd] = size(.22);
      h.box(sw + .02, .16, sd, P.trim, cx, .08, cz, { r: 0, cast: false });
      h.box(sw + .02, .08, sd, P.trim, cx, HEIGHT - .05, cz, { r: 0, cast: false });
    }
    // the wall above each doorway, with the name of the room you are entering
    const sign = name => texture(384, 96, (c, w, hh) => {
      c.fillStyle = P.trim; c.beginPath(); c.roundRect(0, 0, w, hh, 30); c.fill();
      words(c, name, w / 2, hh / 2 + 4, 50, '#fff', w - 30);
    });
    for (const [x, z, along, left, right, span] of [[-3, -3.5, false, 'Hall', 'Library', 2], [-3, 3.5, false, 'Hall', 'Game room', 2], [3, -3.5, false, 'Office', 'Hall', 2], [3, 3.5, false, 'Workshop', 'Hall', 2], [-6, 0, true, 'Game room', 'Library', 1.8], [6, 0, true, 'Workshop', 'Office', 1.8]]) {
      h.box(along ? span : .18, HEIGHT - 2.55, along ? .18 : span, P.accentWall, x, (HEIGHT + 2.55) / 2, z, { r: 0, cast: false });
      for (const s of [-1, 1]) h.box(along ? .1 : .26, 2.55, along ? .26 : .1, P.trim, x + (along ? s * span / 2 : 0), 1.275, z + (along ? 0 : s * span / 2), { r: 0 });
      // "left" is the name read from the low side of the wall, on the way to the other room
      for (const [side, name] of [[-1, left], [1, right]]) {
        const turn = along ? (side < 0 ? Math.PI : 0) : side * Math.PI / 2;
        h.art(1.3, .325, sign(name), x + (along ? 0 : side * .1), 2.93, z + (along ? side * .1 : 0), turn, true);
      }
    }
    // sliding glass doors between the hall and the rooms
    const glass = mat(P.accent2, { transparent: true, opacity: .34, roughness: .05 });
    const frame = mat(P.metal, { metalness: .6, roughness: .35 });
    for (const x of [-3, 3]) for (const z of [-3.5, 3.5]) {
      const leaves = [-1, 1].map(side => {
        const leaf = group(scene, x, 0, z + side * .46);
        part(leaf, new THREE.BoxGeometry(.05, 2.4, .9), glass, 0, 1.22).castShadow = false;
        part(leaf, new THREE.BoxGeometry(.08, .08, .94), frame, 0, 2.45);
        part(leaf, new THREE.BoxGeometry(.08, .12, .94), frame, 0, .07);
        part(leaf, new THREE.BoxGeometry(.09, .5, .05), frame, 0, 1.15, -side * .36);
        return { leaf, home: z + side * .46, side };
      });
      doors.push({ x, z, leaves, open: 0 });
    }
    // windows that show the sky of the current hour
    const hour = new Date().getHours(), day = hour >= 7 && hour < 18;
    const sky = texture(256, 200, (c, w, hh) => {
      const g = c.createLinearGradient(0, 0, 0, hh);
      g.addColorStop(0, day ? '#5fa8f5' : '#0a1038'); g.addColorStop(1, day ? '#d5ecff' : '#3a2f7a');
      c.fillStyle = g; c.fillRect(0, 0, w, hh);
      c.fillStyle = day ? '#ffe27a' : '#f4f1ff';
      c.beginPath(); c.arc(190, 52, 22, 0, 7); c.fill();
      if (!day) { c.fillStyle = '#fff'; for (let i = 0; i < 50; i++) c.fillRect((i * 97) % 256, (i * 53) % 120, 2, 2); }
      c.fillStyle = day ? '#6fbf7a' : '#161a45';
      c.beginPath(); c.moveTo(0, hh); c.lineTo(0, 150); c.quadraticCurveTo(70, 105, 130, 152); c.quadraticCurveTo(200, 122, 256, 146); c.lineTo(256, hh); c.fill();
    });
    for (const [x, z, turn] of [[-8.9, -2.6, Math.PI / 2], [8.9, -5.6, -Math.PI / 2], [-8.9, 5.6, Math.PI / 2], [6, 6.9, Math.PI], [-6, 6.9, Math.PI]]) {
      const w = place(x, 1.85, z, turn);
      w.box(1.7, 1.35, .08, P.wood, 0, 0, 0);
      w.art(1.52, 1.18, sky, 0, 0, .05, 0, true);
      w.box(.05, 1.18, .04, P.wood, 0, 0, .07, { r: 0 });
      w.box(1.52, .05, .04, P.wood, 0, 0, .07, { r: 0 });
      w.box(1.9, .07, .2, P.wood, 0, -.71, .08);
    }
    // ceiling lamps
    let lit = 0;
    for (const [x, z] of [[0, 2.5], [-6, -3.5], [6, -3.5], [-6, 3.5], [6, 3.5], [0, -4], [0, 5.5], [0, -1]]) {
      h.cyl(.34, .42, .08, P.trim, x, HEIGHT - .04, z, { cast: false });
      h.cyl(.28, .28, .04, '#fff1c9', x, HEIGHT - .1, z, { emissive: '#ffdb8a', emissiveIntensity: 1.1, cast: false });
      if (lit++ < Q.lights) {
        const lamp = new THREE.PointLight('#ffd9a8', P.lamp, 9, 1.5);
        lamp.position.set(x, HEIGHT - .5, z);
        scene.add(lamp);
      }
    }
  }

  function plant(x, z) {
    const p = place(x, 0, z);
    p.cyl(.24, .17, .42, P.accent2, 0, .21, 0);
    for (let i = 0; i < (Q.details ? 11 : 5); i++)
      p.ball(.19, i % 2 ? '#3fae6a' : '#2f9158', Math.cos(i * 2.4) * .2, .58 + i * .065, Math.sin(i * 2.4) * .18, {}, 1, .6, .75);
    solidArea(x, z, .5, .5);
  }
  function rug(x, z, w, d, color) {
    const p = place(x, 0, z);
    p.box(w, .016, d, color, 0, .008, 0, { r: 0, cast: false, roughness: 1 });
    p.box(w - .3, .018, d - .3, P.accentWall, 0, .01, 0, { r: 0, cast: false, roughness: 1 });
  }
  function poster(x, y, z, turn, title, color, name) {
    const p = place(x, y, z, turn);
    p.box(.94, 1.22, .04, P.trim, 0, 0, 0);
    p.art(.84, 1.12, texture(256, 342, (c, w, h) => {
      const g = c.createLinearGradient(0, 0, w, h);
      g.addColorStop(0, color); g.addColorStop(1, P.dark);
      c.fillStyle = g; c.fillRect(0, 0, w, h);
      glyph(c, name, w / 2, h * .42, 150, '#fff');
      words(c, title, w / 2, h - 52, 36, '#fff', w - 30);
    }), 0, 0, .028);
  }

  /* ---------- rooms ---------- */
  function library() {
    for (const x of [-7.45, -4.55]) {
      const c = place(x, 0, -6.62);
      c.box(.1, 2.75, .5, P.wood, -1.33, 1.375, 0);
      c.box(.1, 2.75, .5, P.wood, 1.33, 1.375, 0);
      c.box(2.76, 2.75, .05, P.dark, 0, 1.375, -.24, { r: 0 });
      for (const y of [.12, 1, 1.88, 2.72]) c.box(2.76, .08, .5, P.wood, 0, y, 0);
      solidArea(x, -6.65, 2.9, .65);
    }
    tool('home', { title: 'Library', icon: 'folder', color: P.accent, tag: [-6, 3.02, -6.35], min: [-8.8, 0, -6.95], max: [-3.2, 2.8, -6.35], stand: [-6, -3.9], look: [-6, 1.45, -6.6] });
    rug(-6, -3.2, 3.4, 2.4, P.sofa);
    // reading corner
    const chair = place(-7.9, 0, -1.6, Math.PI * .75);
    chair.box(.95, .32, .85, P.sofa, 0, .34, 0, { r: .12 });
    chair.box(.95, .85, .24, P.sofa, 0, .82, -.36, { r: .12 });
    for (const x of [-.52, .52]) chair.box(.18, .52, .85, P.sofa, x, .48, 0, { r: .08 });
    for (const x of [-.4, .4]) for (const z of [-.32, .32]) chair.cyl(.035, .025, .18, P.dark, x, .09, z);
    solidArea(-7.9, -1.6, 1.15, 1.15);
    const lamp = place(-8.45, 0, -.75);
    lamp.cyl(.18, .2, .05, P.dark, 0, .03, 0);
    lamp.cyl(.02, .02, 1.55, P.metal, 0, .8, 0);
    lamp.cyl(.14, .28, .3, P.accent2, 0, 1.66, 0, { emissive: P.accent2, emissiveIntensity: .35 });
    solidArea(-8.45, -.75, .45, .45);
    const table = place(-6.6, 0, -1.2);
    table.cyl(.38, .38, .06, P.wood, 0, .55, 0);
    table.cyl(.05, .08, .52, P.metal, 0, .27, 0);
    if (Q.details) for (let i = 0; i < 4; i++) table.box(.34 - i * .03, .055, .25, Object.values(colors)[i * 3], .02, .61 + i * .057, 0, { ry: i * .4 });
    solidArea(-6.6, -1.2, .7, .7);
    plant(-3.55, -.55);
  }

  function gameRoom() {
    const marquee = (title, color) => texture(256, 80, (c, w, h) => { c.fillStyle = P.dark; c.fillRect(0, 0, w, h); words(c, title, w / 2, h / 2 + 3, 46, color, w - 16); });
    [[2.05, 'GAMES', P.accent], [3.45, 'PLAY', P.sofa], [4.85, 'ARCADE', P.accent2]].forEach(([z, title, color], i) => {
      const a = place(-8.42, 0, z, Math.PI / 2);
      a.box(.98, .98, .82, color, 0, .49, 0, { r: .07 });
      a.box(.98, .9, .5, color, 0, 1.43, -.16, { r: .07 });
      a.box(1.02, .1, .52, P.dark, 0, 1.01, .26, { rx: .2 });
      a.box(1.02, .34, .6, P.dark, 0, 2.06, -.11, { r: .07 });
      a.cyl(.02, .02, .16, P.metal, -.22, 1.14, .3);
      a.ball(.06, '#ff4d6d', -.22, 1.23, .3);
      for (let k = 0; k < 3; k++) a.cyl(.048, .048, .04, ['#ffd45c', '#5cf2c2', '#86a8ff'][k], .07 + k * .15, 1.09, .31);
      a.art(.86, .25, marquee(title, color), 0, 2.06, .2, 0, true);
      const screen = texture(160, 128, () => {});
      screen.seed = i;
      screens.push(screen);
      a.art(.76, .62, screen, 0, 1.45, .1, 0, true);
      solidArea(-8.4, z, .95, 1.05);
    });
    tool('games', { title: 'Games', icon: 'Games', color: '#a557e8', tag: [-8.2, 2.5, 3.45], min: [-8.95, 0, 1.5], max: [-7.9, 2.3, 5.4], stand: [-5.7, 3.45], look: [-8.5, 1.3, 3.45] });
    // sofa in front of the big screen
    const sofa = place(-5.1, 0, 4.9);
    sofa.box(2.2, .34, .9, P.sofa, 0, .33, 0, { r: .12 });
    sofa.box(2.2, .66, .26, P.sofa, 0, .72, -.4, { r: .12 });
    for (const x of [-1.18, 1.18]) sofa.box(.22, .5, .95, P.sofa, x, .46, 0, { r: .1 });
    for (const x of [-.55, .55]) sofa.box(.86, .14, .68, P.accent, x, .55, .08, { r: .07 });
    solidArea(-5.1, 4.9, 2.55, 1.05);
    const tv = place(-5.1, 1.55, 6.86, Math.PI);
    tv.box(2.1, 1.24, .08, P.dark, 0, 0, 0);
    tv.art(1.96, 1.1, texture(512, 288, (c, w, h) => {
      const g = c.createLinearGradient(0, 0, 0, h);
      g.addColorStop(0, '#2b1670'); g.addColorStop(.62, '#ff6a8b'); g.addColorStop(1, '#ffb457');
      c.fillStyle = g; c.fillRect(0, 0, w, h);
      c.fillStyle = '#ffe9a8'; c.beginPath(); c.arc(w / 2, 172, 62, Math.PI, 0); c.fill();
      c.fillStyle = '#1b0f45'; c.fillRect(0, 172, w, h);
      c.strokeStyle = '#ff62b0'; c.lineWidth = 2;
      for (let i = -8; i <= 8; i++) { c.beginPath(); c.moveTo(w / 2 + i * 18, 172); c.lineTo(w / 2 + i * 90, h); c.stroke(); }
      for (let y = 180; y < h; y += (y - 170) * .5) { c.beginPath(); c.moveTo(0, y); c.lineTo(w, y); c.stroke(); }
    }), 0, 0, .05, 0, true);
    tv.box(1.8, .34, .4, P.wood, 0, -1.18, .16);
    solidArea(-5.1, 6.75, 2, .5);
    rug(-5.4, 3.3, 2.6, 2.2, P.accent);
    poster(-8.9, 1.8, .9, Math.PI / 2, 'Level up', '#6b4bd8', 'Games');
    if (Q.details) {
      poster(-3.1, 1.8, 1.4, -Math.PI / 2, 'Soundtrack', '#d8447f', 'Music');
      for (const [x, z, color] of [[-7.1, 5.9, P.accent2], [-3.9, 2.1, P.accent]]) { place(x, 0, z).ball(.42, color, 0, .26, 0, { roughness: 1 }, 1, .65, 1); solidArea(x, z, .7, .7); }
    }
  }

  function office() {
    const d = place(5.7, 0, -6.45);
    d.box(2.9, .1, .9, P.wood, 0, .76, 0);
    for (const x of [-1.36, 1.36]) for (const z of [-.36, .36]) d.box(.08, .72, .08, P.dark, x, .36, z);
    d.box(.7, .52, .8, P.accentWall, 1, .45, 0);
    d.box(.24, .03, .03, P.metal, 1, .56, .42);
    solidArea(5.7, -6.5, 3, 1);
    d.box(.46, .035, .26, P.metal, -.3, .83, -.12);
    d.box(.09, .26, .05, P.metal, -.3, .96, -.18);
    d.box(1.3, .8, .06, P.dark, -.3, 1.45, -.2);
    d.art(1.22, .72, texture(384, 228, (c, w, h) => {
      const g = c.createLinearGradient(0, 0, w, h); g.addColorStop(0, '#2b2580'); g.addColorStop(1, '#0f6f8a');
      c.fillStyle = g; c.fillRect(0, 0, w, h);
      Object.values(colors).slice(0, 8).forEach((col, i) => {
        const x = 32 + (i % 4) * 86, y = 40 + Math.floor(i / 4) * 80;
        c.fillStyle = col; c.beginPath(); c.roundRect(x, y - 8, 28, 16, 6); c.fill(); c.beginPath(); c.roundRect(x, y, 62, 46, 8); c.fill();
      });
      c.fillStyle = '#0008'; c.fillRect(0, h - 24, w, 24);
    }), -.3, 1.45, -.166, 0, true);
    d.box(.72, .03, .24, P.metal, -.3, .825, .2);
    d.box(.12, .04, .18, P.metal, .22, .83, .21);
    d.cyl(.07, .06, .17, '#f4f1ff', -1.15, .9, .18);
    d.cyl(.11, .11, .03, P.dark, 1.05, .83, -.14);
    d.cyl(.018, .018, .5, P.metal, 1.05, 1.08, -.14);
    d.cyl(.07, .15, .18, P.accent2, .98, 1.36, -.1, { rz: .6 });
    tool('pc', { title: 'This PC', icon: 'pc', color: '#3b86f0', tag: [5.4, 2.2, -6.5], min: [4.6, .75, -6.95], max: [6.3, 1.95, -6.2], stand: [5.4, -4.5], look: [5.4, 1.4, -6.6] });
    const chair = place(5.3, 0, -5.45, .35);
    chair.box(.62, .1, .6, P.accent, 0, .5, 0, { r: .05 });
    chair.box(.6, .66, .1, P.accent, 0, .92, .3, { r: .06 });
    chair.cyl(.045, .045, .42, P.metal, 0, .27, 0);
    chair.cyl(.3, .3, .05, P.dark, 0, .05, 0);
    solidArea(5.3, -5.45, .7, .7);

    // search: a card catalogue with a big magnifying glass on top
    const cat = place(8.6, 0, -3.3, -Math.PI / 2);
    cat.box(1.3, 1.02, .55, P.wood, 0, .51, 0);
    for (let r = 0; r < 3; r++) for (let k = 0; k < 4; k++) {
      cat.box(.28, .26, .03, P.dark, -.465 + k * .31, .24 + r * .3, .28);
      cat.box(.12, .035, .03, '#d8b25a', -.465 + k * .31, .24 + r * .3, .305, { metalness: .6 });
    }
    cat.cyl(.14, .17, .06, P.dark, 0, 1.05, 0);
    cat.cyl(.035, .045, .34, P.wood, .09, 1.23, 0, { rz: -.45 });
    cat.ring(.26, .045, '#d8b25a', .26, 1.6, 0, { metalness: .7, roughness: .3 });
    cat.cyl(.25, .25, .012, '#bfe9ff', .26, 1.6, 0, { rx: Math.PI / 2, transparent: true, opacity: .35, cast: false });
    solidArea(8.6, -3.3, .7, 1.45);
    tool('search', { title: 'Search', icon: 'search', color: '#14a98b', tag: [8.4, 2.18, -3.3], min: [8.15, 0, -4], max: [8.95, 1.95, -2.6], stand: [6.5, -3.3], look: [8.7, 1.15, -3.3] });

    board = place(8.88, 1.7, -1.25, -Math.PI / 2);
    board.box(1.76, 1.34, .06, P.metal, 0, 0, 0);
    board.picture = board.art(1.64, 1.22, texture(512, 384, chart), 0, 0, .04);
    board.box(.7, .05, .1, P.metal, 0, -.72, .06);
    tool('insights', { title: 'Insights', icon: 'insights', color: '#ec4f8b', tag: [8.75, 2.55, -1.25], min: [8.75, 1, -2.15], max: [8.95, 2.4, -.35], stand: [6.7, -1.35], look: [8.9, 1.65, -1.25] });
    rug(5.8, -3.6, 2.6, 2.2, P.accent2);
    plant(3.55, -6.45);
    if (Q.details) poster(3.1, 1.8, -1.3, Math.PI / 2, 'Stay sorted', '#1c8f84', 'Folders');
  }

  function workshop() {
    const g = place(8.5, 0, 2.2, -Math.PI / 2);
    g.box(2.1, .1, .8, P.wood, 0, .9, .02);
    for (const x of [-.95, .95]) for (const z of [-.3, .32]) g.box(.08, .86, .08, P.metal, x, .43, z);
    g.box(1.95, .05, .68, P.dark, 0, .3, 0);
    g.box(.8, .34, .42, '#e0453f', .42, 1.12, .06, { r: .05 });
    g.box(.82, .1, .44, '#c63a35', .42, 1.34, .06, { r: .04 });
    g.box(.44, .05, .06, P.metal, .42, 1.52, .06);
    for (const x of [.25, .59]) g.box(.05, .14, .05, P.metal, x, 1.45, .06);
    g.box(.1, .08, .02, '#ffd45c', .42, 1.27, .29, { r: 0 });
    g.box(2.1, 1.05, .07, P.accentWall, 0, 1.92, -.38);
    const steel = { metalness: .65, roughness: .32 };
    g.box(.06, .55, .05, P.wood, -.75, 1.82, -.3);
    g.box(.3, .12, .09, P.metal, -.75, 2.14, -.3, steel);
    g.box(.07, .48, .04, P.metal, -.32, 1.9, -.3, steel);
    for (const [y, rz] of [[2.2, Math.PI * .72], [1.6, -Math.PI * .28]]) g.ring(.085, .032, P.metal, -.32, y, -.3, steel, { arc: Math.PI * 1.55, rz });
    g.box(.1, .24, .08, P.accent2, .12, 2.1, -.3, { r: .04 });
    g.cyl(.02, .02, .36, P.metal, .12, 1.8, -.3, steel);
    g.box(.22, .18, .05, P.accent, .58, 2.16, -.3, { r: .05 });
    g.box(.13, .5, .012, P.metal, .58, 1.83, -.3, steel);
    solidArea(8.55, 2.2, .9, 2.2);
    tool('settings', { title: 'Settings', icon: 'settings', color: '#6b86a8', tag: [8.3, 2.75, 2.2], min: [7.95, 0, 1.15], max: [8.95, 2.45, 3.25], stand: [6.3, 2.2], look: [8.7, 1.45, 2.2] });

    const c = place(7.9, 0, 5.85, -.5);
    c.cyl(.03, .03, 1.9, P.wood, -.62, 1.22, -.2, { rz: -.16 });
    c.box(.46, .14, .18, P.accent2, -.78, .34, -.2, { rz: -.16 });
    for (let i = 0; i < 8; i++) c.box(.045, .3, .13, '#e3b65a', -.95 + i * .05, .15, -.2, { rz: (i - 4) * .05, r: 0 });
    for (const [w, h, x, y, z, t] of [[.82, .6, .15, .3, 0, .1], [.66, .5, .2, .86, .02, -.22], [.55, .44, .78, .22, .42, .5]]) {
      c.box(w, h, w * .82, '#c99763', x, y, z, { ry: t });
      c.box(.11, .012, w * .84, '#e9d7b4', x, y + h / 2 + .006, z, { ry: t, r: 0 });
    }
    c.cyl(.24, .18, .4, P.metal, -.55, .2, .5, { metalness: .5, roughness: .4 });
    solidArea(7.95, 5.9, 1.9, 1.5);
    tool('tidy', { title: 'Tidy drive', icon: 'tidy', color: '#e2a33a', tag: [7.8, 2.1, 5.7], min: [6.9, 0, 5.1], max: [8.95, 1.6, 6.9], stand: [5.7, 5.4], look: [7.9, .7, 5.9] });

    const s = place(3.35, 0, 1.35, Math.PI / 2);
    for (const x of [-.85, .85]) s.box(.06, 1.9, .4, P.metal, x, .95, 0);
    for (const y of [.35, .95, 1.55]) s.box(1.76, .05, .42, P.wood, 0, y, 0);
    if (Q.details) for (let i = 0; i < 12; i++) s.cyl(.11, .11, .2 + (i % 3) * .05, Object.values(colors)[i], -.66 + (i % 4) * .44, .48 + Math.floor(i / 4) * .6 + (i % 3) * .025, 0);
    solidArea(3.4, 1.35, .55, 1.85);
    poster(6, 1.8, .11, 0, 'Measure twice', '#c27a1e', 'tidy');
  }

  function hall() {
    const k = place(0, 2.35, -6.86);
    k.cyl(.58, .58, .1, P.wood, 0, 0, 0, { rx: Math.PI / 2 });
    k.art(1.02, 1.02, texture(256, 256, c => {
      c.fillStyle = '#fbfcff'; c.beginPath(); c.arc(128, 128, 126, 0, 7); c.fill();
      c.translate(128, 128); c.fillStyle = '#17213b';
      for (let i = 0; i < 12; i++) { c.fillRect(-3, -112, i % 3 ? 4 : 8, i % 3 ? 14 : 24); c.rotate(Math.PI / 6); }
    }), 0, 0, .056);
    const hand = (len, wide, color, z) => {
      const pivot = group(scene, 0, 2.35, -6.86 + z);
      part(pivot, new THREE.BoxGeometry(wide, len, .012), mat(color), 0, len / 2 - .05).castShadow = false;
      return pivot;
    };
    clock = [hand(.28, .045, '#17213b', .07), hand(.42, .032, '#17213b', .083), hand(.45, .014, '#ef5350', .096)];
    // the log book under the clock
    const l = place(0, 0, -6.2);
    l.cyl(.24, .28, .07, P.dark, 0, .035, 0);
    l.cyl(.05, .06, .95, P.wood, 0, .52, 0);
    l.box(.76, .06, .52, P.wood, 0, 1.03, 0, { rx: .35 });
    for (const x of [-.17, .17]) l.box(.32, .035, .42, '#fbf7ec', x, 1.075, .005, { rx: .35 });
    solidArea(0, -6.25, .85, .7);
    tool('activity', { title: 'Activity', icon: 'activity', color: '#f0654a', tag: [0, 3.12, -6.7], min: [-.62, 0, -6.95], max: [.62, 2.95, -5.9], stand: [0, -4.2], look: [0, 1.75, -6.8] });

    // front door and coat rack
    const door = place(0, 0, 6.88, Math.PI);
    door.box(1.5, 2.55, .06, P.trim, 0, 1.275, 0);
    door.box(1.26, 2.36, .07, P.wood, 0, 1.19, .02);
    for (const y of [.62, 1.7]) door.box(.86, .78, .03, P.accentWall, 0, y, .065);
    door.ball(.055, '#d8b25a', .48, 1.15, .1, { metalness: .7 });
    const rack = place(1.9, 0, 6.35);
    rack.cyl(.2, .24, .05, P.dark, 0, .03, 0);
    rack.cyl(.03, .03, 1.7, P.wood, 0, .88, 0);
    for (let i = 0; i < 4; i++) rack.cyl(.02, .02, .3, P.wood, Math.cos(i * 1.57) * .12, 1.62, Math.sin(i * 1.57) * .12, { rz: Math.cos(i * 1.57) * -.9, rx: Math.sin(i * 1.57) * .9 });
    solidArea(1.9, 6.35, .5, .5);
    plant(-2.45, 6.4);
    plant(2.45, -6.4);
    rug(0, 1.2, 2.4, 5.4, P.accent);
    for (const side of [-1, 1]) {
      const b = place(side * 2.6, 0, 0, side * -Math.PI / 2);
      b.box(1.6, .12, .42, P.wood, 0, .46, 0);
      for (const x of [-.68, .68]) b.box(.08, .42, .34, P.metal, x, .21, 0);
      solidArea(side * 2.6, 0, .55, 1.7);
      if (Q.details) poster(side * 2.89, 1.85, 0, side * -Math.PI / 2, side < 0 ? 'cspro' : 'Home', side < 0 ? '#6b4bd8' : '#2d77c9', side < 0 ? 'room' : 'folder');
    }
    sorter();
  }

  function face(c, w, h) {
    c.clearRect(0, 0, w, h);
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
  }

  function sorter() {
    const g = group(scene, .9, 0, -1.3);
    const white = mat('#eef1fb'), dark = mat(P.dark), metal = mat(P.metal);
    for (const x of [-.3, .3]) part(g, shapes.cyl(.13, .13, .14), dark, x, .13).rotation.z = Math.PI / 2;
    const body = group(g);
    part(body, shapes.box(.6, .56, .46, .16), white, 0, .5);
    part(body, shapes.box(.26, .18, .03, .01), mat(P.accent), 0, .52, .235);
    part(body, shapes.cyl(.018, .018, .2), metal, 0, 1.44);
    const bulb = part(body, shapes.ball(.06), new THREE.MeshBasicMaterial(), 0, 1.57);
    materials.set('bulb', bulb.material);
    const arms = [-.39, .39].map(x => {
      const shoulder = group(body, x, .68, 0);
      part(shoulder, shapes.box(.1, .36, .13, .05), metal, 0, -.16);
      return shoulder;
    });
    const head = group(body, 0, 1.1, 0);
    part(head, shapes.box(.74, .5, .5, .18), white);
    const screen = texture(248, 144, face);
    part(head, new THREE.PlaneGeometry(.56, .32), textured(screen, true), 0, 0, .256).castShadow = false;
    robot = { g, body, head, arms, bulb, screen, cheer: 0 };
    const t = tool('power', { title: 'Sorter', icon: 'bolt', color: '#35a862', tag: [.9, 1.95, -1.3], min: [.45, 0, -1.65], max: [1.35, 1.6, -.95], stand: [.3, .6], look: [.9, 1, -1.3] });
    t.robot = true;
    solidArea(.9, -1.3, .7, .7);
  }

  /* ---------- the parts that follow your files ---------- */
  function drop(node) {
    if (!node) return;
    node.traverse(o => { o.geometry?.dispose(); for (const m of [o.material].flat()) if (m?.map) { m.map.dispose(); m.dispose(); } });
    node.removeFromParent();
  }

  function contents() {
    drop(shelfGroup);
    shelfGroup = group(scene);
    books = [];
    const list = Object.entries(data.folders);
    const most = Math.log1p(Math.max(1, ...list.map(f => f[1])));
    list.slice(0, 18).forEach(([name, n], i) => {
      const bay = Math.floor(i / 9), k = i % 9, row = Math.floor(k / 3), col = k % 3;
      const x = (bay ? -4.55 : -7.45) - .78 + col * .78, y = [1.92, 1.04, .16][row];
      const h = .52 + .24 * Math.log1p(n) / most;
      const w = n ? .52 + .18 * Math.log1p(n) / most : .48;
      const color = colors[name] || colors.Other;
      const g = group(shelfGroup, x, y, -6.56);
      part(g, shapes.box(w, h, .34, .03), new THREE.MeshStandardMaterial({ color, roughness: .7, transparent: !n, opacity: n ? 1 : .42 }), 0, h / 2);
      const spine = texture(192, 208, (c, tw, th) => {
        c.fillStyle = '#ffffffec'; c.beginPath(); c.roundRect(14, 14, tw - 28, 62, 14); c.fill();
        words(c, name, tw / 2, 47, 38, '#17213b', tw - 40, 'Instrument');
        glyph(c, name, tw / 2, th - 80, 62, '#fff');
        words(c, n.toLocaleString('en-US'), tw / 2, th - 24, 30, '#fff', tw - 30);
      });
      part(g, new THREE.PlaneGeometry(w * .94, h * .94), textured(spine, false), 0, h / 2, .172).castShadow = false;
      books.push({ name, n, g, color, top: new THREE.Vector3(x, y + h / 2, -6.2), box: new THREE.Box3(new THREE.Vector3(x - w / 2, y, -6.75), new THREE.Vector3(x + w / 2, y + h, -6.36)) });
    });

    drop(parcels);
    parcels = group(scene, -1.55, 0, 1.6);
    data.plan.slice(0, 14).forEach((name, i) => {
      const lift = i < 8 ? 0 : i < 12 ? 1 : 2;
      const k = i < 8 ? i : i < 12 ? i - 8 : i - 12;
      const x = lift === 0 ? -.6 + (k % 4) * .4 : lift === 1 ? -.4 + (k % 4) * .4 : -.2 + k * .42;
      const z = lift === 0 ? -.2 + Math.floor(k / 4) * .42 : .0;
      const g = group(parcels, x, .16 + lift * .31, z, ((i * 37) % 11 - 5) * .05);
      part(g, shapes.box(.33, .3, .33, .025), mat('#d2a06a'));
      part(g, shapes.box(.34, .09, .34, .01), mat(colors[name] || colors.Other), 0, .02);
    });
    tools.filter(t => t.id === 'plan').forEach(t => t.el.remove());
    tools = tools.filter(t => t.id !== 'plan');
    if (data.planCount) tool('plan', { title: 'Waiting', icon: 'list', color: '#e2a33a', tag: [-1.55, 1.3, 1.7], min: [-2.45, 0, 1.2], max: [-.7, 1, 2.3], stand: [-.4, 3.3], look: [-1.55, .4, 1.7] });

    if (board) {
      board.picture.material.map.redraw(chart);
      robot.screen.redraw(face);
      robot.bulb.material.color.set(data.enabled ? '#4fdca4' : '#8b94ad');
    }
    tags();
    sunDirty = true;
  }

  function chart(c, w, h) {
    c.fillStyle = '#fbfcff'; c.fillRect(0, 0, w, h);
    const list = Object.entries(data.folders).filter(f => f[1] > 0).sort((a, b) => b[1] - a[1]);
    const sum = list.reduce((n, f) => n + f[1], 0);
    let at = -Math.PI / 2;
    for (const [name, n] of sum ? list : [['', 1]]) {
      const next = at + Math.PI * 2 * n / (sum || 1);
      c.beginPath(); c.moveTo(150, 190); c.arc(150, 190, 112, at, next); c.closePath();
      c.fillStyle = colors[name] || '#d9deea'; c.fill();
      c.strokeStyle = '#fbfcff'; c.lineWidth = 4; c.stroke();
      at = next;
    }
    c.fillStyle = '#fbfcff'; c.beginPath(); c.arc(150, 190, 56, 0, 7); c.fill();
    words(c, String(sum), 150, 192, 44, '#17213b', 100);
    words(c, 'Files in your library', w / 2, 38, 30, '#17213b', w - 40);
    list.slice(0, 5).forEach(([name, n], i) => {
      const y = 96 + i * 46;
      c.fillStyle = colors[name]; c.beginPath(); c.roundRect(290, y, Math.max(14, 190 * n / list[0][1]), 24, 7); c.fill();
    });
  }

  function arcadeScreen(t, time) {
    t.redraw((c, w, h) => {
      c.fillStyle = '#0b0620'; c.fillRect(0, 0, w, h);
      const alien = ['00100000100', '00010001000', '00111111100', '01101110110', '11111111111', '10111111101', '10100000101', '00011011000'];
      const color = ['#5cf2c2', '#ff62b0', '#ffd45c'][t.seed % 3];
      const sway = Math.sin(time / 600 + t.seed) * 18;
      for (let a = 0; a < 3; a++) alien.forEach((r, j) => [...r].forEach((v, i) => {
        if (v === '1') { c.fillStyle = color; c.fillRect(14 + a * 48 + i * 3 + sway, 22 + j * 3 + (Math.floor(time / 500) % 2) * 3, 3, 3); }
      }));
      c.fillStyle = '#fff';
      const ship = w / 2 + Math.sin(time / 900 + t.seed * 2) * 50;
      c.fillRect(ship - 12, 108, 24, 6); c.fillRect(ship - 3, 101, 6, 7);
      c.fillRect(ship - 1, 100 - (time / 5 + t.seed * 40) % 66, 3, 10);
    });
  }

  function tags() {
    const files = Object.values(data.folders).reduce((a, b) => a + b, 0);
    const say = {
      home: `${files.toLocaleString('en-US')} item${files === 1 ? '' : 's'}`,
      games: data.games ? `${data.games} filed` : 'Play',
      tidy: 'Loose folders', pc: 'Your files', search: 'Find a file', insights: 'Space used', activity: 'What moved',
      settings: 'Graphics and themes', power: data.enabled ? 'Organizing is on' : 'Organizing is off',
      plan: `${data.planCount.toLocaleString('en-US')} file${data.planCount === 1 ? '' : 's'} to sort`,
    };
    for (const t of tools) t.el.querySelector('small').textContent = say[t.id];
  }

  function build() {
    drop(scene);
    textures.forEach(t => t.dispose()); textures.length = 0;
    materials.forEach(m => m.dispose()); materials.clear();
    labels.replaceChildren();
    Q = quality();
    P = PALETTES[themeName] || PALETTES.aurora;
    scene = new THREE.Scene();
    scene.background = new THREE.Color(P.fog);
    tools = []; books = []; blocks = []; doors = []; screens = []; flights = []; parcels = shelfGroup = board = dust = null; hover = aimed = null;

    renderer.shadowMap.enabled = Q.shadows > 0;
    renderer.setPixelRatio(Math.min(Q.scale, Math.max(devicePixelRatio, 1) * 1.25));
    renderer.setSize(width, height, false);

    scene.add(new THREE.HemisphereLight(P.sky, P.ground, P.hemi + (Q.lights ? 0 : .9)));
    sun = new THREE.DirectionalLight('#fff4e6', P.sun);
    sun.position.set(3.5, 12, 4.5);
    if (Q.shadows) {
      sun.castShadow = true;
      sun.shadow.mapSize.set(Q.shadows, Q.shadows);
      sun.shadow.radius = 3;
      sun.shadow.bias = -.0005;
      sun.shadow.normalBias = .02;
      Object.assign(sun.shadow.camera, { left: -12, right: 12, top: 11, bottom: -11, near: 2, far: 26 });
    }
    scene.add(sun);

    shell(); library(); gameRoom(); office(); workshop(); hall();
    flush();
    contents();

    marker = new THREE.Mesh(new THREE.RingGeometry(.2, .27, 32), new THREE.MeshBasicMaterial({ transparent: true, depthWrite: false }));
    materials.set('marker', marker.material);
    marker.rotation.x = -Math.PI / 2;
    marker.visible = false;
    scene.add(marker);
    if (Q.details && level !== 'medium') {
      const spots = new Float32Array(600 * 3);
      for (let i = 0; i < 600; i++) spots.set([(i * 7.31) % 18 - 9, .3 + (i * .577) % 2.8, (i * 3.77) % 14 - 7], i * 3);
      const geometry = new THREE.BufferGeometry();
      geometry.setAttribute('position', new THREE.BufferAttribute(spots, 3));
      dust = new THREE.Points(geometry, new THREE.PointsMaterial({ color: '#fff2cf', size: .012, transparent: true, opacity: .5 }));
      materials.set('dust', dust.material);
      scene.add(dust);
    }
    screens.forEach(s => arcadeScreen(s, 0));
    sunDirty = true;
    wake();
  }

  /* ---------- walking ---------- */
  const hits = (x, z) => {
    for (const [x1, z1, x2, z2] of WALLS) {
      const dx = x2 - x1, dz = z2 - z1, t = clamp(((x - x1) * dx + (z - z1) * dz) / (dx * dx + dz * dz), 0, 1);
      if (Math.hypot(x - x1 - dx * t, z - z1 - dz * t) < BODY + .09) return true;
    }
    return blocks.some(([x1, z1, x2, z2]) => x > x1 - BODY && x < x2 + BODY && z > z1 - BODY && z < z2 + BODY);
  };
  const clear = (a, b) => {
    const n = Math.ceil(Math.hypot(b[0] - a[0], b[1] - a[1]) / .1);
    for (let i = 1; i <= n; i++) if (hits(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n)) return false;
    return true;
  };

  // A* over a fine grid, then straightened so the walk looks like a person's, not a robot's.
  function route(to) {
    const cols = Math.round(18 / CELL) + 1, rows = Math.round(14 / CELL) + 1;
    const point = i => [(i % cols) * CELL - 9, Math.floor(i / cols) * CELL - 7];
    const nearest = (x, z) => {
      let best = -1, score = Infinity;
      for (let i = 0; i < cols * rows; i++) {
        const [px, pz] = point(i), d = (px - x) ** 2 + (pz - z) ** 2;
        if (d < score && !hits(px, pz)) { best = i; score = d; }
      }
      return best;
    };
    const start = nearest(me.x, me.z), goal = nearest(to[0], to[1]);
    const cost = new Map([[start, 0]]), from = new Map(), open = [[0, start]], done = new Set();
    while (open.length) {
      let at = 0;
      for (let i = 1; i < open.length; i++) if (open[i][0] < open[at][0]) at = i;
      const [, here] = open.splice(at, 1)[0];
      if (here === goal) break;
      if (done.has(here)) continue;
      done.add(here);
      const cx = here % cols, cz = Math.floor(here / cols);
      for (let dx = -1; dx <= 1; dx++) for (let dz = -1; dz <= 1; dz++) {
        const x = cx + dx, z = cz + dz;
        if ((!dx && !dz) || x < 0 || z < 0 || x >= cols || z >= rows) continue;
        const next = z * cols + x;
        if (hits(...point(next)) || (dx && dz && (hits(...point(cz * cols + x)) || hits(...point(z * cols + cx))))) continue;
        const total = cost.get(here) + Math.hypot(dx, dz);
        if (total >= (cost.get(next) ?? Infinity)) continue;
        cost.set(next, total);
        from.set(next, here);
        const [px, pz] = point(next), [gx, gz] = point(goal);
        open.push([total + Math.hypot(px - gx, pz - gz) / CELL, next]);
      }
    }
    if (start !== goal && !from.has(goal)) return null;
    const path = [];
    for (let i = goal; i !== start; i = from.get(i)) path.unshift(point(i));
    path.unshift([me.x, me.z]);
    const short = [path[0]];
    for (let i = 0; i < path.length - 1;) {
      let j = path.length - 1;
      while (j > i + 1 && !clear(path[i], path[j])) j--;
      short.push(path[j]);
      i = j;
    }
    return short;
  }

  function walkTo(to, look, done, quick = false) {
    const path = route(to);
    if (!path) return done?.();
    const lengths = path.slice(1).map((p, i) => Math.hypot(p[0] - path[i][0], p[1] - path[i][1]));
    const total = lengths.reduce((a, b) => a + b, 0);
    const end = path.at(-1);
    let yaw = null, pitch = -.06;
    if (look) {
      yaw = Math.atan2(end[0] - look.x, end[1] - look.z);
      pitch = Math.atan2(look.y - EYE, Math.hypot(look.x - end[0], look.z - end[1]));
    }
    const ms = calm.matches ? 0 : quick ? clamp(total / 7, .5, 1.3) * 1000 : clamp(total / 3.2, .55, 3.2) * 1000;
    tour = { path, lengths, total, yaw, pitch, done, ms, start: performance.now(), from: me.yaw };
    me.vx = me.vz = 0;
    wake();
  }
  function along(distance) {
    const { path, lengths } = tour;
    let d = distance;
    for (let i = 0; i < lengths.length; i++) {
      if (d <= lengths[i] || i === lengths.length - 1) {
        const k = lengths[i] ? Math.min(1, d / lengths[i]) : 1;
        return [path[i][0] + (path[i + 1][0] - path[i][0]) * k, path[i][1] + (path[i + 1][1] - path[i][1]) * k];
      }
      d -= lengths[i];
    }
    return path.at(-1);
  }

  // Walk up to a tool, turn to it, then open it.
  function use(t) {
    if (t.robot && Math.hypot(me.x - .9, me.z + 1.3) < 3.2) {
      robot.cheer = performance.now();
      return pick(t.id);
    }
    walkTo(t.stand, t.look, () => { if (t.robot) robot.cheer = performance.now(); pick(t.id); });
  }

  /* ---------- controls ---------- */
  const MOVES = { KeyW: [0, 1], ArrowUp: [0, 1], KeyS: [0, -1], ArrowDown: [0, -1], KeyA: [-1, 0], KeyD: [1, 0] };
  const busy = () => panel || document.querySelector('dialog[open]');
  const typing = e => e.target.matches?.('input,textarea,select');
  addEventListener('keydown', e => {
    if (busy() || typing(e) || e.ctrlKey || e.metaKey || e.altKey) return;
    // e.code is the physical key, so walking works with a Persian keyboard layout too.
    if (MOVES[e.code] || e.code === 'ArrowLeft' || e.code === 'ArrowRight' || e.code.startsWith('Shift')) {
      keys.add(e.code);
      if (!e.code.startsWith('Shift')) { tour = null; e.preventDefault(); }
      touched = true;
      wake();
    } else if ((e.code === 'KeyE' || e.code === 'Enter') && aimed && !e.target.closest?.('button')) {
      e.preventDefault();
      if (aimed.book) pick('folder:' + aimed.book.name);
      else use(aimed.tool);
    }
  });
  addEventListener('keyup', e => keys.delete(e.code));
  addEventListener('blur', () => keys.clear());

  const ray = new THREE.Raycaster(), ndc = new THREE.Vector2(), spot = new THREE.Vector3();
  function under(x, y) {
    ndc.set(x, y);
    ray.setFromCamera(ndc, camera);
    let best = null, near = Infinity;
    const test = (box, result) => {
      if (!ray.ray.intersectBox(box, spot)) return;
      const d = spot.distanceTo(camera.position);
      if (d < near && !walled(me.x, me.z, spot.x, spot.z)) { near = d; best = { ...result, distance: d }; }
    };
    for (const b of books) test(b.box, { book: b });
    for (const t of tools) if (t.id !== 'home' || !best?.book) test(t.box, { tool: t });
    // binders sit inside the bookcase, so they win over it
    if (best?.tool?.id === 'home') for (const b of books) if (ray.ray.intersectBox(b.box, spot)) return { book: b, distance: spot.distanceTo(camera.position) };
    return best;
  }
  const screenPoint = e => {
    const r = canvas.getBoundingClientRect();
    return [(e.clientX - r.left) / r.width * 2 - 1, -(e.clientY - r.top) / r.height * 2 + 1];
  };

  let drag = null, pointer = null;
  canvas.addEventListener('pointerdown', e => {
    if (busy() || e.button > 0) return;
    drag = { x: e.clientX, y: e.clientY, lx: e.clientX, ly: e.clientY, moved: false };
    canvas.setPointerCapture(e.pointerId);
    touched = true;
  });
  canvas.addEventListener('pointermove', e => {
    if (busy()) return;
    if (document.pointerLockElement === canvas) {
      me.wantYaw -= e.movementX * .0022 * gfx.speed;
      me.wantPitch = clamp(me.wantPitch - e.movementY * .0022 * gfx.speed, -1, 1);
      tour = null;
    } else if (drag) {
      if (Math.abs(e.clientX - drag.x) + Math.abs(e.clientY - drag.y) > 6) drag.moved = true;
      if (drag.moved) {
        tour = null;
        me.wantYaw += (e.clientX - drag.lx) * .0042 * gfx.speed;
        me.wantPitch = clamp(me.wantPitch + (e.clientY - drag.ly) * .0034 * gfx.speed, -1, 1);
      }
      drag.lx = e.clientX; drag.ly = e.clientY;
    } else pointer = screenPoint(e);
    wake();
  });
  canvas.addEventListener('pointerup', e => {
    const was = drag;
    drag = null;
    if (!was || was.moved || busy()) return;
    const locked = document.pointerLockElement === canvas;
    const [x, y] = locked ? [0, 0] : screenPoint(e);
    const hit = under(x, y);
    if (hit?.book) return walkTo([hit.book.g.position.x, -4.9], hit.book.top, () => pick('folder:' + hit.book.name));
    if (hit?.tool) return use(hit.tool);
    // a click on the floor walks there
    ndc.set(x, y);
    ray.setFromCamera(ndc, camera);
    const o = ray.ray.origin, d = ray.ray.direction;
    if (d.y < -.05) {
      const k = -o.y / d.y, fx = o.x + d.x * k, fz = o.z + d.z * k;
      if (k < 16 && Math.abs(fx) < 9 && Math.abs(fz) < 7) {
        walkTo([fx, fz], null);
        marker.userData.at = performance.now();
        marker.position.set(fx, .03, fz);
      }
    }
    if (gfx.lock && !locked) canvas.requestPointerLock?.();
  });
  canvas.addEventListener('pointercancel', () => drag = null);
  canvas.addEventListener('pointerleave', () => pointer = null);
  canvas.addEventListener('click', e => e.stopPropagation());
  canvas.addEventListener('wheel', e => {
    if (busy() || e.ctrlKey) return;
    tour = null;
    const s = -Math.sign(e.deltaY) * 2.4;
    me.vx -= Math.sin(me.yaw) * s; me.vz -= Math.cos(me.yaw) * s;
    wake();
  }, { passive: true });

  /* ---------- the loop ---------- */
  function move(dt, now) {
    if (tour) {
      const t = tour.ms ? Math.min(1, (now - tour.start) / tour.ms) : 1;
      const s = ease(t) * tour.total;
      const [x, z] = along(s);
      const [ax, az] = along(Math.min(tour.total, s + .9));
      me.step += Math.hypot(x - me.x, z - me.z);
      me.x = x; me.z = z;
      let yaw = Math.hypot(ax - x, az - z) > .2 ? Math.atan2(x - ax, z - az) : me.wantYaw;
      let pitch = -.06;
      const arrive = tour.total > .3 ? clamp((t - .55) / .45, 0, 1) : clamp(t * 1.4, 0, 1);
      if (tour.yaw !== null) { yaw += wrap(tour.yaw - yaw) * ease(arrive); pitch += (tour.pitch - pitch) * ease(arrive); }
      me.wantYaw = me.yaw + wrap(yaw - me.yaw);
      me.wantPitch = pitch;
      if (t === 1) { const { done } = tour; me.yaw = me.wantYaw; me.pitch = me.wantPitch; tour = null; done?.(); }
    } else {
      let fx = 0, fz = 0;
      for (const code of keys) if (MOVES[code]) { fx += MOVES[code][0]; fz += MOVES[code][1]; }
      if (keys.has('ArrowLeft')) me.wantYaw += dt * 2 * gfx.speed;
      if (keys.has('ArrowRight')) me.wantYaw -= dt * 2 * gfx.speed;
      const run = keys.has('ShiftLeft') || keys.has('ShiftRight') ? 4.6 : 2.7;
      const len = Math.hypot(fx, fz) || 1, sin = Math.sin(me.yaw), cos = Math.cos(me.yaw);
      const tx = panel ? 0 : (fx * cos - fz * sin) / len * run, tz = panel ? 0 : (-fx * sin - fz * cos) / len * run;
      me.vx += (tx - me.vx) * damp(9, dt);
      me.vz += (tz - me.vz) * damp(9, dt);
      const nx = me.x + me.vx * dt, nz = me.z + me.vz * dt;
      const ox = me.x, oz = me.z;
      if (!hits(nx, me.z)) me.x = nx; else me.vx = 0;
      if (!hits(me.x, nz)) me.z = nz; else me.vz = 0;
      me.step += Math.hypot(me.x - ox, me.z - oz);
    }
    const k = damp(tour ? 7 : 20, dt);
    me.yaw += (me.wantYaw - me.yaw) * k;
    me.pitch += (me.wantPitch - me.pitch) * k;
  }

  function animate(dt, now) {
    for (const door of doors) {
      const want = Math.hypot(me.x - door.x, me.z - door.z) < 2.3 ? 1 : 0;
      if (Math.abs(want - door.open) > .002) {
        door.open += (want - door.open) * damp(6, dt);
        for (const { leaf, home, side } of door.leaves) leaf.position.z = home + side * .86 * door.open;
      }
    }
    for (const b of books) {
      const want = hover?.book === b || aimed?.book === b ? -6.4 : -6.56;
      b.g.position.z += (want - b.g.position.z) * damp(12, dt);
    }
    if (!calm.matches) {
      // the sorter bobs, watches you, and lifts its arms when you use it
      const dx = me.x - robot.g.position.x, dz = me.z - robot.g.position.z;
      const turn = Math.atan2(dx, dz);
      robot.g.rotation.y += wrap(turn - robot.g.rotation.y) * damp(2.5, dt);
      robot.body.position.y = data.enabled ? Math.abs(Math.sin(now / 420)) * .03 : Math.sin(now / 1100) * .007;
      robot.head.rotation.z = Math.sin(now / 1700) * .06;
      const cheer = Math.max(0, 1 - (now - robot.cheer) / 1400);
      robot.arms.forEach((arm, i) => arm.rotation.z = (i ? 1 : -1) * (.14 + cheer * 2.2 + cheer * Math.sin(now / 80) * .25));
      if (dust) { dust.rotation.y = Math.sin(now / 24000) * .05; dust.position.y = Math.sin(now / 3200) * .08; }
      if (Q.details && frames % 6 === 0) screens.forEach(s => arcadeScreen(s, now));
      for (const t of tools) if (t.id === 'power') { t.at.y = 1.95 + robot.body.position.y; }
    }
    const d = new Date();
    clock[0].rotation.z = -(d.getHours() % 12 + d.getMinutes() / 60) * Math.PI / 6;
    clock[1].rotation.z = -(d.getMinutes() + d.getSeconds() / 60) * Math.PI / 30;
    clock[2].rotation.z = -(d.getSeconds() + (calm.matches ? 0 : d.getMilliseconds() / 1000)) * Math.PI / 30;

    flights = flights.filter(f => {
      const t = clamp((now - f.start) / 1800, 0, 1), k = ease(t);
      f.g.visible = now >= f.start;
      f.curve.getPoint(k, f.g.position);
      f.g.rotation.set(k * 6, k * 8, 0);
      f.g.scale.setScalar(1 - .4 * k);
      if (t < 1) return true;
      drop(f.g);
      return false;
    });

    // a ring on the floor where you clicked, or in front of the tool you point at
    const target = hover?.tool || aimed?.tool;
    const since = now - (marker.userData.at || -1e9);
    if (since < 900) {
      marker.visible = true;
      marker.material.opacity = 1 - since / 900;
      marker.material.color.set('#ffffff');
      marker.scale.setScalar(1 + since / 700);
    } else if (target && !panel) {
      marker.visible = true;
      marker.position.set((target.box.min.x + target.box.max.x) / 2, .03, (target.box.min.z + target.box.max.z) / 2);
      marker.material.opacity = .55 + Math.sin(now / 250) * .25;
      marker.material.color.set(target.color);
      const size = Math.max(target.box.max.x - target.box.min.x, target.box.max.z - target.box.min.z);
      marker.scale.setScalar(size * 2.4);
    } else marker.visible = false;
  }

  const point = new THREE.Vector3();
  function project(v) {
    point.copy(v).project(camera);
    return point.z < 1 ? [(point.x + 1) / 2 * width, (1 - point.y) / 2 * height] : null;
  }
  function overlay() {
    const locked = document.pointerLockElement === canvas;
    aimed = null;
    if (!panel && !tour) {
      const hit = under(...(locked || !pointer ? [0, 0] : pointer));
      if (hit && (hit.distance < 4.2 || (pointer && !locked))) aimed = hit;
    }
    canvas.style.cursor = drag?.moved ? 'grabbing' : aimed ? 'pointer' : 'grab';
    const shown = [];
    for (const t of tools) {
      const distance = Math.hypot(t.at.x - me.x, t.at.z - me.z);
      if (frames % 5 === 0) t.seen = distance < 11.5 && !walled(me.x, me.z, t.at.x, t.at.z);
      const p = t.seen && !panel ? project(t.at) : null;
      const on = p && p[0] > -40 && p[0] < width + 40 && p[1] > -40 && p[1] < height + 40;
      t.el.classList.toggle('gone', !on);
      t.el.classList.toggle('on', aimed?.tool === t || hover === t);
      if (on) shown.push({ t, p, distance });
    }
    // the nearest tag keeps its place; the ones behind it step up out of the way
    const taken = [];
    for (const { t, p, distance } of shown.sort((a, b) => a.distance - b.distance)) {
      const w = t.el.offsetWidth, h = t.el.offsetHeight;
      const x = clamp(p[0] - w / 2, 8, width - w - 8);
      let y = clamp(p[1] - h / 2, 70, height - h - 60);
      for (let again = true; again;) {
        again = false;
        for (const o of taken) if (x < o.x + o.w && x + w > o.x && y < o.y + o.h && y + h > o.y) { y = o.y - h - 6; again = true; }
      }
      taken.push({ x, y, w, h });
      t.el.style.transform = `translate(${x}px, ${y}px) scale(${clamp(1.15 - distance * .05, .75, 1)})`;
    }
    const text = aimed?.book ? `Open ${aimed.book.name}, ${aimed.book.n.toLocaleString('en-US')} item${aimed.book.n === 1 ? '' : 's'}` : aimed?.tool ? aimed.tool.title : '';
    if (hud.prompt.dataset.text !== text) {
      hud.prompt.dataset.text = text;
      hud.prompt.lastChild.textContent = text;
      hud.prompt.classList.toggle('on', !!text);
    }
  }

  function frame(now) {
    if (!running) return;
    requestAnimationFrame(frame);
    // Behind an open page the house only needs to tick over; an unfocused window even less.
    const still = panel && !tour && Math.abs(me.shift - wantShift()) < 1;
    const fps = !document.hasFocus() ? 15 : still ? (level === 'low' ? 4 : 24) : Q.fps;
    // Paced by due time, so a 144 Hz screen still gets the full 60.
    if (fps) {
      if (now < due - 2) return;
      due = Math.max(due + 1000 / fps, now);
    }
    const dt = Math.min(.1, (now - last) / 1000 || .016);
    const gap = now - last;
    last = now;
    frames++;

    move(dt, now);
    const moving = tour || Math.hypot(me.vx, me.vz) > .05 || drag?.moved || flights.length;
    const bob = gfx.bob && !calm.matches ? Math.sin(me.step * 5.2) * .028 * Math.min(1, moving ? 1 : 0) : 0;
    idle += (bob - idle) * damp(14, dt);
    const breathe = calm.matches ? 0 : Math.sin(now / 1300) * .004;
    camera.position.set(me.x, EYE + idle + breathe, me.z);
    camera.rotation.set(me.pitch, me.yaw, 0);
    me.shift += (wantShift() - me.shift) * (calm.matches ? 1 : damp(6, dt));
    if (Math.abs(me.shift) > 1) camera.setViewOffset(width, height, me.shift, 0, width, height);
    else camera.clearViewOffset();
    camera.updateMatrixWorld();

    animate(dt, now);
    renderer.shadowMap.needsUpdate = sunDirty || (Q.shadows > 0 && level !== 'medium' && frames % 3 === 0);
    sunDirty = false;
    renderer.render(scene, camera);
    overlay();
    measure(now, gap, still);
  }

  // Frame meter, and the step down that "Auto" takes on a machine that cannot keep up.
  let count = 0, spent = 0;
  function measure(now, gap, still) {
    if (!still && document.hasFocus() && gap < 500) { count++; spent += gap; }
    if (now - meterAt < 1000) return;
    meterAt = now;
    if (!count) return;
    const real = 1000 / (spent / count);
    hud.meter.hidden = !gfx.meter;
    hud.meter.textContent = `${Math.round(real)} fps, ${level}`;
    if (gfx.preset === 'auto' && level !== 'low' && count > 8) {
      slow = real < Math.min(Q.fps || 60, 60) * .62 ? slow + 1 : 0;
      if (slow >= 3) {
        slow = 0;
        level = level === 'ultra' || level === 'high' ? 'medium' : 'low';
        build();
        onLevel?.(level);
      }
    }
    count = spent = 0;
  }

  // On wide windows an open page sits on the right, so the tool shows in the strip on the left.
  function wantShift() {
    if (!panel || width < 1000) return 0;
    const strip = width - Math.min(860, width - 300);
    return width / 2 - strip / 2;
  }

  function wake() {
    if (running || document.hidden || !scene) return;
    running = true;
    last = performance.now() - 16;
    due = 0;
    requestAnimationFrame(frame);
  }
  document.addEventListener('visibilitychange', () => { if (document.hidden) { running = false; keys.clear(); } else wake(); });

  new ResizeObserver(() => {
    width = canvas.clientWidth; height = canvas.clientHeight;
    if (!width || !height) return;
    renderer.setSize(width, height, false);
    camera.aspect = width / height;
    fit();
    wake();
  }).observe(canvas);
  // tall windows need a wider lens to feel like a room
  function fit() {
    camera.fov = camera.aspect < 1 ? Math.min(95, gfx.fov / Math.max(.6, camera.aspect)) : gfx.fov;
    camera.updateProjectionMatrix();
  }

  width = canvas.clientWidth || innerWidth; height = canvas.clientHeight || innerHeight;
  camera.aspect = width / height;
  fit();
  build();
  // Canvas text is drawn once, so wait for the embedded fonts and draw again.
  document.fonts.load('700 30px Instrument').then(() => document.fonts.load('800 40px Bricolage')).then(build, () => {});

  // step in from the front door
  if (!calm.matches) {
    me.z = 6.55; me.pitch = me.wantPitch = -.3;
    setTimeout(() => { if (!touched && !panel && !tour) walkTo([0, 4.4], new THREE.Vector3(0, 1.2, -4), null); }, 350);
  }

  return {
    theme(name) { if (name !== themeName) { themeName = name; build(); } },
    update(next) {
      if (JSON.stringify(next) === JSON.stringify(data)) return;
      data = next;
      contents();
      wake();
    },
    // A page was opened (or closed with null). Stroll over to its tool if we are not there yet.
    panel(id) {
      const next = id === 'folder' ? 'home' : id;
      if (next === panel) return;
      panel = next;
      keys.clear();
      drag = null;
      labels.classList.toggle('gone', !!panel);
      if (panel) {
        if (document.pointerLockElement) document.exitPointerLock();
        hud.prompt.classList.remove('on');
        hud.prompt.dataset.text = '';
        const t = tools.find(x => x.id === panel);
        const near = t && Math.hypot(me.x - t.stand[0], me.z - t.stand[1]) < 1;
        if (t && !near) walkTo(t.stand, t.look, null, true);
      }
      wake();
    },
    goto(id) {
      const t = tools.find(x => x.id === id);
      if (t) use(t);
    },
    sorted(categories) {
      if (calm.matches || document.hidden) return;
      robot.cheer = performance.now();
      categories.slice(0, 8).forEach((name, i) => {
        const book = books.find(b => b.name === name);
        if (!book) return;
        const g = group(scene, -1.55, .6, 1.7);
        part(g, shapes.box(.3, .27, .3, .025), mat('#d2a06a'));
        part(g, shapes.box(.31, .09, .31, .01), mat(book.color), 0, .02);
        // out of the hall, through the library door, onto the shelf
        const curve = new THREE.CatmullRomCurve3([g.position.clone(), new THREE.Vector3(-1.9, 2.1, -1.5), new THREE.Vector3(-3, 1.9, -3.5), book.top.clone()]);
        flights.push({ g, curve, start: performance.now() + i * 260 });
      });
      wake();
    },
    where: () => ({ x: me.x, z: me.z, yaw: me.yaw }),
    tools: () => tools.map(t => ({ id: t.id, title: t.title, color: t.color, x: t.look.x, z: t.look.z })),
    graphics: () => ({ ...gfx, level, ...quality() }),
    set(patch) {
      const tuned = ['scale', 'shadows', 'fps', 'details'].some(k => k in patch);
      if (tuned) {
        const q = quality();
        gfx.custom = { scale: q.scale, shadows: q.shadows, fps: q.fps, details: q.details, lights: q.lights, ...patch };
        gfx.preset = 'custom';
      } else Object.assign(gfx, patch);
      if ('preset' in patch) level = gfx.preset === 'auto' ? guess() : gfx.preset === 'custom' ? 'medium' : gfx.preset;
      if (tuned) level = 'medium';
      try { localStorage.gfx = JSON.stringify(gfx); } catch {}
      // smooth edges are fixed when the canvas is created
      if ('preset' in patch && (gfx.preset !== 'low') !== smooth) return location.reload();
      if (tuned || 'preset' in patch) build();
      fit();
      wake();
    },
  };
}

window.Room = { init, rooms: ROOMS, walls: WALLS };
