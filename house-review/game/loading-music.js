globalThis.startLoadingMusic = function startLoadingMusic(loadingContent, before) {
  const music = new Audio('opening-web.mp3');
  music.loop = true;
  music.volume = 0.55;

  const button = document.createElement('button');
  button.type = 'button';
  let loading = true;

  function updateButton() {
    button.textContent = music.paused ? '播放加载音乐 / Play loading music' : '关闭加载音乐 / Turn off loading music';
  }

  async function play() {
    try {
      await music.play();
    } catch {
      updateButton();
    }
  }

  music.addEventListener('play', updateButton);
  music.addEventListener('pause', updateButton);
  music.addEventListener('error', () => button.remove());
  button.addEventListener('click', () => {
    if (music.paused) void play();
    else music.pause();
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
      stop();
      return;
    }

    const started = performance.now();
    const volume = music.volume;
    const fade = setInterval(() => {
      music.volume = volume * Math.max(0, 1 - (performance.now() - started) / 400);
      if (music.volume === 0) {
        clearInterval(fade);
        stop();
      }
    }, 25);
  };
};
