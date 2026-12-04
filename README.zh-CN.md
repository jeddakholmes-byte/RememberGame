[English](README.md) · 简体中文

# Remember Me

**v70 Windows 与网页版**。七岁的 Grace 在奶奶的葬礼、厨房记忆和梨树花园之间，重新理解家人的害怕与陪伴。

[v71 协作版下载](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v71) · [v71 改动与交接](docs/HANDOFF.zh-CN.md#v71-协作交接)

[在线试玩 / Play](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v70.html) · [下载 / Downloads](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v70)

## 从这里开始

| 需要 | 文件或入口 |
| --- | --- |
| Windows | [RememberMe-v70-Windows.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v70/RememberMe-v70-Windows.zip) |
| WebGL | [RememberMe-v70-Web.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v70/RememberMe-v70-Web.zip) |
| Unity 6000.6.1f1 | [RememberMe-v70-UnityProject.zip](https://github.com/jeddakholmes-byte/RememberGame/releases/download/playtest-v70/RememberMe-v70-UnityProject.zip) |
| 改动与操作 | [v70](docs/HANDOFF.zh-CN.md#v70-协作交接) · [v69](RememberMeUnity/Docs/Release69.zh-CN.md) |
| 交接与验证 | [HANDOFF](docs/HANDOFF.zh-CN.md) |
| 美术与比例检查要求 | [VisualContinuity](RememberMeUnity/Docs/VisualContinuity.zh-CN.md) |

完整解压 Windows 包后运行 RememberMe.exe，保留旁边所有文件。选择 New Game 体验完整流程。WASD/方向键移动，Shift 跑步，C 蹲下，E/Enter/Space 交互，I 物品栏，Esc 暂停与存读档，M 房屋地图。

## 接手修改

有效工程是 RememberMeUnity/，美术素材在 Assets/Art 与 Assets/Resources，音频在 Assets/Resources/Soundtrack。打开 Assets/Scenes/RememberMeAct1.unity。工程 ZIP 包含源码、素材与项目设置，不含缓存和旧打包文件。

[协作步骤](CONTRIBUTING.zh-CN.md) · [构建发布](docs/DEPLOY.zh-CN.md) · [交互规范](RememberMeUnity/Docs/Interaction.zh-CN.md)

旧网页构建已从当前分支清除，旧入口转到 v70；历史源码和已发布旧包可从 Git 历史与 Releases 查找。项目保留原画参考和制作剧本。
