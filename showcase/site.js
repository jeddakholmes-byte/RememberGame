"use strict";

const gameLink = document.querySelector(".visit .desktop-play");
const gameUrl = gameLink.href;
const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
const english = document.documentElement.lang === "en";
const scenes = english ? {
  rain: ["Walking home", "Grace and her mother share an umbrella on a rain-soaked path.", 1448],
  kitchen: ["In the kitchen", "Grace stirs with a wooden spoon while Eleanor holds the bowl.", 1360],
  greenhouse: ["The glasshouse", "Eleanor smiles with a music box in her hands. The place beside her on the bench is empty.", 1448]
} : {
  rain: ["雨中归途", "格蕾丝和妈妈撑着伞走在雨中的石板路上", 1448],
  kitchen: ["厨房午后", "奶奶扶着碗，格蕾丝握着木勺搅拌面糊，两人相视而笑", 1360],
  greenhouse: ["玻璃花房", "奶奶在玻璃花房里捧着八音盒微笑，长椅上还留着一个空位。", 1448]
};

const heroArt = document.querySelector("#hero-art");
const sceneButtons = [...document.querySelectorAll("[data-scene]")];
const cover = document.querySelector(".hero");
const intro = document.querySelector(".hero-intro");
const memories = {
  rain: intro.innerHTML,
  kitchen: english ? "Grandma said I had flour on my nose.<br>She had some on hers, too." : "奶奶说我鼻尖上沾了面粉。<br>她自己也有。 ",
  greenhouse: english ? "She kept the chair beside her empty.<br>That was my seat." : "奶奶身旁总空着一把椅子。<br>那是我的位置。"
};
const dust = cover.querySelector(".dust");
for (let i=0; i<23; i++) {
  const mote = document.createElement("i");
  mote.style.cssText = "--x:"+(i*37%99)+"%; --y:"+(i*67%85+6)+"%; --t:"+(9+i%9)+"s; --lag:"+(-i*2.35)+"s";
  dust.appendChild(mote);
}
let sceneRequest = 0;
sceneButtons.forEach(button => button.addEventListener("click", async () => {
  const request = ++sceneRequest;
  if (button.getAttribute("aria-pressed") === "true") return;
  const id = button.dataset.scene;
  const [title, alt, width] = scenes[id];
  const image = new Image();
  image.alt = alt;
  image.className = "hero-image";
  image.sizes = "(max-width:760px) 100vw, 78vw";
  const revision = id === "greenhouse" ? "?v=1214c" : "";
  const full = "assets/" + id + ".webp" + revision;
  image.srcset = "assets/" + id + "-small.webp" + revision + " 680w, " + full + " " + width + "w";
  image.src = full;
  try { await image.decode(); } catch { return; }
  if (request !== sceneRequest) return;
  const previous = heroArt.querySelector(".is-active");
  cover.dataset.view = id;
  heroArt.append(image);
  document.querySelector("#still-no").textContent = "0" + (sceneButtons.indexOf(button) + 1);
  intro.innerHTML = memories[id];
  if (!reducedMotion.matches && intro.animate) {
    intro.animate([{opacity:.1,transform:"translateY(7px)"}, {opacity:1,transform:"none"}], {duration:650});
  }
  heroArt.closest(".hero").classList.toggle("dry", id !== "rain");
  image.getBoundingClientRect();
  image.classList.add("is-active");
  previous.classList.remove("is-active");
  previous.alt = "";
  window.setTimeout(() => previous.remove(), reducedMotion.matches ? 0 : 950);
  sceneButtons.forEach(item => item.setAttribute("aria-pressed", String(button === item)));
  document.querySelector("#scene-name").textContent = title;
}));

