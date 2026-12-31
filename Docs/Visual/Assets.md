# 《归航》素材库

运行时入口为 [ArtLibrary.cs](../../Game/Art/ArtLibrary.cs)。优先复用已有资源。下列图片来自本项目生成的黑绘海战系列，正式分发前核对来源和授权。

| 调用名 | 文件 | 用途 |
|---|---|---|
| OdysseusShip | [crew.png](../../Game/Art/crew.png) | 当前船队。第二版的奥德修斯与第三版两名船员合成一张透明图。适合战斗、启航与结算。 |
| NightSea | [aegean.png](../../Game/Art/aegean.png) | 原型夜海背景。等比覆盖，保留月亮与远岸。 |
| HornedBeast | [ram.png](../../Game/Art/ram.png) | 卷角海兽。其他敌人暂借，后续独立造型。 |
| Border() | [Meander.cs](../../Game/Meander.cs) | 每次创建独立控件。根据宽度重复完整回纹，根据高度调整笔画。 |

旧版 galley.png 留作对照。Battle、Map 和 Menu 概念图仅作参考。文字、伤害数值、选中状态由游戏绘制。后续新增图标或角色分层素材时同步更新此表，记录版本与来源。替换贴图保留调用名。
陶纹组件见 Game/Pottery.cs。Game/Emblem.cs 提供战技、地图和奖励共用的矢量图标，Game/Art/clay.gdshader 叠加细颗粒。头像通过图集区域引用原图。
title.png 直接复用 Menu-v1，title.gdshader 提取字形和叶饰。journal.png 为按同一参考使用 imagegen 生成的空白航海册，由 Journal.cs 实时排版。
日志现用 portolan.png。由 imagegen 参考 Menu-v1 生成，旧 journal.png 仅留档。ArtLibrary.LaurelRegion 和 TitleInk 供主菜单与日志共用。
vellum.png 为独立透明羊皮纸素材，日志右侧叠在 portolan.png 上，文字动态排版。

medallions.png 由 OpenAI 图像生成工具为归航生成。九枚陶绘徽章，按行依次为剑、弓、盾、翼、斧、舵、战士、猫头鹰、骰子。由 medal.gdshader 取样并裁圆，保留 mipmaps。
sea.png 由 OpenAI 图像生成工具生成。EnemyArt.cs 的 Pieces 按区域拆为刺鳍、甲龟、雷鳗、章鱼、巨蟹与触腕。头像复用同一区域，触腕独立旋转。
mourner.png 和 clay-coast.png 由 OpenAI 图像生成工具参考 B 稿分别制作，海岸只取无船区域，角色、手、面纱与挂件独立绘制。
Plates/master.png 为确认的生成稿，fill.png 为生成补底。Plates 目录下运行 Godot --headless --script split.gd 重建 native 和 Game/Art/Relief。native/layout.json 按叠放顺序记录左上角，index.html 可切换图层。游戏版拓宽天空并补全前浪。
Game/Art/Relief/rulers.png 由 OpenAI 图像生成工具参照定稿生成，3×2 格，每格512像素。依次为独眼巨人、塞壬歌者、风囊守卫、塔洛斯、食莲祭司、塞壬女王。战场与头像共享图集。

深海巨怪图集 Game/Art/Relief/abyss.png。按行排列群首海蛇、卡律布狄斯、百腕海魔、暴食鲸。EnemyArt.cs 的 Abyss 与 Faces 分别裁取本体和头像。

船首视角使用 front_rulers.png（3×2）与 front_abyss.png（2×2），顺序对应原图集。FrontFaces 单独裁切敌方头像。

船首战资源位于 Game/Art/Relief。prow.png 为船首，scylla.png 与 charybdis.png 为独立巨怪，masks.png 为六位人形首领。原 front_abyss 仍供应百腕海魔和暴食鲸。标尺复用 border.png 及 title.png 月桂叶。

首领正面新版使用 eclipse.png（歌者）、lament.png（女王）、omens4.png（岩眼、风面、空甲、莲花）。masks.png 保留作为旧稿。surf.png 对应 sea.png 自第 3 像素开始的裁片，移动和缩放需同步。

歌者改用 eclipse_tucked.png，独眼巨人与三臂战士分别取 drowned.png 左右两格。风神和莲花继续使用 omens4.png。

歌者现用 eclipse_dive.png，铜躯巨人现用 black_armor.png 右半幅。独眼巨人仍用 drowned.png 左半幅。

### 分件动画当前用图

- 塔洛斯旧关节演示 [Warrior.cs](../../Game/Warrior.cs) 仅在开发参数 `--sword-review` 下使用。husk.png、warrior.png、black_armor.png 均为旧稿。
- [Eel.cs](../../Game/Eel.cs) 与 CombatCue.cs 复用 eel_parts.png 的身躯、上颚、下颚和闪电，源自本项目 sea.png 参考图。撕咬和放电按敌人种类区分。
- 首领从远至近使用同一套分件。cutout.gdshader 在透明边界处理后混合四个采样点，缩小时留意头盔、甲片及挂链的细线。普通战使用 reduction.gdshader。

### 沉军之骸静态素材与挥剑试作

- 首领 30 沿用游戏内名称「铜躯巨人塔洛斯」。[透明角色 PNG](../../Game/Art/Relief/legion_cutout.png) 为 1536 × 1024，来自 [残披风定稿](../../../美术参考/沉军之骸-残披风定稿.png) 的 imagegen 透明抠图。原图遮挡的剑尖与披风下摆有补绘，细线可能与原画略有差别。头像取同图 (736,68) 起的 302 × 302 区域。
- [LegionRig.cs](../../Game/LegionRig.cs) 按原图像素裁出胸甲与旗杆、头盔、肩甲、上臂、护臂、握剑手与断剑。关节坐标依赖原图尺寸，换图时要保留画布和透明边距。[披风补图](../../Game/Art/Relief/legion_mantle.png) 由 imagegen 去掉持剑臂后补绘，仅用手臂后方的局部。
- [Legion.cs](../../Game/Legion.cs) 分层组合夜空、海面、角色、前景浪和 [六帧水花](../../Game/Art/Relief/blade_spray.png)。水花由 imagegen 生成，3 列 2 行，每格 512 × 512。剑不裁短，前景海浪遮住水下部分。按相邻两帧的剑尖与平均水线插值求交，出水小浪，入水大浪。船首与标尺最后绘制。
- `--legion-preview` 为独立预览，左右方向键重置为指定距离，存档路径为 `user://legion-preview.json`。追加 `--smoke` 后检查角色路径、天空和胸腔透明度及头盔实色，导出五个距离的图片至 `user://legion-{0..4}.png`。
- 空格只预览动作，结束回合走正常战斗逻辑。用 `--fixed-fps 30 -- --legion-preview --smoke --legion-motion` 输出贴船、远海各 90 帧，检查拔剑出水、落剑入水、浪花消退和实际敌方回合挥剑。
