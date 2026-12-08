"use strict";

const gameLink = document.querySelector(".visit .desktop-play");
const gameUrl = gameLink.href;
const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
const english = document.documentElement.lang === "en";
const scenes = english ? {
  foldout: ["The cover", "Remember Me on a folded paper cover. A blue ribbon runs from Grace in the rain through the kitchen and doorways to Grandma tending flowers in the glasshouse.", 1672],
  rain: ["Walking home", "Grace and her mother share an umbrella on a rain-soaked path.", 1448],
  kitchen: ["In the kitchen", "Grace stirs with a wooden spoon while Eleanor holds the bowl.", 1360],
  greenhouse: ["The glasshouse", "Eleanor sits by the long windows and an empty chair.", 1360]
} : {
  foldout: ["折页封面", "折页封面《Remember Me》。蓝丝带从雨中的格蕾丝身旁穿过厨房与门廊，一直延伸到奶奶照料鲜花的花房。", 1672],
  rain: ["雨中归途", "格蕾丝和妈妈撑着伞走在雨中的石板路上", 1448],
  kitchen: ["厨房午后", "奶奶扶着碗，格蕾丝握着木勺搅拌面糊，两人相视而笑", 1360],
  greenhouse: ["玻璃花房", "奶奶坐在有长窗的玻璃花房中，望向身边的空椅子", 1360]
};

const heroArt = document.querySelector("#hero-art");
const sceneButtons = [...document.querySelectorAll("[data-scene]")];
let sceneRequest = 0;
sceneButtons.forEach(button => button.addEventListener("click", async () => {
  const request = ++sceneRequest;
  if (button.getAttribute("aria-pressed") === "true") return;
  const id = button.dataset.scene;
  const [title, alt, width] = scenes[id];
  const image = new Image();
  image.alt = alt;
  image.className = "hero-image";
  image.sizes = "100vw";
  image.srcset = "assets/" + id + "-small.webp 680w, assets/" + id + ".webp " + width + "w";
  image.src = "assets/" + id + ".webp";
  try { await image.decode(); } catch { return; }
  if (request !== sceneRequest) return;
  const previous = heroArt.querySelector(".is-active");
  heroArt.append(image);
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
function updateLanguageLink() {
  languageLink.href = alternatePage + location.hash;
}
window.addEventListener("hashchange", updateLanguageLink);
updateLanguageLink();
const navItems = [...nav.querySelectorAll("a")];
navItems.push(document.querySelector(".nav-play"));
const sections = navItems.map(link => document.querySelector(link.hash));
const progress = document.querySelector("#read-progress");
let scheduled = false;
function updateReading() {
  scheduled = false;
  const distance = document.documentElement.scrollHeight - innerHeight;
  const fraction = distance > 0 ? Math.min(1, Math.max(0, scrollY / distance)) : 0;
  progress.style.transform = "scaleX(" + fraction + ")";
  let current = -1;
  sections.forEach((section, index) => {
    if (section.getBoundingClientRect().top <= innerHeight * .45) current = index;
  });
  if (fraction > .99) current = sections.length - 1;
  navItems.forEach((link, index) => {
    if (index === current) link.setAttribute("aria-current", "location");
    else link.removeAttribute("aria-current");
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
const musicError = document.querySelector("#music-error");
let musicEnabled = false;
score.volume = 0.32;
function updateMusicButton() {
  musicToggle.setAttribute("aria-pressed", String(musicEnabled));
  document.querySelector("#music-label").textContent = musicEnabled
    ? (english ? "Pause game music" : "暂停游戏原声")
    : (english ? "Play game music" : "播放游戏原声");
}
function syncMusic() {
  if (!musicEnabled || film.open || !teaser.paused || document.hidden) {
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
