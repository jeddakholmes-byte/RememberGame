[English](HANDOFF.md) · 简体中文

# v70 协作交接

本分支的 Unity 工程更新了三个烘焙小游戏和错位房屋的路线。配对和接单恢复原来的托盘和食谱卡布局，翻盖、配成一对、选取食材和上菜各有短动画。配对和接单中的插话会暂停计时。奶奶用右边的碗先赢下首场，玩家在左边操控 Grace，逐轮赢下三轮才能继续。公开试玩入口和下载记录见 [release.json](../release.json)。

烘焙情节参考 ADKS 第 6、7、9、15、17、19、22、24 和 30 题。奶奶提到医生建议她找人聊聊心事，勺子失手后也说起手抖是另一回事。爸爸听完奶奶讲的童年往事，提出和她分着吃司康。Grace 把图卡留在手边，和奶奶继续备餐。

错位的房屋里，爸爸提起婆孙俩比搅拌时的笑声，妈妈讲起奶奶过去在集市摆摊。迷宫把两段回忆变成找路的方法。Grace 敲两下等回应、跟着蓝丝带转弯，再点亮熟悉的花房灯。情节参考 DAS 第 1、10、11、12 和 15 题，沿用现有插画与人物素材。

帮爸爸开门的提示落在门槛前。争执回忆在淡入前安排 Grace 的站位，她让开门闩时会走过去。两幕的普通移动按底图距离采用统一速度，迷宫保留较快的节奏。

# v69 交接

Windows 与网页版均采用 v69 的场景和故事流程，历史试玩入口也会跳转到 v69。

[改动与插画参考](../RememberMeUnity/Docs/Release69.zh-CN.md) · [Windows 验证](handoff/v69-native-verification.log) · [浏览器验证](handoff/v69-browser-verification.log)

# v68 Windows 版交接

Windows 版新增照护插画、烘焙弹性限时和可跳过的照片过场。GitHub Pages 继续提供 v67。

[v68](../RememberMeUnity/Docs/Release68.zh-CN.md) · [Windows QA](handoff/v68-native-verification.log)

# v67 项目交接

有效 Unity 工程为 RememberMeUnity。v67 修复夜间场景、墓地配乐、烘焙小游戏、迷宫指引和父女结尾。[改动与插画参考](../RememberMeUnity/Docs/Release67.zh-CN.md) · [在线试玩](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v67.html) · [发布页](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v67)

[Windows 验证](handoff/v67-native-verification.log) · [网页验证](handoff/v67-browser-verification.log)

## v63 家庭茶馆源码

当前 Unity 源码的故事、操作和存档规则见[家庭茶馆完整流程](../RememberMeUnity/Docs/FamilyCafe63.zh-CN.md)。Windows 试玩包对应游戏提交 `d998493bcb15124c692107ead0d5828e6a35d211`，在 Apple Silicon Mac 上通过 Wine 和 DXMT 运行。实测覆盖沙发上的两个结尾和关怀卡、三种装饼干的方法、Eleanor 的两处避雨地点，以及八个存档状态的跨进程恢复。当时的公开网页版为 v62。v63 的 Unity WebGL 导出和浏览器通关仍待验证。

下方家庭故事预览和录像对应此前的版本。

## 家庭故事预览

葬礼当天的清晨，妈妈把一杯茶放在空椅子前。她把手收回来，停在自己那只蓝杯旁边的桌面上。后来，妈妈带 Grace 离开争执现场，爸爸独自抚平照片翘起的一角。两段过场都可以跳过。分镜原画、镜头顺序和时长放在 `RememberMeUnity/Assets/StreamingAssets/FamilyFilms`，渲染脚本可用同一套分镜生成 H.264 短片。[故事与设计理由](../script/FamilyStory.zh-CN.md) · [短片渲染脚本](../tools/render-family-films.py)

歪了一角的星星饼干串起了两次书房之行。爸爸答应把饼干分一半给 Eleanor。等 Grace 推开本该通向厨房的门，爸爸的椅子已经空了，饼干还完整地放在桌上。玩家可以走到窗边听雨滴，再到门边听木头和黄铜的声音，重听或动手回敲。答错一次，对方会多等一会儿再敲一遍。Grace 用一句话说出雨滴的特征，门边的每次敲击也都有对应的文字提示。[交互说明](../RememberMeUnity/Docs/Interaction.zh-CN.md)

### Windows 实机通关录像

