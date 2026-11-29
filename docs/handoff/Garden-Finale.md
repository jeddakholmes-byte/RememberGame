[简体中文](Garden-Finale.zh-CN.md)

# Garden finale

[Start at the garden](https://jeddakholmes-byte.github.io/RememberGame/house-review/garden-preview/?scene=garden) · [Play the updated story from the cemetery](https://jeddakholmes-byte.github.io/RememberGame/house-review/garden-preview/)

The preview starts outside the front door of the memory house. Grace walks to the pear tree bench, writes her name for Grandma, listens to the music box twice, then follows Dad’s voice out. You can turn back to see Grandma on the bench before leaving. Use WASD or the arrow keys to move, and press E or Enter or click the prompt to interact.

## Story continuity

1. Keep the existing third photograph, reunion and latch sequence. It calls `EnterGarden()` when the door opens.
2. Grace starts on the garden side of the door. Grandma is already seated under the pear tree from the second photograph. The game retains Grace’s normal walking scale.
3. Keep the interactive handwriting, collar choice, music-box recording and baking photograph inside the keepsake. After the last tune, players can continue exploring, look back from the path or gate, or go home. The gate returns Grace to the existing bedroom and living-room epilogue. The v48 route where Grace leaves through the porch before the reunion still returns her directly to reality.

## Scene and assets

- [GardenArtBuilder.cs](../../RememberMeUnity/Assets/Editor/GardenArtBuilder.cs) assembles the ground from the cemetery lawn and stone textures. The asset manifest references the original bench, tree, fences, birdbath, flowers and keepsake sprites.
- [KitchenGarden.cs](../../RememberMeUnity/Assets/Scripts/KitchenGarden.cs) places the props, collision footprints and characters as separate objects.
- The two new seated poses in `RememberMeUnity/Assets/Art/GardenFinale/` use the original Grace and Grandma sprites as pose-edit references. The chapter keeps v47’s portraits and close-ups.
- The two previous garden illustrations are under `Assets/Art/GardenFinale/Reference/` for art reference.

The preview uses the v49 source on `demo/nov29-story-v3`, including Dad’s updated hallway lighting. Use Unity 6000.6.1f1 and the existing `RememberMe.Editor.WebBuild.Build` command with `-customBuildPath`. The optional `-webBrotli` flag compresses large Pages builds. **Remember Me → Assemble Garden Art** regenerates the ground and asset manifest.
