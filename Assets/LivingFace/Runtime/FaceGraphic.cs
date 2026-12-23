using UnityEngine;
using UnityEngine.UI;

namespace LivingFace
{
    public enum Feeling { Happy, Sad, Worried, Angry, Sleepy, Surprised, Smug }
    public enum FaceStyle { Classic, Dots, Cyclops, Robot, Cat }

    /// A face drawn entirely by a shader. Place it on anything: a button, a card, a health bar.
    [AddComponentMenu("UI/Effects/Living Face")]
    public class FaceGraphic : FxGraphic
    {
        public Feeling Feeling; public FaceStyle Style; [Tooltip("Match the body, so the eyelids look like skin")] public Color Eyelids = new Color(0.8f, 0.3f, 0.25f), Cheeks = new Color(1, 0.4f, 0.4f);
        [Tooltip("Off shows only the eyes")] public bool Mouth = true;
        [Tooltip("Where to look, on the screen. Leave empty to glance around.")] public Vector2? LookAt;
        float open = 1, smile = 1, brow, shake, gape, blush, blinkIn = 2, blink, talk, startle; Vector2 look, wander; float wanderIn;

        public void Set(Feeling f, bool pop = true) { if (Feeling != f && pop) { blink = 0.12f; startle = 1; } Feeling = f; }
        public void Talk(float seconds) => talk = seconds;
        /// Lid, smile, brow (+ worried, - angry), trembling, mouth open, blush.
        static (float, float, float, float, float, float) Look(Feeling f) => f switch
        {
            Feeling.Sad => (0.68f, -1, 0.85f, 0, 0, 0), Feeling.Worried => (1.08f, -0.55f, 0.75f, 0.7f, 0.12f, 0), Feeling.Angry => (0.80f, -0.8f, -1, 0.35f, 0.25f, 0.5f),
            Feeling.Sleepy => (0.30f, 0.25f, 0.2f, 0, 0, 0.3f), Feeling.Surprised => (1.18f, 0.1f, 0.3f, 0, 1, 0), Feeling.Smug => (0.58f, 0.95f, -0.25f, 0, 0, 0.7f), _ => (1.1f, 1, -0.05f, 0, 0.35f, 1),
        };
        protected override void Tick(float dt)
        {
            var (o, s, b, sh, g, bl) = Look(Feeling); float k = 1 - Mathf.Exp(-dt * 11);
            open = Mathf.Lerp(open, o, k); smile = Mathf.Lerp(smile, s, k); brow = Mathf.Lerp(brow, b, k); shake = Mathf.Lerp(shake, sh, k); blush = Mathf.Lerp(blush, bl, k);
            talk -= dt; gape = Mathf.Lerp(gape, talk > 0 ? Mathf.PerlinNoise(Time.unscaledTime * 9, 0) * 1.1f : g, 1 - Mathf.Exp(-dt * 20));
            if ((blinkIn -= dt) < 0) { blinkIn = Random.Range(1.6f, 4.5f); blink = 0.13f; } blink -= dt; startle = Mathf.MoveTowards(startle, 0, dt * 4);
            if ((wanderIn -= dt) < 0) { wanderIn = Random.Range(0.7f, 2.2f); wander = Random.insideUnitCircle * 0.8f; }
            var want = wander; if (LookAt is Vector2 at) { var c = canvas.rootCanvas; var cam = c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera; var me = RectTransformUtility.WorldToScreenPoint(cam, transform.position); want = Vector2.ClampMagnitude((at - me) / (rectTransform.rect.height * c.scaleFactor), 1); }
            look = Vector2.Lerp(look, want, 1 - Mathf.Exp(-dt * 14)); SetVerticesDirty();
        }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (!Application.isPlaying) (open, smile, brow, shake, gape, blush) = Look(Feeling);
            var r = GetPixelAdjustedRect(); float s = Mathf.Min(r.width, r.height); r = new Rect(r.center - Vector2.one * s / 2, Vector2.one * s);
            var lid = Linear(Eyelids); var ch = Linear(Cheeks); lid.w = blush; ch.w = Mouth ? 1 : 0;
            Quad(vh, r, color, new Vector4(blink > 0 ? 0 : open + startle * 0.1f, look.x, look.y, smile), new Vector4(gape, brow, shake, 0), lid, Pack(ch), (int)Style);
        }
        /// Squeezes the cheek colour and the mouth switch into one spare number.
        static float Pack(Vector4 c) => Mathf.Floor(c.x * 63) + Mathf.Floor(c.y * 63) * 64 + Mathf.Floor(c.z * 63) * 4096 + (c.w > 0.5f ? 262144 : 0);
    }
}
