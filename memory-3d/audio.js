// Remember Me · a six-beat music-box tune. All sound is synthesized locally.
(() => {
  'use strict';

  // D minor, with the same six teeth on the playable comb in every room.
  const comb = [74, 77, 79, 81, 84, 86];
  const chords = {
    home: [[50, 57, 65], [46, 53, 62], [41, 48, 57], [48, 55, 62]],
    dark: [[38, 45, 53], [39, 46, 53], [43, 50, 57], [45, 52, 58]],
    warm: [[41, 48, 57], [48, 55, 64], [50, 57, 65], [46, 53, 60]],
    rest: [[46, 53, 62], [41, 48, 57], [48, 55, 64], [50, 57, 65]]
  };
  // seconds per eighth, progression, instrument level, rain, low air
  const rooms = {
    title:      [.37, 'home', 1,   .12, .2],
    bedroom:    [.44, 'home', .72, 1,   .6],
    hall:       [.39, 'dark', .76, .42, .8],
    cemetery:   [.49, 'home', .7,  1.2, 1],
    kitchen:    [.28, 'warm', .95, 0,   .1],
    study:      [.34, 'dark', .78, .22, .7],
    parlour:    [.31, 'dark', .76, .3,  1],
    glasshouse: [.42, 'rest', .89, .18, .26],
    ending:     [.46, 'rest', .85, 0,   .1]
  };
  // Question, silence, answer. A different answer returns on the second pass.
  const phrases = [
    [0, 3, 1, 0, 6, 4, 10, 3], [2, 2, 4, 1, 7, 0],
    [0, 3, 2, 0, 5, 3, 8, 5], [1, 4, 4, 2, 9, 0],
    [0, 3, 2, 0, 7, 4], [1, 3, 6, 1, 10, 2],
    [0, 3, 3, 5, 6, 4, 8, 3], [0, 2, 3, 1, 6, 0]
  ];

  let ctx, mix, master, noise, felt, scene, timer, sleep;
  let roomId = 'title', muted = false, paused = false, hidden = document.hidden;
  const hz = midi => 440 * 2 ** ((midi - 69) / 12);
  const random = (lo, hi) => lo + Math.random() * (hi - lo);
  const asleep = () => muted || paused || hidden;
  function gain(destination, value) {
    const g = ctx.createGain();
    g.gain.value = value;
    g.connect(destination);
    return g;
  }
  function buffer(seconds, generator) {
    const b = ctx.createBuffer(2, Math.ceil(seconds * ctx.sampleRate), ctx.sampleRate);
    for (let c = 0; c < 2; ++c) {
      const data = b.getChannelData(c);
      for (let k = 0; k < data.length; ++k) data[k] = generator(k / data.length);
    }
    return b;
  }
  function setup() {
    const Context = window.AudioContext || window.webkitAudioContext;
    if (!Context) return;
    ctx = new Context();
    master = gain(ctx.destination, 0);
    const limiter = ctx.createDynamicsCompressor();
    limiter.threshold.value = -13;
    limiter.knee.value = 10;
    limiter.ratio.value = 6;
    limiter.connect(master);
    mix = gain(limiter, .83);
    const tail = ctx.createConvolver();
    tail.buffer = buffer(1.65, x => random(-1, 1) * (1 - x) ** 4 * Math.min(1, x * 100));
    mix.connect(tail);
    tail.connect(gain(limiter, .26));
    noise = buffer(4.9, () => random(-1, 1));
    felt = ctx.createPeriodicWave(new Float32Array(7),
      new Float32Array([0, 1, .38, .13, .055, .032, .012]));
    changeRoom();
  }

  function sync() {
    if (!ctx || ctx.state === 'closed') return;
    clearTimeout(sleep);
    clearInterval(timer);
    const off = asleep(), time = ctx.currentTime;
    master.gain.cancelScheduledValues(time);
    master.gain.setTargetAtTime(off ? 0 : .88, time, .035);
    if (off) {
      sleep = setTimeout(() => {
        if (asleep()) ctx.suspend().catch(() => {});
      }, 200);
    } else {
      // A later user gesture can resume playback if the browser blocked this one.
      if (ctx.state !== 'running') ctx.resume().catch(() => {});
      schedule();
      timer = setInterval(schedule, 90);
    }
  }
  function unlock() {
    if (!ctx) {
      try { setup(); } catch { return; }
    }
    if (ctx && (ctx.state !== 'running' || !timer)) sync();
  }

  // Each finite source owns its envelope. The two looping air sources belong
  // to the room and stop on the audio clock once the room has faded out.
  function envelope(bus, time, level, duration, attack) {
    const g = gain(bus, 0);
    g.gain.setValueAtTime(0, time);
    g.gain.linearRampToValueAtTime(level, time + attack);
    g.gain.exponentialRampToValueAtTime(.00001, time + duration);
    return g;
  }
  function tone(bus, t, frequency, level, duration, end = frequency, attack = .006, piano = false) {
    const o = ctx.createOscillator();
    if (piano) o.setPeriodicWave(felt);
    o.frequency.setValueAtTime(frequency, t);
    if (end !== frequency) o.frequency.exponentialRampToValueAtTime(end, t + duration);
    o.connect(envelope(bus, t, level, duration, attack));
    o.start(t);
    o.stop(t + duration + .01);
  }
  function air(bus, t, center, q, level, duration = 0, attack = .003) {
    const source = ctx.createBufferSource(), filter = ctx.createBiquadFilter();
    source.buffer = noise;
    source.loop = true;
    filter.type = 'bandpass';
    filter.frequency.value = center;
    filter.Q.value = q;
    source.connect(filter);
    filter.connect(duration ? envelope(bus, t, level, duration, attack) : gain(bus, level));
    source.start(t, random(0, noise.duration));
    if (duration) source.stop(t + duration + .01);
    return source;
  }
  function piano(bus, t, key, volume) {
    const f = hz(key);
    tone(bus, t, f, volume, 3.8, f, .016, true);
    tone(bus, t + .004, f * 1.002, volume * .38, 2.8);
    air(bus, t, 930, .8, volume * .31, .085);
  }
  function bell(bus, t, key, volume) {
    const f = hz(key);
    tone(bus, t, f, volume, 2.5);
    tone(bus, t, f * 2.006, volume * .38, 1.3);
    tone(bus, t, f * 3.97, volume * .12, .38);
    air(bus, t, 3200, 3, volume * .7, .055);
  }

  function changeRoom() {
    const now = ctx.currentTime;
    if (scene) {
      scene.bus.gain.cancelScheduledValues(now);
      scene.bus.gain.setTargetAtTime(0, now, .15);
      scene.loops.forEach(source => source.stop(now + 1));
    }
    const bus = gain(mix, 0), [, , , rain, wind] = rooms[roomId];
    bus.gain.setTargetAtTime(1, now, .34);
    const loops = [air(bus, now, 165, .65, wind * .115)];
    if (rain) {
      loops.push(air(bus, now, 1740, .6, rain * .046));
      loops.push(air(bus, now, 5600, 1.8, rain * .013));
    }
    scene = { bus, loops, beat: 0, next: now + .08 };
  }
  function schedule() {
    if (asleep() || ctx.state !== 'running') return;
    const now = ctx.currentTime, [pulse, mood, volume, rain] = rooms[roomId];
    const { bus } = scene;
    scene.next = Math.max(now + .01, scene.next);
    while (scene.next < now + .23) {
      const n = scene.beat % 12, bar = Math.floor(scene.beat / 12) % 8;
      const chord = chords[mood][bar % 4], t = scene.next;
      const dark = mood === 'dark', warm = mood === 'warm';
      if (!n || n === 6) piano(bus, t, chord[n ? 1 : 0], volume * (n ? .043 : .073));
      if (n === 3 || (warm && n === 9)) piano(bus, t, chord[2], volume * .047);
      if (warm && n % 3 === 2) piano(bus, t, chord[1] + 12, .03);
      if (dark && !(n % 3)) {
        air(bus, t, n % 2 ? 1610 : 1150, 7, .07, .105);
        tone(bus, t, hz(chord[0]), .064, .9, hz(chord[0] - 1), .08);
      }
      const phrase = phrases[bar];
      for (let i = 0; i < phrase.length; i += 2) {
        if (n !== phrase[i]) continue;
        const key = comb[phrase[i + 1]];
        if (dark) {
          if (!(i % 4)) piano(bus, t, key - 12, .035);
        } else if (roomId === 'cemetery' || (bar % 2 && !warm)) {
          piano(bus, t + .03, key - 12, volume * .061);
        } else bell(bus, t + .02, key, volume * random(.033, .052));
      }
      if (rain && Math.random() < .6) {
        air(bus, t + random(0, .22), random(850, 4100), 5, rain * random(.016, .055), .115);
      }
      scene.next += pulse * (n === 11 && !dark ? 1.23 : 1);
      scene.beat++;
    }
  }

  function note(index) {
    if (ctx && !asleep() && Number.isInteger(index) && comb[index]) {
      bell(mix, ctx.currentTime + .005, comb[index], .14);
    }
  }
  function sfx(id) {
    if (!ctx || asleep()) return;
    const t = ctx.currentTime + .005, b = mix;
    switch (id) {
      case 'step': case 'run': {
        const a = id === 'run' ? .12 : .073, wet = roomId === 'cemetery';
        tone(b, t, random(104, 145), a, .19, 52);
        air(b, t, wet ? 1600 : 570, 1.3, a * 1.15, .18);
        air(b, t + .049, random(1500, 3100), 1.5, a * (wet ? .75 : .32), .14);
        break;
      }
      case 'latch':
        air(b, t, 2400, 1.6, .18, .09);
        tone(b, t + .07, 335, .11, .23, 164);
        air(b, t + .07, 560, 1, .32, .22);
        break;
      case 'turn':
        for (let i = 0; i < 6; ++i) {
          const at = t + i * .045 + i * i * .002;
          tone(b, at, 990 + 95 * i, .044, .076, 655);
          air(b, at, 2640, 2, .095, .066);
        }
        break;
      case 'correct': [74, 81, 86].forEach((k, i) => bell(b, t + i * .135, k, .087)); break;
      case 'wrong':
        piano(b, t, 53, .12);
        piano(b, t + .15, 49, .10);
        break;
      case 'pick': bell(b, t, 81, .08); bell(b, t + .09, 84, .058); break;
      case 'thunder':
        air(b, t, 370, .45, .31, .8, .035);
        air(b, t + .04, 105, .6, .97, 4, .18);
        air(b, t + .54, 78, .5, .71, 5.8, .4);
        break;
      case 'stir':
        air(b, t, 1080, .9, .15, .46, .112);
        tone(b, t + .13, 905, .032, .23);
        break;
      case 'stamp': tone(b, t, 164, .15, .37, 59); air(b, t, 640, .65, .29, .29); break;
      case 'tick': tone(b, t, 1140, .048, .076, 870); air(b, t, 2700, 3, .09, .07); break;
      case 'catch':
        tone(b, t, 122, .18, 1.72, 36, .09, true);
        tone(b, t + .23, 93, .14, .79, 49);
        air(b, t, 440, 1.4, .29, 1.38, .21);
        break;
      case 'whisper':
        air(b, t, 1450, 2, .14, 1.6, .3);
        air(b, t + .32, 3400, 2.8, .069, .99, .22);
        break;
      case 'knock':
        tone(b, t, 235, .19, .36, 180, .003, true);
        tone(b, t, 397, .091, .25, 375);
        air(b, t, 830, 1, .27, .135);
        break;
      case 'metal': bell(b, t, 89, .113); tone(b, t, 3220, .052, .93); break;
      case 'page': air(b, t, 3100, 1, .078, .34, .09); air(b, t + .09, 800, .9, .11, .28); break;
    }
  }

  window.score = {
    unlock, sfx, note,
    room(id) {
      if (!Object.hasOwn(rooms, id) || id === roomId) return;
      roomId = id;
      if (ctx) changeRoom();
    },
    mute(value) { muted = !!value; sync(); },
    pause(value) { paused = !!value; sync(); }
  };
  document.addEventListener('visibilitychange', () => { hidden = document.hidden; sync(); });
  window.addEventListener('pagehide', () => { hidden = true; sync(); });
  window.addEventListener('pageshow', () => { hidden = document.hidden; sync(); });
})();
