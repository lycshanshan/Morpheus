# Morpheus · 莫菲丝

《杀戮尖塔 2》独立角色模组，支持简体中文和英文。当前版本为 **0.5.6「卡尔顿与梦境」**。

## 安装试玩版

1. 关闭游戏。使用《杀戮尖塔 2》v0.115.0，安装并启用 [RitsuLib 0.6.24 或更高版本](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295)。
2. 将 `Morpheus-0.5.6-sts2-0.115.0.zip` 中的 `Morpheus` 文件夹解压到游戏安装目录的 `mods` 下。更新时覆盖旧版同名文件。
3. 确认 `mods/Morpheus/` 中直接包含 `Morpheus.json`、`Morpheus.dll` 和 `Morpheus.pck` 三个文件。
4. 启动游戏，启用 Morpheus，在新游戏的角色选择界面选取莫菲丝。角色直接解锁。

## 自愿参与平衡统计

在 **RitsuLib → 遥测 → Morpheus** 中可以同意、拒绝或随时关闭统计。默认不发送，选择不影响游玩。授权后，仅在本机使用莫菲丝的对局结束时，通过 RitsuLib 向 PostHog 美国区发送一份摘要。联机时只统计本机玩家的选择。

- 记录游戏、框架和模组版本，模式、自定义标记、人数、进阶、章节、层数，以及通关、战败或放弃。
- 统计莫菲丝专属卡牌在战斗奖励中的出现和抓取次数，以及终局牌组中的数量和升级数量。跳过和重抽前的选项计入出现次数。商店、事件及事件转战斗的混合节点不计入战斗抓率。
- 统计专属遗物、药水的获得和跳过次数，包含商店记录。

每局使用独立的随机编号，重试时沿用该编号。摘要不含玩家姓名、Steam ID、固定安装标识、种子、完整存档或其他模组列表。发送时关闭 PostHog 的用户档案处理和 IP 地理定位。

## 试玩内容

共有 97 种卡牌、9 件专属遗物和 3 瓶专属药水。联机时额外开放篝火晚会、玩偶租赁、传输损耗、大梦一场和等价代换。

莫菲丝以 72 点生命和 99 枚金币开局，每回合有 3 点能量，抽 5 张牌。联机时多位玩家可以同时选择莫菲丝，各自操作自己的卡尔顿。

| 开局内容 | 数量 | 当前效果 |
| --- | ---: | --- |
| 打击 | 3 | 消耗 1 点能量，造成 6 点伤害，升级后为 9 点 |
| 防御 | 3 | 消耗 1 点能量，获得 5 点格挡，升级后为 8 点 |
| 分裂灵魂 | 1 | 对敌人施加 1 层剥魂。消耗 1 点能量，升级后为 0 点 |
| 碰碰撞 | 1 | 随机一个卡尔顿对指定敌人造成 5 点基础伤害。消耗 1 点能量，升级后为 0 点 |
| 白色抹布 | 1 | 每场战斗开始时生成 1 只卡尔顿。 |

## 操作卡尔顿

剥魂在己方回合结束时使敌人获得等层虚弱，并为施加者生成等量卡尔顿。若敌人提前死亡，立即生成双倍数量。满员时仍会施加虚弱。

- **选择**　点击自己的卡尔顿进行选择，再点一次取消，点击另一只即可切换。金色标记表示手动选择，青色标记表示默认单位。选择跨回合保留。
- **出牌**　没有手动选择时，使用最近生成或堆叠且满足要求的单位。附身拖向敌人，牺牲选中的整组卡尔顿后由莫菲丝攻击。附身+只牺牲其中一只。寿来可直接拖向敌人或自己的卡尔顿。随机和全体效果各按牌面执行。
- **堆叠**　两只卡尔顿交错环绕，三只排成旋转的三角形。一组共用一条生命和能力栏，单只、二叠、三叠分别造成 1、2、4 倍出击伤害。悬停能力栏的「卡尔顿！」「堆叠！」或「过堆叠！」可查看最大生命和伤害倍率。拥有指挥家后，组上方显示攻击意图。
- **分摊**　玩偶租赁和护置身前先按格挡前的伤害分摊，玩偶租赁优先。玩家再使用自己的格挡，寄托承接格挡后的剩余伤害。每个单位独立抵挡自己的份额，死亡时溢伤留在该单位。

