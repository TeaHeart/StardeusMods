# AI Girls

**版本：** 1.0.0 | **游戏版本：** 0.15.0

Q版AI娘机器人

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

## 背景身份

新生成的 AI 娘不会抽到「实验对象」。在原版配置中它是 AI 娘唯一可抽到的背景，因此排除补丁需和 [常规运行](Config/Roles/AIGirlsStandardOperation.json) 一起使用。这个专属背景适用于所有年龄阶段，不增减技能，也不附加特质。更新时同步背景配置、排除补丁和翻译，无需重编 DLL；已有心智的背景不变。