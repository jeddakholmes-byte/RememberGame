[English](README.md) · 简体中文

# 家庭茶馆道具

`Counter-master.png` 是本次生成的原始透明道具画。画面采用低饱和的窗光，刻意让两种压痕、空的蓝边碟、木头招牌辨认得出来。运行时把玩家选择的店名印在招牌上。工作台、营业托盘和爸爸书桌使用同一组饼干图像。

原画按每行从左到右取图。

| 行 | 第一格 | 第二格 | 第三格 | 第四格 |
| --- | --- | --- | --- | --- |
| 一 | 生面团 | 正星压痕 | 歪星压痕 | 旧烤盘 |
| 二 | 蓝边碟 | 纸袋 | 开盖铁盒 | 分装纸包 |
| 三 | 空白招牌 | 蓝格布 | 纽扣碟 | 剪刀 |

安装 Pillow 后运行 `python3 pack-counter.py`。它会重建 `Assets/StreamingAssets/Cafe63/Counter.png`，同时输出十二格在 Unity 中的像素坐标。若修改物件轮廓，请同步调整 `CafeObjects63.cs` 的 `counterPieces63`。爷爷和妈妈的站姿分别从原工程 `Assets/Art/Actors/Grandpa/0.png` 和 `Assets/Art/Actors/Mom/0.png` 原样复制到同一 StreamingAssets 文件夹。Windows、WebGL 打包时需一起带上。
