# Remember Me v57 — Bilingual Production Script

English · [简体中文](Production.zh-CN.md)

Supplied production script. Dialogue is retained in both languages.

- **版本基线**：v57.0（基于 Unity v56.1 场景流、核心玩法与 `v11-美术资产清单.md` 全面精修）
- **适用对象**：Unity / Codex 编程 AI、2D 美术生成与整合 AI、音频混音工程师、CSS5190 项目协作团队
- **设计原则**：**零歧义交付（Zero-Ambiguity Spec）**——AI 可直接依据本文件生成完整本地化文本表（ZH/EN）、状态机、对话触发器、新增美术整合参数及音频无缝淡入淡出逻辑，无需再反问剧情意图或道具归属。
- **配套总览大纲**：同目录 `RememberMe_Outline_v57_Refined_ZH.md`

---

## 0. 全局制作铁律（AI 必须严格遵守）

### 0.1 核心叙事规则与严肃游戏隐性教学映射

1. **第二幕记忆空间底层铁律（双层叠合）**：
   - **表层（孩子视角）**：Grace 带着葬礼上的困惑与思念，借着星花印章的气味与八音盒旋律，在雨夜伏案入梦/回溯记忆，想把没来得及做完的小事补完。
   - **里层（奶奶主观体验）**：当回厨房的门错接到冷暗空荡、却摆着刚送出饼干的爸爸书房，且奶奶呼喊“门闩抬不起来、厨房去哪儿了”时，空间错位隐喻阿尔茨海默病患者的空间定向障碍——让 Grace 与玩家亲身体会“明明在自己家，却找不到回去的门”的无助。
2. **节奏策略**：**不刻意压缩单次通关时长**，允许留白、慢停顿、可选探索与自主告别节奏，优先保证情绪沉浸与人物共鸣。
3. **严肃游戏隐性映射（杜绝说教弹窗）**：
   - 序章与第一幕：建立照护者矛盾情绪与“我要回家”的日落/晚间焦虑（DAS #20, ADKS #15）。
   - 第二幕第一场：展示患者尊严、创造力与单步视觉提示（蓝丝带、一步一卡），通过“指步骤卡协作 vs 提议全盘接管”让玩家切身感受自主权重量（DAS #3, #10, #12, #14, #18; ADKS #5, #6, #24）。
   - 第二幕第二至三场：破除“凶狠反派”刻板印象，呈现照护者长期耗竭与恐惧，用怀旧相片、音乐锚点与共情倾听化解冲突（DAS #2, #4, #9, #11, #15, #16, #17, #19, #20; ADKS #15, #30）。
   - 第三幕与现实尾声：书面范本护尊严（写下放大的 `G`）、平和接纳不可逆告别、代际疗愈与照护支持（DAS #5, #13, #15, #18; ADKS #24, #29）。

### 0.2 统一术语与道具词典（Canonical Domain Glossary）

> **强制校验**：全剧所有对话、UI 按钮、物品栏名称、提示文字均须严格遵循下表，**严禁混用 `cake` 与 `biscuit`**，严禁道具数量前后打架。

| 规范中文 | 规范英文（游戏内文本） | 全剧唯一定义与流转闭环 |
| --- | --- | --- |
| **星花黄油饼干** | `Star Biscuit`（单数）/ `Star Biscuits`（复数） | 全剧唯一烘焙成品名称（**彻底废弃 `cake` 称呼**）。烤盘出炉 3 块，最小的一块 Grace 先尝，**最大、星星压歪的一块**装蓝边碟送去爸爸书房，留置在爸爸桌上成为“错接的门”铁证。 |
| **木柄星花印章** | `Star Biscuit Stamp` | 遗物盒内核心触觉媒介，凹槽里卡着干面粉。第一幕随盒交出 → 第二幕入梦媒介与厨房压星工具 → 第三幕由奶奶放回遗物盒最上方。 |
| **遗物盒** | `Keepsake Box` | 棕色系麻绳纸盒，盒侧有奶奶照着 Grace 纸条写下的歪斜 `GRACE`（特征：**斜斜的 `G`**）。现实盒内固定仅含 4 件：(1) 纸盒本身、(2) 旧黄铜八音盒与小发条钥匙、(3) 木柄星花印章、(4) 折叠蓝布及压在布底的**唯一一张祖孙烘焙合照**。 |
| **三张老照片** | `Childhood Photo`（童年泥靴爸爸）<br>`Pear-Tree Bench Photo`（梨树长椅奶奶）<br>`Baking Photo`（祖孙烘焙合照） | 第一幕闪回中奶奶紧攥并散落的三张照片。现实归属：童年照与长椅照由爸爸收在大衣内袋（故第一幕墓园爸爸能直接掏出童年照，且角已捏弯）；**祖孙烘焙合照**被奶奶单独压在留给 Grace 的蓝布底下（第三幕长椅明确台词闭环，尾声卧室揭晓）。 |
| **糖罐蓝丝带** | `Blue Ribbon` | 奶奶亲选的蓝色，爸爸系在糖罐上帮她区分糖与盐；墓园泥边一截旧蓝丝带作前置视觉钩子，第二幕客厅通餐厅门上蓝丝带作寻路记忆锚点。 |
| **数到二暗号** | `Count to Two ("One..." / "Two.")` | 全剧四次情感回旋镖：(1) 序章奶奶门前独自数完；(2) 序章床边爸爸慢半拍生涩接“二”；(3) 第二幕第三场路线 A 女儿用“一、二”叫停崩溃的爸爸；(4) 现实尾声玩家可选触发的父女稳稳齐声接“一、二”。 |
| **两指挥手** | `Two-Finger Wave` | 奶奶隔着门框/玻璃道别时的招牌小动作。第二幕第一场离开厨房时首次铺垫，第三幕花园门口 `Look back` 时精准回收。 |

### 0.3 人物灵魂档案与 4×2 表情索引

对话头像复用 `Assets/Resources/ExpressionSheets/{Name}.png`（1024×512，4×2 格）与 `Assets/Art/Portraits/{Name}.png`：

- **Grace（7 岁，称呼：`Grace`）**
  - **灵魂底色**：真实、敏感的 7 岁孩子（怕打雷、馋刚出炉饼干），用“数数”和“记住小细节”来对抗害怕——潜意识以为只要记牢一切，奶奶就不会走丢；结局成长为明白“留不住时间，但记住的小事把爱留住了”。
  - **英文台词约束**：短句、具象感官（气味、声音、温度、形状），禁用成人抽象词（如 *dementia, grief, trauma, overwhelm*）。
  - **表情标签**：`[Neutral]`, `[Curious]`, `[Happy]`, `[Sad]`, `[Worried]`, `[Startled]`, `[Gentle]`, `[Determined]`。
- **奶奶（78 岁，全名仅见墓碑 `Eleanor Vance`，对白称呼：`Grandma`）**
  - **灵魂底色**：爱体面带点小倔强的优雅老太太（压歪星星会狡黠圆场；忘事时最刺痛她的是怕丢体面、怕添乱）；肌肉记忆里永远“先照顾别人”；怕浓百合花香、爱蓝色、习惯隔窗两指挥手。
  - **英文台词约束**：温暖自然、略带英式/家常慈爱口吻（*sweetheart, little helper, oh dear*），困惑时显露脆弱与维护尊严的克制，绝不显得愚蠢。
  - **表情标签**：`[Warm]`, `[Happy]`, `[Confused]`, `[Scared]`, `[Pleading]`, `[Tired]`, `[Relieved]`, `[Tender]`。
- **爸爸（仅称呼：`Dad`，不设正式英文名）**
  - **灵魂底色**：不善言辞的“笨拙动手派照护者”——爱全藏在蓝丝带、一步一卡和一地废稿里；失控源于长期失眠与害怕湿台阶让奶奶摔倒。
  - **英文台词约束**：克制、短促、带一点疲惫的自嘲幽默（“把木勺画了三遍才不像铁锹”）；焦虑状态下说的是**担忧而非威胁**。
  - **表情标签**：`[Neutral]`, `[Sad]`, `[Crying]`, `[Tense]`, `[Angry]`, `[Guilty]`, `[Soft]`, `[WarmSmile]`。
- **妈妈（仅称呼：`Mom`，不设正式英文名）**
  - **灵魂底色**：家庭缓冲垫与情绪翻译官——保护 Grace 的心理边界，同时默默托住疲惫的爸爸。
  - **表情标签**：`[Gentle]`, `[Sad]`, `[Protective]`, `[Reassuring]`。

---

### 0.4 新增美术资产一致性与环境融合硬规范（AI 生图与整合必读）

> **核心要求与部署说明**：当前策划目录仅存放剧本与规格文档，**实际美术源文件与 Unity 工程资产位于另一台开发电脑/仓库中**。下游执行 AI 在生成或修改任何新增图像前，必须先读取本地 Unity 工程中的既有参考原图（如 `Act1ArtBaseline.png`、`ClosedParcel.png`、`Kitchen.png` 及同目录 `.meta`），确保**所有新增美术资产与原有手绘水彩绘本风格 100% 一致，且与所处游戏环境自然融合、绝不突兀**。

#### A. 全局画风锁定参数（Style Anchor）
1. **媒介与笔触**：柔和温暖的**手绘水彩＋彩铅描边绘本风（Soft Watercolor & Colored-Pencil Storybook Illustration）**，纸张表面保留极轻微冷压水彩纸纹理（subtle cold-press paper grain），边缘线条呈暖棕/炭灰柔和铅笔质感，**严禁纯黑粗描边、严禁二次元赛璐璐平涂、严禁写实照片或 3D 塑料光泽**。
2. **色彩与光影统一**：
   - 现实雨天/序章/第一幕：低饱和冷灰蓝（`#6C7D8C`）配暖木褐（`#7A6352`）与微弱暖黄室内台灯光（`#E8C58E`）。
   - 第二幕厨房/第三幕花园：暖琥珀日光（`#F4D8A8`）、奶油黄油白（`#FAF2E1`）、柔和灰蓝点缀（蓝丝带 `#6A8EB5`）。
   - 第二幕错门与焦虑风暴：由原有 `RememberMeUnity/Assets/Resources/KitchenChapter/Art/MemoryWash.shader` 动态叠加冷蓝去色与柔和暗角，**新资产底图本身保持自然中庸明度，绝不把纯黑高对比死影直接画死在底图上**。
3. **技术导入规格（严格对齐 `v11-美术资产清单.md`）**：
   - 全屏剧情插画（Story CG）：`1448×1086` · RGB · `SpriteMode 1` · `PPU 96` · `Pivot {x: 0.5, y: 0}`。
   - 场景独立道具（Props / SetDressing）：RGBA 透明底 · `PPU 96`（第一幕/现实）或 `PPU 100`（第二幕房间）· 脚底接地锚点 `Pivot {x: 0.5, y: 0}`。
   - 角色动画帧：沿用现有 `328×416`（成人）/ `328×344`（Grace）· `PPU 192` · `Pivot {x: 0.5, y: 0}`，保留原 `.meta` GUID。

