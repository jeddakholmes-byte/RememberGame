using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine.Networking;
#endif

namespace RememberMe
{
    // The H.264 export and the in-engine presentation share FamilyFilms.json.
    internal static class FamilyFilm
    {
        [Serializable] sealed class Films { public Timeline[] films; }
        [Serializable] sealed class Timeline { public string title; public Shot[] shots; }
        [Serializable] sealed class Shot
        {
            public string source, panel, capture;
            public int frames;
            public float x, y;
        }

        internal static IEnumerator Play(string title, RawImage screen, Func<bool> skipped, bool verify,
            Func<string,IEnumerator> capture)
        {
            double reached = 0;
            string error = null;
            bool ended = false;
#if UNITY_WEBGL && !UNITY_EDITOR
            bool paint = false;
#else
            bool paint = Array.IndexOf(Environment.GetCommandLineArgs(), "-painted-film") >= 0;
#endif
            // These scenes use the updated painted timeline on every player, including systems
            // whose H.264 decoder reports a texture before it has produced a visible frame.
            paint |= title == "TwoCups" || title == "TheFold";
            if (!paint)
            {
                VideoPlayer video = null;
                bool firstFrame = false;
                try
                {
                    try
                    {
                        video = screen.gameObject.AddComponent<VideoPlayer>();
                        video.playOnAwake = false;
                        video.renderMode = VideoRenderMode.APIOnly;
                        video.audioOutputMode = VideoAudioOutputMode.None;
                        video.source = VideoSource.Url;
                        video.url = Url(title + ".mp4");
                        video.loopPointReached += _ => ended = true;
                        video.errorReceived += (_, message) => error = message;
                        video.Prepare();
                    }
                    catch (Exception e) { error = e.Message; }
                    bool started = false;
                    float lastProgress = Time.realtimeSinceStartup;
                    while (!ended && error == null)
                    {
                        if (skipped()) yield break;
                        if (video.isPrepared && !started)
                        {
                            try { video.Play(); started = true; }
                            catch (Exception e) { error = e.Message; }
                        }
                        if (started && video.texture)
                        {
                            screen.texture = video.texture;
                            screen.enabled = true;
                            if (!firstFrame || video.time > reached + .02)
                            {
                                firstFrame = true;
                                reached = double.IsNaN(video.time) ? 0 : Math.Max(0, video.time);
                                lastProgress = Time.realtimeSinceStartup;
                            }
                        }
                        if (Time.realtimeSinceStartup - lastProgress > 4f)
                            error = "Decoder stopped advancing.";
                        yield return null;
                    }
                }
                finally
                {
                    if (video)
                    {
                        video.Stop();
                        UnityEngine.Object.Destroy(video);
                    }
                }
                if (ended && firstFrame && error == null)
                {
                    if (verify) Debug.Log("FAMILY_FILM_PASS: " + title);
                    yield break;
                }
                Debug.LogWarning(title + ": " + (error ?? "Decoder returned no frames.") + " Using painted frames.");
            }

            yield return Paint(title, screen, skipped, verify, reached, capture);
        }

        static string Url(string name)
        {
            string path = Application.streamingAssetsPath.TrimEnd('/') + "/FamilyFilms/" + name;
#if UNITY_WEBGL && !UNITY_EDITOR
            return path;
#else
            return new Uri(path).AbsoluteUri;
#endif
        }

