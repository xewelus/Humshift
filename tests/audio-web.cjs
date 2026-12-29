const fs = require("fs"),
  vm = require("vm"),
  assert = require("assert"),
  path = require("path");
const code = fs.readFileSync(path.join(__dirname, "../docs/audio.js"), "utf8");
function engine(rate) {
  let Processor;
  class Base {
    constructor() {
      this.port = {
        messages: [],
        postMessage(m) {
          this.messages.push(m);
        },
      };
    }
  }
  vm.runInNewContext(code, {
    AudioWorkletProcessor: Base,
    sampleRate: rate,
    registerProcessor(name, p) {
      assert.equal(name, "humshift");
      Processor = p;
    },
    Math,
    Float64Array,
    Number,
    Array,
    Set,
    Infinity,
  });
  return new Processor();
}
function send(e, data) {
  e.port.onmessage({ data });
}
function render(e, seconds, rate) {
  let energy = 0,
    difference = 0,
    peak = 0;
  const blocks = Math.ceil((seconds * rate) / 128);
  for (let b = 0; b < blocks; b++) {
    const l = new Float32Array(128),
      r = new Float32Array(128);
    e.process([], [[l, r]]);
    for (let i = 0; i < 128; i++) {
      assert(Number.isFinite(l[i]) && Number.isFinite(r[i]));
      energy += l[i] * l[i] + r[i] * r[i];
      difference += Math.abs(l[i] - r[i]);
      peak = Math.max(peak, Math.abs(l[i]), Math.abs(r[i]));
    }
  }
  return { energy, difference, peak };
}
function voices(e) {
  return e.port.messages.at(-1).voices.filter((v) => v.active !== false);
}
for (const rate of [44100, 48000]) {
  const scene = engine(rate);
  scene.update(0.01);
  const first = scene.voices.filter((v) => v.end === Infinity);
  assert.equal(first.length, 4);
  for (let i = 0; i < first.length; i++) {
    const gap = ((first[(i + 1) % first.length].azimuth - first[i].azimuth + 2 * Math.PI) % (2 * Math.PI));
    assert(gap > 1);
  }
  scene.time = 5;
  scene.next = Infinity;
  scene.update(0.01);
  scene.time = 10;
  scene.allowed = 0;
  scene.next = 0;
  scene.update(0.01);
  const departed = scene.voices.find((v) => v.departing);
  const incoming = scene.voices.find((v) => v.slot === departed.slot && !v.departing);
  assert(departed && incoming && departed.id !== incoming.id);
  assert.notEqual(departed.kind, incoming.kind);
  assert.equal(scene.voices.filter((v) => v.departing).length, 1);
  const departureDistance = departed.distance, arrivalDistance = incoming.distance;
  scene.time += 2;
  scene.update(0.01);
  assert(departed.distance > departureDistance && incoming.distance < arrivalDistance);
  assert(departed.gain < departed.retireGain && incoming.gain > 0);
  const ids = scene.voices.filter((v) => !v.departing).map((v) => v.id);
  const kinds = scene.voices.filter((v) => !v.departing).map((v) => v.kind);
  send(scene, { type: "change" });
  scene.update(0.01);
  assert(scene.voices.filter((v) => !v.departing).every((v) => !ids.includes(v.id)));
  assert(scene.voices.filter((v) => !v.departing).every((v) => !kinds.includes(v.kind)));
  const firstHidden = scene.voices.find((v) => v.hidden);
  const expiry = firstHidden.end;
  const resetIds = scene.voices.filter((v) => !v.departing).map((v) => v.id);
  send(scene, { type: "change" });
  scene.update(0.01);
  assert(scene.voices.filter((v) => v.end === Infinity).length === 4);
  assert.deepEqual(scene.voices.filter((v) => !v.departing).map((v) => v.id), resetIds);
  assert.equal(firstHidden.end, expiry);
  scene.time += 0.13;
  scene.update(0.01);
  assert(scene.voices.filter((v) => !v.departing).every((v) => !resetIds.includes(v.id)));
  const fresh = engine(rate);
  render(fresh, 0.05, rate);
  const initial = [
    { kind: 0, hz: 31, angle: 0, slot: 0 },
    { kind: 12, hz: 122, angle: 1, slot: 1 },
    { kind: 2, hz: 51, angle: 2, slot: 2 },
    { kind: 13, hz: 171, angle: 3, slot: 3 },
  ];
  send(fresh, { type: "restore", voices: initial });
  render(fresh, 0.01, rate);
  assert.deepEqual(voices(fresh).map((v) => v.kind), initial.map((v) => v.kind));
  assert(fresh.next > fresh.time && fresh.restoreQueue === null);
  const e = engine(rate);
  let result = render(e, 5, rate);
  assert(result.energy > 1 && result.difference > 1 && result.peak < 1);
  send(e, { type: "settings", settings: { movement: 0 } });
  render(e, 0.2, rate);
  const frozen = voices(e).map((v) => v.angle);
  render(e, 1, rate);
  assert.deepEqual(
    voices(e).map((v) => v.angle),
    frozen,
  );
  send(e, { type: "settings", settings: { movement: 100, room: 4 } });
  render(e, 2, rate);
  assert(voices(e).some((v, i) => v.angle !== frozen[i]));
  assert(e.cathedralMix > 0.9);
  const before = voices(e).map((v) => v.kind);
  send(e, { type: "change" });
  render(e, 9, rate);
  const after = voices(e).map((v) => v.kind);
  assert(before.some((v, i) => v !== after[i]));
  const saved = voices(e).map((v) => ({ ...v, angle: 0.5 + v.slot }));
  send(e, { type: "restore", voices: saved });
  render(e, 34, rate);
  const recalled = voices(e);
  assert.deepEqual(
    recalled.map((v) => v.kind),
    saved.map((v) => v.kind),
  );
  assert.deepEqual(
    recalled.map((v) => v.hz),
    saved.map((v) => v.hz),
  );
  send(e, { type: "settings", settings: { volume: 0, rate: 100 } });
  result = render(e, 20, rate);
  assert(e.master < 1e-8);
  const beforeAuto = voices(e).map((v) => v.kind);
  e.next = e.time;
  render(e, 1, rate);
  assert.equal(voices(e).filter((v, i) => v.kind !== beforeAuto[i]).length, 1);
  result = render(e, 1, rate);
  assert(result.energy < 1e-12);
  console.log(`${rate} Hz: stereo, movement, rooms, manual/automatic transitions, recall and silence passed`);
}