#### B. 环境自然融合规则（Anti-Sticker Integration Rules）
1. **必须配接地阴影**：所有摆放在地面或桌面的新道具（如爸爸书桌上的星花饼干盘、客厅沙发下的照片露出角、花园长椅旁的盒袋），均须在下方叠加 `Assets/Art/SetDressing/ContactShadow.png`（乘算 Multiply，透明度 `0.28–0.42`），杜绝“悬浮贴纸感”。
2. **受环境光色温染色**：放置在第二幕房间内的新道具必须挂载与房间同源的 `RememberSprited.mat` / `MemoryWash.shader` 材质实例，确保房间变冷或回暖时，道具与背景同步变色、同步受光，不出现“房间变暗了，桌上饼干盘却亮得像荧光贴图”的穿帮。
3. **景深与边缘羽化**：特写插画（如照片折弯角、印章粉尘、玻璃暖光剪影）四周保留 8–12% 柔和手绘水彩晕边（Soft Vignette Edge），与现有 `OpenParcel.png` / `Gravestone.png` 视觉语言完全一致。

#### C. 增量新增美术资产清单（仅列出 v57 确需新增的轻量资产）

| 资产编号 | 目标路径（建议） | 规格与材质 | 画面内容与风格融合说明（给生图/美术 AI） |
| --- | --- | --- | --- |
| `[NEW-ART-01]` | `Art/Story/PhotoCornerBent_CG.png` | `1448×1086` RGB, PPU 96 | 爸爸微红略粗糙的手握着一张微泛黄的童年泥靴合照，右上角有一道清晰的折弯折痕；背景为柔和虚化的细雨墓园灰绿水彩底，冷色调低饱和，笔触对齐 `ClosedParcel.png`。 |
| `[NEW-ART-02]` | `Art/Story/StampFlourDust_CG.png` | `1448×1086` RGB, PPU 96 | 卧室木桌特写：木柄黄铜星花饼干印章（与 `OpenParcel.png` 构图同透视），星纹凹槽卡着细腻白面粉；几粒暖金色粉尘微光缓缓升起，左侧过渡冷雨窗光、右侧渐融暖黄油日光。 |
| `[NEW-ART-03]` | `Resources/KitchenChapter/Art/StarBiscuitPlate.png` | `256×256` RGBA, PPU 100 | 蓝边小瓷碟上放着一块金黄微酥、中央压着**略微歪斜五角星纹**的黄油饼干（明确为扁圆饼干造型，绝非海绵蛋糕）。需配 `ContactShadow.png` 放置于爸爸书桌台灯旁并挂载 `MemoryWash.shader`。 |
| `[NEW-ART-04]` | `Art/Story/PorchGlassReunion_CG.png` | `1448×1086` RGB, PPU 96 | 路线 B 专属：透过带细微雨珠的室内玻璃门窗格望去，暖黄色灯光下爸爸正蹲在椅子旁，轻柔地把叠好的手帕递给低着头的奶奶；水彩柔焦剪影感，玻璃外侧保留冷灰雨夜边框，内外冷暖对比克制温柔。 |
| `[NEW-ART-05]` | `Art/Story/GardenBenchWriteG_CG.png` | `1448×1086` RGB, PPU 96 | 阳光梨树影下的纸盒侧面特写：左侧压着一张工整写着放大版 `GRACE` 的小纸条，右侧奶奶微皱纹的手握着深色记号笔，在盒侧刚刚落笔写出与 `ClosedParcel.png` **完全一致的斜体 `G`**。 |
| `[NEW-ART-06]` | `Art/Story/BakingPhotoNoseFlour_CG.png` | `1448×1086` RGB, PPU 96 | 现实尾声掀开蓝格布后的老照片特写：奶奶和 7 岁 Grace 笑着举起星花黄油饼干，两人袖口沾满白面粉，**奶奶鼻尖上有一小块俏皮的白色面粉印**；微微泛黄的老照片质感，置于傍晚暖橘卧室桌面。 |
| `[NEW-ART-07]` | `Art/Story/SofaEnding_CG.png` | `1448×1086` RGB, PPU 96 | 暖黄台灯照亮的傍晚客厅，Grace 靠在爸爸肩头坐在沙发上，父女俩一起低头看着膝头那张祖孙烘焙合照，爸爸嘴角带着释然微笑，窗外雨停透出微蓝暮色。 |

---

### 0.5 现有配乐与音效无缝衔接工程规范（Audio Engineering Rules）

> **核心要求**：充分利用现有 27 个入包音频资产（`v11-美术资产清单.md`），**彻底杜绝 BGM 重复播放时的生硬断层、机械循环感与切场音频硬切。**

#### A. BGM 循环防生硬四条铁律（Anti-Loop-Seam Spec）
1. **双源交叠循环（Dual-AudioSource Overlap Loop）**：所有长时探索场景的循环 BGM（`RM_StoryTitle.ogg`、`RM_StoryKeepsake.ogg`、`RM_Remember.ogg`、`RM_StoryFarewell.ogg`）**严禁直接使用 Unity 默认 `AudioSource.loop = true` 硬回弹**。改由 `SeamlessMusicPlayer` 使用两个交替 `AudioSource`（A/B 轨）：在当前轨距离尾音剩余 `1.8s–2.5s` 时，下一轨提前淡入（等功率曲线 `Equal-Power Crossfade`），同时上一轨自然淡出，消除一切乐句首尾卡顿。
2. **呼吸留白循环（Breathing Rest Loop，用于安静探索场）**：在**序章雷雨夜**与**第一幕墓园**，每完整播放 1 遍主钢琴/主题 BGM 后，不立刻紧接第二遍，而是插入 `4.0s–7.5s` 随机静默呼吸区间——期间仅保留雨声 `RM_StoryRain.ogg`、室内底噪 `RM_StoryRoom.ogg` 或挂钟滴答声，再以 `2.2s` 柔和淡入重新起奏，让玩家感觉音乐是“自然流淌出来”而非机械复读。
3. **动态滤波与音量闪避（Dynamic LPF & Ducking）**：
   - 切入特写插画或低声内心独白时，BGM 不停播，而是平滑衰减 `-4 dB` 并开启低通滤波（Low-Pass Filter 截止频率从 `22000 Hz` 1.0s 内滑降至 `3800 Hz`），制造“听觉收束进内心”的电影感；退出特写后 1.2s 恢复通透。
   - 爸爸焦虑风暴期间（第二幕第三场），`RM_StoryFlashback.ogg` 不重头切播，而是**持续走时**，根据玩家已收集的照片数量（0→1→2→3）动态调整低通滤波与音量，同时逐步混入微弱的暖调 `RM_StoryKeepsake.ogg` 同步轨，让音乐像房间温度一样一点点“暖回来”。
4. **跨场景环境音桥接（Ambient Bridge）**：每次切场景（如序章清晨开门→第一幕墓园、第一幕回家→第二幕卧室、第三幕离开花园→现实卧室），**环境音轨（`RM_StoryRain.ogg` / `Rain.ogg` / `RM_StoryRoom.ogg`）设为 `DontDestroyOnLoad` 持续跨场衔接**，仅平滑调节音量与室外/室内滤波（室内 LPF `1800 Hz`，室外全频 `22000 Hz`），彻底消除切场黑屏时的“声音真空断层”。

#### B. 全剧音频资产调度总表（复用现有资产路径）

| 幕／场景 | 主 BGM（循环策略） | 环境底噪 BGS（跨场桥接） | 关键 SFX（含音高微随机 `pitch ±0.04` 防机械） |
| --- | --- | --- | --- |
| **标题与内容提示** | `Audio/RM_StoryTitle.ogg`（交叠循环 2.0s） | 极轻 `Audio/RM_StoryRoom.ogg`（Vol 0.20） | UI 确认 `KitchenChapter/Audio/RM_StoryTap.ogg` |
| **序章 · 雷雨夜** | 无满编 BGM；仅在回忆“数到二”时轻入 `RM_StoryKeepsake.ogg`（前 8 秒淡入淡出） | `Audio/RM_StoryRain.ogg`（室内 LPF 1800Hz, Vol 0.40）+ `Audio/RM_StoryRoom.ogg`（Vol 0.35）+ 节拍挂钟滴答 | 木地板脚步 `Footsteps/Wood/Step1-3.ogg`、雷声轻混 `RM_Swell.ogg`（低频柔和）、开门 `Audio/RM_DoorCreak.ogg` |
| **第一幕 · 墓园** | `Audio/RM_StoryTitle.ogg` 柔和延续 → 领盒时 2.5s Crossfade 至 `Audio/RM_StoryKeepsake.ogg`（呼吸留白循环 5s） | `Audio/RM_StoryRain.ogg`（室外全频, Vol 0.48） | 石板脚步 `Footsteps/Stone/Step1-3.ogg`、墓碑 `Audio/RM_StoryStone.ogg`、衣料 `Audio/RM_Cloth.ogg` |
| **第一幕 · 争执闪回** | `Audio/RM_StoryFlashback.ogg`（1.2s 淡入，退出时 1.5s 淡出） | `Audio/RM_StoryRain.ogg`（Vol 0.65 暴雨感） | 扭门把/拍门 `Audio/RM_DoorPalm.ogg`、衣料遮眼 `Audio/RM_Cloth.ogg` |
| **第二幕第一场 · 厨房** | `KitchenChapter/Audio/RM_StoryKeepsake.ogg`（温暖交叠循环 2.2s）；入梦瞬间先播 `Resources/MusicBox/Winding.wav` + `KitchenChapter/Audio/RM_Remember.ogg` 前 4 音符 | 极柔和暖室底噪 `Audio/RM_StoryRoom.ogg`（Vol 0.22，室外雨声完全淡出） | 翻盖/点选 `RM_StoryTap.ogg`、配对/出炉叮声 `RM_Chime.ogg`、木地板脚步 `Footsteps/Wood/Step1-3.ogg` |
| **第二幕第二场 · 送饼干与错门** | 延续 `RM_StoryKeepsake.ogg` → 离开爸爸房回程时 3.0s 缓慢渐弱并开启 LPF 2400Hz → 推开错门瞬间无声停顿 0.8s 后由 `RM_Swell.ogg` 极轻托底 | 回程渐入 `KitchenChapter/Audio/Rain.ogg`（Vol 0.15→0.40）与 `RM_StoryDrip.ogg` | 开门 `KitchenChapter/Audio/RM_DoorCreak.ogg`、远处磕碰门闩 `Audio/RM_DoorPalm.ogg`（低音量带混响） |
| **第二幕第三场 · 焦虑风暴与双路线** | `Audio/RM_StoryFlashback.ogg`（低频紧绷，随相片 0→3 逐步拉高 LPF 并交叉淡入 `RM_StoryKeepsake.ogg`）；走廊八音盒道具独立空间音源播 `RM_Remember.ogg` | `KitchenChapter/Audio/Rain.ogg`（Vol 0.45） | 拾取相片暖弦 `RM_Chime.ogg`、锁闩推开 `KitchenChapter/Audio/Key.ogg` + `RM_DoorCreak.ogg`、脚步声随蹲姿 `C` 音量降至 35% |
| **第三幕 · 梨树花园** | `KitchenChapter/Audio/RM_Remember.ogg`（微风间歇播放）→ 选 `Open the music box` 时播放 `Winding.wav` 后完整清澈奏响全曲 → 离开时 2.5s Crossfade 至 `Audio/RM_StoryFarewell.ogg` | 晴朗微风感（雨声清零，保留极轻空间空气感） | 写字轻响 `RM_StoryTap.ogg`、纸盒轻响 `Audio/RM_StoryWood.ogg` |
| **现实尾声 · 卧室与客厅** | 延续 `Audio/RM_StoryFarewell.ogg`（交叠循环 2.5s，零断层）→ 结尾插画尾音叠加一声清脆 `RM_Chime.ogg` | 雨渐停的室内细雨 `Audio/RM_StoryRain.ogg`（Vol 0.22, LPF 1600Hz，客厅段落降至 0.12） | 掀蓝布 `Audio/RM_Cloth.ogg`、沙发微响 `Audio/RM_StoryWood.ogg` |

