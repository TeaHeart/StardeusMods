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