const chapterFrames = english ? {
  night: ["The clock hall · The storm", "Blue light falls across the floor of the clock hall."],
  photo: ["Dad’s photograph · After the funeral", "Dad looks down at a family photograph."],
  kitchen: ["The stirring race · Eleanor’s kitchen", scenes.kitchen[1]],
  lamplight: ["A lamp left on · The house out of place", "A lamp lights the corner of a table beside the dark hall."]
} : {
  night: ["挂钟走廊 · 雷雨夜", "蓝色夜光落在挂钟走廊的地板上"],
  photo: ["爸爸手中的照片 · 葬礼之后", "爸爸低着头注视手中的家庭合照"],
  kitchen: ["搅拌比赛 · 奶奶的厨房", scenes.kitchen[1]],
  lamplight: ["给她留一盏灯 · 错位的家", "通往走廊的门边，昏暗的灯把桌角照亮"]
};
const chapterImage = document.querySelector("#chapter-image");
document.querySelectorAll("[data-chapter]").forEach(chapter => {
  chapter.addEventListener("toggle", () => {
    if (!chapter.open) return;
    const id = chapter.dataset.chapter;
    const [caption, alt] = chapterFrames[id];
    chapterImage.src = "assets/" + id + ".webp";
    chapterImage.alt = alt;
    if (!reducedMotion.matches && chapterImage.animate) {
      chapterImage.animate([{ opacity: .48 }, { opacity: 1 }], { duration: 440 });
    }
    document.querySelector("#chapter-caption").textContent = caption;
  });
});

const menu = document.querySelector(".menu-toggle");
const nav = document.querySelector("#nav-links");
const openMenuLabel = menu.getAttribute("aria-label");
const closeMenuLabel = english ? "Close menu" : "关闭导航";
function setMenu(open) {
  nav.classList.toggle("open", open);
  menu.setAttribute("aria-expanded", String(open));
  menu.setAttribute("aria-label", open ? closeMenuLabel : openMenuLabel);
}
menu.addEventListener("click", () => setMenu(!nav.classList.contains("open")));
nav.addEventListener("click", () => setMenu(false));
document.addEventListener("keydown", event => {
  if (event.key === "Escape" && nav.classList.contains("open")) {
    setMenu(false);
    menu.focus();
  }
});
document.addEventListener("click", event => {
  if (!event.target.closest(".site-head")) setMenu(false);
});
const languageLink = document.querySelector(".language-link");
const alternatePage = languageLink.href;
window.addEventListener("hashchange", scheduleReading);
const navItems = [...nav.querySelectorAll("a")];
navItems.splice(navItems.length - 1, 0, document.querySelector(".nav-play"));
const sections = navItems.map(link => document.querySelector(link.hash));
const progress = document.querySelector("#read-progress");
let scheduled = false;
function updateReading() {
  scheduled = false;
  document.querySelector(".site-head").classList.toggle("pinned", scrollY > 35);
  const distance = document.documentElement.scrollHeight - innerHeight;
  const fraction = distance > 0 ? Math.min(1, Math.max(0, scrollY / distance)) : 0;
  progress.style.transform = "scaleX(" + fraction + ")";
  let current = -1;
  sections.forEach((section, index) => {
    if (section.getBoundingClientRect().top <= innerHeight * .45) current = index;
  });
  if (fraction > .99) current = sections.length - 1;
  const activeHash = current < 0 ? "" : navItems[current].hash;
  const rect = document.getElementById("tins").getBoundingClientRect();
  const target = alternatePage + (rect.top < innerHeight * .5 && rect.bottom > innerHeight * .5 ? "#tins" : activeHash);
  if (languageLink.href !== target) languageLink.href = target;
  navItems.forEach((link, index) => {
    if (index === current && !link.hasAttribute("aria-current")) link.setAttribute("aria-current", "location");
    else if (index !== current) link.removeAttribute("aria-current");
  });
}
function scheduleReading() {
  if (!scheduled) { scheduled = true; requestAnimationFrame(updateReading); }
}
window.addEventListener("scroll", scheduleReading, { passive: true });
window.addEventListener("resize", scheduleReading);
scheduleReading();
if ("IntersectionObserver" in window) {
  document.documentElement.classList.add("js");
  const reveal = new IntersectionObserver(entries => {
    entries.forEach(entry => {
      if (entry.isIntersecting) {
        entry.target.classList.add("in-view");
        reveal.unobserve(entry.target);
      }
    });
  }, { threshold: .04, rootMargin: "0px 0px -4% 0px" });
  document.querySelectorAll(".reveal").forEach(element => reveal.observe(element));
}

