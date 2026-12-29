(() => {
  "use strict";
  const defaults = {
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
  const words = {
    en: {
      eyebrow: "A GENERATIVE SOUND SPACE",
      title: "Find your frequency.",
      subtitle: "A living soundscape of machines in motion. Made for focus, rest, and everything in between.",
      headphones: "Best with headphones",
      windows: "Windows app",
      fieldKicker: "YOUR SOUND SPACE",
      fieldTitle: "The stereo field",
      ready: "READY",
      playing: "LIVE",
      paused: "PAUSED",
      front: "FRONT",
      behind: "BEHIND",
      fieldCaption: "Sources move and change as you listen.",
      play: "Play",
      pause: "Pause",
      resume: "Resume",
      change: "Change",
      save: "Save mix",
      hint: "Press play and let the noise find its place.",
      mixerKicker: "MAKE IT YOURS",
      mixerTitle: "Shape your sound",
      space: "SPACE",
      spaceHint: "Choose your surroundings",
      advanced: "Advanced settings",
      orbit: "Around you · 5D",
      orbitHint: "Simulated spatial movement",
      saved: "SAVED MIXES",
      empty: "Save a mix to find your way back to it.",
      footer: "A little space for your mind.",
      generated: "GENERATED, NEVER LOOPED",
      volume: "Volume",
      bass: "Low hum",
      buzz: "Buzz",
      width: "Stereo width",
      movement: "Movement",
      rate: "Change rate",
      floor: "Sound floor",
      count: "Sources",
      listen: "Listen",
      remove: "Delete",
      mix: "Mix",
      savedNotice: "Mix saved.",
      startFirst: "Press play to create a mix.",
      unsupported: "Audio is unavailable in this browser. Try the demo.",
      error: "Unable to start audio. Try again or listen to the demo.",
      demo: "Listen to the demo",
      rooms: ["Workshop", "Hangar", "Outdoors", "Cocoon", "Cathedral"],
      names: [
        "Diesel",
        "Hair dryer",
        "Compressor",
        "Vacuum",
        "Fan",
        "Turbine",
        "Transformer",
        "Extractor",
        "Ship engine",
        "Electric motor",
        "Generator",
        "Blower",
        "Hair dryer · warm",
        "Vacuum · bass",
        "Hair dryer · salon",
        "Vacuum · cyclone",
        "Hair dryer · mini",
        "Vacuum · brush",
      ],
    },
    ru: {
      eyebrow: "ГЕНЕРАТИВНОЕ ЗВУКОВОЕ ПРОСТРАНСТВО",
      title: "Найди свою частоту.",
      subtitle: "Живой звуковой пейзаж из движущихся машин. Для работы, отдыха и всего, что между ними.",
      headphones: "Лучше в наушниках",
      windows: "Приложение Windows",
      fieldKicker: "ТВОЁ ЗВУКОВОЕ ПРОСТРАНСТВО",
      fieldTitle: "Стереополе",
      ready: "ГОТОВО",
      playing: "ИГРАЕТ",
      paused: "ПАУЗА",
      front: "ВПЕРЕДИ",
      behind: "ПОЗАДИ",
      fieldCaption: "Источники движутся и меняются во время прослушивания.",
      play: "Включить",
      pause: "Пауза",
      resume: "Продолжить",
      change: "Сменить",
      save: "Сохранить",
      hint: "Нажми «Включить» и позволь звукам найти своё место.",
      mixerKicker: "НАСТРОЙ ПОД СЕБЯ",
      mixerTitle: "Настрой звук",
      space: "ПРОСТРАНСТВО",
      spaceHint: "Выбери окружение",
      advanced: "Дополнительные настройки",
      orbit: "Вокруг головы · 5D",
      orbitHint: "Имитация пространственного движения",
      saved: "СОХРАНЁННЫЕ МИКСЫ",
      empty: "Сохрани микс, чтобы вернуться к нему.",
      footer: "Немного пространства для мыслей.",
      generated: "ГЕНЕРИРУЕТСЯ, А НЕ ПОВТОРЯЕТСЯ",
      volume: "Громкость",
      bass: "Низкий гул",
      buzz: "Жужжание",
      width: "Ширина стерео",
      movement: "Движение",
      rate: "Частота смены",
      floor: "Уровень звука",
      count: "Источники",
      listen: "Слушать",
      remove: "Удалить",
      mix: "Микс",
      savedNotice: "Микс сохранён.",
      startFirst: "Включи звук, чтобы создать микс.",
      unsupported: "Аудио недоступно в этом браузере. Попробуй демо.",
      error: "Не удалось запустить звук. Попробуй ещё раз или послушай демо.",
      demo: "Послушать демо",
      rooms: ["Мастерская", "Ангар", "На улице", "Кокон", "Собор"],
      names: [
        "Дизель",
        "Фен",
        "Компрессор",
        "Пылесос",
        "Вентилятор",
        "Турбина",
        "Трансформатор",
        "Вытяжка",
        "Судовой мотор",
        "Электромотор",
        "Генератор",
        "Воздуходувка",
        "Фен · тёплый",
        "Пылесос · бас",
        "Фен · салон",
        "Пылесос · циклон",
        "Фен · мини",
        "Пылесос · щётка",
      ],
    },
  };
  const $ = (id) => document.getElementById(id);
  const read = (key, fallback) => {
    try {
      const v = localStorage.getItem("humshift." + key);
      return v ? JSON.parse(v) : fallback;
    } catch (_) {
      return fallback;
    }
  };
  const write = (key, value) => {
    try {
      localStorage.setItem("humshift." + key, JSON.stringify(value));
    } catch (_) {}
  };
  const savedSettings = read("settings", {});
  let settings = { ...defaults };
  for (const key of Object.keys(defaults)) {
    const value = savedSettings[key];
    if (key === "orbit" && typeof value === "boolean") settings[key] = value;
    else if (key !== "orbit" && Number.isFinite(value))
      settings[key] = Math.max(
        key === "count" ? 2 : 0,
        Math.min(key === "count" ? 6 : key === "room" ? 4 : 100, Math.round(value)),
      );
  }
  words.en.title = "Mechanical sounds for focus";
  words.en.subtitle = "Mix moving fans, motors and airflow in stereo.";
  words.ru.title = "Звуки техники для работы";
  words.ru.subtitle = "Смешивай гул моторов, шум вентиляторов и потоки воздуха.";
  let lang =
    read("language", navigator.language.toLowerCase().startsWith("ru") ? "ru" : "en") === "ru" ? "ru" : "en";
  let favorites = read("favorites", []);
  if (!Array.isArray(favorites)) favorites = [];
  let context,
    node,
    voices = [],
    everStarted = false,
    busy = false;
  const preview = [
    { kind: 4, angle: -0.9 },
    { kind: 0, angle: 0.8 },
    { kind: 5, angle: 2.5 },
    { kind: 3, angle: -2.4 },
  ];
  const t = (key) => words[lang][key];
  const send = (data) => {
    if (node) node.port.postMessage(data);
  };
  function persist() {
    write("settings", settings);
    send({ type: "settings", settings: { ...settings } });
  }
  function renderSliders() {
    const make = (key) => {
      const row = document.createElement("div");
      row.className = "slider-row";
      const label = document.createElement("label");
      label.htmlFor = "slider-" + key;
      label.textContent = t(key);
      const output = document.createElement("output");
      output.htmlFor = label.htmlFor;
      output.textContent = settings[key] + (key === "count" ? "" : "%");
      const input = document.createElement("input");
      input.type = "range";
      input.id = label.htmlFor;
      input.min = key === "count" ? 2 : 0;
      input.max = key === "count" ? 6 : 100;
      input.value = settings[key];
      input.style.setProperty(
        "--fill",
        ((settings[key] - Number(input.min)) / (Number(input.max) - Number(input.min))) * 100 + "%",
      );
      input.addEventListener("input", () => {
        settings[key] = Number(input.value);
        output.textContent = input.value + (key === "count" ? "" : "%");
        input.style.setProperty(
          "--fill",
          ((settings[key] - Number(input.min)) / (Number(input.max) - Number(input.min))) * 100 + "%",
        );
        persist();
      });
      row.append(label, output, input);
      return row;
    };
    $("sliders").replaceChildren(...["volume", "bass", "buzz", "width", "movement"].map(make));
    $("advanced-sliders").replaceChildren(...["rate", "floor", "count"].map(make));
    $("orbit").checked = settings.orbit;
  }
  function renderRooms() {
    $("rooms").replaceChildren(
      ...t("rooms").map((name, i) => {
        const b = document.createElement("button");
        b.type = "button";
        b.className = "room" + (i === settings.room ? " active" : "");
        b.textContent = name;
        b.setAttribute("aria-pressed", String(i === settings.room));
        b.addEventListener("click", () => {
          settings.room = i;
          persist();
          renderRooms();
        });
        return b;
      }),
    );
  }
  function renderSources() {
    const radar = $("radar"), wrapper = radar.parentElement, sources = $("sources");
    const existing = new Map(Array.from(sources.children, (el) => [el.dataset.id, el]));
    const entries = (voices.length ? voices.filter((v) => !Number.isFinite(v.distance) || v.distance <= 1) : preview).map((voice, i) => {
      const id = String(voice.id ?? `preview-${i}`);
      const el = existing.get(id) || document.createElement("div"), dot = el.firstElementChild || document.createElement("div"), label = el.lastElementChild || document.createElement("span");
      el.dataset.id = id;
      const angle = Number(voice.angle) || 0, radius = 44 * (Number.isFinite(voice.distance) ? voice.distance : 0.7);
      el.className = "source";
      el.style.left = 50 + Math.sin(angle) * radius + "%";
      el.style.top = 50 - Math.cos(angle) * radius + "%";
      el.style.opacity = Number.isFinite(voice.distance) ? Math.min(1, Math.max(0, (1 - voice.distance) / 0.12)) : 1;
      dot.className = "source-dot";
      label.className = "source-label";
      label.textContent = t("names")[voice.kind] || "";
      el.append(dot, label);
      return { el, dot, label };
    });
    const visible = new Set(entries.map((entry) => entry.el));
    for (const el of Array.from(sources.children)) if (!visible.has(el)) el.remove();
    for (const { el } of entries) if (el.parentElement !== sources) sources.append(el);
    const bounds = wrapper.getBoundingClientRect();
    const obstacles = entries.map(({ dot }) => dot.getBoundingClientRect());
    obstacles.push(radar.querySelector(".listener").getBoundingClientRect());
    const overlap = (a, b) => Math.max(0, Math.min(a.right, b.right + 3) - Math.max(a.left, b.left - 3)) *
      Math.max(0, Math.min(a.bottom, b.bottom + 3) - Math.max(a.top, b.top - 3));
    for (const { el, dot, label } of entries) {
      const point = dot.getBoundingClientRect(), size = label.getBoundingClientRect();
      let best, bestScore = Infinity;
      for (const side of [point.left < bounds.left + bounds.width / 2 ? 1 : -1, point.left < bounds.left + bounds.width / 2 ? -1 : 1]) {
        for (let step = 0; step < 24; step++) {
          const dy = step === 0 ? 0 : Math.ceil(step / 2) * 16 * (step % 2 ? 1 : -1);
          const left = Math.max(bounds.left + 2, Math.min(bounds.right - size.width - 2, side === 1 ? point.right + 6 : point.left - size.width - 6));
          const top = Math.max(bounds.top + 2, Math.min(bounds.bottom - size.height - 2, point.top - 4 + dy));
          const rect = { left, top, right: left + size.width, bottom: top + size.height };
          const score = obstacles.reduce((sum, obstacle) => sum + overlap(rect, obstacle), 0) * 1000 + Math.abs(dy) + (side === 1 ? 0 : 1);
          if (score < bestScore) { best = rect; bestScore = score; }
        }
      }
      const origin = el.getBoundingClientRect();
      label.style.left = best.left - origin.left + "px";
      label.style.right = "auto";
      label.style.top = best.top - origin.top + "px";
      obstacles.push(best);
    }
  }
  function renderFavorites() {
    $("saved-count").textContent = favorites.length;
    $("empty").hidden = favorites.length > 0;
    $("favorites").replaceChildren(
      ...favorites.map((item, i) => {
        const row = document.createElement("div");
        row.className = "favorite";
        const name = document.createElement("span");
        name.textContent = item.name || `${t("mix")} ${i + 1}`;
        const listen = document.createElement("button");
        listen.type = "button";
        listen.textContent = t("listen");
        listen.addEventListener("click", async () => {
          const volume = settings.volume;
          settings = { ...defaults, ...item.settings, volume };
          const restored = Array.isArray(item.voices) ? item.voices : [];
          if (!context || context.state !== "running") await togglePlayback();
          if (!node) return;
          voices = restored;
          persist();
          send({ type: "restore", voices: restored });
          renderSliders();
          renderRooms();
          renderSources();
        });
        const remove = document.createElement("button");
        remove.type = "button";
        remove.textContent = t("remove");
        remove.setAttribute("aria-label", `${t("remove")} ${name.textContent}`);
        remove.addEventListener("click", () => {
          favorites.splice(i, 1);
          write("favorites", favorites);
          renderFavorites();
        });
        row.append(name, listen, remove);
        return row;
      }),
    );
  }
  function renderPlayback() {
    const playing = context && context.state === "running";
    $("play").querySelector("[data-i18n]").textContent = t(
      playing ? "pause" : everStarted ? "resume" : "play",
    );
    $("play").querySelector(".play-icon").textContent = playing ? "Ⅱ" : "▶";
    $("live-label").textContent = t(playing ? "playing" : everStarted ? "paused" : "ready");
    $("change").disabled = !everStarted;
    if (playing) $("message").textContent = "";
  }
  function renderLanguage() {
    document.documentElement.lang = lang;
    document.querySelectorAll("[data-i18n]").forEach((el) => {
      const key = el.dataset.i18n;
      if (typeof t(key) === "string") el.textContent = t(key);
    });
    document.querySelectorAll("[data-lang]").forEach((el) => {
      el.classList.toggle("active", el.dataset.lang === lang);
      el.setAttribute("aria-pressed", String(el.dataset.lang === lang));
    });
    renderRooms();
    renderSliders();
    renderFavorites();
    renderSources();
    renderPlayback();
  }
  function showError(key) {
    const message = $("message");
    message.textContent = t(key) + " ";
    const a = document.createElement("a");
    a.href = "https://raw.githubusercontent.com/xewelus/Humshift/main/docs/media/humshift.mp3";
    a.textContent = t("demo") + " ↗";
    a.style.color = "var(--mint)";
    message.append(a);
  }
  async function togglePlayback() {
    if (busy) return;
    busy = true;
    $("play").disabled = true;
    try {
      if (!context) {
        const AudioContextClass = window.AudioContext || window.webkitAudioContext;
        if (!AudioContextClass) {
          showError("unsupported");
          return;
        }
        context = new AudioContextClass();
        if (!context.audioWorklet || typeof AudioWorkletNode === "undefined") {
          await context.close();
          context = null;
          showError("unsupported");
          return;
        }
        await context.audioWorklet.addModule("./audio.js");
        node = new AudioWorkletNode(context, "humshift", {
          numberOfInputs: 0,
          numberOfOutputs: 1,
          outputChannelCount: [2],
        });
        node.port.onmessage = (event) => {
          if (Array.isArray(event.data?.voices)) {
            voices = event.data.voices;
            renderSources();
          }
        };
        node.connect(context.destination);
        persist();
      }
      if (context.state === "running" && everStarted) await context.suspend();
      else {
        await context.resume();
        everStarted = true;
      }
      $("message").textContent = t("hint");
    } catch (error) {
      console.error(error);
      if (context && !everStarted) {
        try {
          await context.close();
        } catch (_) {}
        context = null;
        node = null;
      }
      showError("error");
    } finally {
      busy = false;
      $("play").disabled = false;
      renderPlayback();
    }
  }
  $("play").addEventListener("click", togglePlayback);
  $("change").addEventListener("click", () => send({ type: "change" }));
  $("save").addEventListener("click", () => {
    if (!voices.length) {
      $("message").textContent = t("startFirst");
      return;
    }
    favorites.push({
      name: `${t("mix")} ${favorites.length + 1}`,
      settings: { ...settings },
      voices: voices.filter((v) => v.active !== false).map(({ kind, hz, angle, slot }) => ({ kind, hz, angle, slot })),
    });
    write("favorites", favorites);
    renderFavorites();
    $("message").textContent = t("savedNotice");
  });
  $("orbit").addEventListener("change", (event) => {
    settings.orbit = event.target.checked;
    persist();
  });
  document.querySelectorAll("[data-lang]").forEach((button) =>
    button.addEventListener("click", () => {
      lang = button.dataset.lang;
      write("language", lang);
      renderLanguage();
    }),
  );
  renderLanguage();
})();