---

## 一、序章 · 雷雨夜找奶奶（`00_Prologue_StormNight`）

- **场景核心目标**：不直接宣告“奶奶去世了”，而是通过空房间的生活余温、独自补完的“数到二”和爸爸在床边笨拙慢半拍接上的“……二”，让玩家在前 3 分钟里先一步心碎，并立住爸爸的温柔底色。
- **美术复用**：`Bedroom.png`、`Hall.png`、`Parlor.png`、`Kitchen.png`（夜间冷蓝光照层 `MemoryWash` 轻度夜色滤镜），`GraceIdlePolished` / `GraceWalkPolished`、`Dad`、`Mom`。

### 节拍 0.1：雷声惊醒（`Bedroom_Night`）
- `[Screen: Black]` `[BGS: RM_StoryRain.ogg (室内 LPF 1800Hz, Vol 0.40) + RM_StoryRoom.ogg (Vol 0.35)]`
- `[SFX: 柔和远雷 RM_Swell.ogg (Vol 0.55)]` `[Visual: 窗外柔和淡蓝闪电微亮 0.35s，禁止刺眼纯白强闪]`
- `[Fade In: 1.8s]` Grace 坐在床边，轻轻晃了晃双脚下床。
- **Grace** `[Grace: Startled]`：
  - ZH：“……奶奶？”
  - EN："...Grandma?"
- `[Wait 1.2s]` 只有雨打玻璃和走廊传来的挂钟滴答声。
- **Grace（轻声）** `[Grace: Worried]`：
  - ZH：“打雷了。屋子里怎么这么静……”
  - EN："It's thundering. Why is the whole house so quiet..."
- `[Control: Unlocked]` `[HUD: 去找奶奶 / Go find Grandma]`

### 节拍 0.2：夜里绕一绕（可选环境细节 `[OPTIONAL]`）
- **未写完的作业本（Grace 卧室书桌）**：
  - **Grace** `[Grace: Neutral]`：
    - ZH：“昨天的拼写作业还没写完。奶奶本来答应今天帮我检查的。”
    - EN："I didn't finish my spelling sheet. Grandma said she'd check it with me today."
- **挂钟（挂钟走廊）**：
  - **Grace** `[Grace: Worried]`：
    - ZH：“平时奶奶在屋里说话的时候，我都听不见挂钟响。今晚每一声都像在敲门。”
    - EN："I never hear the wall clock when Grandma's talking. Tonight every tick sounds like knocking."
- **蓝盘子（餐厅餐桌）**：
  - **Grace** `[Grace: Sad]`：
    - ZH：“蓝盘子只有全家人都在的时候才会拿出来。今晚橱柜里收得整整齐齐，只留了三个位置。”
    - EN："We only take out the blue plates when everyone is here. Tonight there are only three spots set."
- **叠得太整齐的披肩（客厅沙发）**：
  - **Grace** `[Grace: Sad]`：
    - ZH：“奶奶的披肩被叠成了方方正正的一块。她自己从来不这样叠，总是随手搭在扶手上。”
    - EN："Grandma's shawl is folded into a neat square. She never folds it like that—she just drapes it over the arm."
- **厨房水槽（可选喝水）**：
  - **Grace** `[Grace: Neutral]`：
    - ZH：“水凉凉的。喝完就去奶奶房门前吧。”
    - EN："Cold water. Okay—I'll go check Grandma's room now."
- **紧扣的花房门（里屋侧门）**：
  - **Grace** `[Grace: Neutral]`：
    - ZH：“玻璃外面全是雨。门闩扣得死紧，天晴之前都出不去。”
    - EN："Nothing but rain outside the glass. The latch is bolted tight until it clears up."

### 节拍 0.3：门前独自数到二 & 门缝对话（`GrandmaDoor_Night` · `[REQUIRED]`）
- 玩家靠近奶奶房门自动触发 `[Control: Locked]`。
- `[SFX: 轻雷 RM_Swell.ogg]` `[Visual: 画面微暖 1.8s，极淡的牵手回忆叠影]` `[BGM: RM_StoryKeepsake.ogg 轻柔淡入 1.5s]`
- **Grace（回忆独白）** `[Grace: Gentle]`：
  - ZH：“以前打雷的时候，我只要站在门前数‘一’，奶奶就会在里面笑着接‘二’。”
  - EN："Whenever it thundered before, I'd say 'one' by the door, and Grandma would laugh from inside and answer 'two.'"
- `[Visual: 暖光褪去，回到冷蓝雨夜]` `[BGM: RM_StoryKeepsake.ogg 2.0s 淡出，只留雨声与钟声]`
- Grace 对着紧闭的房门，轻轻抬起手又放下。
- **Grace** `[Grace: Worried]`：
  - ZH：“……一。”
  - EN："...One."
- `[Wait 2.6s]` （**强制静默留白，仅有细雨声与两声挂钟滴答**）
- **Grace（声音更轻、微微发涩）** `[Grace: Sad]`：
  - ZH：“……二。”
  - EN："...Two."
- `[Control: 提示按 E 轻轻推开一条门缝]` → `[SFX: RM_DoorCreak.ogg (Vol 0.55)]`
- 透过门缝，床是空的。爸爸和妈妈站在床头柜旁，爸爸手里捧着那只**旧黄铜八音盒与系着麻绳的纸盒**。
- **Dad（压低声音，疲惫沙哑）** `[Dad: Sad]`：
  - ZH：“明天……要不要把这个一起带过去？”
  - EN："Tomorrow... should we bring this along?"
- **Mom（声音很轻，手搭在爸爸肩上）** `[Mom: Gentle]`：
  - ZH：“妈每晚都把它放在枕边。带去吧，明天你亲手交给 Grace。”
  - EN："She kept it right by her pillow every night. Bring it. Give it to Grace yourself tomorrow."
- `[Prompt: 推门进去 / Push the door open]` → 玩家按 `E` 进房。

### 节拍 0.4：床边笨拙接“二” & 清晨出门（`GraceBedroom_Bedside` → `Foyer_Morning`）
- 爸妈听见门响同时回头，迅速收敛了神色。
- **Dad** `[Dad: Soft]`：
  - ZH：“Gracie？雷声吵醒你了吗？”
  - EN："Gracie? Did the thunder wake you up?"
- **Grace（低头捏着睡衣角）** `[Grace: Sad]`：
  - ZH：“我刚才在门前数到二……有一秒钟，我忘了奶奶不在里面。”
  - EN："I counted to two outside the door... and for one second, I forgot she wasn't in there."
- `[Wait 0.9s]` 爸爸眼眶立刻红了，却没有说大道理，只是蹲下来把她抱起/牵起手。
- **Dad** `[Dad: Soft]`：
  - ZH：“走吧，爸爸陪你回床边。我坐着等你睡着。”
  - EN："Come on. Let's get you back to bed. I'll sit right there until you fall asleep."
- `[Fade Transition 1.2s → Grace 床边]` 爸爸坐在床沿帮她掖好被角。
- `[SFX: 远处轻雷 RM_Swell.ogg (Vol 0.35)]` Grace 缩进被窝，下意识闭着眼极轻地说了一句：
- **Grace** `[Grace: Gentle]`：
  - ZH：“……一。”
  - EN："...One."
- `[Wait 1.1s]` （**比奶奶慢了半拍的静默**）黑暗里，爸爸的声音有点生涩、沙哑，却极认真地接了上来：
- **Dad** `[Dad: Soft]`：
  - ZH：“……二。”
  - EN："...Two."
- Grace 没有睁眼，只悄悄把手指钩住了爸爸的袖口。爸爸静静地没动，任由她拉着。
- `[Warm-Grey Fade 1.8s → 清晨前厅 Foyer_Morning]` `[BGS: RM_StoryRain.ogg 渐亮]`
- 妈妈蹲在 Grace 面前，一颗一颗帮她扣好黑色小外套的扣子；爸爸站在门边握着黑伞，眼底发青。妈妈扣完最后一颗扣子，悄悄抬头担忧地看了爸爸一眼。
- **Mom** `[Mom: Gentle]`：
  - ZH：“扣好了，宝贝。帮爸爸把门打开吧。”
  - EN："All buttoned up, sweetheart. Can you open the front door for Dad?"
- `[Control: Unlocked]` 玩家走到正门按 `E` 开门 → `[SFX: RM_DoorCreak.ogg]` `[BGS: RM_StoryRain.ogg 从室内 LPF 1800Hz 1.5s 平滑拉全频 22000Hz]` → 淡入第一幕。

---

## 二、第一幕 · 墓园、争执闪回与遗物盒（`01_Act1_Cemetery`）

- **场景核心目标**：通过零水词的亲友互动立住奶奶的鲜活与爸爸的耗竭；用“折弯一角的童年照＋暴雨门把手”感官转场自然引出争执闪回；建立 Grace 压在心底的困惑，并交出带斜 `G` 字迹的遗物盒。
- **音频**：`RM_StoryTitle.ogg` 柔和延续（呼吸留白循环 5s），`RM_StoryRain.ogg` 室外全频（Vol 0.48）。

### 节拍 1.1：雨中入画与亲友环境拼图
- `[Fade In: 1.8s]` 细雨墓园。妈妈轻牵 Grace 的手。
- **Mom** `[Mom: Gentle]`：
  - ZH：“你先去右边那束白花旁待一会儿好吗？妈妈和亲戚们说两句话就过来。”
  - EN："Why don't you stand by the white flowers on the right for a moment? I'll be right over after I speak with everyone."
