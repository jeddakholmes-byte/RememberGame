[English](Garden-Finale.md)

# 花园终幕

[直达花园终幕](https://jeddakholmes-byte.github.io/RememberGame/house-review/garden-preview/?scene=garden) · [从墓园开始完整试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/garden-preview/)

预览从记忆屋前门外开始。Grace 沿小路走到梨树下的长椅，给奶奶写名字，听两遍八音盒，再循着爸爸的声音离开。离开前可以停下回头看奶奶。用 WASD 或方向键移动，用 E、Enter 或鼠标点击提示互动。

## 剧情衔接

1. Grace 交还第三张相片，完成重逢。奶奶托起门闩，开门演出结束后调用 `EnterGarden()`。
2. Grace 从同一扇门的花园一侧入场，沿用前几幕的角色比例。奶奶已经坐在第二张相片里的梨树长椅上。
3. 沿用写字动画、理衣领的选择、八音盒录音，以及遗物盒里的烘焙合照。最后一遍旋律结束后，玩家可以继续走、在小路或花园门口回头，或者离开。Grace 从这里回到现有的卧室和客厅尾声。v48 新增的提前从前廊离开路线依旧直接回到现实。

## 场景与素材

- [GardenArtBuilder.cs](../../RememberMeUnity/Assets/Editor/GardenArtBuilder.cs) 用墓园原有的草地和石路材质生成底图。场景素材清单引用原版长椅、树、围栏、鸟浴盆、花丛和遗物盒。
- [KitchenGarden.cs](../../RememberMeUnity/Assets/Scripts/KitchenGarden.cs) 将道具、碰撞范围和人物分别摆放。
- `RememberMeUnity/Assets/Art/GardenFinale/` 中新增的两个坐姿以原版 Grace 和奶奶的角色素材为参考。头像和过场特写沿用 v47。
- 两张旧花园插画移至 `Assets/Art/GardenFinale/Reference/`，供美术比对。

预览采用 `demo/nov29-story-v3` 的 v49 源码，包括爸爸在走廊中的最新光照。用 Unity 6000.6.1f1 和现有的 `RememberMe.Editor.WebBuild.Build` 命令构建，传入 `-customBuildPath` 指定输出目录。大型 Pages 构建可加 `-webBrotli` 压缩。通过 **Remember Me → Assemble Garden Art** 可重新生成底图和素材清单。
