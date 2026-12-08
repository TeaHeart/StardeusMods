# AI Girls

**版本：** 1.1.0 | **游戏版本：** 0.15.0

Q版AI娘机器人，能安装升级模块和使用算力资源的人形机器人。

![ModCover](ModCover.jpg)

## 按机体外观命名

新生成的 AI 娘会按选中的 Body 图片获得默认名字。制造出来的空机体在装入空白核心、生成新心智时才会获得这个名字。读档、安装已有心智和玩家手动改名都不会触发重新命名。同款机体可以重名；没有对应关系的图片沿用游戏取的名字。

| 图片编号 | 默认名字 |
| --- | --- |
| `Body01` | Claude |
| `Body02` | DeepSeek |
| `Body03` | Doubao |
| `Body04` | Gemini |
| `Body05` | GLM |
| `Body06` | Grok |
| `Body07` | Kimi |
| `Body08` | Qwen |

要调整名字，修改 [AIGirlsBodyNames.cs](Code/AIGirlsBodyNames.cs) 中的 `Names` 表。在 Mod 根目录运行 `dotnet build .vscode/mod.csproj`，把生成的 `Libraries/Stardeus_AIGirls.dll` 一并放入游戏实际加载的 Mod 目录。若游戏不在默认路径，可为构建命令加上 `-p:StardeusManagedPath="<游戏目录>/Stardeus_Data/Managed"`。

## 随机固件特质

新生成 AI 娘或给空机体装入空白核心时，新心智会从下表随机获得 **1–3 条**固件。先决定条数，再等概率、不放回地抽取。机体外观只决定默认名字，不影响抽取；AI 娘机体不再自带灵巧 +10% 修正。

| 固件特质 | 属性修正 |
| --- | --- |
| [精密校准](Config/Traits/Defs/AigirlsPrecision.json) | 灵巧 +5% |
| [路径优化](Config/Traits/Defs/AigirlsPathOptimization.json) | 移动速度 +5% |
| [任务优化](Config/Traits/Defs/AigirlsTaskOptimization.json) | 通用工作速度 +5% |
| [电池扩容](Config/Traits/Defs/AigirlsBatteryExpansion.json) | 电池容量 +5% |
| [节能模式](Config/Traits/Defs/AigirlsPowerSaving.json) | 耗电速率 −5% |
| [光学校准](Config/Traits/Defs/AigirlsOpticalCalibration.json) | 视力 +5% |

| 条数 | 1 | 2 | 3 |
| --- | --- | --- | --- |
| 概率 | 95% | 4% | 1% |

固件随心智保存；改名、换机体或读档都不会重抽，也不会给旧存档补发。已有固件保留并按新版数值生效；新条数上限只适用于新抽取。更新时同步六份固件配置、[机体配置](Config/Body/Parts/Body/BodyAIGirls.json)、中英文翻译和 DLL。

## 模块升级

AI 娘有一个默认留空的[模块升级槽](Config/Body/PartTypes/AIGirlsModule.json)。六种升级共用此槽，一次只能装一种，不占用核心或植入物槽。解锁 AI 娘科技后，用高级机器人配方制造；模块不会随机预装。

| 模块 | 联动技能 |
| --- | --- |
| 战斗升级 | 射击、近战 |
| 建造升级 | 建造、拆毁、维修 |
| 后勤升级 | 清洁、灭火、烹饪、种植 |
| 外勤升级 | 挖掘、探险、社交、驾驶 |
| 研发升级 | 制造、研究；额外授予研究能力 |
| 医疗工程升级 | 医疗、机器人 |

玩家控制的 AI 娘装有可用模块时，仅所列技能的有效等级由舰载 GPU 总量决定。0–9 级升下一级每级需 2 THz；10→11 级需额外 4 THz，随后每级所需算力再增加 2 THz。GPU 不被消耗，多台 AI 娘共享同一舰载 GPU 总量。

| 有效等级 | 1 | 5 | 10 | 11 | 12 | 15 | 20 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 所需 GPU 总量（THz） | 2 | 10 | 20 | 24 | 30 | 60 | 150 |

未覆盖的技能、未装模块或模块不可用时按心智的原版技能等级工作。模块不改写经验，也不代替可用的手部、工作能力或工作优先级等原版条件。

从正式版升级后，存档中已有的 AI 娘会获得空的模块升级槽。此版本不提供「算力接口核心」测试版的存档迁移：仍包含旧核心或其制造订单的存档不支持直接升级，建议使用未安装过该测试版的存档。若采用覆盖复制更新模组，须另外删除旧版三个 `AIGirlsResearchCore.json`（部件、物品和配方）。

## 背景身份

新生成的 AI 娘不会抽到「实验对象」。在原版配置中它是 AI 娘唯一可抽到的背景，因此排除补丁需和 [常规运行](Config/Roles/AIGirlsStandardOperation.json) 一起使用。这个专属背景适用于所有年龄阶段，不增减技能，也不附加特质。更新时同步背景配置、排除补丁和翻译，无需重编 DLL；已有心智的背景不变。


## 更新日志

| 版本 | 说明 |
|---|---|
| 1.1.0 | 平衡性调整；添加图片和昵称绑定；新增种族特有特质；实现升级模块和算力资源联动 |
| 1.0.0 | 新增 AI 娘机器人种族 |