本地 Windows x64 预览包沿用 v62 的 Unity Mono 播放器，加载分支的游戏程序集和故事素材。录制在 Apple Silicon Mac 上通过 Wine 和 DXMT 运行 Windows 客户端，录制驱动让 Grace 沿可通行路线移动，在场景内触发交互。从启动、墓园、厨房、错门后的书房、门廊、花园，到最后坐在爸爸身边，整段来自同一次通关。两段过场实机走的都是游戏内置的分镜原画保底模式。录像保留了游戏原声。20,486 张原始画面按时间戳合成 12 分 46.23 秒的 MP4，960 × 720、30 fps，含 14 个章节。成片的 H.264 画面、AAC 立体声音轨均已完整解码。另在 Chrome 播放开头、跳转至书房，并确认片尾触发播放结束。[章节时间、实际路线与视频 SHA-256](handoff/family-story-preview-route.json)

复核修图可在录像 **01:22** 看《两杯茶》。**08:26** 推错门，**08:40** 开始听声回敲，**12:21** Grace 坐到爸爸身边。

### 平台与片头验收范围

预览源码已用 v62 的托管程序集分别编译 Windows、WebGL 两套条件分支。在 Chrome 单独播放两个 H.264 文件，《两杯茶》156 帧、《折角》210 帧均播完。模拟播放测试覆盖自然结束、键盘与鼠标跳过、超时和解码失败后的恢复。本次端到端通关记录对应 Windows 客户端和上面这条路线。新版 WebGL 的 Unity 构建与浏览器通关仍待进行。页首在线入口和下载链接对应已发布的 v62。

完整录像录好后，片头又有两项调整。第一项让 “Remembering is God’s punishment for humanity.” 单独出现在纯黑底上，启动帧耗时较长时也能留出阅读时间。第二项从 Eleanor 给 Grace 写名字的场景取材，参照已有的 `WriteGrace57` 与 `NamedParcel41` 两幅画重画菜单封面。冷色窗光落在系绳木盒上，盒上刻着 GRACE，前面的纸条手写着 Grace，右边是蓝格布。新封面原图为 1448 × 1086。新版片头另有一次 14.25 秒的实录，共采集 423 帧，从题词、菜单、选择 New Game 到 Grace 的第一句 “…Grandma?”。题词画面共 691,200 个像素，其中 687,679 个为纯黑，其余像素全部位于文字区域。主菜单截图与 Windows 正式预览包实机截图逐字节一致。路线记录内附封面、片头短片和 Windows 压缩包的 SHA-256。

## 已发布 v62 的工程与下载

- 工程：RememberMeUnity/，Unity 6000.6.1f1。
- [完整流程与剧情](../RememberMeUnity/Docs/CompleteStory.zh-CN.md)，包括全部主线、可选支线、两条找人路线和两个尾声。
- [美术与比例标准](../RememberMeUnity/Docs/VisualContinuity.zh-CN.md)；[本轮修改与检查](../RememberMeUnity/Docs/Release62.zh-CN.md)。
- 三个下载包分别用于 Windows 游玩、网页离线部署、Unity 素材与源码编辑。源码包带全部有效素材，不带缓存与旧打包文件。

## 已发布 v62 的验证记录

Windows 与 Chrome 完整流程、普通玩家浏览器启动、十二房间比例、24 个双向门口、两条追逐路线、两个尾声、存读档、音量设置及低帧率花园行走通过。新日夜客厅底图逐图与实机比对画风、门比例、墙面基线、光线天气与剧情语境。ZIP CRC、源码资产哈希及交付 SHA-256 校验通过。

Source: `c268b78ef1d00f8165657c14d0359d0eef9945c9`.

[浏览器检查日志](handoff/v62-browser-verification.log) · [Windows 检查日志](handoff/v62-native-verification.log) · [门口与空间检查](handoff/v62-spatial-verification.log) · [GitHub 清理清单](handoff/v62-remote-cleanup-plan.json) · [本地清理记录](handoff/v62-local-cleanup-delivery.json)

旧网页载荷已从当前分支移除，旧入口保留跳转；已发布旧版仍可从 Git 历史与 Releases 恢复。旧本地克隆的未提交改动和独有花园素材已归档到工作区 .workbuddy/backup/2026-12-02/game-cleanup。后续每次新增美术均需执行 VisualContinuity 检查、受影响流程与重新构建，再按使用者指令发布。