- **Grace** `[Grace: Neutral]`：
  - ZH：“嗯。”
  - EN："Okay."
- `[Control: Unlocked]` `[HUD: 去看看白花旁的墓碑 / Visit Grandma's headstone]`

#### 可选互动（`[OPTIONAL]`，每处 2–3 句，零水词）
1. **白花束（`Props/Lilies.png`）** `[Flag: act1_inspected_flowers = true]`：
   - **Grace** `[Grace: Curious]`：“好大一束白百合。奶奶其实最怕香味太浓的花，闻了会一直打喷嚏。” / "So many white lilies. Grandma hated strong flowers—they always made her sneeze."
   - **Grace** `[Grace: Sad]`：“……可我不记得，她是什么时候不再提这件事的了。” / "...I just can't remember when she stopped saying that."
2. **姑姨（`Actors/AuntHD`）**：
   - **Aunt**：“Eleanor 以前最爱俏、最讲究，今天倒给她摆了这么浓的百合。” / "Eleanor was always so particular—and look at all these heavy lilies they picked."
   - **Aunt**：“不过她肯定会笑眯眯地说‘人家一片心意，别扫兴’。” / "Though she'd still smile and say, 'Don't be rude, they meant well.'"
3. **叔叔（`Actors/UncleHD`）**：
   - **Uncle**：“你爸这大半年几乎没睡过一个整觉……唉，总算能喘口气了——不对，我不是那个意思。” / "Your dad hasn't slept through a single night in months... at least now he can rest—oh, I didn't mean it like that, kiddo."
   - **Grace（内心）** `[Grace: Curious]`：“爸爸每天晚上都没睡觉吗？” / "Has Dad been awake every night?"
4. **爷爷（`Actors/Grandpa`）**：
   - **Grandpa**：“小帮手，以后烤星花饼干的手艺，可就得靠你接班咯。” / "Little helper, someone's going to have to take over those star biscuits now."
   - **Grace** `[Grace: Gentle]`：“嗯，我记得怎么压星星。” / "I remember how to press the stars."
5. **与妈妈交谈（`Actors/Mom`）**：
   - **Grace** `[Grace: Worried]`：“妈妈，爸爸看起来比昨天晚上还要累。” / "Mom, Dad looks even more tired than last night."
   - **Mom** `[Mom: Sad]`：“他心里藏了很多没来得及说的话。你一会儿去陪他站一小会儿，好吗？” / "He's carrying a lot of things he didn't get to say. Go stand beside him for a bit, okay?"
6. **登记册（`Props/Register.png`）**：
   - **Grace** `[Grace: Neutral]`：“本子上写满了大人的名字。有一页被雨点打湿了一小块。” / "Pages full of grown-up names. A raindrop smudged the corner of one."
7. **鸟浴盆（`Props/Birdbath.png`）& 旧墓碑（`Props/GravePlain.png`）**：
   - **Grace** `[Grace: Neutral]`：“雨水把小鸟喝水的石盆装得满满的。今天没有小鸟来。” / "The stone birdbath is full to the brim. No birds today."
8. **蹲下查看水洼（`Props/Puddle.png`，需按 `C` 蹲下，触发 `PuddleReflection.png` 1.5s）**：
   - **Grace** `[Grace: Neutral]`：“雨点落下来，水里的我就碎成一块一块的。” / "Every raindrop breaks my reflection into little pieces."
9. **蹲下查看泥边蓝丝带（`Props/Ribbon.png`，需按 `C` 蹲下）** `[Flag: act1_saw_mud_ribbon = true]`：
   - **Grace** `[Grace: Curious]`：“泥里掉了一小截蓝丝带……和奶奶糖罐上系的一模一样。” / "A scrap of blue ribbon in the mud... the exact same blue as Grandma's sugar jar."

### 节拍 1.2：查看墓碑（`Props/GraveMain.png` · `[REQUIRED]`）
- `[Control: Locked]` `[SFX: RM_StoryStone.ogg]` `[Show CG: Art/Story/Gravestone.png]`（碑文：`Eleanor Vance · 1948–2026`）
- **Grace** `[Grace: Neutral]`：
  - ZH：“Eleanor Vance。我认得，是妈妈教我拼的。”
  - EN："Eleanor Vance. I know how to read it—Mom taught me."
- **Grace** `[Grace: Sad]`：
  - ZH：“奶奶，昨天晚上打雷，我又跑到你门前数到二了。这次没人接我。”
  - EN："Grandma, it thundered last night, and I went to your door and counted to two again. Nobody answered this time."
- `[Close CG]` `[Flag: act1_inspected_grave = true]` 镜头微微右移 0.6s：爸爸（`Actors/DadCrying`）背对着人悄悄抬手抹了一下眼角。
- `[Control: Unlocked]` `[HUD: 去看看墓碑旁的爸爸 / Go talk to Dad]`

### 节拍 1.3：折弯照片角 → 感官转场切入争执闪回（`01b_Act1_HallFlashback` · `[REQUIRED]`）
- 玩家靠近爸爸交互 `[Control: Locked]`。
- **Grace** `[Grace: Curious]`：“爸爸？” / "Dad?"
- 爸爸迅速擦干眼角，转过身蹲低一点（切换 `Actors/Dad`）。
- **Dad** `[Dad: Sad]`：“嗯，Gracie，怎么了？冷不冷？” / "Yeah, Gracie? Are you cold?"
- **Grace** `[Grace: Curious]`：“你在哭吗？” / "Are you crying?"
- **Dad** `[Dad: Crying]`：“有一点……爸爸很想奶奶。” / "A little... I just miss Grandma so much."
- 爸爸伸手从大衣内袋掏出一张略微泛黄的照片。`[Show CG: [NEW-ART-01] PhotoCornerBent_CG.png]`（**特写：穿泥靴的童年爸爸，右上角有一道清晰折弯**）。
- **Grace** `[Grace: Curious]`：“这是爸爸小时候穿泥靴的照片……角怎么折弯了？” / "That's you in your mud boots... why is the corner bent?"
- **Dad（声音发紧）** `[Dad: Sad]`：
  - ZH：“她生病后忘了好多事，却一直把这几张照片揣在身上……连那天晚上，也攥得死紧。”
  - EN："She forgot so many things near the end, yet she kept these photos close... even that night, she wouldn't let go of them."
- **【感官无缝转场】**：`[BGS: RM_StoryRain.ogg 音量 0.48 → 0.68 变为拍打大门的暴雨声]` `[SFX: 门把手被急促拧动的咔哒声 RM_DoorCreak.ogg (short)]` `[BGM: 1.2s Crossfade 至 RM_StoryFlashback.ogg]` `[Visual: 画面随水彩冷色去饱和平滑叠化进 01b_Act1_HallFlashback，零闪烁]`

#### 闪回演出（`01b_Act1_HallFlashback`）
- 画面依次快速闪过三张老照片的锚点画面：**穿泥靴的童年爸爸 → 满身面粉的祖孙烘焙 → 梨树下的长椅**。
- 镜头落回雨夜玄关大门：奶奶左手死死攥着这三张照片，右手不断扯门把手。爸爸紧绷着肩膀挡在门前。
- **Grandma** `[Grandma: Scared]`：
  - ZH：“让我出去！我妈妈还在家等我吃晚饭呢，天黑了她会着急的！”
  - EN："Let me out! My mother is waiting for me for supper—she'll worry if I'm late!"
- **Dad** `[Dad: Tense]`：
  - ZH：“妈，外面下大雨，台阶全是水！你就在家里，这就是你的家！”
  - EN："Mom, it's pouring, the steps are slick! You're already home—this is your house!"
- `[SFX: RM_DoorPalm.ogg]` 爸爸用力按回半开的门板，碰到了奶奶的手臂，**三张照片从奶奶指间散落一地**。
- **Grandma** `[Grandma: Pleading]`：
  - ZH：“不是的！这屋子我不认识……我想回家！！”
  - EN："No it isn't! I don't know these walls—I want to go home!!"
- 爸爸肩膀猛地一颤，压抑太久的崩溃决堤大吼：
- **Dad** `[Dad: Angry]`：
  - ZH：“你已经在家了！！你到底还要这样闹多少次——！”
  - EN："You ARE home!! How many times do we have to do this—!"
- 奶奶受惊往后一缩。站在走廊边的 Grace 僵住了。
- **Grace（声音发抖）** `[Grace: Startled]`：“妈妈……奶奶怎么办？” / "Mom... what about Grandma?"
- 妈妈快步上前蹲下，温柔而坚定地向 Grace 伸出手，握紧她的掌心（`[Anim: 伸手 → 牵手 → 并肩离开]`）。
- **Mom** `[Mom: Protective]`：
  - ZH：“别怕，Grace，妈妈先带你去隔壁待一会儿，安顿好你，我立刻回来陪奶奶。”
  - EN："It's okay, Grace. Let's go next door for a minute—then I'll come right back and sit with Grandma, I promise."
- `[SFX: RM_Cloth.ogg]` `[BGM: RM_StoryFlashback.ogg 1.5s 淡出，雨声回落至墓园细雨]`

### 节拍 1.4：回到墓园交盒 & 回家（`01_Act1_Cemetery_PostFlashback` → `Foyer_Day`）
- 回到墓园。爸爸担心地看着发呆的 Grace。
- **Dad** `[Dad: Soft]`：“Grace？怎么了，发呆了？” / "Grace? Hey—what's on your mind?"
- **Grace（把疑惑咽回心里）** `[Grace: Neutral]`：“……没什么。” / "...Nothing."
- **Grace（内心独白）** `[Grace: Worried]`：
  - ZH：“那天晚上，爸爸明明冲奶奶那么大声……可现在他又在哭。我还是不明白。”
  - EN："He yelled so loud at Grandma that night... and now he's crying. I still don't understand."
- `[BGM: 2.5s Crossfade 至 RM_StoryKeepsake.ogg]` 爸爸转身拿出系着麻绳的小纸盒，蹲下递给 Grace。
- **Dad** `[Dad: Soft]`：
  - ZH：“奶奶特意留给你的。她说，你什么时候想听那首歌了，就自己给八音盒上发条。”
  - EN："Grandma left this for you. She said whenever you want to hear the song, you can wind the music box yourself."
- `[Show CG: Art/Story/ClosedParcel.png]` **【关键特写 2.5s：聚焦盒侧手写 `GRACE` 与斜斜的 `G`】**
- **Grace** `[Grace: Curious]`：
  - ZH：“上面写着我的名字……这个 G 写得歪歪的。”
  - EN："It has my name on it... the G leans sideways."
- **Dad** `[Dad: WarmSmile]`：
  - ZH：“是她一笔一画亲手写的。快藏进外套里面，别让雨淋湿了。”
  - EN："She wrote every letter herself. Tuck it under your coat so the rain doesn't get it."
