# Morpheus · 莫菲丝

《杀戮尖塔 2》角色模组，为游戏新增角色：【明日方舟】莫菲丝。支持简体中文和英文。

## 安装模组

1. 关闭游戏。使用《杀戮尖塔 2》v0.115.0，安装并启用 [RitsuLib 0.6.24 或更高版本](https://steamcommunity.com/sharedfiles/filedetails/?id=3747602295)。
2. 将最新版本 `Release` 中的 `Morpheus` 文件夹解压到游戏安装目录的 `mods` 下。更新时覆盖旧版同名文件。
3. 确认 `mods/Morpheus/` 中直接包含 `Morpheus.json`、`Morpheus.dll` 和 `Morpheus.pck` 三个文件。

## 遥测

我们会使用遥测收集数据，用于调整平衡性、改善体验。在 **RitsuLib → 遥测 → Morpheus** 中可以同意、拒绝或随时关闭统计。

- 记录游戏、框架和模组版本，模式、自定义标记、人数、进阶、章节、层数，以及通关、战败或放弃。
- 统计莫菲丝专属卡牌在战斗奖励中的出现和抓取次数，以及终局牌组中的数量和升级数量。跳过和重抽前的选项计入出现次数。商店、事件及事件转战斗的混合节点不计入战斗抓率。
- 统计专属遗物、药水的获得和跳过次数，包含商店记录。

## 模组内容概述

莫菲丝有 72 点初始生命上限，共有 97 种卡牌、9 件专属遗物和 3 瓶专属药水。其中有 5 张卡牌为联机模式专属。

莫菲丝与卡尔顿拥有专属战斗音效。沉睡、惊醒、分摊和重生各有不同的声音提示。日语语音每场最多播放两段，联机时仅播放本机莫菲丝的语音。背景音乐沿用原版。

初始卡组：打击\*3，防御\*3，碰碰撞\*1，分裂灵魂\*1。

### 核心机制——卡尔顿
卡尔顿是莫菲丝的召唤物。每场战斗开始时，初始遗物「白色抹布」会带来一只卡尔顿。通过特定卡牌，可以召唤卡尔顿或指挥其行动。
- 卡尔顿可以攻击敌人，可以替莫菲丝分摊伤害。
- 卡尔顿的初始上限为4个。召唤达到上限后，卡尔顿会堆叠，每个卡尔顿最多堆叠两只。
- 堆叠的卡尔顿会获得双倍生命值，造成双倍伤害。
- 点击卡尔顿可以选中它，再点一次取消。部分需要选定卡尔顿的卡牌依赖于这一选择机制。

### 核心机制——沉睡与噩梦
- 让敌人陷入**沉睡**。沉睡的单位造成和受到的伤害会降低。
- 沉睡的敌人可以被施加**噩梦**。陷入噩梦的敌人会重新承受正常伤害。
- 噩梦中的敌人每次受到攻击会累积警觉，直到**惊醒**。惊醒时，一次性受到大量伤害。

完整的卡牌、遗物、药水和能力设计详见 [Morpheus.md](Morpheus.md)。

## 源码与资源

每项卡牌、能力、遗物和药水各有一个与类同名的文件。卡牌池、遗物池和药水池放在 [Code 根目录](src/Code/)，各类内容的基类放在对应的子目录中。

| 目录 | 内容 |
| --- | --- |
| [Cards](src/Code/Cards/) | 所有卡牌，按稀有度/来源分组 |
| [Relics](src/Code/Relics/) 和 [Potions](src/Code/Potions/) | 遗物与药水 |
| [Powers](src/Code/Powers/) | 能力基类与独立效果。梦境、卡尔顿和分摊分别在 `Dreams`、`Kalton` 和 `Protection` |
| [Dreams](src/Code/Dreams/) 和 [Kalton](src/Code/Kalton/) | 梦境结算、卡尔顿队伍、战斗表现与联机操作 |
| [Morpheus/images](src/Morpheus/images/) | 卡图为 JPG，横版 1000×760，先古牌 606×852。能力、遗物和药水图标使用 PNG，药水大图沿用游戏的 [模型编号路径](src/images/potions/large/) |
| [Morpheus/audio](src/Morpheus/audio/) | 战斗音效和日语语音，播放规则见 [CombatAudio.cs](src/Code/CombatAudio.cs) |
| [Morpheus/spine](src/Morpheus/spine/) | 莫菲丝战斗模型 `battle`、商店与休息处的基建模型 `base` 和卡尔顿 `kalton`。 |
| [Morpheus/localization](src/Morpheus/localization/) | 简中和英文本地化 |

## 从源码构建

在 Windows 上准备 .NET SDK（支持 `net9.0`）、Godot 4.5.1 .NET、游戏和 RitsuLib。首次配置时，将 [src/local.props.example](src/local.props.example) 复制为 `src/local.props`，分别填写游戏目录 `Sts2Dir`、RitsuLib 目录 `RitsuLibDir` 和 Godot 可执行文件路径 `GodotExe`。

若需启用[平衡统计](src/Code/Telemetry/)，在 `src/local.props` 的 `MorpheusPostHogToken` 中填写 PostHog 的公开项目令牌（`phc_` 开头）。令牌随 DLL 分发。留空时不会注册 Morpheus 遥测。

构建时需要 Spine 4.2 的 Godot 编辑器扩展，玩家无需额外安装。下载 [Spine 4.2 GDExtension](https://spine-godot.s3.eu-central-1.amazonaws.com/4.2/4.5.1-stable/spine-godot-extension-4.2-4.5.1-stable.zip)，解压后在 `bin/windows/` 中找到 `libspine_godot.windows.editor.x86_64.dll`。任选一种方式配置。

- **默认目录**　将该 DLL 放入项目的 `src/SpineEditor/`。此时 `src/local.props` 的 `SpineEditorDll` 可留空。
- **自定义目录**　在 `src/local.props` 中填写 DLL 所在目录，例如 `<SpineEditorDll>D:/Tools/spine-godot/bin/windows</SpineEditorDll>`。

构建脚本优先使用 `src/SpineEditor/` 中已有的 DLL。缺少时，脚本从配置的路径复制 DLL。找不到文件时，脚本会在编译前报错并停止。

在项目根目录用 PowerShell 运行以下命令。

```powershell
.\build.ps1
```

构建产物位于 `artifacts/Morpheus/`，同级目录生成可安装的 ZIP 包。

> **警告**：以下重新构建的相关内容已弃用/依赖与原始资源可能不完整/未经测试，不保证可用。一般不需要使用以下内容。

工程已包含生成好的动画和图像。若要从原始素材重新生成全部模型和基础图像，在项目根目录执行以下命令，然后重新构建。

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

仅导出卡图时，在命令末尾加上 `-- --cards`。构建脚本会为卡图单独配置 Godot 的有损纹理压缩。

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
