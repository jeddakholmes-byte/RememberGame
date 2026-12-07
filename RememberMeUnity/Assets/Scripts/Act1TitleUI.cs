using UnityEngine;
using UnityEngine.UI;

namespace RememberMe
{
    public sealed partial class Act1HUD
    {
        const string TitleCoverKey = "RememberMe.TitleCover";
        static readonly string[] CoverNames = { "Rain at the window", "Early light", "Lamplight" };
        static readonly string[] CoverPictures = { "TitleWindowRain72", "TitleWindowMorning72", "TitleWindowLamp72" };
        static readonly string[] TitleChoices = { "New Game", "Load Game", "Settings", "", "Quit" };
        static readonly Color[] CoverLight = {new(1f,.97f,.90f), new(1f,.99f,.94f), new(1f,.86f,.72f)};
        static Texture2D titleShadow, titleRainTexture;
        RectTransform titleKeepsakes, coverPicker;
        RawImage coverBase, coverNext, coverBox, coverStamp;
        RawImage[] coverRain;
        Texture2D[] covers;
        Text titleHeading, coverLabel;
        Text[] titleOptionLabels;
        int coverIndex;
        float coverBlend;
        float coverNextAt;
        const float CoverCycleSeconds = 7f, CoverBlendSeconds = .8f;