- `[Show CG: Art/Story/WalkHomeInRain.png (2.0s)]` → 白天前厅（`Foyer_Day`）。
- **Mom** `[Mom: Gentle]`：
  - ZH：“把盒子拿上楼吧，宝贝。爸爸去泡杯热茶，我们都在楼下。”
  - EN："Take the box upstairs, sweetheart. Dad's making some warm tea—we're right downstairs."
- `[Title Card: 第二幕 · 奶奶的厨房 / Act II: Grandma's Kitchen]` → 切 `02a_Act2_Kitchen_Entry`。

---

## 三、第二幕第一场 · 奶奶的厨房（`02a_Act2_Kitchen`）

- **场景核心目标**：建立丝滑的“伏案听音入梦”逻辑；呈现全作最温暖、空间完全稳定的避风港；通过“指步骤卡 vs 全盘接管”让玩家体会尊严照护；完成“歪星饼干送爸爸”的动机闭环与“两指挥手”伏笔。

### 节拍 2.1.1：卧室开盒 → 伏案听音入梦（`Bedroom_Rainy`）
- `[BGS: RM_StoryRain.ogg (室内 LPF 1800Hz, Vol 0.38)]` `[HUD: 打开奶奶留下的盒子 / Open Grandma's box]`
- 玩家走到书桌盒前按 `E` 打开 `[Show CG: Art/Story/OpenParcel.png]`：旧黄铜八音盒、小钥匙、以及缝隙里卡着干面粉的木柄星花印章（蓝格布静静叠在底下，此刻不触发翻看）。
- **Grace** `[Grace: Gentle]`：
  - ZH：“是奶奶压饼干的星星印章……缝隙里还卡着干面粉，好像还有一点点黄油味。”
  - EN："Grandma's star biscuit stamp... there's still dried flour in the grooves. It almost smells like butter."
- `[Choice UI: Wind the music box / 给八音盒上发条]` → 玩家确认。
- `[SFX: Resources/MusicBox/Winding.wav]` `[Show CG: [NEW-ART-02] StampFlourDust_CG.png]`
- `[BGM: KitchenChapter/Audio/RM_Remember.ogg 奏响前 4 个清亮音符]` Grace 听着旋律，下巴轻轻枕在手臂上闭上眼睛。
- **【无缝声画叠化】**：窗外冰冷雨声（`RM_StoryRain.ogg`）在 2.2s 内平滑淡出为烤箱预热的暖嗡；印章上的面粉尘飘起化作暖金色光粒，匹配剪辑为奶奶在阳光厨房里把同一枚印章从金黄面团上提起！
- `[BGM: 2.2s Crossfade 至 KitchenChapter/Audio/RM_StoryKeepsake.ogg (温暖交叠循环)]` `[Load: 02a_Act2_Kitchen]`

### 节拍 2.1.2：厨房重逢与翻盖找食材
- 阳光洒满厨房木案板。奶奶围着围裙转过身，眼里满是笑意。
- **Grandma** `[Grandma: Happy]`：
  - ZH：“哎呀，我的小帮手来得正好！烤箱刚暖起来。”
  - EN："Oh, my little helper—just in time! The oven's nice and warm."
- **Grace（像生怕梦醒一样轻声问）** `[Grace: Gentle]`：
  - ZH：“奶奶……趁外面还没下雨，我们再烤一次星花黄油饼干好不好？”
  - EN："Grandma... before it starts raining outside, can we bake the star biscuits one more time?"
- **Grandma** `[Grandma: Warm]`：
  - ZH：“当然好呀。奶奶去拿大木勺，你帮我把台子上的面粉、黄油和白糖找出来，好不好？”
  - EN："Of course we can, sweetheart. I'll grab the wooden spoon—can you find the flour, butter, and sugar for me?"
- `[Control: Unlocked]` `[HUD: 翻盖找齐三对烘焙食材 / Match the 3 baking ingredients]`

#### 厨房可选生活细节（`[OPTIONAL]`）
1. **系蓝丝带的糖罐**：
   - **Grace** `[Grace: Curious]`：“糖罐盖子上系着一条蓝丝带。” / "There's a blue ribbon tied around the sugar jar."
   - **Grandma** `[Grandma: Warm]`：“是爸爸帮我系的，颜色是我自己挑的蓝。以前总把糖和盐拿混，看见蓝色就知道是甜的，省事多啦。” / "Your dad tied it for me—I picked the blue myself. I kept mixing up the sugar and salt, and now blue just means sweet. Clever, isn't it?"
2. **手绘步骤图卡（`Card0-2.png`）**：
   - **Grace** `[Grace: Curious]`：“每张卡片只画了一步：搅拌、揉圆压星星、放进烤箱。” / "Each card only has one step drawn on it: stir, shape and stamp, bake."
   - **Grandma** `[Grandma: Warm]`：“一步一张卡，看着就不乱啦。” / "One step per card. Keeps my head nice and clear."
3. **带凹痕的旧烤盘**：
   - **Grandma** `[Grandma: Happy]`：“看见边上那块小凹痕没？你爸爸四岁那年端不动烤盘，‘哐当’摔出来的。后来学校义卖我把饼干烤焦了一盘，他照样嘎吱嘎吱全吃光了。” / "See that dent on the rim? Your dad dropped it when he was four. And years later when I burnt a whole tray for the bake sale, he still ate every crunchy last one."

#### 翻盖配对玩法（6 盖 3 对：面粉、黄油、白糖）
- 翻错无惩罚，奶奶温和笑道：`"不急，慢慢找，奶奶也老忘罐子藏哪儿了。"` / `"No rush, dear—I forget which lid is which half the time myself."`
- 三对配齐 `[SFX: RM_Chime.ogg]` `[Flag: kitchen_ingredients_done = true]` → `[HUD: 去搅拌台帮奶奶 / Join Grandma at the mixing bowl]`

### 节拍 2.1.3：尊严照护选择（`[REQUIRED]` · 核心埋点）
- 奶奶站在搅拌碗前，低头看着碗和卡片，手悬在半空停住了一两秒，眼神微微发愣。
- **Grandma** `[Grandma: Confused]`：
  - ZH：“咦……面粉和黄油都放进去了，下一步是该拿木勺拌匀，还是先揉成团来着？”
  - EN："Now wait... the flour and butter are in, so do I stir it with the spoon next, or shape the dough?"
- **【玩家二选一】**（记录 `kitchen_coop_first_choice`）：
  - **选项 A：`Point to the stirring card`（指着搅拌步骤卡）** `[Value: "coop"]`
    - **Grace** `[Grace: Gentle]`：
      - ZH：“奶奶你看这张！是木勺搅拌卡！你帮我扶稳碗好不好，我一个人搅老是洒出来。”
      - EN："Look, Grandma—the wooden spoon card! Can you hold the bowl steady for me? I always spill when I stir alone."
    - **Grandma** `[Grandma: Happy]`：
      - ZH：“哎呀，对对对！没奶奶给你扶着，面粉都要飞到天花板上去咯！”
      - EN："Oh, of course! Without me holding this bowl, you'd have flour on the ceiling!"
  - **选项 B：`Offer to do it yourself`（提议自己全部来做）** `[Value: "takeover"]`
    - **Grace** `[Grace: Worried]`：
      - ZH：“奶奶你坐着歇会儿吧，剩下的我一个人来就行。”
      - EN："You can sit down and rest, Grandma. I'll do the rest myself."
    - `[Visual: 画面暖度轻微回落 12%，奶奶肩膀微塌，默默把沾着面粉的手在围裙上擦了擦]`
    - **Grandma** `[Grandma: Tired]`：
      - ZH：“……哦，好吧。奶奶现在连这个也只会添乱了。”
      - EN："...Oh. Alright, dear. I suppose my hands are only in the way now."
    - Grace 立刻察觉她神情黯了下来，心里一紧，马上把碗往奶奶那边推了推。
    - **Grace** `[Grace: Gentle]`：
      - ZH：“不对不对！这碗太滑了，我一搅它就乱转，还是得奶奶扶着我才行！”
      - EN："Wait—no! The bowl spins when I stir by myself. I really need you to hold it steady, Grandma!"
    - `[Visual: 暖度平缓恢复]` **Grandma** `[Grandma: Warm]`：
      - ZH：“好呀，来，奶奶替你按稳了。”
      - EN："Alright then—come on, I've got it nice and steady."

### 节拍 2.1.4：搅拌、分面团、压歪星星与两指挥手告别
- **节奏搅拌**（4 次命中目标区）→ **冰箱旁蓝托盘摆三块面团**（奶奶提醒：`"把最后一块揉大些，爸爸从小就专挑最大的那块。"` / `"Make the last one extra big—your dad always went straight for the biggest piece."`）→ **烤箱前选 `Press the star`**。
- 压最后一块大面团时，奶奶手微微一滑，星星印得有点歪。
- **Grandma** `[Grandma: Happy]`：
  - ZH：“哎呀，手滑按歪了一点点！正好——你爸爸四岁那年就专挑歪的吃，说歪的才像他自己。”
  - EN："Oops, my thumb slipped! Perfect—when your dad was four, he swore the crooked ones tasted better."
- `[SFX: 烤箱清脆叮声 RM_Chime.ogg]` 热腾腾的星花黄油饼干出炉。奶奶拿起最小的一块递给 Grace。
- **Grandma** `[Grandma: Warm]`：“来，小帮手先尝第一块。” / "Helper gets the very first bite."
- `[Choice UI: Take a bite / 先尝一口]`
- **Grace** `[Grace: Happy]`：“好香！脆脆的，全是黄油味！” / "Mmm! Warm and buttery!"
- 奶奶把**最大、带着歪星星的星花黄油饼干**小心放进蓝边瓷碟（`[NEW-ART-03] StarBiscuitPlate.png`），端给 Grace，并顺手把**星花印章**揣回围裙兜里。
- **Grandma** `[Grandma: Warm]`：
  - ZH：“爸爸一下午闷在房间里，肩膀绷得紧紧的。你趁热把这块最大的端去给他好不好？顺便帮奶奶问问，装梨树长椅照片的信封他见没见过——等外面地干了，我想和你去那儿坐坐。”
  - EN："Your dad's been shut up in his room all afternoon with his shoulders tight as knots. Take him this big one while it's warm, alright? And ask if he's seen the envelope with the pear-tree bench photo—once the ground dries, I want to sit out there with you."
- **Grace** `[Grace: Happy]`：“好！我端得稳稳的！” / "Okay! I won't drop it!"
- `[Acquire Item: 给爸爸的歪星饼干 / Crooked-Star Biscuit for Dad]`（持盘只能步行）
- Grace 走向厨房门离开。回头一瞬，奶奶留在门框旁，**竖起两根手指轻轻挥了挥**（`[Anim: TwoFingerWave]`）。
- **Grandma** `[Grandma: Warm]`：“慢慢走呀，别把歪星星摔了。” / "Walk slowly now—mind the crooked star."
- `[SFX: RM_DoorCreak.ogg]` → 进入第二幕第二场。