const teaser = document.querySelector("#opening-teaser");
const preview = document.querySelector("#trailer-dialog");
const inlineScreen = teaser.parentElement;
preview.querySelector("button").addEventListener("click", () => preview.close());
preview.addEventListener("click", event => {
  if (event.target !== preview) return;
  const b=preview.getBoundingClientRect();
  if (event.clientX < b.left || event.clientX > b.right || event.clientY < b.top || event.clientY > b.bottom) preview.close();
});
preview.addEventListener("close", () => {
  teaser.pause();
  inlineScreen.prepend(teaser);
  document.body.classList.remove("show-film");
  syncMusic();
});
document.querySelector(".film-link").addEventListener("click", event => {
  if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
  if (preview.showModal) {
    event.preventDefault();
    preview.querySelector(".screen").appendChild(teaser);
    preview.showModal();
    document.body.classList.add("show-film");
    syncMusic();
  }
  teaser.play().catch(() => { /* Keep native controls available. */ });
});
if ("IntersectionObserver" in window) {
  const visibility = new IntersectionObserver(entries => {
    for (const entry of entries) {
      if (entry.target === teaser) {
        if (!preview.open && !entry.isIntersecting && !teaser.paused && document.pictureInPictureElement!==teaser) teaser.pause();
      } else entry.target.classList.toggle("offstage",!entry.isIntersecting);
    }
  });
  visibility.observe(document.querySelector(".hero"));
  visibility.observe(teaser);
}
document.querySelectorAll("[data-tin-note]").forEach(button => {
  button.addEventListener("click", () => {
    const card = button.closest(".card-back");
    card.querySelectorAll("button").forEach(choice => choice.setAttribute("aria-pressed", String(choice === button)));
    card.querySelector(".tin-reply").textContent = button.dataset.tinNote;
  });
});
const film = document.querySelector("#film-dialog");
const video = film.querySelector("video");
const filmLink = document.querySelector("#open-film");
const score = document.querySelector("#game-score");
const musicToggle = document.querySelector("#music-toggle");
const wind = document.querySelector("#wind");
wind.addEventListener("click", () => musicToggle.click());
const musicError = document.querySelector("#music-error");
let musicEnabled = false;
score.volume = 0.32;
function updateMusicButton() {
  musicToggle.setAttribute("aria-pressed", String(musicEnabled));
  wind.setAttribute("aria-pressed", String(musicEnabled));
  wind.querySelector("span").textContent = musicEnabled
    ? (english ? "Pause the music" : "暂停原声")
    : (english ? "Wind the music box" : "拧动发条，听听原声");
  document.querySelector("#music-label").textContent = musicEnabled
    ? (english ? "Pause music" : "暂停原声")
    : (english ? "Soundtrack" : "游戏原声");
}
function syncMusic() {
  if (!musicEnabled || preview.open || film.open || !teaser.paused || document.hidden) {
    score.pause();
    return;
  }
  score.play().catch(error => {
    if (error.name === "AbortError") return;
    musicEnabled = false;
    updateMusicButton();
    musicError.textContent = english ? "Couldn’t play the music. Tap to try again." : "音乐暂时无法播放，点一下可以重试。";
  });
}
musicToggle.addEventListener("click", () => {
  musicEnabled = !musicEnabled;
  musicError.textContent = "";
  updateMusicButton();
  syncMusic();
});
document.addEventListener("visibilitychange", syncMusic);
teaser.addEventListener("play", syncMusic);
teaser.addEventListener("pause", syncMusic);
filmLink.addEventListener("click", event => {
  if (!film.showModal) return;
  event.preventDefault();
  if (!video.getAttribute("src")) video.src = filmLink.href;
  film.showModal();
  teaser.pause();
  syncMusic();
  document.body.classList.add("show-film");
  video.currentTime = 0;
  video.play().catch(() => { /* Native controls remain available. */ });
});
document.querySelector("#close-film").addEventListener("click", () => film.close());
film.addEventListener("click", event => {
  const box = film.getBoundingClientRect();
  if (event.target === film && (event.clientX < box.left || event.clientX > box.right ||
      event.clientY < box.top || event.clientY > box.bottom)) film.close();
});
film.addEventListener("close", () => {
  video.pause();
  syncMusic();
  document.body.classList.remove("show-film");
  filmLink.focus({ preventScroll: true });
});

