# Chinese Search Fix

**版本：** 1.0.1 | **游戏版本：** 0.15.0

修复 Stardeus 搜索框无法使用单个汉字进行检索的问题。

![ModCover](ModCover.jpg)

## 功能

- **快速搜索面板**：绕过原版 `q.Length < 2` 的最短输入限制，使单个汉字可以触发搜索
- **建造面板实时过滤**：修复 `BuildMenuWidget.LoadFiltered` 中的同类限制，输入单字即时筛选列表
- **建造面板确认搜索**：修复 `BuildMenuWidget.SubmitFilter`，按 Enter 时单字也能提交
- **包含匹配语义**：对中文查询改用 `Contains` 匹配，取代原版基于 `\b` 单词边界的匹配方式，确保汉字能正确命中结果

## 更新日志

| 版本 | 说明 |
|---|---|
| 1.0.1 | 修复建造面板（BuildMenuWidget）中文搜索无效的问题 |
| 1.0.0 | 初始发布，修复快速搜索面板的中文单字检索 |
