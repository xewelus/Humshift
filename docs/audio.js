/* Humshift's continuously generated stereo engine, adapted from Engine.cs. */
const PITCH = [31, 185, 51, 260, 67, 133, 50, 97, 37, 156, 58, 208];
const AIR = [0.14, 1.3, 0.32, 0.94, 0.71, 0.65, 0.08, 1.1, 0.19, 0.32, 0.26, 1.2];
const CUT = [500, 3300, 820, 2150, 690, 1550, 400, 1050, 350, 2400, 820, 1800];
const PULSE = [0.49, 0.02, 0.28, 0.05, 0.11, 0.015, 0.01, 0.14, 0.42, 0.07, 0.22, 0.04];
const RPM = [122, 171, 211, 327, 268, 138],
  RES = [680, 410, 1350, 1880, 2220, 870];
const BLADES = [6, 5, 7, 6, 5, 8],
  BUZZ = [0.18, 0.34, 0.23, 0.27, 0.25, 0.31];
const TAU = 2 * Math.PI;
class Humshift extends AudioWorkletProcessor {
  constructor() {
    super();
    this.settings = {
      volume: 24,
      bass: 72,
      buzz: 65,
      width: 80,
      movement: 15,
      rate: 55,
      floor: 65,
      count: 4,
      room: 0,
      orbit: true,
    };
    this.voices = [];
    this.voiceId = 0;
    this.recent = [];
    this.time = 0;
    this.next = 0;
    this.allowed = 0;
    this.turn = 0;
    this.master = 0;
    this.power = 0;
    this.boost = 1;
    this.goal = 1;
    this.wet = 0;
    this.spread = 0;
    this.delayMix = 0;
    this.cathedralMix = 0;
    this.left = new Float64Array(Math.ceil(sampleRate * 0.2) + 2);
    this.right = new Float64Array(this.left.length);
    this.cursor = 0;
    this.hall = [1493, 1601, 1747, 1867].map(
      (n) => new Float64Array(Math.max(1, Math.round((n * sampleRate) / 44100))),
    );
    this.hallPos = [0, 0, 0, 0];
    this.hallFilter = [0, 0, 0, 0];
    this.publish = 0;
    this.refresh = false;
    this.manualAllowed = 0;
    this.restoreQueue = null;
    const scale = 44100 / sampleRate,
      alpha = (x) => 1 - Math.pow(1 - x, scale);
    this.coeff = {
      slow: alpha(0.017),
      back: alpha(0.2),
      shadow: alpha(0.23),
      master: alpha(0.00042),
      hall: alpha(0.22),
      power: alpha(0.000125),
      up: alpha(0.000055),
      down: alpha(0.00022),
    };
    this.delays = [1217, 4481, 1601, 5501].map((n) => Math.round((n * sampleRate) / 44100));
    this.port.onmessage = (e) => this.message(e.data);
  }
  message(data) {
    if (!data || typeof data !== "object") return;
    if (data.type === "settings" && data.settings) {
      const oldCount = this.settings.count;
      for (const key of ["volume", "bass", "buzz", "width", "movement", "rate", "floor", "count", "room"]) {
        const x = data.settings[key];
        if (typeof x !== "number" || !Number.isFinite(x)) continue;
        const limits = key === "count" ? [2, 6] : key === "room" ? [0, 4] : [0, 100];
        this.settings[key] = Math.max(
          limits[0],
          Math.min(limits[1], key === "count" || key === "room" ? Math.round(x) : x),
        );
      }
      if (typeof data.settings.orbit === "boolean") this.settings.orbit = data.settings.orbit;
      if (this.restoreQueue && oldCount !== this.settings.count) this.restoreQueue = null;
    } else if (data.type === "change") {
      this.restoreQueue = null;
      this.refresh = true;
    } else if (data.type === "restore" && Array.isArray(data.voices)) {
      const list = data.voices;
      if (
        list.length < 2 ||
        list.length > 6 ||
        !list.every(
          (v) =>
            v &&
            Number.isInteger(v.kind) &&
            v.kind >= 0 &&
            v.kind < 18 &&
            Number.isFinite(v.hz) &&
            v.hz > 10 &&
            v.hz < 500 &&
            Number.isFinite(v.angle) &&
            Number.isInteger(v.slot) &&
            v.slot >= 0 &&
            v.slot < list.length,
        ) ||
        new Set(list.map((v) => v.slot)).size !== list.length
      )
        return;
      this.settings.count = list.length;
      if (this.time < 0.2) {
      for (const old of this.voices) {
        this.retire(old, 0.12);
        if (!old.hidden) old.hiddenAt = this.time;
        old.hidden = true;
        old.end = old.hiddenAt + 0.12;
      }
        this.voices.push(...list.map((v) => this.makeVoice(v.slot, v.kind, v.hz, v.angle, 2 + v.slot * 0.6)));
        this.restoreQueue = null;
        this.refresh = false;
        this.allowed = this.time + 8;
        this.next = this.allowed + (0.65 + Math.random() * 0.7) * (2 + (1 - this.settings.rate * 0.01) ** 2 * 160);
        this.publish = 0;
        return;
      }
      this.restoreQueue = list
        .slice()
        .sort((a, b) => a.slot - b.slot)
        .map((v) => ({ ...v }));
      for (const v of this.voices)
        if (v.end === Infinity && v.slot >= list.length)
          this.restoreQueue.push({ slot: v.slot, remove: true });
      this.refresh = false;
    }
  }
  makeVoice(slot, kind, hz, angle, fade) {
    const fan = kind >= 12 ? kind - 12 : -1,
      base = fan < 0 ? kind : fan * 2 + 1;
    return {
      slot,
      id: ++this.voiceId,
      kind: base,
      fan,
      baseHz: hz,
      azimuth: angle,
      angle: 0,
      born: this.time,
      fade,
      distance: 1.15,
      fromDistance: 1.15,
      travel: 6 + Math.random() * 2,
      departing: false,
      retireAt: 0,
      retireDistance: 0.55,
      retireGain: 1,
      gain: 0,
      end: Infinity,
      state: (Math.random() * 4294967295) >>> 0 || 1,
      phase: 0,
      noise: 0,
      slow: 0,
      low: 0,
      mid: 0,
      back: 0,
      rear: 0,
      depth: 0,
      pan: 0,
      level: 0,
      shadow: 0,
      filter: 0,
      speed: 0,
      motionAge: 0,
      index: 0,
      history: new Float64Array(Math.ceil((sampleRate * 28) / 44100) + 3),
    };
  }
  add(slot, immediate = false, excluded = new Set()) {
    let choices = [];
    for (let i = slot % 2; i < 12; i += 2)
      if (!excluded.has(i) && !this.voices.some((v) => v.end === Infinity && v.kind === i) && !this.recent.includes(i))
        choices.push(i);
    if (!choices.length)
      for (let i = slot % 2; i < 12; i += 2)
        if (!excluded.has(i) && !this.voices.some((v) => v.end === Infinity && v.kind === i)) choices.push(i);
    if (!choices.length) return;
    if (this.settings.count >= 4 && slot % 2) {
      const preferred = (slot >> 1) % 2,
        family = choices.filter((i) => Math.floor(i / 2) % 2 === preferred);
      if (family.length) choices = family;
    }
    const k = choices[Math.floor(Math.random() * choices.length)];
    this.recent.push(k);
    if (this.recent.length > 3) this.recent.shift();
    const fan = slot % 2 && !(this.time > 0 && k >= 5 && this.turn % 5 === 0) ? Math.floor(k / 2) : -1;
    const kind = fan < 0 ? k : 12 + fan,
      hz = (fan < 0 ? PITCH[k] : RPM[fan]) * (0.91 + 0.18 * Math.random());
    const voice = this.makeVoice(
      slot, kind, hz, (slot * TAU) / this.settings.count + (Math.random() - 0.5) * 0.2, immediate ? 0.12 : 5,
    );
    if (immediate || this.time < 0.01) voice.distance = voice.fromDistance = 0.55;
    this.voices.push(voice);
  }
  retire(v, duration = 7) {
    if (v.end !== Infinity) return;
    v.departing = true;
    v.retireAt = this.time;
    v.retireDistance = v.distance;
    v.retireGain = v.gain;
    v.travel = duration;
    v.end = this.time + duration;
  }
  update(dt) {
    const s = this.settings,
      t = this.time;
    this.voices = this.voices.filter((v) => t < v.end);
    if (this.refresh && t >= this.manualAllowed) {
      this.restoreQueue = null;
      const previous = new Set(this.voices.filter((v) => v.end === Infinity).map((v) => v.kind));
      for (const v of this.voices) {
        this.retire(v, 0.12);
        if (!v.hidden) v.hiddenAt = t;
        v.hidden = true;
        v.end = v.hiddenAt + 0.12;
      }
      for (let i = 0; i < s.count; i++) this.add(i, true, previous);
      this.refresh = false;
      this.manualAllowed = t + 0.12;
      this.allowed = t + 8;
      this.next = this.allowed + (0.65 + Math.random() * 0.7) * (2 + (1 - s.rate * 0.01) ** 2 * 160);
      this.publish = 0;
    }
    if (this.restoreQueue && t >= this.allowed) {
      const v = this.restoreQueue.shift();
      for (const old of this.voices) if (old.end === Infinity && old.slot === v.slot) this.retire(old);
      if (!v.remove) this.voices.push(this.makeVoice(v.slot, v.kind, v.hz, v.angle, 5));
      this.allowed = t + 8;
      if (!this.restoreQueue.length) {
        this.restoreQueue = null;
        this.next = this.allowed + (0.65 + Math.random() * 0.7) * (2 + (1 - s.rate * 0.01) ** 2 * 160);
      }
    } else if (!this.restoreQueue) {
      const due = t >= this.allowed && t >= this.next,
        target = this.turn % s.count,
        previous = new Map();
      if (due) {
        this.refresh = false;
        this.turn = t > 0 ? this.turn + 1 : 1;
        this.allowed = t === 0 ? 0 : t + 8;
        this.next = t + 8 + (0.65 + Math.random() * 0.7) * (2 + (1 - s.rate * 0.01) ** 2 * 160);
      }
      for (const v of this.voices)
        if (v.end === Infinity && (v.slot >= s.count || (due && v.slot === target))) {
          previous.set(v.slot, v.kind);
          this.retire(v, 6 + Math.random() * 2);
        }
      for (let i = 0; i < s.count; i++)
        if (!this.voices.some((v) => v.end === Infinity && v.slot === i))
          this.add(i, false, new Set(previous.has(i) ? [previous.get(i)] : []));
    }
    if (t >= this.publish) {
      this.publish = t + 0.1;
      this.port.postMessage({
        voices: this.voices
          .filter((v) => !v.hidden)
          .sort((a, b) => a.slot - b.slot)
          .map((v) => ({
            kind: v.fan < 0 ? v.kind : 12 + v.fan,
            hz: v.baseHz,
            angle: (v.azimuth + v.angle) % TAU,
            slot: v.slot,
            id: v.id,
            distance: v.distance,
            active: !v.departing,
          })),
      });
    }
    const total = this.voices.filter((v) => v.end === Infinity).length,
      smooth = 1 - Math.exp(-dt * 3);
    this.wet += ([0.21, 0.36, 0.025, 0.29, 0][s.room] - this.wet) * smooth;
    this.cathedralMix += ((s.room === 4 ? 1 : 0) - this.cathedralMix) * smooth;
    this.delayMix += ((s.room === 1 ? 1 : s.room === 3 ? 0.48 : 0) - this.delayMix) * smooth;
    this.spread += ((s.room === 3 ? 0.44 : 1) * s.width * 0.01 - this.spread) * smooth;
    for (const v of this.voices) {
      const motionDt = dt * s.movement * 0.01;
      v.angle += motionDt * (s.orbit ? (v.slot % 2 === 0 ? -0.12 : 0.19) * (1 + 0.14 * (v.kind % 4)) : 0.018);
      v.motionAge += motionDt;
      const age = t - v.born,
        a = v.azimuth + v.angle;
      const progress = Math.max(0, Math.min(1, (t - (v.departing ? v.retireAt : v.born)) / v.travel));
      const settledDistance = 0.55 + 0.12 * Math.sin(v.motionAge * 0.12 + v.kind);
      v.distance = v.departing ? v.retireDistance + (1.15 - v.retireDistance) * progress : v.fromDistance + (settledDistance - v.fromDistance) * progress;
      v.gain = v.departing ? v.retireGain * (1 - progress) : Math.min(1, age / v.fade);
      const far = v.distance;
      v.rear += ((s.orbit ? 0.5 - 0.5 * Math.cos(a) : 0) * this.spread - v.rear) * smooth;
      v.depth = far;
      v.pan += (Math.sin(a) * this.spread - v.pan) * smooth;
      const freq =
        v.baseHz *
        (1 +
          0.019 * Math.sin(age * 0.37 + v.kind) +
          0.03 * Math.sin(age * 0.126) +
          0.002 * Math.sin(age * 5));
      v.speed = (freq * TAU) / sampleRate;
      const cutoff = v.fan < 0 ? CUT[v.kind] : 1800 + RES[v.fan] * 1.3;
      v.filter = 1 - Math.exp((-6.28 * cutoff) / sampleRate / (1 + v.depth * v.depth * 3));
      const band = (v.kind % 2 === 0 ? s.bass : s.buzz) * 0.01;
      v.level +=
        (band / (1 + 2.7 * v.depth * v.depth) / Math.sqrt(Math.max(1, total)) - v.level) * smooth;
    }
  }
  sample(v) {
    let x = v.state;
    x ^= x << 13;
    x ^= x >>> 17;
    x ^= x << 5;
    v.state = x >>> 0;
    v.noise += v.filter * (v.state / 2147483648 - 1 - v.noise);
    v.slow += this.coeff.slow * (v.noise - v.slow);
    v.phase += v.speed;
    if (v.phase > TAU) v.phase -= TAU;
    const s = Math.sin(v.phase),
      c = Math.cos(v.phase),
      s2 = 2 * s * c;
    const motor =
      0.36 * s + 0.26 * s2 + 0.12 * s * (3 - 4 * s * s) + 0.06 * Math.sin((5 + (v.kind % 5)) * v.phase);
    let result =
      (motor * (1 - 0.53 * AIR[v.kind]) + AIR[v.kind] * (v.noise + v.slow * 1.6)) *
      (1 + PULSE[v.kind] * Math.sin(v.phase * 2));
    if (v.fan >= 0) {
      const f = (TAU * RES[v.fan]) / sampleRate;
      v.low += f * v.mid;
      v.mid += f * (v.noise - v.low - (v.fan % 2 === 0 ? 0.58 : 0.32) * v.mid);
      const blade = Math.sin(v.phase * BLADES[v.fan]),
        whirr = (s + 0.63 * s2 + 0.39 * Math.sin(v.phase * 3) + 0.27 * blade) * (1 + 0.13 * c),
        rush = (v.fan % 2 === 0 ? 0.85 : 0.46) * (v.noise - v.slow) + 0.48 * v.mid + 0.7 * v.slow;
      result = BUZZ[v.fan] * whirr + rush * (1 + 0.19 * blade + 0.08 * s2);
    }
    v.back += this.coeff.back * (result - v.back);
    return result + v.rear * 0.72 * (v.back - result);
  }
  process(inputs, outputs) {
    const output = outputs[0];
    if (!output || output.length < 2) return true;
    const L = output[0],
      R = output[1],
      n = L.length,
      coeff = this.coeff,
      delays = this.delays;
    this.update(n / sampleRate);
    for (let j = 0; j < n; j++) {
      let l = 0,
        r = 0;
      for (const v of this.voices) {
        const resetFade = v.hidden ? Math.max(0, 1 - (this.time - v.hiddenAt) / 0.12) : 1;
        const x = this.sample(v) * v.level * v.gain * resetFade,
          h = v.history;
        h[v.index] = x;
        const lag = ((Math.abs(v.pan) * 28) / 44100) * sampleRate,
          whole = Math.floor(lag),
          frac = lag - whole,
          at = (v.index - whole + h.length) % h.length;
        const delayed = h[at] * (1 - frac) + h[(at - 1 + h.length) % h.length] * frac;
        v.index = (v.index + 1) % h.length;
        v.shadow += coeff.shadow * (delayed - v.shadow);
        const other = delayed + Math.abs(v.pan) * (0.68 * v.shadow - delayed);
        l += v.pan > 0 ? other : x;
        r += v.pan < 0 ? other : x;
      }
      const length = this.left.length,
        cursor = this.cursor;
      const el =
          this.right[(cursor - delays[0] + length) % length] * (1 - this.delayMix) +
          this.right[(cursor - delays[1] + length) % length] * this.delayMix,
        er =
          this.left[(cursor - delays[2] + length) % length] * (1 - this.delayMix) +
          this.left[(cursor - delays[3] + length) % length] * this.delayMix;
      this.left[this.cursor] = l + 0.53 * el;
      this.right[this.cursor] = r + 0.53 * er;
      this.cursor = (this.cursor + 1) % this.left.length;
      this.master += (this.settings.volume * 0.01 - this.master) * coeff.master;
      l += this.wet * el;
      r += this.wet * er;
      for (let i = 0; i < 4; i++)
        this.hallFilter[i] += coeff.hall * (this.hall[i][this.hallPos[i]] - this.hallFilter[i]);
      const a = this.hallFilter[0],
        b = this.hallFilter[1],
        c = this.hallFilter[2],
        e = this.hallFilter[3],
        hl = (a + b - c - e) * 0.5,
        hr = (a - b + c - e) * 0.5;
      this.hall[0][this.hallPos[0]] = 0.18 * l + 0.5 * (a + b + c + e) * 0.9543;
      this.hall[1][this.hallPos[1]] = 0.18 * r + 0.5 * (a - b + c - e) * 0.9511;
      this.hall[2][this.hallPos[2]] = 0.18 * l + 0.5 * (a + b - c - e) * 0.9467;
      this.hall[3][this.hallPos[3]] = 0.18 * r + 0.5 * (a - b - c + e) * 0.9431;
      for (let i = 0; i < 4; i++) this.hallPos[i] = (this.hallPos[i] + 1) % this.hall[i].length;
      l = l * (1 - 0.18 * this.cathedralMix) + this.cathedralMix * hl;
      r = r * (1 - 0.18 * this.cathedralMix) + this.cathedralMix * hr;
      this.power += (0.5 * (l * l + r * r) - this.power) * coeff.power;
      if (j === 0)
        this.goal =
          this.time < 4 || this.power < 0.000025
            ? 1
            : Math.max(1, Math.min(3, (this.settings.floor * 0.00225) / Math.sqrt(this.power)));
      this.boost += (this.goal - this.boost) * (this.goal > this.boost ? coeff.up : coeff.down);
      L[j] = (29000 / 32768) * Math.tanh(this.master * this.boost * l);
      R[j] = (29000 / 32768) * Math.tanh(this.master * this.boost * r);
      this.time += 1 / sampleRate;
    }
    return true;
  }
}
registerProcessor("humshift", Humshift);