        static IEnumerator Read(string name, Func<bool> skipped, Action<byte[]> accept)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            for (int attempt = 0; attempt < 3 && !skipped(); attempt++)
            {
                using var request = UnityWebRequest.Get(Url(name));
                request.timeout = 12;
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    if (skipped()) { request.Abort(); yield break; }
                    yield return null;
                }
                if (request.result == UnityWebRequest.Result.Success)
                {
                    accept(request.downloadHandler.data);
                    yield break;
                }
                if (attempt == 2 || request.responseCode == 404)
                {
                    Debug.LogWarning(name + ": " + request.error);
                    yield break;
                }
                yield return new WaitForSecondsRealtime(.4f * (attempt + 1));
            }
#else
            string path = Path.Combine(Application.streamingAssetsPath, "FamilyFilms", name);
            byte[] bytes = null;
            try { bytes = File.ReadAllBytes(path); }
            catch (Exception e) { Debug.LogWarning(name + ": " + e.Message); }
            if (bytes != null) accept(bytes);
            yield break;
#endif
        }

        static IEnumerator Paint(string title, RawImage screen, Func<bool> skipped, bool verify, double reached,
            Func<string,IEnumerator> capture)
        {
            byte[] layout = null;
            yield return Read("FamilyFilms.json", skipped, bytes => layout = bytes);
            if (skipped()) yield break;
            Timeline film = null;
            if (layout != null)
            {
                var films = JsonUtility.FromJson<Films>(Encoding.UTF8.GetString(layout)).films;
                if (films != null) film = Array.Find(films, f => f.title == title);
            }
            if (film == null || film.shots == null || film.shots.Length == 0)
            {
                Missing(title, "FamilyFilms.json", verify);
                yield break;
            }

            var textures = new Dictionary<string,Texture2D>();
            try
            {
                int total = 0;
                foreach (var shot in film.shots)
                {
                    total += shot.frames;
                    if (textures.ContainsKey(shot.source)) continue;
                    byte[] bytes = null;
                    if (shot.source.EndsWith(".jpg", StringComparison.Ordinal))
                        yield return Read(shot.source, skipped, data => bytes = data);
                    else
                    {
                        var asset = Resources.Load<TextAsset>("KitchenChapter/Art/" + shot.source);
                        if (asset) bytes = asset.bytes;
                    }
                    if (skipped()) yield break;
                    var texture = new Texture2D(2, 2, TextureFormat.RGB24, false);
                    textures.Add(shot.source, texture);
                    if (bytes == null || !texture.LoadImage(bytes))
                    {
                        Missing(title, shot.source, verify);
                        yield break;
                    }
                    PaintedArtwork.FinishStream(texture, shot.source.EndsWith(".jpg", StringComparison.Ordinal)
                        ? "Assets/StreamingAssets/FamilyFilms/" + shot.source
                        : "Assets/Resources/KitchenChapter/Art/" + shot.source + ".bytes");
                    texture.wrapMode = TextureWrapMode.Clamp;
                    texture.filterMode = FilterMode.Bilinear;
                }

                const float fps = 24f;
                float startAt = Mathf.Clamp((float)reached, 0, (total - 1) / fps);
                float elapsed = startAt;
                int index = 0, shotStart = 0, capturedIndex = -1;
                screen.enabled = true;
                while (elapsed < total / fps)
                {
                    if (skipped()) yield break;
                    int frame = Mathf.Min(Mathf.FloorToInt(elapsed * fps), total - 1);
                    while (index + 1 < film.shots.Length && frame >= shotStart + film.shots[index].frames)
                        shotStart += film.shots[index++].frames;
                    var shot = film.shots[index];
                    float t = (frame - shotStart) / (float)Math.Max(1, shot.frames - 1);
                    float visible = 1f / (1f + .0175f * (1f - Mathf.Cos(Mathf.PI * t)));
                    float height = shot.panel == "full" ? 1f : .5f;
                    float y0 = shot.panel == "top" ? .5f : 0f;
                    screen.texture = textures[shot.source];
                    screen.uvRect = new Rect((1f - visible) * shot.x,
                        y0 + (1f - visible) * (1f - shot.y) * height, visible, visible * height);
                    float light = Mathf.Clamp01(Mathf.Min(frame, total - 1 - frame) / 6f);
                    screen.color = new Color(light, light, light, 1f);
                    if (capture != null && capturedIndex != index && light == 1f && !string.IsNullOrEmpty(shot.capture))
                    {
                        capturedIndex = index;
                        yield return capture(shot.capture);
                    }
                    yield return null;
                    elapsed += Time.unscaledDeltaTime;
                }
                Debug.Log("FAMILY_FILM_PAINTED_PASS: " + title);
                if (verify) Debug.Log("FAMILY_FILM_PASS: " + title);
            }
            finally
            {
                screen.texture = null;
                foreach (var texture in textures.Values) UnityEngine.Object.Destroy(texture);
            }
        }

        static void Missing(string title, string asset, bool verify)
        {
            string message = title + " could not read its painted frames from " + asset;
            if (verify) throw new InvalidOperationException(message);
            Debug.LogWarning(message);
        }
    }
}
