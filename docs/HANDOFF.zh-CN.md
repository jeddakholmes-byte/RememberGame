[English](HANDOFF.md) · **简体中文**

# 协作者接力说明

GitHub Releases 的 playtest-hearth-v53 和 playtest-hearth-v54 均附有可编辑的 Unity 工程及 Windows 试玩包。解压工程后，在 Unity Hub 中选中包含 Assets、Packages 和 ProjectSettings 的目录。试玩工程使用 Unity 2022.3.20f1c1，源码分支为 demo/nov29-story-v3。v54 中，Grace 在门廊喊到爸爸后，可以等他，也可以折返找奶奶。陪奶奶进花园的路线会经过长椅、八音盒和回家看照片。玩家看完父女坐在沙发上的尾声后，可以主动打开照护资源。

追逐段可以借沙发遮住身形，给八音盒上弦引开爸爸，再借卧室的地毯放轻脚步。到里屋后，Grace 要喊他、等他走过来，接住他递出的最后一张相片。

[花园终幕交接](handoff/Garden-Finale.zh-CN.md)提供完整预览与花园直达入口，并记录三张相片重逢、梨树长椅和现实尾声之间的衔接。

[从祖孙相册开始试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=album)。三张相片掉落后妈妈带 Grace 离开，回到墓园直接由爸爸交付遗物。追逐关找回相同的相片后，会补上父亲独自捡相片的回忆。过门时走到门洞尽头再按 E。

更新于 2026-11-25。首次接力先读本页，再读[工程入口](../RememberMeUnity/README.zh-CN.md)和[交互约定](../RememberMeUnity/Docs/Interaction.zh-CN.md)。

下一次上传先运行 node tools/check-repo.cjs，后续操作见[固定上传流程](UPLOAD.zh-CN.md)。release.json 记录当前正式版本及对应源码。

项目文档现提供 27 组中英对照，包括历史第一幕完整阅读稿和厨房工作稿，默认入口使用英文。上传预检通过 tools/check-languages.cjs 检查语言配对及切换链接。


第二幕第二场改成可步行的暗廊。走入错误房间深处时画面轻颤、光线变暗；退到安全岔口后，房间封闭。存读档会保留已封的岔路。在游戏网址末尾加 `?scene=maze` 可从厨房端起蛋糕开始试玩，途经正常走廊、当面交给爸爸，再走回厨房门。

[实机录像](../house-review/scene2.mp4)记录了送蛋糕、返程遇到的错房和通向客厅的出口。网页版和 Windows 版均完成了通往结尾的路线测试。[上版试玩](../house-review/game/v41.html)也可继续打开。

在游戏网址末尾加 `?scene=bake`，可以从搅拌面团开始，摆好三块饼干后按 **Press the star** 压印。饼干在炉中上色，Grace 把星形饼干放到爸爸的蛋糕上，两条协作路线都接回试吃。

打开[厨房选择场景](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=choices)，读完奶奶的台词，试着切换 Grace 的回应。金色箭头和 E 键会一起移动。只有「压下星形模具」一个动作时，面板会收短。[游戏截图](../house-review/choices.jpg) · [上一版烘焙试玩](../house-review/game/v44.html)

## 物品栏

New Game 直接进入葬礼。探索时按 I 或点右侧的四格图标打开物品栏，新游戏所有格子为空。拾到的丝带可以跨幕保留，拿起模具才出现印章，爸爸接过蛋糕后，蛋糕从栏中消失。继续存档会恢复已经取得的物品。[从爸爸追逐处试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/?scene=chase)可以看到爸爸穿着原来的西装追来。每次捡起相片，他脸上的冷光都会减弱。

## 11 月 29 日 · Eleanor 的故事 v4.1

第二版转场已接入可玩流程。卧室里的印花盖接到厨房的面团，爸爸停步后露出脸。奶奶按木盒上原有的笔迹逐笔写下 GRACE。在花园门口选择停留或回头，可以继续陪她。选择回家后，长椅上的奶奶慢慢融入卧室。捡齐三张照片后，即使此前被追上两次，走近奶奶也会立即触发重逢。可查看[四段游戏实录](../art/previsualization/RememberMe-transitions-02-gameplay.mp4)。此版本机试玩端口为 8782。

从 v11 派生的项目继续制作。查看[中文分场剧本](../script/REMEMBER_ME_V41.zh-CN.md)及[三段转场样片](../art/previsualization/RememberMe-v41-transitions-01.mp4)。样片使用独立剪辑，供团队讨论镜头长度。网页试玩使用本机 8781 端口；`?scene=chase` 从客厅的照片追逐开始。Windows 和网页版压缩包位于 `RememberMeUnity/Build`。

样本记录为自愿导出的本地匿名 JSON。可在厨房组件填写 HTTPS 后测网址。建议用首次游玩者实测 12–15 分钟目标，自动走查耗时不能作为课堂实验时长。

## 11 月 29 日独立试玩版

《最大的那块》从已发布的 unity-v11 源码 6aad5aef 分出，分支为 demo/nov29-story-v3。公开 v11 可用于和这版对照。对白与玩家动作见[分场剧本](../script/THE_BIGGEST_ONE.zh-CN.md)。本地网页在 RememberMeUnity/Build/StoryDemoWeb，带 ?kitchen=1 的入口从 Grace 的卧室开始。

