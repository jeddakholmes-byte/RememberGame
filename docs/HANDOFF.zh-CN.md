[English](HANDOFF.md) · 简体中文

## 游戏展示网站

[展示网站](https://jeddakholmes-byte.github.io/RememberGame/showcase/) 源文件位于 `showcase/`，收录 v77 原画、四段章节、游戏过场《照片的折角》和敲两下木勺的网页互动。展示页独立于 Unity 下载。手机可浏览全部介绍并复制电脑试玩链接。

## v77 网页启动

游戏数据分成 48 份，压缩后共 395,307,082 字节。分片网址带有整个数据包的 SHA-256，浏览器可在下次启动时复用完整响应。普通连接最多并行下载六片，省流量模式下最多三片。中断后仍可续传，每片通过长度检查后按顺序交给浏览器解压。缺少原生 gzip 流式解压的浏览器使用 Unity 的解压器。运行 `node --test tools/test-web-playtest-download.cjs` 可复核两种解压路径和断点续传。

网页版仅供电脑游玩。手机和平板会先看到中英文提示，浏览器不会请求游戏资源。嵌入式入口和请求桌面网站的 iPad 同样适用。安装 Playwright 和 Chromium 后运行 `node tools/check-web-desktop-entry.cjs <试玩网址>` 可检查移动端提示和触屏笔电的入口。

# v77 烘焙与双语修订

网页版加载时显示耳机图标，以中英文提示玩家戴上耳机以获得最佳体验。标题自动换景前，原八音盒的黄铜发条先播放八张画帧，盒身留在原位，标题配乐持续播放。发条画帧以标题原画和卧室上发条动画为 ImageGen 的参考。

- 台面还有多对食材时，奶奶每次给出的配对提示有 10% 的概率猜对。前三盘跟着奶奶的提示翻错时，罐盖保持敞开，停表对白提到重复付钱、因焦虑寻求心理咨询，以及忘记糖放在哪里。
- 商店保留爸爸的苹果派回忆、手边的订单图卡和逐步提示。新增奶奶用旧时集市的纽扣记号来记订单、曾差点摔倒后改成坐着量食材、提不起劲时主动请 Grace 留下来陪她。最后两单可以转过图卡和挪开做完的食材图。对话期间停表，并保留已选食材。厨房覆盖 15 题短问卷中六道认知题所对应的 ADKS 5、6、15、22、24、30。差点摔倒和收音机的情节也分别对应 ADKS 第 14 和第 1 题。
- 奶奶先赢练习局，Grace 再赢三局正式赛。末轮奶奶两次滑勺，接到两人一起扶碗的情节。ADKS 第 9 题指针对抑郁和焦虑的心理治疗，第 19 题将手抖列为常见症状是错项。[ADKS 答案键](https://dornsife.usc.edu/cesr/wp-content/uploads/sites/54/2024/04/ADKS_Answer_Key.pdf)
- 翻盖小游戏改用正篇的奶奶表情立绘。爸爸的第二幕微笑立绘以原表情表为参考，用 ImageGen 保留发型、衣服和镜头裁切。片尾开头的 Remember Me 使用标题同款 Great Vibes 花体。

# v76 剧情与问卷对照

后续修改厨房三个小游戏时，用 ADKS 原题和答案键核对奶奶的台词与实际操作。修改错位房间和迷宫时，用 DAS 原题设计爸妈的回忆，以及格蕾丝如何把回忆用在眼前的情境里。改动前同时核对团队的《Remember Me - 态度与认知15题》问卷和 v71 游戏设计与量表对照。下表沿用原量表题号。[ADKS 答案键](https://dornsife.usc.edu/cesr/wp-content/uploads/sites/54/2024/04/ADKS_Answer_Key.pdf) · [DAS 开发论文与题项](https://pmc.ncbi.nlm.nih.gov/articles/PMC2911590/)

| 场景 | 玩家听见与做的事 | 原量表题项 |
| --- | --- | --- |
| 翻盖 | 连续两次翻错后，奶奶提起集市多付钱、找不到词时的焦虑和心理咨询，或一度以为糖被人拿走。格蕾丝陪她看罐子。对白时保持开盖，读完后指针才指出一对。前两盘如果很快完成，对白可在收盘前发生。 | ADKS 9、15、22、23 |
| 烘焙订单 | 玩家确认看过图卡后才能选配料。爸爸接住奶奶记得的烤派往事，邀请她分现在点的司康。格蕾丝把图卡留在两人眼前，按步骤和奶奶一起做。奶奶想自己摆水果时就递上盘子，听奶奶说起脚被磨破后可以把椅子搬过来。 | ADKS 4、5、6、15、24、30。奶奶主动决定如何参与，也体现第 16 题涉及的自主性。 |
| 搅拌 | 奶奶说起医生建议白天多活动，主动发起比赛并赢下示范局。格蕾丝随后赢满三局。末局奶奶两次失手，并说起医生对手抖的解释，格蕾丝帮她扶碗。 | ADKS 6、7、17、19 |
| 错位房间和迷宫 | 木勺敲两下、椅子、蓝绳结、手绘食谱、灯与水杯都能在关卡里用起来。玩家看到回应的结果，格蕾丝回家后也能陪爸爸坐一会儿。 | DAS 1–20 沿用 v71 六站的对应。修订后的回忆更清楚地表现奶奶的创造力、乐趣和应对方法，以及爸妈如何从害怕或着急变成能陪伴和照顾她。 |

对白改动要连同中英文和场景动作一起查看。各语言统一人物称呼，读到道具上的手写字母时保留画面里的拼写。美术优先沿用原画。新增或替换时核对人物比例、情绪和场景衔接。[美术连续性](../RememberMeUnity/Docs/VisualContinuity.zh-CN.md)

# v75 协作交接

网页版首次打开默认简体中文，并记住上次选择的语言。标题、暂停菜单和对话菜单都可以切换语言。对话和烘焙小游戏中按 Esc 可打开菜单，也可以直接返回标题画面。

雷雨夜、墓园和沙发尾声的对白按场景重写了中英文。格蕾丝起床和躺回去用同一套蓝夜光，爸爸在床边接她的数数。到墓园时，格蕾丝站在妈妈身边。卧室上发条后，先看到格蕾丝睡着，再进入厨房回忆。爸爸在沙发上解释雨夜发生的事，片尾字幕后可以返回标题。

配对界面右侧使用奶奶的半身像。气泡里的两只手指会指到她推荐的盖子。玩家照她说的掀错时，才会听到买面粉多付钱、想不起黄油名字等情节。接单、搅拌和六站照护迷宫沿用 v71 的设计脉络。烘焙打开暂停菜单时配乐继续。黑暗迷宫先完整播放 Part 1，再循环 Part 2，进入照护回忆时音乐渐隐。量表对应见 [v71 协作交接](#v71-协作交接)。ADKS 第 9 题采用心理支持的原意，第 19 题把手抖作为奶奶需要协助的个人处境。

标题两种语言都显示 *Remember Me*，使用 Great Vibes 花体。ImageGen 绘制了透明底的胡桃木八音盒，保留盒盖内的老合照、黄铜音筒和左侧上弦钥匙。

# v72 协作交接

雷雨夜和花房告别改用两人的歌声。卧室八音盒动画接在发条交互与烘焙回忆之间。片尾字幕后进入独立的帮助和科普页面。详见 [v72 剧情、功能与美术改动](handoff/v72-changes.zh-CN.md)。

# v71 协作交接

在墓地闪回中，Grace 从奶奶身旁绕到门闩前。妈妈牵 Grace 离开后，镜头先拍爸爸拾起照片，再切到他低头看照片的正脸，接着拍他按平折角、松开手。最后切回墓园。

奶奶在练习托盘两次问面粉放在哪个罐子，又一时叫不出黄油的名字。Grace 指给她看时，两只罐子保持打开。接单时，Grace 把 James 的图卡留在餐盘旁，再陪奶奶按图一步步完成爷爷的第二份订单。交流期间暂停计时。情节参考 ADKS 第 5、6、7、9、15、17、19、22、24 和 30 题，其他场景细节参考了阿尔茨海默病协会对重复提问、找词困难和跟做熟悉食谱困难的描述。[症状资料](https://www.alz.org/alzheimers-dementia/10_signs)

| 场景 | 父母自述 | DAS 题号 |
| --- | --- | --- |
| 门铃图卡 | 爸爸坐下陪奶奶比搅拌，笑到忘记开计时器。 | 1、12、14 |
| 木勺图卡 | 爸爸讲奶奶教他扶碗，以及她想再玩一轮时敲的两下。Grace 学着敲，听到回应。 | 1、4、12、14 |
| 摊开的手掌 | 妈妈讲第一次得知诊断后的害怕和躲避，以及后来怎么坐下来，等奶奶主动碰她的手。Grace 坐在奶奶身边，把手摊开。 | 2、5、6、8、9、13、15 |
| 蓝丝带罐 | 妈妈讲集市摊位和奶奶给罐子打结的习惯。Grace 沿着蓝结找路。 | 7、10、11、18 |
| 手绘食谱 | 爸爸讲他一口气读完食谱时也会乱，后来怎样跟着奶奶的铅笔画慢慢来。Grace 把木勺那一步留在眼前。 | 3、4、18、19 |
| 花房灯 | 爸爸讲夜里为什么会着急，怎样听见奶奶对台阶的担心。Grace 把灯留亮。 | 10、15、16、19、20 |
| 水杯与拖鞋 | 妈妈讲爸爸怎样坐下来问奶奶要什么，以及他们如何轮流陪夜。Grace 把水杯放在奶奶够得到的地方。爸爸还记得，有时奶奶想自己穿鞋。 | 7、15、17、19、20 |

六处回忆沿原有最短路线分布，由八音盒提示下一站。每处都让 Grace 做一个具体选择。选错时可以重听对应的一句再尝试。v70 迷宫内的旧存档继续原三站路线，新进入迷宫时走六站路线。

内置 ImageGen 绘制了四张 4:3 插画，并修了旧拾照片镜头的背景。[爸爸低头看照片](../RememberMeUnity/Assets/StreamingAssets/FamilyFilms/DadWithPhoto71.jpg) 参考原爸爸立绘和相邻镜头，提示词要求保留克制的表情、照片折角和侧窗冷光。[拾照片镜头](../RememberMeUnity/Assets/StreamingAssets/FamilyFilms/PhotoPickup68.jpg) 保留贴地视角、手势和三张照片，按提示关上背景里的同一扇门。[摊开的手掌](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareHand71.png) 参考旧递水和拖鞋图，以真人坐姿绘制奶奶的两指和妈妈的手掌。[手绘食谱](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareRecipe71.png) 参考门铃图卡的铅笔线条和厨房蓝布，画下面粉、搅拌和按面团三步。[玻璃水杯](../RememberMeUnity/Assets/Resources/KitchenChapter/Art/CareGlass71.png) 参考递水与花房灯的画面，保留自然的杯子大小、坐姿和暖色灯光。

Windows 跑通沙发上的两种结尾，Chrome 跑通故事和完整字幕。回归覆盖奶奶脚下的旧存档恢复、六处回忆和旧三站存档、12 个房间、24 个门口，以及烘焙、迷宫、追逐和舒缓配乐的分段。浏览器长帧曾跳过首张片尾照片，现已限制单帧对片尾时间的推进。旧追逐双路线见 v62 流程与验收记录。

[在线试玩 v71](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v71.html) · [下载](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-v71) · [验证记录](handoff/v71-verification.log) · [迷宫](handoff/v71-maze-final.jpg) · [墓地回忆](handoff/v71-flashback-final.jpg) · [烘焙](handoff/v71-bakery-delivery.jpg) · [房间比例](handoff/v71-room-final.jpg)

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
