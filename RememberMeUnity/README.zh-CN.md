[English](README.md) · 简体中文

# Remember Me Unity 工程

这是 v71 的 Unity 工程。用 Unity Hub 打开本目录，选择 6000.6.1f1，然后打开 Assets/Scenes/RememberMeAct1.unity。按构建目标安装 Windows 或 WebGL 支持模块。

[v71 交接说明](../docs/HANDOFF.zh-CN.md) · [剧情和操作](Docs/CompleteStory.zh-CN.md) · [美术与比例标准](Docs/VisualContinuity.zh-CN.md)

场景由 Assets/Editor/Act1Builder.cs 组装；持久布局修改应写进生成脚本。第二幕由 KitchenPrototype 及其 partial 文件管理。RoomLayout59 管理人物与场景标定、家具碰撞与可见门槛，HouseRooms 管理房屋连通和门前安全站位。

美术：Assets/Art、Assets/Resources。音频：Assets/Resources/Soundtrack。Assets、Packages、ProjectSettings 是打开工程所需内容；Library、Temp、Logs 与 Build 由 Unity 再生成，不需要放进源码或素材交付包。

## 构建与验证

批处理入口为 `RememberMe.Editor.BakeryBuild64.Windows` 和 `RememberMe.Editor.BakeryBuild64.Web`。可用 `-customBuildPath` 指定输出路径。Windows 成品使用 `-remember-smoke -with-kitchen` 检查当前主线，使用 `-kitchen-check -spatial-check` 检查房间和门口。主线通过标记为 `V71_MAZE_SIX_MEMORIES_PASS` 和 `KITCHEN_ROUTE_PASS`，空间检查通过标记为 `V62_ALL_DOOR_GEOMETRY_PASS` 和 `V59_SPATIAL_PASS`。改动美术后对照实机截图。[交互约定](Docs/Interaction.zh-CN.md)