---

## 四、第二幕第二场 · 送饼干 → 错接的门 → 奶奶呼救（`02b_Act2_DeliveryAndWrongDoor`）

- **去程动线**：`厨房 → 餐厅 → 客厅 → 挂钟走廊 → 父母卧室`（可按 `M` 展开房屋图，送达前可折返或绕看天井雨桶、里屋披肩）。

### 节拍 2.2.1：送达星花黄油饼干 & “画了三遍的木勺”
- 推开父母卧室门。爸爸坐在书桌台灯下，面前摊着照护便签，脚边散落着揉皱的草稿纸团。
- 靠近爸爸交付饼干 `[SFX: RM_StoryWood.ogg]`，**`StarBiscuitPlate.png` 连同接地阴影明确摆留在爸爸书桌台灯旁**。
- **Grace** `[Grace: Happy]`：
  - ZH：“爸爸，刚烤好的星花饼干！星星是奶奶亲手按的，她说歪的这块专门留给你。”
  - EN："Dad, fresh star biscuits! Grandma pressed the star herself—she said the crooked one is just for you."
- 爸爸紧绷的肩膀明显松了下来，指尖轻轻碰了碰碟子边，眼里泛起柔软的笑意。
- **Dad** `[Dad: WarmSmile]`：
  - ZH：“真的呀……我小时候过生日，她每次都要偷偷在我点心上多按一颗糖星。替爸爸谢谢奶奶。”
  - EN："She did, huh... When I was your age, she used to sneak an extra sugar star onto my treats. Tell her thank you for me."
- Grace 好奇地看了一眼桌上摊开的便签和地上的纸团（可主动互动查看，或在对话中自然触发）：
- **Grace** `[Grace: Curious]`：“爸爸，桌上这些画着小勺子的卡片，都是你画的吗？” / "Dad, did you draw all these little spoon cards?"
- **Dad（略带不好意思地轻笑）** `[Dad: Soft]`：
  - ZH：“嗯……一整页密密麻麻的食谱，奶奶看着会不知道从哪儿开始，我就改成一页只画一步。光画那把木勺，我画了三遍才不像铁锹。”
  - EN："Yeah... a whole page of instructions made her freeze up, so we switched to one step per card. Took me three tries to draw a wooden spoon that didn't look like a shovel."
- **Grace** `[Grace: Gentle]`：“奶奶问，装梨树长椅照片的信封你见没见过？她说等雨停了想带我去坐坐。” / "Grandma asked if you've seen the envelope with the pear-tree bench photo. She wants to sit out there when it dries."
- **Dad** `[Dad: Soft]`：
  - ZH：“哦，我记得！她上午顺手塞在客厅沙发边了。你快回去告诉她，免得她着急。”
  - EN："Oh, I remember! She tucked it right by the living room sofa this morning. Go tell her so she doesn't worry."
- `[Flag: act2_biscuit_delivered = true]` `[HUD: 回厨房把信封线索告诉奶奶 / Go back to the kitchen to tell Grandma]`

### 节拍 2.2.2：回程变暗 & 错接的门（空间规则爆发点）
- Grace 离开父母卧室，沿原路返回：`挂钟走廊 → 客厅 → 蓝丝带门 → 餐厅`。
- **【视听同步降温】**：
  - 走到客厅时，窗外日光平滑转阴，挂钟滴答声重新响起；`RM_StoryKeepsake.ogg` 在 3.0s 内缓缓淡弱并开启低通滤波 `LPF 2400 Hz`，室外雨声 `Rain.ogg` 从 `0.0 → 0.32` 渐入。
  - 客厅通往餐厅的门把手上多了一条**蓝丝带**（视觉锚点）。
- Grace 穿过餐厅，走到原本通往厨房的那扇门前，按 `E` 推开。
- `[SFX: RM_DoorCreak.ogg]` `[Audio: 所有 BGM 静默 0.8s，仅留滴水声 RM_StoryDrip.ogg 与冷雨声]`
- **【关键空间铁证】**：门后不是阳光温暖的厨房，而是**冷蓝昏暗、空无一人的父母卧室——书桌上台灯微弱亮着，那盘一分钟前刚送来的歪星饼干（`StarBiscuitPlate.png`）还静静摆在桌边！**
- **Grace（僵在原地，声音发虚）** `[Grace: Startled]`：
  - ZH：“不对……刚才这里明明是厨房……我的饼干怎么在这里？”
  - EN："Wait... this was the kitchen a minute ago... why is my biscuit still right here?"
- `[HUD: 从这扇门退回餐厅 / Step back out into the dining room]`

### 节拍 2.2.3：退回餐厅，听见奶奶呼救
- Grace 退回餐厅的同一拍，门锁猛地响起急促的磕碰声 `[SFX: 远距离混响 RM_DoorPalm.ogg]`。
- **Grandma（从客厅深处传来的发抖声音）** `[Grandma: Scared]`：
  - ZH：“Grace？你在哪儿……这扇门的门闩抬不起来了！厨房怎么不见了？！”
  - EN："Grace? Where are you... the latch won't lift! Where did the kitchen go?!"
- 紧接着，另一方向传来爸爸压抑又急促的喊声（呼应第一幕玄关争执）：
- **Dad（远处，声音发紧变形）** `[Dad: Tense]`：
  - ZH：“妈！外面在下雨，别开那扇门——台阶全是水！”
  - EN："Mom! It's pouring outside, don't open that door—the steps are wet!"
- `[BGM: 1.5s 渐入 RM_StoryFlashback.ogg (低频焦虑基底)]` `[Visual: MemoryWash.shader 冷蓝暗角平滑展开，零闪烁]`
- **Grace（内心一紧，突然明白了奶奶的恐惧）** `[Grace: Worried]`：
  - ZH：“屋子全乱了……奶奶一定很害怕。我得找到她！”
  - EN："The rooms are all mixed up... Grandma must be so scared. I have to find her!"
- 循声走进客厅 → 进入第二幕第三场。

---

## 五、第二幕第三场 · 焦虑风暴与两条找人路线（`02c_Act2_StormAndRoutes`）

- **核心演出规范（彻底去恐怖化）**：
  - 爸爸的阴影绝非怪物，而是**被冷蓝雨影笼罩、低头急促踱步、反复念叨担忧话语的焦躁父亲**（浮动环境语：`"Where did she go? The steps are too wet..."` / `"Mom, please just stay inside..."`）。
  - **触碰反馈**：若不小心撞到爸爸的阴影，**严禁惊吓音效或攻击动画**。爸爸急促喊一声 `"Wait—don't run!"`（`"别乱跑！"`），巨大的焦虑压迫感让 Grace 本能退回**当前房间入口**（已收集照片**全部保留**），小声喘口气：`"His voice is too loud right now... I need to stay quiet and find the photo first."`（`"爸爸现在声音太大了……我得轻一点，先找到照片。"`）。
  - **自适应友好**：累计被撞 ≥ 2 次，爸爸踱步移速自动下调 20%，给足走位空间。

### 节拍 2.3.1：客厅分岔选择（`LivingRoom_Storm`）
- Grace 站在客厅入口，一眼看见**沙发底下露出的一角泛黄照片**，同时看见通往前厅与门廊的亮光方向。
- `[HUD & 房屋图 M 提示]`：暖色光点标注**奶奶所在的里屋**（自己找照片），蓝绿色光点标注**门廊**（请爸爸帮忙）。两条路线中途可自由折返。
- **Grace** `[Grace: Determined]`：
  - ZH：“沙发底下露出了照片的一角……我可以悄悄找齐照片去陪奶奶，也可以去门廊把爸爸叫住。”
  - EN："There's a photo sticking out under the sofa... I can gather the photos and reach Grandma myself—or go out to the porch and get Dad to stop and help."

---

### 【路线 A】自己找齐三张照片 → “数到二”叫停爸爸 → 三人和解

#### 节拍 2.3.A1：第一张「童年泥靴爸爸」（`LivingRoom_Storm`）
- 玩家按 `C` 蹲下（脚步声降至 35%），借沙发挡住视线或等爸爸踱步经过，伸手抽出照片 `[SFX: RM_Chime.ogg]` `[Flag: photo_1_collected = true]`。
- **【视听暖度回升 1/3】**：画面冷蓝淡去 30%，爸爸的脚步猛地顿住一拍；`RM_StoryFlashback.ogg` 低通滤波放宽，隐约透出一丝暖弦。
- **Grace（不打断移动的浮层独白，停留 3.0s）** `[Grace: Gentle]`：
  - ZH：“这是爸爸很小的时候，小到还能坐在奶奶腿上……奶奶其实一直舍不得他长大。”
  - EN："Dad was so tiny here, small enough to sit on Grandma's lap... she never really wanted him to grow up."
- 从橡木门进入挂钟走廊。

#### 节拍 2.3.A2：第二张「梨树下的长椅」（`ClockHallway_Storm`）
- 第二张照片卡在走廊远门门缝下，爸爸焦躁地在附近来回踱步。
- 玩家靠近走廊小桌上的八音盒按 `E` 上发条 `[SFX: Winding.wav]` → `[3D 空间音源播放 RM_Remember.ogg]`。
- 爸爸听见熟悉的八音盒旋律，脚步猛地停住，肩膀微颤地循声走近小桌：
- **Dad（声音卸下一点锋芒，带着困惑与颤音）** `[Dad: Sad]`：
  - ZH：“……是妈的八音盒吗？”
  - EN："...Is that Mom's music box?"
- 玩家趁机轻步（或绕进 Grace 卧室借地毯消音）靠近远门抽出照片 `[SFX: RM_Chime.ogg]` `[Flag: photo_2_collected = true]`。
- **【视听暖度回升 2/3】**：冷雾散去过半，暖黄光晕重新爬上墙面。
- **Grace（浮层独白，3.0s）** `[Grace: Determined]`：
  - ZH：“是奶奶最喜欢的梨树长椅，膝头还放着八音盒……就差最后一张了！”
  - EN："Grandma's favorite bench under the pear tree, with the music box on her lap... just one more!"
- 推门进入里屋（`BackRoom_Storm`）。

#### 节拍 2.3.A3：里屋重逢、“数到二”叫停爸爸与和解（`BackRoom_Storm`）
- 奶奶正背靠着发涩的花房玻璃门缩坐着，微微发抖。Grace 跑过去蹲在她身边。
- **Grace** `[Grace: Worried]`：“奶奶！我找到你了，我带回了两张照片！” / "Grandma! I found you—I brought two of your photos!"
- 此时，爸爸的冷蓝身影脚步沉重地踏进里屋门口。Grace 没有再躲，她站起身挡在奶奶身前半步，选择 **`Call to Dad`（叫住爸爸）**。
- `[Control: Locked]` Grace 站在爸爸正前方的光里，深吸一口气，用序章雷雨夜里他们共同的暗号，清晰而坚定地数出来：
- **Grace** `[Grace: Determined]`：
  - ZH：“一……”
  - EN："One..."
