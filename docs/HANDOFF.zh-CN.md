[English](HANDOFF.md) · **简体中文**

# 协作者接力说明

[在线试玩 v56.1](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v56.1.html)。网页成品按版本放在 `house-review/game/Build/`。按[发布说明](DEPLOY.zh-CN.md)分包，发布前测试分片中断续传和正式在线链接。清理 `publish/*` 分支前确认已合并且没有开放的 PR。发布清单记录在线入口和已验证的 Windows 包。

更新于 2026-11-25。首次接力先读本页，再读[工程入口](../RememberMeUnity/README.zh-CN.md)和[交互约定](../RememberMeUnity/Docs/Interaction.zh-CN.md)。

下一次上传先运行 node tools/check-repo.cjs，后续操作见[固定上传流程](UPLOAD.zh-CN.md)。release.json 记录当前正式版本及对应源码。

项目文档现提供 27 组中英对照，包括历史第一幕完整阅读稿和厨房工作稿，默认入口使用英文。上传预检通过 tools/check-languages.cjs 检查语言配对及切换链接。

## 开场与原画预览

首次启动时，英文题记淡出后进入标题。按 E、回车、空格或点击可以缩短停留时间。遗照、家庭插画和对话头像沿用 Eleanor 的灰短发与手绘五官。遗照收住表情，烘焙时她会主动和 Grace 开玩笑。普通贴图在导入时减轻平面内的细碎噪点和偏黄，对动画保留透明边缘；编码存放的厨房插画在首次载入时处理。动作时间图和功能图层不参与调色。已发布的 v58 网页构建早于这些改动。

## 迷宫里的餐厅

在错位的餐厅里，可以观察两个餐位，用爸爸食谱卡的一角垫平摇晃的盘子；也可以在西门先听，再亲手敲两下回应。两种做法都能打开西门。敲击有文字提示，路线测试覆盖两种解法和敲到一半后的读档。

## 厨房操作台

玩家可以自行决定何时盖上罐盖，慢慢搅拌四次后，依次走到冰箱旁的整形台、烤箱和小桌。盛着面团的碗、木勺、星形印章和晾饼干的托盘使用现有美术与台面。

## 本地 v58 道具彩蛋试玩

第二幕可以在厨房用星形印章，在爸爸的书桌前再次展开木勺草图，也可以在花园的石鸟浴盆旁举起长椅照片。三处发现各自存档。从门廊撤出的玩家也有这张照片。全部跳过仍可沿主线走到原有的结尾选择。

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

## 实现约束与文件入口

- 第一幕剧情在 Act1Game.cs／Act1Story.cs，布局在 Act1Builder.cs。构建会重新装配第一幕，场景手改应同步到装配脚本。
- 第二幕主流程在 KitchenPrototype.cs，界面在 KitchenCanvas.cs，物品栏和存档在 KitchenInventory.cs。
- 菜单输入通过 Act1HUD.HandleMenuInput 和 StoryInput；鼠标和键盘调用同一个动作入口。
- 剧情行走使用 GraceMotor.MoveScripted，Place 用于换场景和恢复位置。
- 第一幕与第二幕分别使用 96 PPU 和 134 PPU，坐标原点也不同，按交互约定转换。
- 新资源与 .meta 一起提交。历史网页位于 archive/web/，旧版入口兼容逻辑位于根目录 404.html。

## v56.1 奶奶的房间

[在线试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v56.1.html)。更新了夜间、葬礼、烘焙衔接、门路错位和两条追逐分支。Windows 和 Chrome 均已跑完主线。

后续场景更新应保持角色基础配色、道具比例和画风一致，依据室内外光线调整明暗。门路、家具碰撞和地图一起核对，检查双向通行与小地图图层。用 oven.mp3 的响铃对齐烤盘揭晓，追逐由 chase-part1 进入并循环 chase-part2。检查转场和循环的听感，脚步与动作同步。

## v57 数到二

[在线试玩 v57](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v57.html)。本次按 v57 完整制作剧本更新：序章与床边数到二、照片折角、协作烘焙、错门与留在桌上的饼干、两条追逐和解路线、花园照片归属与放大的 G，以及两个沙发结尾。爸爸以焦虑照护者的身份呈现，熟悉的暗号让他停下来；门廊路线透过雨窗呈现父亲和奶奶的和解。

夜间家具同时使用前景遮挡与实体脚印；起床动作与自由行走统一落点、比例和光色；妈妈及牵手离场使用八帧步行动画。门口指引对准画面门面。八音盒使用 `musicbox.mp3`，送完饼干立即播放 `Maze-Part1`；追逐结束后使用 `relax-part1`，在实测的 57.03683 秒处衔接 `relax-part2`，尾段以两秒交叠循环（13.050–107.606 秒）。

Windows 与 Chrome 验收覆盖双路线、双收尾、结尾存档恢复与低帧率花园移动；原生音频验证检查追逐和 relax 两组配乐的衔接及重复播放，音频控制器测试覆盖柔和循环、呼吸留白、音量闪避与滤波。雨声跨幕衔接。新增伏案入梦、雨窗和解、抄写 GRACE、面粉鼻尖照片和暖灯沙发插画；厨房和花园均播放实际两指挥手。本地截图和日志保存在 `.diag/hearth-v57/`，发布验收日志记录通过标记。试玩导出记录 `script_version: v57.0`、路线、安慰与收尾选择、照片数量、亲友互动，以及追逐自适应次数。

## v57.1 音频连续性

[在线试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v57.1.html)。Windows 与 Chrome 主线均已通过。所有配乐按同一份记录运行：墓地无停顿循环；The Teacher、雷雨、烘焙、迷宫、追逐、relax 与八音盒都使用实测接点和长交叠。第二幕开场字卡与食材配对完成时保持安静，烤箱铃声落在烤盘揭晓。

`RememberMeUnity/Docs/AudioScenes.md` 是每个场景、接点、淡入淡出与音量的唯一依据。不要凭听感改接点：先核对共享采样，再同时更新常量和文档，最后跑完整的 Windows 与 WebGL 主线。

## v58 场景、音乐与花房剧情连续性

[在线试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v58.html)。所有两段配乐完整播完 Part 1 后循环 Part 2；八音盒独立播放，BGM 持续推进。Grace 连续登床、坐下并躺好，妈妈使用原有步行与牵手素材，奶奶告别时保持自然姿态。奶奶房门使用固定门框与渐进开门。内厅玻璃门和书房三面窗户共享晴雨状态。花房从放回照片、写 GRACE、安慰奶奶、完整乐曲、告别一直续接到两个沙发结局，中途存档回到长椅旁继续。

Windows 和 Chrome 完整路线、原生音轨时序、音频控制器回归与发布预检保存在 .diag/hearth-v58 和已发布验证日志中。AudioScenes.md 记录当前完整播放 Part 1 的规则。

[九项验收记录](../RememberMeUnity/Docs/Release58.zh-CN.md) · [原生音轨和剧情检查](handoff/v58-native-verification.log)

## v60 房间修复与独立审阅

[在线游玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v60.html) · [修改与审阅说明](../RememberMeUnity/Docs/Release60.zh-CN.md)。家具图片与碰撞归属同一对象，墙体沿房间边缘设置，室内镜头按墓地人物显示大小统一。送饼干时奶奶留在厨房。保留上游 9321235 最新剧情和 9ece49e 人物及剧情插画修复，原有 v58 音轨和时序保持不变。随发行记录 Windows 与 Chrome 完整路线、十二房间空间检查、音乐一致性核对和仓库发布预检。