从葬礼到厨房翻盖、四门听音、爸爸的书桌、寻物、盒盖落款、花园和沙发，Chromium 及 CrossOver 下的 Windows x64 试玩包均走通。检查覆盖翻错罐盖、恢复配对进度、走错门和花园回头。本地成品通过 Unity 2022.3.20f1c1 兼容副本构建；团队源工程保留 Unity 6 版本。

## 已上传内容

| 内容 | 仓库位置或提交 | 状态 |
| --- | --- | --- |
| 11 月 24 日厨房、配方和家庭记忆更新 | 63ffbf0、563cb85、ab11d82 | 已进入 main，可从历史提交追溯 |
| 11 月 25 日剧情、美术和交互修复 | 98c6c90 | 源码、素材及 .meta、场景、网页成品已进入 main |
| 中英文 README、协作流程与早期截图整理 | b81c9a7、608e6c8 | 已进入 main |
| 当前 Unity 源工程 | RememberMeUnity/Assets、Packages、ProjectSettings | 可克隆后通过 Unity Hub 打开 |
| 当前网页成品 | unity-v10/ | 已公开发布，入口为 unity/ |
| 第二幕厨房原始工作稿 v0.4 | [scene1_draft_2.md](../script/drafts/scene1_draft_2.zh-CN.md) | 从本机提供的原稿补入，供接力核对 |
| 待评审侧围栏预览 | [预览图](handoff/Cemetery-Side-Fence-Preview.png) | 已补入，替换方案等待用户确认 |
| 本轮浏览器与公开网页验证记录 | [完整流程日志](handoff/2026-11-25-browser-verification.log)、[公开入口日志](handoff/2026-11-25-public-verification.log) | 已补入可复核的简短记录 |
| 本轮目录归档验证 | [八个历史入口验证](handoff/2026-11-25-archive-verification.log) | 保留查询参数与页面片段的浏览器跳转已通过 |

[下载 v10 Windows x64](https://github.com/jeddakholmes-byte/RememberGame/releases/download/v10-windows-x64/RememberMe-v10-Windows-x64.zip)。完整解压后运行 RememberMe.exe。

## 昨天和今天完成的内容

- 11 月 24 日加入第二幕厨房、食材与配方、爸爸的饼干、家庭记忆线索，以及走廊和客厅流程，发布到 v9。
- 11 月 25 日调整墓园家属和四座特殊墓碑的引导，第一段八音盒回忆改为空屋，增加雨中回家过场及卧室再次开盒的衔接。
- 补充卧室家具、雨天室内与窗景、食材插画及三张可见的配方卡，修正物件碰撞与旧存档落入家具内部的恢复。
- 恢复暂停物品栏和厨房存读档，移除收集托盘悬浮，修复水门遮罩盖住对话框的问题。
- 统一菜单和对话的确认入口，补齐 WASD 菜单导航、卡片撤回和进度保留，修复剧情行走的站姿覆盖与脚底落点，发布 v10。

## 当前验证证据

公开试玩为 [v10](https://jeddakholmes-byte.github.io/RememberGame/unity-v10/)。网页右上角 Feedback 可提交反馈。

浏览器实测包含 A/D 横向选择、W/S 纵向选择，两幕自动流程、卡片撤回、物品栏和存读档、水门返回、牵奶奶与结尾。自动流程检查了剧情行走存在连续动画帧，动画的美术观感仍由真人试玩评审。

## 下一位协作者的任务

### 1. 接手验收并处理试玩反馈

- 从 main 创建任务分支，按[协作流程](../CONTRIBUTING.zh-CN.md)打开 Unity 6000.6.1f1。
- 分别从 New Game 和 Kitchen 试玩。重点记录壁炉脚底位置、厨房门槛、卡片撤回与重开、暂停后继续、奶奶跟随及进客厅的观感。
- 对反馈先记录版本、复现步骤、预期和实际行为，再修改对应脚本，补验同一路径。验收结果放进 PR。

### 2. Windows 实机验收

本次桌面包对应 v10 游戏提交 98c6c90，使用 Unity 2022.3.20f1c1 兼容构建环境与 Direct3D 11。已在 macOS 的 CrossOver 中运行成品，第一幕、换章和厨房结尾均通过自动通关检查。下一步在 Windows 真机检查显示、声音、WASD 和食谱撤回。

### 3. 核对第二幕剧本并评审围栏

- 将厨房工作稿 v0.4 与 KitchenPrototype.cs 的触发、对白和分支逐项核对，先列出差异与拟改内容。
- 原稿含早期像素画描述，当前美术基准采用已接入的绘本风资源。
- 侧围栏预览已放入本页，交由用户确定替换方案。

[全屋地图编辑器](../house-review/index.html)可预览第二幕四个阶段的布局、分享修改并进入 Unity 试玩。游戏中的追逐沿用现有路线。

## 实现约束与文件入口

- 第一幕剧情在 Act1Game.cs／Act1Story.cs，布局在 Act1Builder.cs。构建会重新装配第一幕，场景手改应同步到装配脚本。
- 第二幕主流程在 KitchenPrototype.cs，界面在 KitchenCanvas.cs，物品栏和存档在 KitchenInventory.cs。
- 菜单输入通过 Act1HUD.HandleMenuInput 和 StoryInput；鼠标和键盘调用同一个动作入口。
- 剧情行走使用 GraceMotor.MoveScripted，Place 用于换场景和恢复位置。
- 第一幕与第二幕分别使用 96 PPU 和 134 PPU，坐标原点也不同，按交互约定转换。
- 新资源与 .meta 一起提交。历史网页位于 archive/web/，旧版入口兼容逻辑位于根目录 404.html。
