[English](README.md) · 简体中文

# Remember Me · 雨停之前

这是格蕾丝故事的中文 3D 叙事解谜游戏。玩家能录下自己的脚步，让过去的自己留在屋子里。原版 v77 的 Unity 工程、网页试玩和展示站均保留。

## 离线试玩

保留整个文件夹，用支持 WebGL 2 的电脑浏览器打开 [index.html](index.html)。无需安装依赖或启动服务器。GitHub 的文件页只显示源码。要单独取出这个分支里的游戏，可执行以下命令。

```sh
git clone --depth 1 --filter=blob:none --sparse --branch feature/remember-me-3d https://github.com/jeddakholmes-byte/RememberGame.git RememberGame-3D
cd RememberGame-3D
git sparse-checkout set memory-3d
```

首次按键或点击后会有声音。存档保存在本机浏览器中。建议用同一浏览器和文件路径继续游玩。限制本地存储时可能无法保留进度。

| 操作 | 按键或鼠标 |
| --- | --- |
| 行走、跑步、蹲下 | WASD 或方向键，按住 Shift 跑，按住 C 蹲。也可以点地面或光点自动走过去 |
| 调查、对话、确认 | E、回车、空格或点击。方向键或 WASD 选择 |
| 观察 | 按住鼠标右键拖动，或用左右方括号转动视角。滚轮缩放 |
| 暂停、存读档、偏好 | Esc 打开菜单，I 查看口袋，M 看房间和已辨认的门 |
| 做饼干 | 方向键移动，R 旋转，Q 换模，E 压下，Z 撤销，T 重来。按 H 逐步求助，也能拖放和点击 |
| 录下脚步 | 按 Q 开始，再按一次结束，R 重播。也可以点带编号的圆盘 |
| 引开爸爸 | Q 把脚步声留在原地，绕到沙发后按住 C 躲藏 |
| 八音盒 | 按 1 到 6 或点击琴键，R 重听并查看数字提示 |

## 故事中的选择

厨房里只剩下一张面皮。你和奶奶一起排好五个模子，给爸爸选糖霜。星星和月亮会改变门后的房间顺序，也会改变最后的旋律。每找回一段声音，钟廊就会换位。

第一间房先录一次停留。第二间房要从金色 1 号盘走到 2 号盘，录下整段路。最后一次，回声去踩 2 号盘，格蕾丝自己去踩蓝色 3 号盘。轻松模式会让回声多等一会儿，也会放慢追逐。

## 从店门到片尾

烘焙店有三列饼干和一只临时小碟。按 1、2、3 从最前排取，Q 从碟里拿回，R 换丝带，E 交单，Z 撤销，T 重做，H 求助。三单都没有倒计时。给爸爸的那块会一直留在蓝边盘子里。

起居室有两条归路。捡齐照片弹响八音盒，去花房接通水管。也可以在门边喊爸爸，到影院站买票，接通电车。两条路各有两关。点格子顺转，右键逆转，或用方向键选格，E 顺转，Q 逆转。H 提示，再按一次帮忙旋转，R 重置，Esc 收起保存。

回家时，沙发上的回答和归路共同决定相册里的四种题字。找到蓝丝带和旧电影票能看到额外一幕。第二天到店里翻牌、包饼干，在相机旁选姿势，再跑到金圈里。拍照后可以保存 JPG、重拍或收进相册看完片尾。标题页可以重访已到过的章节。重访会替换自动进度，保留手动存档。

## 继续开发

| 文件 | 内容 |
| --- | --- |
| [story.js](story.js) | 进度结构、门序、乐句、交互点、回声机关和寻路 |
| [game.js](game.js) | 剧情动作、存档、界面、镜头调度、脚步录制与追逐 |
| [stage.js](stage.js)、[house.js](house.js) | 光照、相机、点击检测、场景搭建、静态网格合并与资源释放 |
| [garden.js](garden.js)、[furniture.js](furniture.js)、[actors.js](actors.js)、[relic.js](relic.js) | 户外场景、家具、人物关节动画与可演奏的八音盒 |
| [baking.js](baking.js)、[audio.js](audio.js) | 饼干拼图和原创 Web Audio 配乐 |

坐标单位为米，Y 轴向上，Z 轴正方向朝向观众。添加物件时，让 story.js 中的交互点和场景模型、碰撞范围一致，并在 [test-rooms.cjs](test-rooms.cjs) 中补上从各个门口走近物件的测试。

独立存档使用 remember.vance.3d.1 前缀，保留剧情、位置、收集物与饼干摆放进度。读档时，正在进行的回声和追逐会在当前房间重新开始。

## 复测

在当前目录用 Node.js 运行以下命令。

```sh
node test-rooms.cjs
node test-route.cjs
node test-playthrough.cjs
```

第一条命令通过 Three.js 构建场景，替代实际绘制步骤，核对几何数据、碰撞、接近路线、人物与琴键点击。第二条命令生成本地 walkthrough.tmp.html。用电脑浏览器打开，保持窗口在前台，等左下角显示 PASSED 或 FAILED。脚本使用独立测试存档，走查两条路线、拼图撤销、错门返回、读档、追逐重试、分岔点重访及结尾选择。镜头、声音、提示可读性和难度仍需真人试玩判断。

本目录的模型、程序纹理、图案与音乐为这次改编制作。离线渲染使用未经修改的 [Three.js r160 浏览器版](https://github.com/mrdoob/three.js/tree/r160/build)，随附 [MIT 许可证](vendor/LICENSE.txt)。

## 下一轮开发与复测

[chapters.js](chapters.js) 负责新场景的互动，房间和目标在 story.js。店面与站台见 [shop.js](shop.js)、[station.js](station.js)，柜台和两套线路机关在 [counter.js](counter.js)、[switchboard.js](switchboard.js)。[album.js](album.js) 从实际画面冲印 JPG，浏览器只保留各题字最新一张缩略图。

第三条命令 [test-playthrough.cjs](test-playthrough.cjs) 用模拟 DOM、音频和绘制接口运行实际输入及存读档，覆盖星星花房与月亮车站两次通关。下一轮请在同一浏览器手动重访两条归路，各换一次沙发回答，确认相册四页、下载照片和片尾彩蛋。另检查静音、轻松节奏、窗口缩放与后台恢复。修改场景后先跑路径测试，再复测两条线路。继续在 feature/remember-me-3d 提交，保留 main 和 v77。
