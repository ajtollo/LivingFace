using LivingFace.Demo;
using UnityEngine;
using UnityEngine.UI;
using static LivingFace.EditorTools.Kit;

namespace LivingFace.EditorTools
{
    static class Maker
    {
        public static void Make()
        {
            Cam.backgroundColor = Hex("BFE3D0"); var c = UI; Color dark = Hex("22333B"); var demo = new GameObject("Demo").AddComponent<FruitStand>();
            for (int i = 0; i < 11; i++) Box(c, "awning", -950 + i * 190, 480, 190, 200, i % 2 == 0 ? Hex("F25F5C") : Hex("FFF6E5")); for (int i = 0; i < 11; i++) Box(c, "awning edge", -950 + i * 190, 380, 190, 190, i % 2 == 0 ? Hex("F25F5C") : Hex("FFF6E5"), Disc);
            Box(c, "counter", 0, -400, 2400, 330, Hex("B9794C")); Box(c, "counter top", 0, -240, 2400, 34, Hex("8A5433"));
            Box(c, "sign", 0, 385, 900, 120, dark, Round, true); demo.Says = Label(c, "Poke one!", 0, 385, 880, 110, 72, Hex("FFF6E5"));
            string[] body = { "E8433F", "F7C331", "8FBF3F", "7C4FB0", "F58A2C" }, lids = { "B32F2E", "D39E1C", "6C9A29", "5B3588", "CB6A17" }; float[] size = { 330, 310, 350, 290, 320 }, squash = { 1, 1.08f, 1.2f, 1, 0.92f };
            demo.Faces = new FaceGraphic[5]; demo.Fruit = new Button[5];
            for (int i = 0; i < 5; i++)
            {
                float h = size[i] * squash[i], x = -720 + i * 360; Box(c, "shade", x, -232, size[i] * 0.9f, 46, new Color(0.2f, 0.1f, 0.05f, 0.35f), Disc);
                var root = Add<RectTransform>(c, "fruit", x, -238, size[i], h); root.pivot = new Vector2(0.5f, 0); root.anchoredPosition = new Vector2(x, -238);
                Box(root, "stalk", 6, h * 0.5f + 12, 16, 62, Hex("6B4A2B"), Round, true).transform.localEulerAngles = new Vector3(0, 0, -12); Box(root, "leaf", 50, h * 0.5f + 24, 90, 40, Hex("4E9A51"), Disc).transform.localEulerAngles = new Vector3(0, 0, 24);
                var b = Box(root, "body", 0, 0, size[i], h, Hex(body[i]), Disc); b.raycastTarget = true; Box(root, "shine", -size[i] * 0.27f, h * 0.33f, 54, 30, new Color(1, 1, 1, 0.4f), Disc).transform.localEulerAngles = new Vector3(0, 0, 35);
                var bt = root.gameObject.AddComponent<Button>(); bt.targetGraphic = b; bt.transition = Selectable.Transition.None; demo.Fruit[i] = bt;
                var f = Add<FaceGraphic>(root, "face", 0, -h * 0.04f, size[i] * 0.74f, size[i] * 0.74f); f.Eyelids = Hex(lids[i]); f.Cheeks = Color.Lerp(Hex(body[i]), Hex("FF5A6E"), 0.6f); f.raycastTarget = false; demo.Faces[i] = f;
            }
            demo.Look = Btn(c, "Look: Classic", 0, -312, 360, 78, dark, Color.white, 40); demo.LookName = demo.Look.GetComponentInChildren<TMPro.TMP_Text>();
            var names = System.Enum.GetNames(typeof(Feeling)); demo.Moods = new Button[names.Length]; for (int i = 0; i < names.Length; i++) demo.Moods[i] = Btn(c, names[i], -750 + i * 250, -420, 232, 92, Hex("FFF6E5"), dark, 42);
        }
    }
}
