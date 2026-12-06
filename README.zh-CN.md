[English](README.md) · 简体中文

# Remember Me

**v72 网页与 Windows 版**。从雷雨夜与葬礼出发，Grace 沿着六段有插画的家庭回忆，从奶奶的烘焙厨房走到花房。

[在浏览器试玩 v72](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v72.html) · [下载 v72](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v72)

## 从这里开始

| 需要 | 文件或入口 |
| --- | --- |
| Windows | [RememberMe-v72-Windows.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v72/RememberMe-v72-Windows.zip) |
| 可自行部署的 WebGL | [RememberMe-v72-Web.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v72/RememberMe-v72-Web.zip) |
| Unity 6000.6.1f1 | [RememberMe-v72-UnityProject.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v72/RememberMe-v72-UnityProject.zip) |
| 剧情改动与验证 | [v72 交接](docs/HANDOFF.zh-CN.md#v72-协作交接) |
| 美术与比例检查要求 | [VisualContinuity](RememberMeUnity/Docs/VisualContinuity.zh-CN.md) |

完整解压 Windows 包后运行 RememberMe.exe，保留旁边所有文件。选择 New Game 体验完整流程。WASD/方向键移动，Shift 跑步，C 蹲下，E/Enter/Space 交互，I 物品栏，Esc 暂停与存读档，M 房屋地图。

对话时按 H 查看每句是谁说的。按 Esc 或点击菜单可存档、读档和切换中英文。

首次打开默认英文。在标题菜单里切换语言，点画名两侧的箭头可浏览三张封面。

## 接手修改

有效工程是 RememberMeUnity/，美术素材在 Assets/Art 与 Assets/Resources，音频在 Assets/Resources/Soundtrack。打开 Assets/Scenes/RememberMeAct1.unity。工程 ZIP 包含源码、素材与项目设置，不含缓存和旧打包文件。

[协作步骤](CONTRIBUTING.zh-CN.md) · [构建发布](docs/DEPLOY.zh-CN.md) · [交互规范](RememberMeUnity/Docs/Interaction.zh-CN.md)

已分享的试玩链接会打开 v72。要回看早期版本，可查看对应 Git 标签或从 [Releases](https://github.com/jeddakholmes-byte/RememberGame/releases) 下载。
