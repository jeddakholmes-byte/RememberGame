"use strict";

const gameLink = document.querySelector(".visit .desktop-play");
const gameUrl = gameLink.href;
const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");
const scenes = {
  rain: ["雨中归途", "格蕾丝和妈妈撑着伞走在雨中的石板路上", 1448],
  kitchen: ["厨房午后", "奶奶坐在格蕾丝身边，笑着递给她搅拌用的木勺", 1360],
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
  image.sizes = "(max-width:760px) 100vw, 78vw";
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

const chapterFrames = {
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
function setMenu(open) {
  nav.classList.toggle("open", open);
  menu.setAttribute("aria-expanded", String(open));
  menu.setAttribute("aria-label", open ? "关闭导航" : "打开导航");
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
const navItems = [...nav.querySelectorAll("a")];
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

const film = document.querySelector("#film-dialog");
const video = film.querySelector("video");
const filmLink = document.querySelector("#open-film");
filmLink.addEventListener("click", event => {
  if (!film.showModal) return;
  event.preventDefault();
  if (!video.getAttribute("src")) video.src = filmLink.href;
  film.showModal();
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
  document.body.classList.remove("show-film");
  filmLink.focus({ preventScroll: true });
});

const knock = document.querySelector("#knock");
const feedback = document.querySelector("#knock-feedback");
const knockLabel = document.querySelector("#knock-label");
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
    knockLabel.textContent = "轻敲木勺";
    feedback.textContent = "点击两次，或用键盘确认。";
    return;
  }
  taps++;
  showTap(580);
  feedback.textContent = taps === 1 ? "笃。再轻敲一下。" : "笃、笃。等一等……";
  if (taps === 2) {
    answering = true;
    setTimeout(() => { showTap(410); }, 650);
    setTimeout(() => {
      showTap(410);
      feedback.textContent = "另一边也敲了两下。奶奶还想再来一轮。";
      knockLabel.textContent = "再试一次";
      answering = false;
    }, 980);
  }
});

const agent = navigator.userAgent + " " + (navigator.userAgentData?.platform || navigator.platform || "");
const mobile = navigator.userAgentData?.mobile || /Android|iPhone|iPad|iPod|Windows Phone|Mobi|Tablet|Silk\/|Kindle|HarmonyOS/i.test(agent) ||
  (/Mac/i.test(agent) && navigator.maxTouchPoints > 1);
if (mobile) {
  const navPlay = document.querySelector(".nav-play");
  navPlay.href = "#visit";
  navPlay.textContent = "如何试玩";
  navPlay.removeAttribute("target");
  gameLink.hidden = true;
  document.querySelector(".mobile-share").hidden = false;
  document.querySelector("#share-url-text").textContent = gameUrl.replace(/^https?:\/\//, "");
}
const copy = document.querySelector("#copy-game");
const copyStatus = document.querySelector("#copy-status");
copy.addEventListener("click", async () => {
  try {
    await navigator.clipboard.writeText(gameUrl);
    copyStatus.textContent = "试玩链接已复制，可发送到电脑。";
    copy.classList.add("copied");
    copy.textContent = "已复制 ✓";
    setTimeout(() => { copy.classList.remove("copied"); copy.textContent = "复制试玩链接"; }, 2400);
  } catch {
    let field = document.querySelector("#game-url");
    if (!field) {
      field = document.createElement("input");
      field.id = "game-url";
      field.readOnly = true;
      field.value = gameUrl;
      field.setAttribute("aria-label", "电脑版试玩地址");
      copy.after(field);
    }
    field.focus();
    field.select();
    copyStatus.textContent = "请复制或长按上方的试玩地址。";
  }
});