- `[Wait 0.7s]` 爸爸脚步微滞。Grace 声音微微发颤，却一步也没有后退：
- **Grace** `[Grace: Gentle]`：
  - ZH：“……二。爸爸，停下来。奶奶就在这里。”
  - EN："...Two. Dad, please stop. Grandma is right here."
- **【情绪核爆点】**：听到“一……二”，爸爸像被猛地拉回现实般定在原地！`[BGM: 2.0s 平滑 Crossfade 从 RM_StoryFlashback.ogg 彻底转回温暖的 RM_StoryKeepsake.ogg]` `[Visual: MemoryWash.shader 冷蓝暗影如退潮般消散，暖光铺满里屋]`
- Grace 第一次看清：爸爸根本没有在生气——**他的肩膀垮着，双手一直在发抖**，指间死死攥着那张**祖孙烘焙合照**，角已经被他捏弯了。
- **Dad（声音彻底哑了，低头看着手里的照片）** `[Dad: Guilty]`：
  - ZH：“……我攥得太紧了，把照片角都捏弯了。”
  - EN："...I held it too tight. I bent the corner."
- `[Interactive Prompt: 走上前接过照片 / Take the photograph from Dad]` → 玩家上前接过第三张 `[Flag: photo_3_collected = true]`，再走到奶奶身前把三张一起放进奶奶手里 `[SFX: RM_Chime.ogg]`。
- 爸爸慢慢蹲下身，视线与奶奶平齐，轻声说出那晚争执后的真相：
- **Dad** `[Dad: Guilty]`：
  - ZH：“妈，对不起……那天晚上雨太大，我太怕你踩滑摔在湿台阶上。妈妈带 Grace 走后，我一个人蹲在玄关地板上，把这些照片一张张捡起来，手抖得根本拿不稳。”
  - EN："Mom, I'm so sorry... It was pouring that night, and I was terrified you'd slip on the wet steps. After Grace left with Mom, I just sat on the floor picking up every single photo, and my hands wouldn't stop shaking."
- **Grandma（呼吸平复下来，轻声说出委屈）** `[Grandma: Scared]`：
  - ZH：“你刚才那么大声，真的吓到我了……我只是有一瞬间，突然认不出这些墙了。”
  - EN："Your voice was so loud, it scared me... For a moment, I just didn't recognize any of these walls."
- **Dad** `[Dad: Soft]`：
  - ZH：“是我不好，以后我不冲你喊了。我……能在这里陪你坐一会儿吗？”
  - EN："That was my fault. I won't yell anymore. Could I... sit beside you for a little while?"
- 奶奶眼神里的惊恐彻底融化，轻轻拍了拍身旁的空位。
- **Grandma** `[Grandma: Relieved]`：“坐吧，傻孩子。” / "Sit right here, silly boy."
- 片刻后，奶奶站起身，面向那扇雨天发涩的玻璃花房门，**亲手稳稳抬起门闩推开了门** `[SFX: Key.ogg + RM_DoorCreak.ogg]`。灿烂的金色日光瞬间涌入房间！
- **Grandma（扶着门微笑）** `[Grandma: Warm]`：“门开啦。Grace，外面的地干了，我们去梨树下坐坐吧。” / "There we go. Grace, the ground's dry—let's go sit under the pear tree."
- `[Control: Unlocked]` 玩家操控 Grace 穿过玻璃花房门 → 暖白淡入第三幕 `[Flag: act2_route = "A"]`。

---

### 【路线 B】去门廊求助爸爸 → 父女坦诚和解 → 玻璃暖光剪影

- 动线：`客厅 → 前厅 → 门廊（Porch_Rain）`。
- 在门廊栏边，冷雨打在屋檐上。爸爸的冷蓝身影正焦躁地准备冲回屋里。
- `[Choice UI]`：
  - **`Ask Dad to help Grandma`（请爸爸去帮奶奶）**
  - **`Go back in for Grandma`（回屋自己找奶奶）** *(可无缝切回路线 A)*
- 玩家选择 **`Ask Dad to help Grandma`** `[Control: Locked]`：
- Grace 顶着雨声用力喊住他，第一次把憋了一整幕的真心话说了出来：
- **Grace** `[Grace: Determined]`：
  - ZH：“爸爸，别再大声喊了！刚才连我都吓坏了……奶奶不是要乱跑，她只是打不开门，她现在很害怕，她需要你！”
  - EN："Dad, please stop shouting! You scared me too... Grandma isn't trying to run away—the latch won't open, she's scared, and she needs you!"
- 爸爸猛地停住脚步，身上的冷蓝暗影如水彩般一层层褪去 `[BGM: 2.0s Crossfade 至温暖的 RM_StoryKeepsake.ogg]`。他慢慢走近，**蹲下来与 Grace 视线平齐**，眼底满是愧疚。
- **Dad** `[Dad: Guilty]`：
  - ZH：“对不起，Gracie……爸爸不该吓到你，也不该那么大声。我只是太害怕外面台阶湿滑、奶奶会摔倒，一着急就什么都忘了。”
  - EN："I'm sorry, Gracie... I never should've scared you, or raised my voice like that. I was just so terrified she'd slip on the wet steps—I panicked and forgot how to slow down."
- **Dad（轻轻摸了摸 Grace 的头）** `[Dad: Soft]`：
  - ZH：“你在屋檐下等爸爸一分钟，好不好？这一次，我轻轻敲门，好好和奶奶说。”
  - EN："Wait right here under the eaves for one minute, okay? This time, I'll knock softly and listen to her."
- 爸爸转身轻轻推门进屋。
- **【路线 B 专属情感高光】**：`[Show CG: [NEW-ART-04] PorchGlassReunion_CG.png (3.5s)]`
  - 透过沾着雨珠的玻璃门窗格，屋内亮起柔和暖黄灯光——Grace 清晰看见爸爸轻轻蹲在奶奶身旁说话、把叠好的手帕递到奶奶手里，奶奶慢慢停下发抖，伸手拍了拍他的肩膀。
- 片刻后，爸爸走回门廊，眼神前所未有的安稳。
- **Dad** `[Dad: WarmSmile]`：
  - ZH：“奶奶没事了，她说外面的雨停了，想和你去梨树下坐一会儿。”
  - EN："Grandma's okay now. She says the rain cleared up, and she wants to sit under the pear tree with you."
- *【动态分支台词：兼容玩家此前是否已捡到照片】*
  - **若尚未拿到长椅照**：爸爸从口袋取出长椅照递给 Grace：“我在走廊门边找到了这张长椅照片，帮爸爸带给奶奶好不好？谢谢你刚才叫住我，Gracie。” / "I found the pear-tree bench photo by the hallway door—will you bring it to her? And thank you for stopping me, Gracie."
  - **若已拿到部分照片**：爸爸温柔拍拍她握着照片的小手：“把你找回来的照片带给奶奶吧。谢谢你刚才叫住我，Gracie。” / "Take the photos you found out to her. And thank you for stopping me, Gracie."
- `[Flag: act2_route = "B"]` 暖白淡入第三幕花园长椅。

---

## 六、第三幕 · 梨树花园与告别（`03a_Act3_Garden`）

- **场景核心目标**：两条路线自然汇合；完成蓝布下独留烘焙照的物理闭环；通过“把 G 写大一点”护尊严回扣第一幕遗物盒；以牵手/靠肩、虚掩的门、两指挥手赋予玩家完全自主的告别节奏。
- **音频**：雨声完全退去，微风鸟鸣空气感 + `RM_Remember.ogg` 柔和间歇。

### 节拍 3.1：梨树长椅与蓝布归属闭环
- 阳光透过梨树叶洒在老照片里的那张木长椅上。奶奶微笑着坐着等她。
- 玩家走到长椅旁坐下 `[Control: Locked]`。
  - *（路线 A 台词）* **Grace** `[Grace: Happy]`：“奶奶，三张照片我全都带回来啦！” / "Grandma, I brought all three photographs back!"
  - *（路线 B 台词）* **Grace** `[Grace: Gentle]`：“奶奶，爸爸找到了梨树长椅的照片，让我带给你！” / "Grandma, Dad found the bench photo and asked me to bring it to you!"
- `[Choice UI: Put the photographs back / 把照片放回盒子里]`
- 奶奶从旁拿出干净的纸盒与旧黄铜八音盒，轻轻抚平那块蓝格布，**特意将祖孙烘焙合照仔细压在蓝布底下**：
- **Grandma** `[Grandma: Warm]`：
  - ZH：“这张满身面粉的合照压在蓝布底下，专门留给我的小帮手。至于另外两张嘛……你爸爸总爱偷偷揣进他大衣口袋里。”
  - EN："This floury one stays tucked under the blue cloth—just for my little helper. As for the other two... your dad always sneaks them into his coat pocket anyway."
- 奶奶从围裙兜里拿出木柄星花印章，放在蓝布最上面。
- **Grandma** `[Grandma: Tender]`：“这些东西，奶奶留给你。” / "Keep these for me, sweetheart."

### 节拍 3.2：把 G 写大一点 — 认出盒上斜斜的 G
- 奶奶拿起深色记号笔，想在盒子侧面写上 Grace 的名字，笔尖悬在半空停住了。
- **Grandma（带着爱体面的轻叹）** `[Grandma: Confused]`：
  - ZH：“真怪呀……我的手明明记得怎么写你的名字，就是突然忘了弯儿该往哪边拐。”
  - EN："How silly of me... my hand knows how to write your name, it just forgot which way the curve goes."
- `[Choice UI: Write Grace on the paper / 在纸条上写下 Grace]`
- `[SFX: RM_StoryTap.ogg]` Grace 立刻拿过旁边小纸条，工整写下 `GRACE` 递到奶奶眼前。
- **Grace** `[Grace: Gentle]`：
  - ZH：“没关系奶奶，我把 G 写得大大的，你看一眼就行啦。”
  - EN："That's okay, Grandma—I made the G extra big so you can see it."
- `[Show CG: [NEW-ART-05] GardenBenchWriteG_CG.png (3.0s)]` 奶奶松了口气，微笑着对照纸条，在盒侧一笔一画写下 `GRACE`——**那个略微向右倾斜的 `G`，与第一幕墓园特写 `ClosedParcel.png` 精准重合！**
- `[Wait 1.0s]` Grace 轻轻吸了一口气。
- **Grace** `[Grace: Sad]`：
  - ZH：“……奶奶，这个歪歪的 G……这就是爸爸今天在墓园交给我的那个盒子。”
  - EN："...Grandma, that leaning G... this is the box Dad gave me today."
