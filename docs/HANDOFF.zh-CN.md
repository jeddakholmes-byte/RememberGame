[English](HANDOFF.md) · 简体中文

# v62 同学接手与发布记录

[Play v62](https://jeddakholmes-byte.github.io/RememberGame/house-review/game/v62.html) · [Downloads](https://github.com/jeddakholmes-byte/RememberGame/releases/tag/playtest-hearth-v62)

## 家庭故事预览

[完整故事、交互与设计理由](../script/FamilyStory.zh-CN.md)。两段无对白短片分别在葬礼清晨、妈妈牵 Grace 离开争执现场后播放。分镜原画在 art/family-films，镜头位置和时长在 tools/render-family-films.py。《折角》以已有 DadDoor41 为首镜、墓园照片为末镜。新画采用同机位上下两格，分别表现手松开空位前的第二杯茶，以及拇指松开同一张照片翘起的右上角。近景对准手和物，沿用家中偏冷的光，衔接时保持物体方位一致。

试玩分支还更新了亲友的葬礼段落、食谱卡的由来、送饼干与错门的照应、两条找人路线、写名字和沙发上的谈话。下方链接与验证记录对应已发布的 v62。故事预览需要在两个目标平台上完成新版 Unity 全流程实机复测。

本次已用 v62 托管程序集编译 Windows 与 WebGL 两套条件分支。两个 H.264 文件在 Chrome 独立播放到结尾，共 156 帧与 210 帧。模拟播放测试覆盖自然结束、按 Esc、鼠标跳过、超时和解码失败。另已校验版本化网页打包路径、Windows 预览包 CRC 与内容。Unity 原生客户端和重新构建的 WebGL 尚待端到端通关。

## 有效内容

- 工程：RememberMeUnity/，Unity 6000.6.1f1。
- [完整流程与剧情](../RememberMeUnity/Docs/CompleteStory.zh-CN.md)，包括全部主线、可选支线、两条找人路线和两个尾声。
- [美术与比例标准](../RememberMeUnity/Docs/VisualContinuity.zh-CN.md)；[本轮修改与检查](../RememberMeUnity/Docs/Release62.zh-CN.md)。
- 三个下载包分别用于 Windows 游玩、网页离线部署、Unity 素材与源码编辑。源码包带全部有效素材，不带缓存与旧打包文件。

## 已完成检查

Windows 与 Chrome 完整流程、普通玩家浏览器启动、十二房间比例、24 个双向门口、两条追逐路线、两个尾声、存读档、音量设置及低帧率花园行走通过。新日夜客厅底图逐图与实机比对画风、门比例、墙面基线、光线天气与剧情语境。ZIP CRC、源码资产哈希及交付 SHA-256 校验通过。

Source: `c268b78ef1d00f8165657c14d0359d0eef9945c9`.

[浏览器检查日志](handoff/v62-browser-verification.log) · [Windows 检查日志](handoff/v62-native-verification.log) · [门口与空间检查](handoff/v62-spatial-verification.log) · [GitHub 清理清单](handoff/v62-remote-cleanup-plan.json) · [本地清理记录](handoff/v62-local-cleanup-delivery.json)

旧网页载荷已从当前分支移除，旧入口保留跳转；已发布旧版仍可从 Git 历史与 Releases 恢复。旧本地克隆的未提交改动和独有花园素材已归档到工作区 .workbuddy/backup/2026-12-02/game-cleanup。后续每次新增美术均需执行 VisualContinuity 检查、受影响流程与重新构建，再按使用者指令发布。
