[English](README.md) · 简体中文

# Remember Me Unity 工程

当前本地工程为 v63 家庭茶馆版。用 Unity Hub 打开本目录，编辑器版本 6000.6.1f1，打开 Assets/Scenes/RememberMeAct1.unity。Windows 与 WebGL 支持模块用于相应平台构建。

[家庭茶馆剧情、操作和源码入口](Docs/FamilyCafe63.zh-CN.md) · [美术与比例标准](Docs/VisualContinuity.zh-CN.md) · [v62 发行记录](Docs/Release62.zh-CN.md)

场景由 Assets/Editor/Act1Builder.cs 组装；持久布局修改应写进生成脚本。第二幕由 KitchenPrototype 及其 partial 文件管理。RoomLayout59 管理人物与场景标定、家具碰撞与可见门槛，HouseRooms 管理房屋连通和门前安全站位。

美术：Assets/Art、Assets/Resources。音频：Assets/Resources/Soundtrack。Assets、Packages、ProjectSettings 是打开工程所需内容；Library、Temp、Logs 与 Build 由 Unity 再生成，不需要放进源码或素材交付包。

## 构建与验证

Unity 批处理入口：RememberMe.Editor.RoomBuild59.Windows / RememberMe.Editor.RoomBuild59.Web；用 -customBuildPath 指定输出路径。先阅读 Docs/Interaction.zh-CN.md。Windows 构建后运行 QA/VerifyNative.ps1 -GameFolder <Windows输出目录> 检查空间和完整剧情；日志应包含 V62_ALL_DOOR_GEOMETRY_PASS、V59_SPATIAL_PASS、KITCHEN_ROUTE_PASS。最后对照实机截图检查美术。
