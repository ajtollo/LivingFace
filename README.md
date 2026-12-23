# Living Face

A face with moods, drawn entirely by a shader, that you can place on anything.

![Living Face](docs/LivingFace-2-moods.jpg)

The demo is a fruit stand where every fruit watches your mouse.

**[See it moving and read the guide](https://claude.ai/artifact/SzBFzU7QzjyhRjT73rabr7#living-face)**

## Looks

Styles: **Classic, Dots, Cyclops, Robot, Cat**. Moods: Happy, Sad, Worried, Angry, Sleepy, Surprised, Smug.

## Use it

1. Add **UI > Effects > Living Face** on top of a body. Match `Eyelids` to the body colour.
2. `face.Set(Feeling.Angry)` changes the mood. `face.Talk(1)` moves the mouth.
3. Set `face.LookAt` to a screen position, or leave it empty to glance around.

**Try changing:** the numbers for each mood in `Look()` in `FaceGraphic.cs`.

## Which part does what

| File | Job |
|---|---|
| `Assets/LivingFace/Runtime/LivingFace.shader` | Shader: eyes, lids, brows and mouth are shapes, not pictures |
| `Assets/LivingFace/Runtime/FaceGraphic.cs` | Motion: blends moods, blinks, looks around |

## Get it

- **In another project:** import `Export/LivingFace.unitypackage`
- **Here:** open this folder in Unity and play `Assets/LivingFace/Demo/Demo.unity`
- **Rebuild the demo or the package:** use the **Living Face** menu in Unity

## Needs

- Unity 6 with TextMesh Pro's standard files (**Window > TextMeshPro > Import TMP Essential Resources**)
- The demo also needs the Input System package
- Tested only in Unity 6000.7.1f1 with URP, on Windows

## Credits

Demo font: Bangers, SIL Open Font License (`Assets/LivingFace/Demo/Font`). You can delete the `Demo` and `Editor` folders; the effect doesn't need them.