## 梦境与圆舞曲

先用敲等牌让敌人沉睡，再施加噩梦。噩梦图标的数字是惊醒门槛，警觉图标显示进度。敌人受到的伤害包括格挡吸收量，达到门槛就会惊醒并受到额外伤害。自然醒来可使数羊回手，惊醒还会触发乐趣和回笼觉。

圆舞曲每层使莫菲丝与卡尔顿对目标造成的伤害增加 5%。共舞在下一次攻击的第一段伤害后施加圆舞曲。

当前卡牌、遗物、药水和能力详见 [Morpheus.md](Morpheus.md)。另有[战斗规则补充](docs/设计/莫菲丝·战斗规则补充.md)和[原始设计稿](Morpheus_origin.md)。

## 先古之民与专属物品

| 途径 | 效果 |
| --- | --- |
| 古老牙齿 | 把碰碰撞替换为恶灵低语 |
| 达弗的尘封魔典 | 获得深度沉眠+ |
| 欧洛巴斯之触 | 把白色抹布替换为可食用面皮。每回合开始时生成 1 只卡尔顿，基础上限提高到 6 个 |

奇美拉在接下来的五个回合各发一张不同的象征牌。升级后，五张牌均为升级版并使用拉丁名。

潘趣酒给予敌人 7 层圆舞曲，杏仁奶给予敌人 3 层沉睡，饺子汤生成 2 只卡尔顿。

## 源码与资源

每张卡、每种能力、每件遗物和每瓶药水各有一个与类同名的文件。卡牌池、遗物池和药水池放在 [Code 根目录](src/Code/)，各类内容的基类放在对应的子目录中。

| 目录 | 内容 |
| --- | --- |
| [Cards](src/Code/Cards/) | 按稀有度和来源分组。初始卡在 [Basic](src/Code/Cards/Basic/)，象征牌在 [Token](src/Code/Cards/Token/) |
| [Relics](src/Code/Relics/) 和 [Potions](src/Code/Potions/) | 遗物与药水，包含初始遗物 [WhiteRag](src/Code/Relics/WhiteRag.cs) |
| [Powers](src/Code/Powers/) | 能力基类与独立效果。梦境、卡尔顿和分摊分别在 `Dreams`、`Kalton` 和 `Protection` |
| [Dreams](src/Code/Dreams/) 和 [Kalton](src/Code/Kalton/) | 梦境结算、卡尔顿队伍、战斗表现与联机操作 |
| [Morpheus/images](src/Morpheus/images/) | 按类名查找卡图、能力、遗物和药水贴图。药水大图沿用游戏的 [模型编号路径](src/images/potions/large/) |
| [Morpheus/spine](src/Morpheus/spine/) | 莫菲丝战斗模型 `battle`、商店与休息处的基建模型 `base` 和卡尔顿 `kalton`。堆叠时每只卡尔顿独立播放骨骼动画，整组共用选中框和血条 |
| [Morpheus/localization](src/Morpheus/localization/) | 简中和英文本地化 |

## 从源码构建

在 Windows 上准备 .NET SDK（支持 `net9.0`）、Godot 4.5.1 .NET、游戏和 RitsuLib。首次配置时，将 [src/local.props.example](src/local.props.example) 复制为 `src/local.props`，分别填写游戏目录 `Sts2Dir`、RitsuLib 目录 `RitsuLibDir` 和 Godot 可执行文件路径 `GodotExe`。

若需启用[平衡统计](src/Code/Telemetry/)，在 `src/local.props` 的 `MorpheusPostHogToken` 中填写 PostHog US Cloud 的公开项目令牌（`phc_` 开头）。令牌随 DLL 分发。留空时不会注册 Morpheus 遥测。

