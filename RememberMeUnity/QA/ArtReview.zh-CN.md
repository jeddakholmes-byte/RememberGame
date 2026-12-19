[English](ArtReview.md) · **简体中文**

# Remember Me · 画面手记与测试记录

分支 `feature/remember-me-art` 基于 [8c133d2](https://github.com/jeddakholmes-byte/RememberGame/commit/8c133d2659b971cc1e72c2a4603a689339bc4661)。这一版的主线从奶奶留下的盒子讲到花房告别，最后回到爸爸身边的沙发。旧追逐保留独立的测试入口。

## 实机画面

下图取自 Mac 测试版，分辨率为 1280 × 800。点击图片可以查看完整画面。

| 开场与回忆 | 烘焙坊 | 错位的家 |
| --- | --- | --- |
| [![折页封面](Reference/ArtReview/Cover.jpg)](Reference/ArtReview/Cover.jpg) | [![食材罐](Reference/ArtReview/Pantry.jpg)](Reference/ArtReview/Pantry.jpg) | [![八音盒引路](Reference/ArtReview/Listen.jpg)](Reference/ArtReview/Listen.jpg) |
| [![雨中墓园](Reference/ArtReview/Cemetery.jpg)](Reference/ArtReview/Cemetery.jpg) | [![家人订单](Reference/ArtReview/Orders.jpg)](Reference/ArtReview/Orders.jpg) | [![走过的路](Reference/ArtReview/Map.jpg)](Reference/ArtReview/Map.jpg) |
| [![客厅回忆](Reference/ArtReview/Flashback.jpg)](Reference/ArtReview/Flashback.jpg) | [![搅拌](Reference/ArtReview/Mix.jpg)](Reference/ArtReview/Mix.jpg) | [![花房告别](Reference/ArtReview/Greenhouse.jpg)](Reference/ArtReview/Greenhouse.jpg) |

## 美术调整

- 重绘蓝皮书、缎带、包裹、雏菊、百合、纪念灯和引路蝶。七张透明图保留原来的轴心和资源标识，宽高各翻一倍，每单位像素从 96 调到 192。可从[原图路径与绘图提示词](Paint-prompts.json)追溯到分支起点的底稿。
- 其余 557 张保留原画，按人物肤色、纸张、木材、夜景等分成十类处理。导入时对强轮廓限制锐化，运行中加载的画面只做一次调色，随后释放像素缓存。
- 给格蕾丝和家人加了脚底接触阴影，厨房里的奶奶沿用自身的阴影。窗光沿墙面与家具延伸。标题、对话、物品栏和烘焙台统一使用深绿、暖纸色和蓝色标记。
- 在迷宫按 **R** 听八音盒，引路蝶会在通路方向短暂亮起。按 **M** 或点击可开关地图。金点标记格蕾丝，蓝点标记发现的记忆，没走过的路仍然隐藏。

## 怎样复测

在独立工程里将 [VerifyPaint.cs](VerifyPaint.cs) 放入 `Assets/Editor`，将 [PaintedArtwork.cs](../Assets/Scripts/PaintedArtwork.cs) 放入 `Assets`。用批处理模式启动编辑器，附加 `-executeMethod VerifyPaint.Run -auditSource /absolute/path/to/RememberMeUnity/Assets`，把最后一项换成项目素材目录的绝对路径。

逐张解码 572 份图片，检查了 535 份导入图和 29 份运行时加载图片，共计 276,907,116 个像素。其中有 311 份角色动作图或图集、21 份肖像、103 份物件、26 份房间、23 份夜景、8 份花园、14 份烘焙、44 份剧情插画、7 份照片、7 份晨光。模板、两张参考图、阴影、门遮罩、笔迹时序、物品栏网格和房屋平面图保持原值。测试比较调色前后的透明度和全透明像素。七张重绘图本身有新的边缘轮廓。

浏览器复测时将 `REMEMBER_WEB_ROOT` 指向包含试玩版首页的构建目录，按需配置 `REMEMBER_PLAYWRIGHT` 和 `REMEMBER_BROWSER`。在仓库根目录运行 `node RememberMeUnity/QA/Verify-Web.cjs`，用独立本地服务和空白浏览器配置跑完整流程。

## 回归检查

| 环节 | 验证内容 |
| --- | --- |
| 剧情 | 检查三套中英标题光照、序章、墓园、回忆、遗物交接和返回沙发。分别走通两种沙发选择，并检查自然片尾与跳过片尾。 |
| 烘焙 | 走完五盘配对、五份订单和搅拌。前两盘超时只提示可用操作，等待奶奶时不能继续搅拌。读剧情卡时计时暂停，关闭后焦点回到食材。 |
| 存档 | 分别重启后读取八个槽位。旧厨房空记录应停在房间里，配对中途的存档应恢复罐子状态。 |
| 房屋 | 检查 12 个房间、24 个通行方向。读回迷宫，听八音盒、开关地图、完成六段记忆。 |
| 旧追逐 | 预览入口有雨和画面扭曲。分别走门廊路线与三张照片救援路线。爸爸平静后雨继续下，画面停止扭曲。 |

## 实机测试结果

本地 Chrome 从新游戏开始走完五份家庭订单、六段记忆、花房和沙发。131.11 秒的片尾自然播放到[剧终画面](Reference/ArtReview/Web-End.png)，离开页面后重新进入，在标题页读回通关记录。通过标记为 `V63_WEB_CAFE_SLOT_REOPENED: count_to_two` 和 `V63_WEB_ROUTE_PASS`。Mac 与 WebGL 构建的 46 个改动文件均与本分支素材及源码一致。

多轮构建与回归共 24 项通过，287 张截图通过 PNG 完整性与分辨率检查。旧追逐两条路线和配乐循环沿用前一轮的实测结果。上面的浏览器全流程另行验证。

在 Apple 芯片的 Mac 上，从标题走到“数到二”结局用时 353 秒，其中 131.11 秒片尾完整播完。另一轮从烘焙坊走到“静坐”并点击跳过片尾，用时 130 秒。还单独测试了跳过订单、按 Esc 跳过片尾。八个存档槽位分别在新进程中读回成功。1920 × 1080 下验证了 12 个房间、24 个通行方向和六幅中英文标题画面。旧追逐的两条路线单独跑通。

本地下载测试五项通过，覆盖分片中断、损坏响应、备用下载和复用已完成分片。另行核对了 52 个历史及现行入口，都指向现有线上 v77。这些测试无法衡量玩家实际的公网下载速度。

## 测试环境与边界

使用 Apple 芯片的 Mac 和 Unity 2022.3.20f1c1。测试副本临时适配旧版引擎依赖与 `Rigidbody2D.velocity`，存档隔离。分支保留 Unity 6000.6.1f1 及原有依赖配置。线上版本、发布清单与历史安装包保持不变。

额外把长句全部塞进最窄的肖像框时，有四条中文出现截断。其中三条尚未找到现行调用，另一条在实际烘焙面板能完整显示。以后若把这些句子移入肖像框，需重新检查。正式发布前还需验证 Unity 6 原生构建、Windows、公网分发及其他浏览器。
