globalThis.startLoadingMusic = function startLoadingMusic(loadingContent, before) {
  const music = new Audio('opening-web.mp3');
  const targetVolume = 0.55;
  music.loop = true;
  music.volume = 0;

  const button = document.createElement('button');
  button.type = 'button';
  let loading = true;
  let fade = null;

  function updateButton() {
    button.textContent = music.paused ? '播放加载音乐 / Play loading music' : '关闭加载音乐 / Turn off loading music';
  }

  function cancelFade() {
    if (fade === null) return;
    clearInterval(fade);
    fade = null;
  }

  function rampTo(volume, duration, done) {
    cancelFade();
    const from = music.volume;
    const started = performance.now();
    fade = setInterval(() => {
      const progress = Math.min(1, (performance.now() - started) / duration);
      music.volume = from + (volume - from) * progress;
      if (progress < 1) return;
      cancelFade();
      if (done) done();
    }, 25);
  }

  async function play() {
    if (!loading) return;
    cancelFade();
    music.volume = 0;
    try {
      await music.play();
      if (!loading) return;
      rampTo(targetVolume, 900);
    } catch {
      updateButton();
    }
  }

  music.addEventListener('play', updateButton);
  music.addEventListener('pause', updateButton);
  music.addEventListener('error', () => button.remove());
  button.addEventListener('click', () => {
    if (music.paused) void play();
    else rampTo(0, 400, () => music.pause());
  });
  updateButton();
  loadingContent.insertBefore(button, before);
  void play();

  return function stopLoadingMusic() {
    if (!loading) return;
    loading = false;
    button.remove();

    function stop() {
      music.pause();
      music.removeAttribute('src');
      music.load();
    }

    if (music.paused || document.hidden) {
      cancelFade();
      stop();
      return;
    }
    rampTo(0, 500, stop);
  };
};