构建时需要 Spine 4.2 的 Godot 编辑器扩展，玩家无需额外安装。下载 [Spine 4.2 GDExtension](https://spine-godot.s3.eu-central-1.amazonaws.com/4.2/4.5.1-stable/spine-godot-extension-4.2-4.5.1-stable.zip)，解压后在 `bin/windows/` 中找到 `libspine_godot.windows.editor.x86_64.dll`。任选一种方式配置。

- **默认目录**　将该 DLL 放入项目的 `src/SpineEditor/`。此时 `src/local.props` 的 `SpineEditorDll` 可留空。
- **自定义目录**　在 `src/local.props` 中填写 DLL 所在目录，例如 `<SpineEditorDll>D:/Tools/spine-godot/bin/windows</SpineEditorDll>`。

构建脚本优先使用 `src/SpineEditor/` 中已有的 DLL。缺少时，脚本从配置的路径复制 DLL。找不到文件时，脚本会在编译前报错并停止。

在项目根目录用 PowerShell 运行以下命令。

```powershell
.\build.ps1
```

构建产物位于 `artifacts/Morpheus/`，同级目录生成可安装的 ZIP 包。

工程已包含生成好的动画和图像。

> **警告**：以下重新构建的相关内容已弃用/依赖与原始资源可能不完整/未经测试，不保证可用。

若要从原始素材重新生成全部模型和基础图像，在项目根目录执行以下命令，然后重新构建。

```powershell
npm ci --prefix tools/animations
npm --prefix tools/animations run bake
```

仅转换骨骼时，安装依赖后执行 `npm --prefix tools/animations run spine`。脚本读取 `res/Morpheus_new/` 和 `res/Kalton/` 下的骨骼、图集和贴图，输出到 `src/Morpheus/spine/`。

如需重新导出卡图、图标和物品轮廓，将首批五张原图放在 `res/ArtReview/`，其余原图按类名放在 `res/Artwork/` 下的 `Cards`、`Powers`、`Relics` 和 `Potions` 目录中。用 `src/local.props` 中配置的 Godot 运行以下命令，然后重新构建。

```powershell
$godot = ([xml](Get-Content -Raw src/local.props)).Project.PropertyGroup.GodotExe
& $godot --headless --path src --script ../tools/pack_art.gd
```

## Steam 创意工坊

可使用 Windows 自带的 Windows PowerShell 5.1。将 [Mega Crit 官方上传工具 v0.4.0](https://github.com/megacrit/sts2-mod-uploader/releases/tag/v0.4.0) 解压到 `artifacts/ModUploader/`，确保该目录直接包含 `ModUploader.exe`、`steam_api64.dll` 和 `steam_appid.txt`。工坊资料集中在 [artifacts/workshop/](artifacts/workshop/)。

| 文件 | 用途 |
| --- | --- |
| [workshop.json](artifacts/workshop/workshop.json) | 标题、可见性、标签、前置依赖和更新说明。每次发布前更新 `changeNote` |
| [description.txt](artifacts/workshop/description.txt) | 中英文介绍，使用 Steam BBCode |
| [image.png](artifacts/workshop/image.png) | 方形封面 |
| [previews/](artifacts/workshop/previews/) | 轮播图。上传器按文件名同步，移除文件会删除对应的线上图片。移走整个目录可保留线上轮播图 |

在项目根目录运行 [publish.ps1](publish.ps1)。正式发布和更新前，请登录对应的 Steam 账号。

| 命令 | 操作 |
| --- | --- |
| `.\publish.ps1 -Check` | 仅在本地核对构建、工坊配置和图片 |
| `.\publish.ps1` | 按配置直接发布或更新。缺少构建、版本不一致或源码及资源较新时，输入 `y` 重新构建并继续发布，输入 `n` 退出 |
| `.\publish.ps1 -Status` | 查询上次上传的审核状态 |

首次发布后保留 `mod_id.txt` 和 `uploaded_content.txt`。