        internal void TitleKeepsakes(Sprite box)
        {
            if (titleKeepsakes)
            {
                titleKeepsakes.gameObject.SetActive(true);
                return;
            }
            var background = Surface(canvas,"Title cover",new Color(.095f,.081f,.06f),Vector2.zero,Vector2.one,
                Vector2.zero,Vector2.zero);
            background.raycastTarget = false;
            titleKeepsakes = background.rectTransform;
            var picture = Rect(titleKeepsakes,"Painted title scene",Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            var fit = picture.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = 1.6f;
            covers = System.Array.ConvertAll(CoverPictures, name => Resources.Load<Texture2D>("Story/" + name));
            coverIndex = Mathf.Clamp(PlayerPrefs.GetInt(TitleCoverKey),0,covers.Length-1);
            coverBase = TitleLayer(picture,"Window painting",covers[coverIndex],Vector2.zero,Vector2.one);
            coverNext = TitleLayer(picture,"Next window painting",null,Vector2.zero,Vector2.one);
            coverNext.enabled = false;

            if (!titleRainTexture) titleRainTexture = MakeRainTexture();
            coverRain = new[]
            {
                TitleLayer(picture,"Rain on upper panes",titleRainTexture,new(.617f,.891f),new(.944f,.999f)),
                TitleLayer(picture,"Rain on lower panes",titleRainTexture,new(.608f,.668f),new(.94f,.863f))
            };
            if (!titleShadow) titleShadow = MakeTitleShadow();
            TitleLayer(picture,"Box contact shadow",titleShadow,new(.56f,.179f),new(.912f,.296f));
            TitleLayer(picture,"Stamp contact shadow",titleShadow,new(.804f,.124f),new(.908f,.188f));
            var titleBox = Resources.Load<Texture2D>("Story/TitleMusicBox72");
            coverBox = TitleLayer(picture,"Title music box",titleBox ? titleBox : box.texture,
                new(.525f,.221f),new(.905f,.773f));
            coverStamp = TitleLayer(picture,"Original star stamp",Story41Art.Load("StarSeal41"),
                new(.81f,.142f),new(.892f,.253f));
            coverStamp.rectTransform.localRotation = Quaternion.Euler(0,0,-13);
            coverBox.color = coverStamp.color = CoverLight[coverIndex];

            coverPicker = Rect(titleKeepsakes,"Title illustration selector",new(.739f,.075f),new(.739f,.075f),
                new(-143,-20),new(143,20));
            var strip = Surface(coverPicker,"Illustration selector background",new Color(.09f,.067f,.049f,.82f),
                Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
            strip.raycastTarget = false;
            coverLabel = Copy(coverPicker,CoverNames[coverIndex],21,Paper,TextAnchor.MiddleCenter,new(46,0),new(240,40));
            CoverButton("‹", 0, -1);
            CoverButton("›", 242, 1);

            void CoverButton(string arrow, float x, int step)
            {
                var face = Surface(coverPicker,step < 0 ? "Previous title illustration" : "Next title illustration",
                    new Color(.29f,.195f,.115f,.8f),Vector2.zero,Vector2.zero,new(x,0),new(x+44,40));
                var button = face.gameObject.AddComponent<Button>();
                button.targetGraphic = face;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.onClick.AddListener(() => ChangeTitleCover(step));
                Copy(face.transform,arrow,32,Paper,TextAnchor.MiddleCenter,Vector2.zero,new(44,40)).font = serif;
            }
        }

        static RawImage TitleLayer(Transform parent, string name, Texture texture, Vector2 min, Vector2 max)
        {
            var layer = Rect(parent,name,min,max,Vector2.zero,Vector2.zero).gameObject.AddComponent<RawImage>();
            layer.texture = texture;
            layer.raycastTarget = false;
            return layer;
        }

        internal void TickTitleCover()
        {
            if (!titleKeepsakes || !titleKeepsakes.gameObject.activeSelf) return;
            bool onMenu = titleHeading && titleHeading.gameObject.activeInHierarchy;
            coverPicker.gameObject.SetActive(onMenu);
            if (onMenu)
            {
                if (coverNextAt <= 0) coverNextAt = Time.unscaledTime + CoverCycleSeconds;
                if (Input.GetKeyDown(KeyCode.LeftArrow)) ChangeTitleCover(-1);
                else if (Input.GetKeyDown(KeyCode.RightArrow)) ChangeTitleCover(1);
                else if (Time.unscaledTime >= coverNextAt) ChangeTitleCover(1, remember: false);
            }
            else coverNextAt = 0;
            if (coverNext.enabled)
            {
                coverBlend = Mathf.Min(1,coverBlend + Time.unscaledDeltaTime / CoverBlendSeconds);
                coverNext.color = new Color(1,1,1,Mathf.SmoothStep(0,1,coverBlend));
                coverBox.color = coverStamp.color = Color.Lerp(coverBox.color,CoverLight[coverIndex],coverBlend);
                float turn = Mathf.Sin(Mathf.PI * coverBlend);
                coverBox.rectTransform.localRotation = Quaternion.Euler(0, 25f * turn, -3f * turn);
                if (coverBlend >= 1)
                {
                    coverBase.texture = coverNext.texture;
                    coverNext.enabled = false;
                    coverBox.rectTransform.localRotation = Quaternion.identity;
                }
            }
            bool raining = coverIndex == 0;
            float rainOpacity = coverNext.enabled ? (raining ? coverBlend : 1-coverBlend) : raining ? 1 : 0;
            for (int i = 0; i < coverRain.Length; i++)
            {
                coverRain[i].enabled = rainOpacity > 0;
                coverRain[i].color = new Color(.74f,.83f,.96f,.17f*rainOpacity);
                float travel = Mathf.Repeat(Time.unscaledTime * (.36f + .10f*i),1);
                coverRain[i].uvRect = new Rect(i*.32f,travel,2.5f,i == 0 ? .72f : 1.28f);
            }
        }

        void ChangeTitleCover(int step, bool remember = true)
        {
            int next = (coverIndex + step + covers.Length) % covers.Length;
            if (!covers[next]) return;
            if (coverNext.enabled && coverBlend >= .5f) coverBase.texture = coverNext.texture;
            coverIndex = next;
            coverNext.texture = covers[next];
            coverNext.color = new Color(1,1,1,0);
            coverNext.enabled = true;
            coverBlend = 0;
            coverNextAt = Time.unscaledTime + CoverCycleSeconds;
            if (remember)
            {
                PlayerPrefs.SetInt(TitleCoverKey,next);
                PlayerPrefs.Save();
            }
            RefreshTitleLanguage();
        }

        internal void RefreshTitleLanguage()
        {
            if (coverLabel) Apply(coverLabel,CoverNames[coverIndex]);
            if (!titleHeading || titleOptionLabels == null) return;
            var script = Resources.Load<Font>("Story/GreatVibes-Regular");
            titleHeading.font = script ? script : serif;
            titleHeading.fontStyle = FontStyle.Normal;
            titleHeading.text = "Remember Me";
            for (int i = 0; i < titleOptionLabels.Length; i++)
                Apply(titleOptionLabels[i],i == 3 ? StoryText.Language : TitleChoices[i]);

            void Apply(Text label, string source)
            {
                label.font = StoryText.Typeface(serif, source == "简体中文");
                label.text = StoryText.Display(source);
                if (StoryText.Chinese) label.fontStyle = FontStyle.Normal;
            }
        }

        internal int TitleCoverIndex => coverIndex;

        internal void VerifyTitleCover(int expected)
        {
            if (!titleOptionLabels[0].text.Equals(StoryText.Display("New Game")) ||
                titleHeading.text != "Remember Me" || coverIndex != expected ||
                coverBase.texture != covers[expected] || coverRain[0].enabled != (expected == 0))
                throw new System.InvalidOperationException("The title controls, localized labels or illustrated background were not updated.");
        }

        internal void NextTitleCoverForVerification() => ChangeTitleCover(1);

        internal void HideTitleKeepsakes()
        {
            if (titleKeepsakes) titleKeepsakes.gameObject.SetActive(false);
            coverNextAt = 0;
        }

        static Texture2D MakeTitleShadow()
        {
            const int size = 32;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var point = new Vector2(2*x/(size-1f)-1,2*y/(size-1f)-1);
                float alpha = Mathf.SmoothStep(0,.66f,Mathf.Clamp01(1-point.sqrMagnitude));
                texture.SetPixel(x,y,new Color(.075f,.047f,.028f,alpha));
            }
            texture.Apply(false,true);
            return texture;
        }

        static Texture2D MakeRainTexture()
        {
            const int size = 96;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false) { wrapMode = TextureWrapMode.Repeat };
            var drops = new Color32[size*size];
            var random = new System.Random(72);
            for (int i = 0; i < 48; i++)
            {
                int x = random.Next(size), start = random.Next(size), length = random.Next(4,13);
                for (int j = 0; j < length; j++)
                {
                    int y = (start + j) % size;
                    byte alpha = (byte)(210 * Mathf.Sin(Mathf.PI*(j+.5f)/length));
                    drops[y*size + (x+j/6)%size] = new Color32(255,255,255,alpha);
                }
            }
            texture.SetPixels32(drops);
            texture.Apply(false,true);
            return texture;
        }
    }
}