const knock = document.querySelector("#knock");
const feedback = document.querySelector("#knock-feedback");
const knockLabel = document.querySelector("#knock-label");
const initialKnockLabel = knockLabel.textContent;
const initialKnockHint = feedback.textContent;
let taps = 0;
let answering = false;
let audio;
function tapSound(frequency) {
  const Audio = window.AudioContext || window.webkitAudioContext;
  if (!Audio) return;
  try {
    audio ||= new Audio();
    if (audio.state === "suspended") audio.resume().catch(() => {});
    const tone = audio.createOscillator();
    const gain = audio.createGain();
    const now = audio.currentTime;
    tone.type = "triangle";
    tone.frequency.setValueAtTime(frequency, now);
    tone.frequency.exponentialRampToValueAtTime(frequency * .49, now + .085);
    gain.gain.setValueAtTime(.13, now);
    gain.gain.exponentialRampToValueAtTime(.001, now + .14);
    tone.connect(gain).connect(audio.destination);
    tone.start(now);
    tone.stop(now + .15);
  } catch { /* The visual and text response also convey each tap. */ }
}
function showTap(frequency) {
  tapSound(frequency);
  knock.classList.remove("sounding");
  void knock.offsetWidth;
  knock.classList.add("sounding");
}
knock.addEventListener("click", () => {
  if (answering) return;
  if (taps === 2) {
    taps = 0;
    knockLabel.textContent = initialKnockLabel;
    feedback.textContent = initialKnockHint;
    return;
  }
  taps++;
  showTap(580);
  const firstTap = english ? "Tap. Once more." : "笃。再轻敲一下。";
  const secondTap = english ? "Tap, tap. Listen…" : "笃、笃。等一等……";
  feedback.textContent = taps === 1 ? firstTap : secondTap;
  if (taps === 2) {
    answering = true;
    setTimeout(() => { showTap(410); }, 650);
    setTimeout(() => {
      showTap(410);
      feedback.textContent = english ? "Two taps come back. Eleanor wants another round." : "另一边也敲了两下。奶奶还想再来一轮。";
      knockLabel.textContent = english ? "Try again" : "再试一次";
      answering = false;
    }, 980);
  }
});

const agent = navigator.userAgent + " " + (navigator.userAgentData?.platform || navigator.platform || "");
const mobile = navigator.userAgentData?.mobile || /Android|iPhone|iPad|iPod|Windows Phone|Mobi|Tablet|Silk\/|Kindle|HarmonyOS/i.test(agent) ||
  (/Mac/i.test(agent) && navigator.maxTouchPoints > 1);