- 奶奶没有惊讶，只轻轻盖好盒盖，眼角带着无比温和的笑意。
- **Grandma** `[Grandma: Tender]`：
  - ZH：“那就太好了。说明它平平安安送到你手里了。”
  - EN："Then I'm so glad. That means it made it safely all the way to you."

### 节拍 3.3：整领子、最后一遍旋律与虚掩的门
- 奶奶侧过身，细致地帮 Grace 把卷进去的小衣领翻好、理平。
- 极远处花园门边，隐约传来现实里爸爸温柔克制的呼唤：
- **Dad（远处柔和混响）**：
  - ZH：“*Gracie？……爸爸就在门边等你。*”
  - EN："*Gracie?... I'm right here by the garden door.*"
- **【轻互动二选一】**：
  - **选项 1：`Hold her hand`（牵住奶奶的手）**
    - Grace 握住奶奶的手，手背暖暖的，像刚出炉的烤盘边；奶奶微笑着，轻轻回捏了她的手心**两下**（像无声的“一、二”）。
    - **Grace** `[Grace: Gentle]`：“奶奶的手好暖和。” / "Your hands are so warm, Grandma."
  - **选项 2：`Lean against her`（靠在奶奶肩上）**
    - Grace 靠进奶奶怀里，闻到很淡的黄油和旧木头味；奶奶下巴轻贴着她的头发，小声哼了一句微微走调却安稳的八音盒调子。
    - **Grace** `[Grace: Gentle]`：“奶奶身上还是香香的黄油味。” / "You still smell like warm butter, Grandma."
- **Grace** `[Grace: Sad]`：“奶奶……我们再把这首歌完整听一遍，我再回去好不好？” / "Grandma... can we listen to the whole song one more time before I go?"
- 奶奶把小发条钥匙放进 Grace 掌心。
- `[Choice UI: Open the music box / 拨响八音盒]` → `[SFX: Winding.wav]` → `[BGM: RM_Remember.ogg 完整清澈播放一遍，无打断]`
- 最后一个音符缓缓落下。`[BGM: 2.5s Crossfade 至 Audio/RM_StoryFarewell.ogg]`
- **Grandma** `[Grandma: Tender]`：
  - ZH：“去吧，宝贝。出门的时候把门虚掩着就好——这样我就能听见屋里你们说话、听见挂钟滴答响。”
  - EN："Go on home, sweetheart. Just leave the door cracked open a little—so I can still hear you and Dad talking inside, and the wall clock ticking."
- **Grace** `[Grace: Gentle]`：“好。我不会忘记你的，奶奶。” / "Okay. I won't forget you, Grandma."

### 节拍 3.4：花园门口的自主告别（两指挥手回旋镖）
- `[Control: Unlocked]` `[HUD: 走向花园门口 / Walk toward the garden gate]`
- 奶奶留在阳光里的梨树长椅上。Grace 走到花园门口，弹出自由选项（不催促玩家）：
  - **`Look back`（回头看一眼）** `[Flag: act3_looked_back = true]`：镜头望向长椅——奶奶像厨房告别时一样，微笑着**竖起两根手指轻轻挥了挥**（`[Anim: TwoFingerWave]`）。画面静静停留 1.5 秒余韵，保留 `Stay a little` 与 `Walk home` 选项。
  - **`Stay a little`（再坐一会儿）**：允许玩家走回长椅再坐片刻，随时可再走向门口。
  - **`Walk home`（回家）**：暖白光柔缓淡出 2.0s，细雨声（室内 LPF 1600Hz, Vol 0.22）平滑接回现实卧室。

---

## 七、现实尾声 · 和爸爸坐一会儿（`03b_Epilogue_Reality`）

- **音频**：`RM_StoryFarewell.ogg` 无缝延续（交叠循环 2.5s，零断层）。

### 节拍 4.1：卧室掀开蓝布，发现唯一烘焙合照
- 傍晚雨渐停，橘色余晖洒在 Grace 的书桌上。遗物盒敞开着。
- `[Control: Unlocked]` `[HUD: 看看遗物盒蓝布底下 / Check under the blue cloth]`
- 玩家交互遗物盒 `[SFX: RM_Cloth.ogg]`，轻轻掀起压在印章下面的蓝格布 `[Show CG: [NEW-ART-06] BakingPhotoNoseFlour_CG.png]`。
- **Grace（忍不住轻轻笑出声）** `[Grace: Gentle]`：
  - ZH：“照片真的压在蓝布底下……原来拍照的时候，奶奶鼻尖上也沾了一小块面粉！”
  - EN："It really was under the blue cloth... look, Grandma even had a dab of flour right on the tip of her nose!"
- `[Acquire Item: 祖孙烘焙合照 / Baking Photo]`
- 客厅方向传来爸爸温和的声音：
- **Dad（客厅呼唤）**：
  - ZH：“Grace？雨快停了。爸爸在客厅留了灯，下来坐会儿吗？”
  - EN："Grace? The rain's almost stopped. I left the lamp on in the living room—want to come sit for a bit?"
- `[HUD: 拿着合照去客厅找爸爸 / Bring the photo to Dad in the living room]`

### 节拍 4.2：客厅面粉袖子 & 玩家自选双收尾
- Grace 走出卧室来到客厅。暖黄台灯亮着，爸爸坐在沙发一端。
- 玩家靠近爸爸交互 `[Control: Locked]`，把烘焙合照递到他手里。
- **Dad（指尖轻轻摩挲照片，声音柔和）** `[Dad: Soft]`：
  - ZH：“是你们俩烤饼干那张……你还记得那天发生了什么吗？”
  - EN："The day you two baked together... what do you remember from it?"
- **Grace** `[Grace: Happy]`：
  - ZH：“奶奶帮我拂掉袖子上的面粉，结果她自己袖子和鼻尖上沾得比我还多！”
  - EN："Grandma tried to brush the flour off my sleeves, and ended up with even more on her own sleeves—and right on her nose!"
- 爸爸眼眶微红，却真的轻轻笑出了声。他往旁边挪出位置，拍了拍身旁的沙发。
- **Dad** `[Dad: WarmSmile]`：
  - ZH：“她以前也老这样——帮我擦袖子，擦完我整条胳膊都是白的。过来坐吧，Gracie。”
  - EN："She used to do the exact same thing to me—by the time she finished brushing me off, my whole sleeve was white. Come sit here, Gracie."
- `[Choice UI: Sit beside Dad / 坐到爸爸身边]` → Grace 爬上沙发靠在爸爸肩头。
- `[Wait 1.2s]` 极远处滚过一声极轻、即将散去的远雷 `[SFX: 极轻远雷 RM_Swell.ogg (Vol 0.18)]`。
- **【玩家终极收尾二选一】**（记录 `epilogue_ending_choice`）：
  - **选项 1：`Whisper "One..."`（轻声说“一……”）** `[Value: "count_to_two"]`
    - **Grace（靠着爸爸轻声）** `[Grace: Gentle]`：“……一。” / "...One."
    - *(这一次，零停顿、不再慢半拍)* **Dad（温柔而稳稳地接住）** `[Dad: WarmSmile]`：“二。爸爸在这儿呢。” / "Two. Right here with you."
  - **选项 2：`Just sit quietly with Dad`（就这样安静靠着爸爸坐一会儿）** `[Value: "quiet_sit"]`
    - Grace 往爸爸肩头又靠近了一点，爸爸轻轻把毯子拉过两人膝头，什么也没说，一起静静看着手里沾着面粉笑脸的合照。
- `[Show CG: [NEW-ART-07] SofaEnding_CG.png (3.5s)]` `[Camera Slow Pull-Back + Warm Fade to Black 2.5s]`
- `[SFX: 最后一声清脆的八音盒余音 RM_Chime.ogg]` → 淡入柔和的关怀卡（`04_EndCard_Resources`：包含阿尔茨海默日常温和沟通指南、照护者支持资源、返回标题、以及导出本次试玩记录按钮）。

---

## 八、给 AI 程序的全局状态变量表与实验埋点 Schema

### 8.1 全局剧情标志位（`StoryFlags.cs`）

| 变量名 | 类型 | 默认值 | 用途说明 |
| --- | --- | --- | --- |
| `prologue_count_two_dad_done` | `bool` | `false` | 序章床边爸爸接“二”演出完成 |
| `act1_inspected_flowers` | `bool` | `false` | 第一幕是否查看白花 |
| `act1_saw_mud_ribbon` | `bool` | `false` | 第一幕是否蹲下查看泥边蓝丝带 |
| `act1_inspected_grave` | `bool` | `false` | 第一幕查看墓碑（解锁爸爸交谈） |
| `act1_flashback_done` | `bool` | `false` | 折弯照片角触发的玄关闪回完成 |
| `kitchen_ingredients_done` | `bool` | `false` | 厨房六盖配对食材完成 |
| `kitchen_coop_first_choice` | `string` | `""` | `"coop"`（指步骤卡）或 `"takeover"`（全盘接管） |
| `act2_biscuit_delivered` | `bool` | `false` | 星花黄油饼干已放至爸爸书桌（触发回程错门） |
| `act2_wrong_door_seen` | `bool` | `false` | 已目睹错接的门与桌上饼干盘 |
| `act2_route` | `string` | `""` | `"A"`（自己找齐三张）或 `"B"`（门廊求助爸爸） |
| `photo_1_collected` | `bool` | `false` | 童年泥靴爸爸照（客厅沙发下） |
| `photo_2_collected` | `bool` | `false` | 梨树长椅奶奶照（走廊门下） |
| `photo_3_collected` | `bool` | `false` | 祖孙烘焙合照（里屋当面接过） |
| `storm_bump_count` | `int` | `0` | 焦虑风暴中被爸爸阴影逼退次数（≥2 触发降速 20%） |
| `act3_comfort_choice` | `string` | `""` | `"hold_hand"` 或 `"lean_against"` |
| `act3_looked_back` | `bool` | `false` | 花园门口是否回头触发“两指挥手” |
| `epilogue_ending_choice` | `string` | `""` | `"count_to_two"` 或 `"quiet_sit"` |

### 8.2 实验埋点导出结构（`TelemetryLogger.cs` → JSON）

```json
{
  "participant_id": "P001",
  "script_version": "v57.0",
  "total_duration_sec": 0,
  "act2_route": "A",
  "key_behaviors": {
    "act1_optional_npcs_talked": ["Mom", "Uncle", "Aunt", "Grandpa"],
    "kitchen_coop_first_choice": "coop",
    "storm_bump_count": 0,
    "storm_adaptivity_triggered": false,
    "photos_collected_count": 3,
    "act3_comfort_choice": "hold_hand",
    "act3_looked_back": true,
    "act3_stayed_a_little": false,
    "epilogue_ending_choice": "count_to_two"
  }
}
```
