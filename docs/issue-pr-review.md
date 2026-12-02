# Issue / Pull Request 处理记录

盘点日期：2026-12-02
本地基线：`main`，提交 `587e46d`（`Remove unnecessary SourceLink PackageReferences (#174)`）
上游：<https://github.com/davidfowl/BedrockFramework>

## 本轮代码变更

| 上游条目 | 处理情况 | 本地改动 |
| --- | --- | --- |
| [#173 LengthPrefixedProtocol 无法处理不合规长度](https://github.com/davidfowl/BedrockFramework/issues/173) | 部分处理 | 示例协议现在拒绝负数长度和超过配置上限的长度；默认上限为 1 MiB。 |
| [#176 拆分 Transports 包](https://github.com/davidfowl/BedrockFramework/pull/176) | 仅移植低风险缺陷修复 | 给 `MemoryEndPoint` 补上与哈希一致的 ordinal 值相等语义；将连接取消令牌传递到 Socket 连接。未进行整个传输程序集的拆分。 |
| [#160 Protocol 层改进](https://github.com/davidfowl/BedrockFramework/pull/160) | 部分处理 | `ProtocolWriter` 被释放后，`WriteAsync` / `WriteManyAsync` 现在抛出 `ObjectDisposedException`，不再静默丢弃写入。 |

### #173 的边界

长度前缀协议没有独立的同步标记时，接收方无法在长度字段错误后可靠判断下一条消息从哪个字节开始。直接把已检查数据全部标记为 consumed 可能丢弃跨多个网络读取到达的合法消息片段。因此本轮采用有限长度和明确失败，避免负长度造成切片错误、过大声明导致无限等待；它不能为长度不匹配的任意字节流提供通用自动重同步。若应用需要从坏帧后继续，应在协议中加入魔数/同步字，并定义校验和与扫描策略。

## 已检查但没有直接修改的条目

| 上游条目 | 判断 |
| --- | --- |
| [#170 并发 HTTP 请求触发 Pipe 的并发读异常](https://github.com/davidfowl/BedrockFramework/issues/170) | 当前 `HttpClientProtocol` 使用 HTTP/1 请求响应流，一个连接只有一个 PipeReader；要支持并发请求需要协调多个实例并处理响应体尚未读取完的情况。简单加锁只包住响应头读取会造成响应体错配，本轮不以局部锁伪装成并发支持。 |
| [#172 发布独立 transports 包](https://github.com/davidfowl/BedrockFramework/issues/172) | [#176](https://github.com/davidfowl/BedrockFramework/pull/176) 曾提交完整拆包方案并于 2026-10-19 关闭；本地基线仍是单一核心包和 Experimental 包。拆分会改变项目、包依赖与公开 API 边界，需要单独评审迁移兼容性。 |
| [#138 WebSocket 负载超过 125 字节时连接关闭](https://github.com/davidfowl/BedrockFramework/issues/138) | 现有帧写入器已按 126/127 标记生成扩展长度字段。Issue 给出的复现路径走 `System.Net.WebSockets` 的流适配，尚未在本地复现出具体缺陷；不据标题推断修复点。 |
| [#158 更新 Nerdbank.GitVersioning 以支持 arm64](https://github.com/davidfowl/BedrockFramework/pull/158) | 依赖/构建环境改动，未纳入本轮代码修复。 |

GitHub 的 issue 与 PR 列表中还有历史用法咨询、特性提案和需要设计决策的变更。本轮没有关闭或评论上游条目，也没有声称它们已在 GitHub 关闭；此文档记录的是本地代码处理和仍需维护者决定的事项。

## 编译与测试

未运行测试。尝试执行 `dotnet build BedrockFramework.sln --no-restore`，但被仓库 `global.json` 要求的 SDK 9.0.100 阻止；当前环境只安装了 SDK 11.0.100，因此编译结果尚未验证。