if (mobile) {
  gameLink.hidden = true;
  document.querySelector(".mobile-share").hidden = false;
  document.querySelector("#share-url-text").textContent = gameUrl.replace(/^https?:\/\//, "");
}
const copy = document.querySelector("#copy-game");
const copyLabel = copy.textContent;
const copyStatus = document.querySelector("#copy-status");
copy.addEventListener("click", async () => {
  try {
    await navigator.clipboard.writeText(gameUrl);
    copyStatus.textContent = english ? "Link copied. Send it to your computer to play." : "试玩链接已复制，可发送到电脑。";
    copy.classList.add("copied");
    copy.textContent = english ? "Copied ✓" : "已复制 ✓";
    setTimeout(() => { copy.classList.remove("copied"); copy.textContent = copyLabel; }, 2400);
  } catch {
    let field = document.querySelector("#game-url");
    if (!field) {
      field = document.createElement("input");
      field.id = "game-url";
      field.readOnly = true;
      field.value = gameUrl;
      field.setAttribute("aria-label", english ? "Desktop game URL" : "电脑版试玩地址");
      copy.after(field);
    }
    field.focus();
    field.select();
    copyStatus.textContent = english ? "Copy or press and hold the game link above." : "请复制或长按上方的试玩地址。";
  }
});


// The browser edition of the tin game is independent of the desktop build.
function kitchenRound() {
  const game = document.querySelector("#tins");
  const grid = game.querySelector("#tin-grid");
  const assist = game.querySelector("#tin-assist");
  const again = game.querySelector("#tin-again");
  const line = game.querySelector("#tin-line");
  const counter = game.querySelector("#tin-count");
  const say = (zh, en) => english ? en : zh;
  const names = say(["面粉", "黄油", "糖"], ["Flour", "Butter", "Sugar"]);
  const tins = [];
  let order, picked, matched, suggestion, missed, cue;
  grid.innerHTML = `<svg width="0" height="0" aria-hidden="true" style="position:absolute">
    <defs>
      <linearGradient id="glaze"><stop stop-color="#968674"/><stop offset=".14" stop-color="#e1d0b5"/><stop offset=".4" stop-color="#fff3db"/><stop offset=".8" stop-color="#e2ccac"/><stop offset="1" stop-color="#998367"/></linearGradient>
      <g id="petals" fill="#3e5672">
        <path d="M0 -1C-10 -11 10 -11 0 -1M1 0C12 -8 12 5 1 0M1 1C11 5 1 13 1 1M-1 1C-1 13 -11 5 -1 1M-1 0C-12 5 -12 -8 -1 0"/>
        <circle r="1.8" fill="#b98447"/>
      </g>
      <g id="china">
        <path d="M18 35Q14 38 15 46L17 79C18 91 82 91 83 79L85 46Q86 38 82 35Z" fill="url(#glaze)"/>
        <ellipse cx="50" cy="35" rx="33" ry="7" fill="#473c31" stroke="#dfc095" stroke-width="3"/>
        <path d="M16 43Q50 55 84 43M17 76Q50 88 83 76" fill="none" stroke="#344c68" stroke-width="2.6"/>
        <path d="M16 47Q50 59 84 47M17 72Q50 84 83 72" fill="none" stroke="#56697b"/>
      </g>
      <g id="sprig">
        <use href="#petals" x="50" y="64"/>
        <path fill="#526880" d="M38 63q-14 4-14-9q9 1 14 9M41 65q-6 10-16 2q8-4 16-2M62 63q14 4 14-9q-9 1-14 9M59 65q6 10 16 2q-8-4-16-2"/>
      </g>
      <g id="lid">
        <path d="M15 36C12 32 19 30 22 27Q49 7 78 27C81 30 88 32 85 36Q50 50 15 36" fill="url(#glaze)" stroke="#b89c77"/>
        <path d="M16 33Q50 45 84 33M24 26Q49 36 76 26" stroke="#374f6b" stroke-width="2.5" fill="none"/>
        <ellipse cx="50" cy="20" rx="9" ry="3" fill="#ad8651"/><ellipse cx="50" cy="15" rx="7" ry="6" fill="#334b64"/><ellipse cx="48" cy="13" rx="3" ry="2" fill="#8596a8"/>
      </g>
    </defs></svg>`;
  for (let i=0; i<6; i++) {
    const btn = document.createElement("button");
    btn.type = "button";
    btn.className = "jar";
    btn.innerHTML = `<svg viewBox="0 0 100 96" aria-hidden="true">
      <use href="#china"/><use class="sprig" href="#sprig"/><use class="lid" href="#lid"/></svg>
      <span class="ingredient"></span><span class="number">${i+1}</span>`;
    btn.addEventListener("click", () => choose(i));
    grid.append(btn);
    tins.push(btn);
  }
  function paint(message) {
    tins.forEach((btn, i) => {
      const paired = matched.has(i);
      const open = paired || picked.includes(i);
      const hint = suggestion.includes(i);
      btn.classList.toggle("up",open);
      btn.classList.toggle("paired",paired);
      btn.classList.toggle("hint",hint);
      btn.setAttribute("aria-disabled",String(open));
      btn.querySelector(".ingredient").textContent = open ? names[order[i]] : "";
      btn.setAttribute("aria-label",[
        say((i+1)+" 号罐","Tin "+(i+1)), open ? names[order[i]] : say("未打开","closed"),
        paired ? say("已配对","matched") : "", hint ? say("奶奶选的","Grandma’s pick") : ""
      ].filter(Boolean).join(", "));
    });
    const count = matched.size / 2;
    counter.textContent = say("已找到 "+count+" / 3 对",count+" / 3 pairs found");
    line.textContent = message + (count===3 ? say(" 三对都找到了！"," All three pairs found!") : "");
    assist.hidden = count===3;
    again.hidden = again.nextElementSibling.hidden = count!==3;
    assist.textContent = picked.length===2 ? say("一起盖好，再试试","Close the lids and try again")
      : suggestion.length ? say("我自己选","I’ll choose") : say("请奶奶帮忙","Ask Grandma");
  }
  function shuffle() {
    order=[0,1,2,0,1,2];
    for(let i=5;i>0;i--){
      const j=Math.floor(Math.random()*(i+1));
      [order[i],order[j]]=[order[j],order[i]];
    }
    picked=[]; matched=new Set(); suggestion=[]; missed=false; cue=false;
    paint(say("「小帮手，你先来。要我帮忙就叫我。」","“You go first, little helper. Give me a shout if you get stuck.”"));
  }
  function closeLids() {
    picked=[]; suggestion=[]; cue=false;
  }
  function choose(i) {
    if (matched.has(i) || picked.includes(i)) return;
    if (picked.length===2) closeLids();
    picked.push(i);
    tapSound(490+order[i]*65);
    if (picked.length===1) {
      if (!suggestion.includes(i)) suggestion=[];
      paint(names[order[i]] + say("。再揭开一只罐子。",". Open one more tin."));
      return;
    }
    const [a,b]=picked;
    const followed=suggestion.includes(b) && suggestion.includes(a);
    suggestion=[];
    if (order[a]!==order[b]) {
      cue=followed;
      if (followed) missed=true;
      paint(followed ? say("「咦，我记错了。明明是我刚放的，怎么就记错了呢？」","“Oh, I got it wrong. I only just put them there. How did I get it wrong?”")
        : names[order[a]]+say("和"," and ")+names[order[b]]+say("。记住它们的位置，再试一次。",". Remember where they are and try again."));
      return;
    }
    matched.add(a); matched.add(b);
    closeLids();
    paint(matched.size===6 ? say("奶奶拿木勺敲了两下碗边。「这回换我先挑，好不好？」","Grandma taps the bowl twice. “Can I go first this time?”")
      : names[order[a]]+say("，一对！「这回轮到谁啦？」","! A pair. “Whose turn is it now?”"));
  }
  assist.addEventListener("click",()=>{
    if(picked.length===2){
      const slip=cue;
      closeLids();
      paint(slip ? say("「奶奶，你挑一只，我找另一只。」","“Grandma, you pick one. I’ll find its twin.”") : say("轮到你了，再挑一只吧。","Your turn. Pick a tin."));
    } else if(suggestion.length) {
      suggestion=[];
      paint(say("「好呀，我保证不偷看。」","“All right. I promise I won’t peek.”"));
    } else {
      const a=picked[0] ?? order.findIndex((_,i)=>!matched.has(i));
      const wrong=!missed && matched.size<4;
      const b=order.findIndex((v,i)=>i!==a && !matched.has(i) && (wrong ? v!==order[a] : v===order[a]));
      suggestion=[a,b];
      paint(say("「试试看 "+(a+1)+" 号和 "+(b+1)+" 号。我记得它们是一对。」","“Try "+(a+1)+" and "+(b+1)+". I think those two go together.”"));
    }
  });
  game.querySelector("#tin-reset").addEventListener("click",shuffle);
  again.addEventListener("click",()=>{ shuffle(); tins[0].focus({preventScroll:true}); });
  shuffle();
  game.hidden=false;
  const cta=document.querySelector("#try-round");
  cta.href="#tins";
  cta.firstChild.textContent=say("和奶奶玩一局","Play a round");
}
kitchenRound();

function readyForScrolling() {
  requestAnimationFrame(() => {
    document.documentElement.classList.add("ready");
    scheduleReading();
  });
}
if (document.readyState === "complete") readyForScrolling();
else window.addEventListener("load",readyForScrolling,{once:true});

// The chapter prints open uncropped. The viewer uses the same paintings as the story.
const album = document.querySelector("#album-dialog");
const enlarge = document.querySelector(".enlarge");
const chapterList = [...document.querySelectorAll("[data-chapter]")];
let plate = 0;
function turnPlate(step) {
  plate = (plate + chapterList.length + step) % chapterList.length;
  const id = chapterList[plate].dataset.chapter;
  const img = album.querySelector("img");
  img.src = "assets/"+id+".webp";
  img.alt = chapterFrames[id][1];
  album.querySelector("#plate-label").textContent = chapterFrames[id][0];
  if (!reducedMotion.matches && img.animate && step) {
    img.animate([{opacity:.5, transform:"translateX("+step*12+"px)"},{opacity:1, transform:"translateX(0)"}], { duration:310 });
  }
}
if (album.showModal) {
  enlarge.hidden = false;
  enlarge.addEventListener("click", () => {
    plate = Math.max(0,chapterList.findIndex(item=>chapterImage.src.endsWith("/"+item.dataset.chapter+".webp")));
    turnPlate(0);
    album.showModal();
    document.body.classList.add("show-film");
  });
  album.addEventListener("click", event => {
    const control = event.target.closest("[data-step]");
    if (control) turnPlate(Number(control.dataset.step));
    if (event.target === album || event.target.closest(".close-plate")) album.close();
  });
  album.addEventListener("close", () => {
    document.body.classList.remove("show-film");
    enlarge.focus({preventScroll:true});
  });
  album.addEventListener("keydown",event=>{
    if (["ArrowLeft","ArrowRight"].includes(event.key)) {
      turnPlate(event.key==="ArrowRight" ? 1 : -1);
      event.preventDefault();
    }
  });
}
function swipeArea(area, move) {
  let start;
  area.addEventListener("touchstart", event=>{
    start = event.touches.length===1 && !event.target.closest("button,a") ? event.touches[0] : null;
  },{passive:true});
  area.addEventListener("touchend", event=>{
    if (!start || event.touches.length) return;
    const dx=event.changedTouches[0].clientX-start.clientX;
    const dy=event.changedTouches[0].clientY-start.clientY;
    if(Math.abs(dx)>64 && Math.abs(dx)>2*Math.abs(dy)) move(dx<0 ? 1 : -1);
    start=null;
  },{passive:true});
}
swipeArea(album,turnPlate);
swipeArea(cover, step=>{
  const at = sceneButtons.findIndex(el=>el.getAttribute("aria-pressed")==="true");
  sceneButtons[(at + step + sceneButtons.length)%sceneButtons.length].click();
});
