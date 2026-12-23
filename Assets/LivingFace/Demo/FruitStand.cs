using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LivingFace.Demo
{
    /// A fruit stand where every fruit is alive. They watch the mouse and react to being picked.
    public class FruitStand : MonoBehaviour, ITour
    {
        public FaceGraphic[] Faces; public Button[] Fruit, Moods; public TMP_Text Says, LookName; public Button Look; int look; public void SetLook(int k) { look = k; for (int i = 0; i < Faces.Length; i++) { Faces[i].Style = (FaceStyle)k; if (lids == null) lids = Array.ConvertAll(Faces, f => f.Eyelids); Faces[i].Eyelids = k == 3 ? new Color(0.35f, 1, 0.75f) : lids[i]; hop[i].Speed = 2; } LookName.text = "Look: " + (FaceStyle)k; } Color[] lids; Spring[] hop; float[] cool; bool pretend; Vector2 pretendAt; Vector2 last; float still = 9;
        static readonly string[] Poke = { "Hey! That tickles!", "Pick me! Pick me!", "Careful, I bruise.", "I was asleep...", "Oh, hello there." };
        void Start()
        {
            hop = new Spring[Fruit.Length]; cool = new float[Fruit.Length]; for (int i = 0; i < hop.Length; i++) hop[i] = new Spring(1);
            for (int i = 0; i < Fruit.Length; i++) { int k = i; Fruit[i].onClick.AddListener(() => { hop[k].Speed = 5; cool[k] = 1.6f; Faces[k].Set(Feeling.Surprised); Faces[k].Talk(0.9f); Says.text = Poke[k]; }); }
            Look.onClick.AddListener(() => SetLook((look + 1) % 5));
            for (int i = 0; i < Moods.Length; i++) { int k = i; Moods[i].onClick.AddListener(() => StartCoroutine(Pass((Feeling)k))); }
        }
        IEnumerator Pass(Feeling f) { Says.text = f + "!"; for (int i = 0; i < Faces.Length; i++) { Faces[i].Set(f); hop[i].Speed = 2.5f; yield return new WaitForSecondsRealtime(0.07f); } }
        void Update()
        {
            var m = pretend ? pretendAt : Mouse.current != null ? Mouse.current.position.ReadValue() : last; still = (m - last).sqrMagnitude > 1 ? 0 : still + Time.unscaledDeltaTime; last = m;
            for (int i = 0; i < Faces.Length; i++)
            {
                Faces[i].LookAt = still < 3 ? m : (Vector2?)null; if (cool[i] > 0 && (cool[i] -= Time.unscaledDeltaTime) <= 0) Faces[i].Set(Feeling.Happy);
                hop[i].Goal = 1; float s = Mathf.Clamp(hop[i].Step(Time.unscaledDeltaTime, 260, 12), 0.7f, 1.35f) + Mathf.Sin(Time.unscaledTime * 2 + i) * 0.012f; Fruit[i].transform.localScale = new Vector3(2 - s, s, 1);
            }
        }
        public IEnumerator Tour(Func<string, IEnumerator> shot)
        {
            pretend = true; pretendAt = new Vector2(Screen.width * 0.5f, Screen.height * 0.95f); yield return new WaitForSecondsRealtime(0.6f); yield return shot("LivingFace-1-watching");
            for (int i = 0; i < Faces.Length; i++) Faces[i].Set(new[] { Feeling.Angry, Feeling.Sad, Feeling.Smug, Feeling.Sleepy, Feeling.Worried }[i]); still = 9; yield return new WaitForSecondsRealtime(0.8f); yield return shot("LivingFace-2-moods");
            Fruit[2].onClick.Invoke(); yield return new WaitForSecondsRealtime(0.35f); yield return shot("LivingFace-3-poked");
            for (int k = 1; k < 5; k++) { SetLook(k); for (int i = 0; i < Faces.Length; i++) Faces[i].Set(new[] { Feeling.Happy, Feeling.Angry, Feeling.Surprised, Feeling.Sad, Feeling.Smug }[i], false); still = 9; yield return new WaitForSecondsRealtime(0.9f); yield return shot("LivingFace-look-" + (FaceStyle)k); }
        }
    }
}
