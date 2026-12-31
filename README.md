# Stationeers TestKit

Shared xUnit test harness props and composable standalone Unity / Stationeers / Harmony stubs for Stationeers mods and `*kit` libraries.

## Stub Layers

Enable any combination of opt-in MSBuild properties before importing `StationeersTestKit.props`:

- `TestKitUnityCore`: `UnityEngine.Object` (fake-null destroyed equality), `HideFlags`, `Vector2`/`3`/`4`, `Quaternion`, `Bounds`, `Matrix4x4`, `Rect`/`RectInt`, `Color`/`Color32`/`ColorUtility`, `Mathf`, `Transform`, `MonoBehaviour`, `Camera`, `Input`, `Physics`, `Animator`, `WaitForSecondsRealtime`, `AudioClip`.
- `TestKitUnityGraphics` (implies `UnityCore`): `GameObject`, `Renderer`, `MeshRenderer`, `Shader`, `Texture`, `Texture2D`, `RenderTexture`, `Graphics`, `Material`, `Sprite`, `ImageConversion`, `Mesh`, `MeshFilter`.
- `TestKitUnityUi` (implies `UnityCore`): `UnityEngine.UI.ColorBlock`, `TMPro.TextAlignmentOptions`.
- `TestKitStationeersCore` (implies `UnityCore` + `UnityGraphics`): `WorldManager`, `GameManager`, `Localization`, `Prefab`, `Thing`, `Structure`, `DynamicThing`, `Item`, `Slot`, `Interactable`, `ThingSaveData`, `SimpleFabricatorBase`, `XmlSaveLoad`, `HarmonyLib`.
- `TestKitStationeersNetworking` (implies `StationeersCore`): `NetworkManager`, `NetworkClient`, `RocketBinaryWriter`, `RocketBinaryReader`.
