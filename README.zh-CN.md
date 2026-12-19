[English](README.md) · 简体中文

# Remember Me

**3D 分支《雨停之前》**　[离线试玩与开发说明](memory-3d/README.zh-CN.md)。保留完整文件夹，直接打开本地 memory-3d/index.html。

**v77 网页与 Windows 版**。从雷雨夜与葬礼出发，Grace 沿着六段有插画的家庭回忆，从奶奶的烘焙厨房走到花房。

[浏览游戏展示网站](https://jeddakholmes-byte.github.io/RememberGame/showcase/) · [在浏览器试玩 v77](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v77.html) · [下载 v77](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v77)

## 从这里开始

| 需要 | 文件或入口 |
| --- | --- |
| Unity 6000.6.1f1 | [RememberMe-v77-UnityProject.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v77/RememberMe-v77-UnityProject.zip) |
| 剧情改动与验证 | [v77 交接](docs/HANDOFF.zh-CN.md#v77-烘焙与双语修订) |
| 美术与比例检查要求 | [VisualContinuity](RememberMeUnity/Docs/VisualContinuity.zh-CN.md) |

选择 New Game 体验完整流程。WASD/方向键移动，Shift 跑步，C 蹲下，E/Enter/Space 交互，I 物品栏，Esc 暂停与存读档，M 房屋地图。

对话时按 H 查看每句是谁说的。按 Esc 或点击菜单可存档、读档和切换中英文。

首次打开默认简体中文。在标题菜单里切换语言，点画名两侧的箭头可浏览三张封面。

## 接手修改

有效工程是 RememberMeUnity/，美术素材在 Assets/Art 与 Assets/Resources，音频在 Assets/Resources/Soundtrack。打开 Assets/Scenes/RememberMeAct1.unity。工程 ZIP 包含源码、素材与项目设置，不含缓存和旧打包文件。

[协作步骤](CONTRIBUTING.zh-CN.md) · [构建发布](docs/DEPLOY.zh-CN.md) · [交互规范](RememberMeUnity/Docs/Interaction.zh-CN.md)

已分享的试玩链接会打开 v77。要回看早期版本，可查看对应 Git 标签或从 [Releases](https://github.com/jeddakholmes-byte/RememberGame/releases) 下载。
