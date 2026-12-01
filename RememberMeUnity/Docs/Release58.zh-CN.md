# v58 验证记录

[English](Release58.md) | 简体中文

Unity 6000.6.1f1；Windows x64、Direct3D 11，以及 Chrome WebGL。沿用原 Act I、Kitchen 场景、依赖锁文件和构建入口。Windows 与 WebGL 构建成功，最终 Windows 游戏和 Chrome 路线均走完两条追逐分支及两个沙发结局。

## 原始九项要求

| 要求 | v58 行为与证据 |
|---|---|
| 1. 夜间八音盒后 BGM 停止 | 八音盒使用独立单次音轨，夜间配乐保持可听和持续推进。`V58_NIGHT_MUSICBOX_BGM_PASS`。 |
| 2. Grace 闪现上床 | 使用连续登床、坐下、躺下动作及固定床面位置。`V58_BED_RETURN_PASS`；已复查上床截图。 |
| 3. 奶奶房门突兀、与背景冲突 | 固定门框、渐进转动门板，先露小门缝再打开进入；修补门后的墙纸。已复查夜间房门截图。 |
| 4. 妈妈动作、亮度及牵手画面 | 使用原 MomStride、FamilyEscort，沿用角色材质和色调。`FAMILY_ESCORT_HANDHOLD_PASS`；已复查伸手、接手、牵手及行走截图。 |
| 5. 烘焙音乐顺序及循环 | Part 1 完整播放 63.360 秒后进入 Part 2；打开互动保留播放进度，循环使用匹配钢琴乐句的交叠。完整开头和实际循环检查通过。 |
| 6. 奶奶比耶 | 厨房告别保持自然静立；花房回望保持双手放在膝上，不再选用比耶帧。 |
| 7. 内厅窗户与玻璃门天气不一致 | 使用同一剧情天气状态；已复查内厅玻璃门白天截图。 |
| 8. 书房侧窗、迷宫切换和八音盒 | 三面窗户统一天气；Funnel、烘焙、迷宫、追逐及 relax 都完整播放 Part 1 后接 Part 2；八音盒独立播放。已复查书房晴天及雨天截图。 |
| 9. 和奶奶坐下后的剧情 | 照片归还、写 GRACE、安慰、完整乐曲、回望或停留、回家照片及两个沙发结局连续触发；花房中途读档后有继续提示。`V58_GARDEN_CONTINUATION_AND_BGM_PASS`、`V57_ENDINGS_PASS`、`KITCHEN_ROUTE_PASS`。 |

## 检查结果

- `QA/CrossfadeAudio.Tests.ps1`：11 项通过，覆盖完整开头、重复请求保留进度、独立八音盒和浏览器异步解码。
- `QA/AudioCueMap.Tests.ps1`：通过。
- Windows：`RememberMe.Editor.Act1Builder.Build` 构建成功；最终游戏以 `-remember-smoke -with-kitchen -slow-song-check` 走完完整路线。
- 原生音轨：`-kitchen-check -verify-soundtrack` 实际播放烘焙、迷宫、追逐和 relax 的完整 Part 1 及后续 Part 2 循环；混音输出非静音且低于削波阈值。
- WebGL：`RememberMe.Editor.WebBuild.Build` 构建成功；分包后 Chrome 完整路线报告 `REMEMBER_WEB_VERIFIED`，未捕获 JavaScript 或剧情异常。
- 独立源码审查未发现需要修复的正确性问题。已查看受影响场景和人物动作截图。音乐接点通过播放状态和输出测量检查，主观听感仍属于试玩判断。

证据保存在本机 `.diag/hearth-v58/`，包含 Windows、WebGL、音轨日志、截图、构建及压缩包哈希。发布验证日志为 `docs/handoff/v58-browser-verification.log`；音频规则见 AudioScenes.md，工程内保留回归检查和墙纸修补来源。
