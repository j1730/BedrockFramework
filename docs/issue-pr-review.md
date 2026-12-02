# 上游 Issue / Pull Request 全量盘点

内容盘点基线：2026-12-02
清单复核日期：2026-12-03
上游仓库：[davidfowl/BedrockFramework](https://github.com/davidfowl/BedrockFramework)
本地仓库：`j1730/BedrockFramework`，分支 `main`
清单基数：2026-12-02 通过 GitHub API 获取到 46 个 open issues、18 个 open pull requests；2026-12-03 重新获取编号集合，数量和编号均无变化。Issue 正文和 PR 元数据按 12-02 基线逐项读取；表格记录逐项判定、代码处理状态和合并建议。评论串及大型 PR 并非全部逐条/逐行审完，未验证的地方明确标出。

项目归属按当前仓库代码路径标注：Core 指 Bedrock.Framework（核心框架、Server/Client 构建 API、内置 middleware、socket/memory transports）；Experimental 指 Bedrock.Framework.Experimental（尚处试验阶段、可能进入核心的协议与传输）。
Core + Experimental 表示跨两个项目；样例、Benchmarks、仓库构建/配置、应用层或仓库外事项会明确标出，不归入这两个包。
## 处理状态索引

### 已处理的 Issue

| Issue | 项目归属 | 处理状态 | 本地改动 | 提交 |
| --- | --- | --- | --- | --- |
| [#58](https://github.com/davidfowl/BedrockFramework/issues/58) | Core | **已处理** | SocketConnectionOptions 增加 NoDelay 与可选 ConnectTimeout，并提供 UseSockets 配置重载；默认设置保持原有行为。 | 4823b02 |
| [#61](https://github.com/davidfowl/BedrockFramework/issues/61) | Core | **现行实现已覆盖** | 当前 SocketConnection 使用 await Socket.ConnectAsync(endpoint, cancellationToken)，捕获失败后清理 socket 并重新抛出；Client.ConnectAsync 也 await factory，旧 EndConnect APM 回调路径不存在。此行为随 PR #176 的适配提交 b45faf0 在本地已有；未重放公网连接超时。 | b45faf0 |
| [#79](https://github.com/davidfowl/BedrockFramework/issues/79) | Core | **已处理** | 修复客户端本地发送完成时过早 Dispose 整个 Socket 的问题；改为只 shutdown 发送方向，让接收方向继续读取对端响应。TCP echo 半关闭回归测试通过。 | 62c6fda |
| [#127](https://github.com/davidfowl/BedrockFramework/issues/127) | 样例（基于 Core） | **样例已补充** | 自定义协议客户端输入 `c` 时调用 Abort 硬断开；EOF 正常退出，reader/writer 通过 await using 释放。 | 2711f77 |
| [#132](https://github.com/davidfowl/BedrockFramework/issues/132) | Experimental | **主要功能已实现** | Experimental 新增可变长度 header framing reader/writer，默认最大 payload 1 MiB；拒绝负数、超限和长度不匹配。参考 PR #143 的 API 方向但未合并原 PR。 | af0e6ab |
| [#67](https://github.com/davidfowl/BedrockFramework/issues/67) | Experimental（HTTP/1） | **现行解析路径已修复** | Request/response start-line 和跨 segment 的 header name 改用 ReadOnlySequence 解析；新增逐字节分段回归用例。原 gist 未重放。 | 6656ece, 037a6cc |
| [#150](https://github.com/davidfowl/BedrockFramework/issues/150) | Core | **部分处理** | SocketSender/Receiver 释放 SocketAsyncEventArgs；ServerConnection 在连接结束时释放 closing CTS，并容忍 Shutdown 与释放竞态。未采纳缺少资源泄漏证据的 SemaphoreSlim 风格建议。 | 6b669b1 |
| [#147](https://github.com/davidfowl/BedrockFramework/issues/147) | Core | **已处理** | Server 生命周期串行化；停止后重置 listener、timer 和 shutdown signal，支持同一 Server 实例再次启动。Loopback 回归测试覆盖同一实例两轮 Start/Stop 和重复 Stop。 | df2eeb0, 866f289 |
| [#173](https://github.com/davidfowl/BedrockFramework/issues/173) | 样例（基于 Core） | **部分处理** | 示例长度前缀协议拒绝负长度及超过配置上限的长度；默认上限 1 MiB。没有实现任意坏流自动重同步。 | 0f37a9e |

### 已处理或参考的 PR

| PR | 项目归属 | 处理状态 | 本地改动 | 提交 |
| --- | --- | --- | --- | --- |
| [#102](https://github.com/davidfowl/BedrockFramework/pull/102) | Experimental（Memcached） | **参考并移植局部修复；未合并原 PR** | Memcached 命令完成 key 编码/请求构造后才获取 Semaphore，避免构造异常遗留锁。 | 79ccc61 |
| [#126](https://github.com/davidfowl/BedrockFramework/pull/126) | 样例（客户端） | **移植；未合并原 PR** | 客户端示例退出时释放本地创建的 LoggerFactory。 | 4cc3b2e |
| [#128](https://github.com/davidfowl/BedrockFramework/pull/128) | 样例（客户端） | **移植；未合并原 PR** | 客户端示例显示 RemoteEndPoint，而非本地临时端口。 | d213741 |
| [#130](https://github.com/davidfowl/BedrockFramework/pull/130) | Core + 样例 | **部分适配样例；未合并原 PR** | 移植连接 Abort 演示并处理 EOF；没有照搬 PR 新增的 ProtocolReader/Writer Complete API。 | 2711f77 |
| [#141](https://github.com/davidfowl/BedrockFramework/pull/141) | 样例（客户端） | **适配并移植；未合并原 PR** | 客户端样例每次选择后重新绘制菜单；输出重定向时跳过 Console.Clear。 | b4f6cb1 |
| [#143](https://github.com/davidfowl/BedrockFramework/pull/143) | Experimental（协议） | **Experimental 协议已修改后移植；未合并原 PR** | 实现变量长度 header framing，并加入负数/上限/header-payload 一致性检查和边界测试；未移植其示例及 benchmark。 | af0e6ab |
| [#148](https://github.com/davidfowl/BedrockFramework/pull/148) | Core | **参考并按当前 Server 实现重写；未合并原 PR** | 其重启修复针对已移除的 TimerAwaitable；保留重启目标，改造 PeriodicTimer、shutdown signal 和 listener 生命周期。 | df2eeb0 |
| [#154](https://github.com/davidfowl/BedrockFramework/pull/154) | Experimental（HTTP/1） | **参考并适配；未合并原 PR** | HTTP/1 reader 接受 relative/absolute request-target；采用 RelativeOrAbsolute，不照搬首字符判断。 | 4cf03f1 |
| [#160](https://github.com/davidfowl/BedrockFramework/pull/160) | Core | **部分移植；未合并原 PR** | 已释放的 ProtocolWriter 写入时抛出 ObjectDisposedException。 | 92d059e |
| [#166](https://github.com/davidfowl/BedrockFramework/pull/166) | Core | **移植单行修复；未合并原 PR** | ProtocolReader 仅在缓存非空时调用 message parser。 | aa89f0b |
| [#176](https://github.com/davidfowl/BedrockFramework/pull/176) |  | **历史 PR 已关闭；移植局部修复** | MemoryEndPoint 相等比较及 Socket connect cancellation token；没有拆分 transports 包。 | b45faf0 |
| [#177](https://github.com/davidfowl/BedrockFramework/pull/177) | Core + Experimental | **直接合并到本地分支；上游 PR 未操作** | 加入原生 WebSocket server/client/session、permessage-deflate、HTTP/2 WebSocket、浏览器 client transport 与互操作测试；关联 Issue #138、#62。临时 worktree 合并干净，429 项测试在 net8.0/net9.0 均通过。 | 0fca63f |

以上代码改动均各自独立提交，提交信息注明来源。PR #177 已直接合并到本地分支；没有在上游关闭、评论或推送改动。

## 未解决与待确认事项（摘要）

以下是当前仍需要工作或证据的事项；它们不是“全部都是已确认缺陷”。详细判断仍以对应 Issue/PR 行为准。

| 类别 | Issue / PR | 项目归属 | 当前未完成内容 |
| --- | --- | --- | --- |
| 需要设计或实现 | Issue [#170](https://github.com/davidfowl/BedrockFramework/issues/170) | Experimental | 一个连接上的并发 HTTP/1 请求协调尚未实现；需定义队列、响应体生命周期、取消语义。维护者建议用连接池隔离并发。 |
| 需要设计或实现 | Issues [#95](https://github.com/davidfowl/BedrockFramework/issues/95)、[#162](https://github.com/davidfowl/BedrockFramework/issues/162) | Core + Experimental（StartTLS 协议升级） | StartTLS/协议中途切换尚无安全 API；需设计暂停读写、残留缓冲区交接和握手失败处理。 |
| 需要设计或实现 | Issues [#60](https://github.com/davidfowl/BedrockFramework/issues/60)、[#69](https://github.com/davidfowl/BedrockFramework/issues/69) | Core + Experimental | NRT 需要跨项目迁移和 API 注解；SequenceReader overload 需要兼容性设计与基准数据。 |
| 尚待完成度/稳定性证明 | Issues [#38](https://github.com/davidfowl/BedrockFramework/issues/38)、[#40](https://github.com/davidfowl/BedrockFramework/issues/40)、[#41](https://github.com/davidfowl/BedrockFramework/issues/41)、[#42](https://github.com/davidfowl/BedrockFramework/issues/42) | Experimental | Named pipe、connection pooling、HTTP/1 和 HTTP/2 仍缺专项测试、互操作或稳定性证明；不代表完全没有实现。 |
| 尚未实现的功能提案 | Issues [#83](https://github.com/davidfowl/BedrockFramework/issues/83)、[#86](https://github.com/davidfowl/BedrockFramework/issues/86)、[#88](https://github.com/davidfowl/BedrockFramework/issues/88)、[#104](https://github.com/davidfowl/BedrockFramework/issues/104)、[#172](https://github.com/davidfowl/BedrockFramework/issues/172) | Experimental（UDP/SerialPort/QUIC）；Core（TLS 扩展）；Core + Experimental（打包） | UDP、SerialPort、QUIC、TLS RFC6066 扩展和 transports 独立打包尚未实现/定案；需先明确 transport、平台或包边界。 |
| 仅部分处理 | Issues [#150](https://github.com/davidfowl/BedrockFramework/issues/150)、[#173](https://github.com/davidfowl/BedrockFramework/issues/173) | Core（#150）；样例（基于 Core，#173） | #150 只补了有明确所有权的资源释放；#173 拒绝负长度和超限帧，但没有同步标记就无法自动恢复任意错帧。 |
| 需要复现或补环境信息 | Issues [#92](https://github.com/davidfowl/BedrockFramework/issues/92)、[#156](https://github.com/davidfowl/BedrockFramework/issues/156)、[#167](https://github.com/davidfowl/BedrockFramework/issues/167) | Core（#92）；仓库外 / 应用 TLS（#156）；Experimental（#167） | #92 的 500 客户端断连负载未重放；#156 缺证书/协议/平台信息；#167 只有截图，缺可读错误和代码。 |
| 旧 reproducer 未完整重放 | Issues [#61](https://github.com/davidfowl/BedrockFramework/issues/61)、[#67](https://github.com/davidfowl/BedrockFramework/issues/67)、[#79](https://github.com/davidfowl/BedrockFramework/issues/79) | Core（#61/#79）；Experimental（HTTP/1，#67） | #61 当前已 await Socket.ConnectAsync，但公网超时未重放；#67 已新增逐字节分段回归测试，但旧 gist 外壳未重放；#79 已通过本地 TCP echo 半关闭测试，旧 Kestrel gist 外壳未重放。 |
| 本地已处理，上游状态未变 | Issues [#62](https://github.com/davidfowl/BedrockFramework/issues/62)、[#138](https://github.com/davidfowl/BedrockFramework/issues/138)，PR [#177](https://github.com/davidfowl/BedrockFramework/pull/177) | Core + Experimental | PR #177 已在本地提交 0fca63f 合并并通过当前测试；原 PR 与 issues 仍在上游开放。本地未在上游评论、关闭或推送，也未逐行完成完整安全审查；Autobahn 互操作未重跑。 |
| PR 只部分移植或未采纳 | PRs [#130](https://github.com/davidfowl/BedrockFramework/pull/130)、[#140](https://github.com/davidfowl/BedrockFramework/pull/140)、[#142](https://github.com/davidfowl/BedrockFramework/pull/142)、[#143](https://github.com/davidfowl/BedrockFramework/pull/143)、[#159](https://github.com/davidfowl/BedrockFramework/pull/159)、[#160](https://github.com/davidfowl/BedrockFramework/pull/160) | Core（#140/#142/#159/#160）；Experimental（#143）；Core + 样例（#130） | #130 只移植安全的 Abort 样例，不采纳 Complete/Cancel API；#143 只移植有边界保护的 Experimental framing，不含其 sample/benchmarks；#160 只保留 dispose 后异常；#140/#142/#159 暂不合并，理由见 PR 表。 |
| 不合并或无需合并 | PRs [#73](https://github.com/davidfowl/BedrockFramework/pull/73)、[#136](https://github.com/davidfowl/BedrockFramework/pull/136)、[#149](https://github.com/davidfowl/BedrockFramework/pull/149)、[#158](https://github.com/davidfowl/BedrockFramework/pull/158) | Experimental（#73/#149）；样例（#136）；仓库构建 / 版本（#158） | #73 被后续 WebSocket 实现取代；#136 只是 UDP 样例，不是 datagram transport；#149 改动语义冗余且夹带无关文件；#158 的目标版本已被仓库更高版本覆盖。 |

除明确写成“已处理/已适配”的本地提交外，以上项目仍是待办、暂缓或待补证。即使本地已解决，上游 Issue/PR 是否关闭仍由上游维护者决定。

## 46 个开放 Issue

以下按 2026-12-02 GitHub API 返回、并于 2026-12-03 确认编号集合未变化的开放 Issue 清单逐项判断。状态说明聚焦“是否需要修改 BedrockFramework、是否可解决、当前处理结果”；使用咨询、功能提案和应用层需求不会误标为代码缺陷。

| Issue | 项目归属 | 类型 / 是否需要改框架代码 | 可解决性与处理状态 |
| --- | --- | --- | --- |
| [#173](https://github.com/davidfowl/BedrockFramework/issues/173) LengthPrefixedProtocol 非合规消息 | 样例（基于 Core） | 示例协议缺少长度边界检查；坏帧自动重同步属于协议设计。 | 部分可解决，已拒绝负长度和大于 1 MiB 的长度，提交 0f37a9e。没有同步标记时不能可靠恢复任意错帧。 |
| [#172](https://github.com/davidfowl/BedrockFramework/issues/172) 发布独立 transports 包 | Core + Experimental（打包边界） | 功能/打包提案，不是缺陷。 | 可实现，但需先决定包和 API 边界；暂缓。关联 PR #176 已关闭，局部修复见处理索引。 |
| [#170](https://github.com/davidfowl/BedrockFramework/issues/170) 并发 HTTP 请求报 Pipe 并发读写异常 | Experimental | 真实能力缺口；一个连接上的多个 HTTP/1 请求没有并发协调。 | 可解决但需请求队列、响应体生命周期和取消语义，不是简单加锁；尚未实现。维护者确认并发请求应通过连接池隔离。 |
| [#167](https://github.com/davidfowl/BedrockFramework/issues/167) HubProtocol 缺 invocationBinder | Experimental | 使用咨询；Issue 正文只附截图，无法读取错误细节。 | 需提交可读代码/错误信息。现有 CreateFromConnection 要求 IInvocationBinder；暂不改 API。 |
| [#162](https://github.com/davidfowl/BedrockFramework/issues/162) DuplexPipeStream/Adapter 可访问性 | Core | StartTLS 使用需求真实，但“公开内部 adapter”未必是合适修复。 | 可由安全的协议升级 API 解决；与 #95 同属 TLS 中途升级设计。当前未提供升级 API，也未公开内部类型。 |
| [#161](https://github.com/davidfowl/BedrockFramework/issues/161) MIDI realtime 消息交错 | Experimental（协议提案） | 协议 parser 能力/用法问题，不是 transport 缺陷。 | 可在 MIDI 专用有状态 reader 中实现；通用 reader 可反复产出单条消息。未改框架接口。 |
| [#156](https://github.com/davidfowl/BedrockFramework/issues/156) TLS no shared cipher | 仓库外 / 应用 TLS | 所贴代码配置 Kestrel cipher suites，属于应用端 TLS 协商问题。 | 需要证书、协议版本、客户端支持等信息；无框架代码修复。 |
| [#155](https://github.com/davidfowl/BedrockFramework/issues/155) 测试环境播种用户/角色 | 仓库外 / ASP.NET Identity | ASP.NET Identity 模板/文档请求，与 Bedrock 网络库无关。 | 可由应用模板或指南解决；不在本仓库处理。 |
| [#150](https://github.com/davidfowl/BedrockFramework/issues/150) 多项 Dispose 问题 | Core | 代码审查项，包含少量资源清理建议和封装风格建议。 | 部分处理，提交 6b669b1：释放 SocketSender/Receiver 的 SocketAsyncEventArgs 和 ServerConnection closing CTS，并处理其释放竞态。SemaphoreSlim 无 unmanaged handle 使用证据，不按泄漏处理；其它建议逐项待审。 |
| [#147](https://github.com/davidfowl/BedrockFramework/issues/147) Server Stop 后重启异常 | Core | 当前 Server 的 timer、shutdown TCS 和 listener 生命周期均为一次性，属于真实缺陷。 | 已修复：Start/Stop 串行执行，stop 完成后清空 listener 状态，下一轮重建 timer 和 shutdown signal；参考 PR #148 按当前实现重写。测试提交 866f289 实际启动、连接并停止同一 Server 两次，也验证重复 Stop。 |
| [#138](https://github.com/davidfowl/BedrockFramework/issues/138) WebSocket 负载大于 125 字节断连 | Core + Experimental | 真实互操作缺陷。 | 已由 PR #177 原生协议/互操作测试覆盖并合入本地提交 0fca63f；net8.0/net9.0 各 429 项通过。上游 issue 仍需维护者关闭。 |
| [#132](https://github.com/davidfowl/BedrockFramework/issues/132) Variable-size length-fielded framing | Experimental | 新协议功能请求，不是当前协议解析缺陷。 | 已实现于 Experimental，提交 af0e6ab：header parser 可消费多 segment，最大 payload 默认 1 MiB，拒绝负长度/超上限并用 long 计算总帧长；writer 检查 header 大小和 payload 长度一致。 |
| [#127](https://github.com/davidfowl/BedrockFramework/issues/127) 如何断开客户端 | 样例（基于 Core） | 使用咨询，不是框架缺陷。 | 已在客户端自定义协议样例演示 `ConnectionContext.Abort()` 硬断开；EOF 时让 connection DisposeAsync 结束。优雅关闭仍由应用协议定义。提交 2711f77。 |
| [#113](https://github.com/davidfowl/BedrockFramework/issues/113) Stateless authentication cookies | 仓库外 / 应用认证 | 应用层认证/授权功能提案，不属于通用 transport。 | 可作为独立协议/中间件；本仓库不实现。 |
| [#110](https://github.com/davidfowl/BedrockFramework/issues/110) 自动重连放在哪层 | 架构咨询（跨项目） | 架构咨询，不是缺陷。 | 应由具体 client/protocol 管理重试和会话状态；transport 透明重连会改变连接语义。无需框架改动。 |
| [#109](https://github.com/davidfowl/BedrockFramework/issues/109) 连接之间消息路由/分组 | 仓库外 / Hub 应用层 | 应用需要 Hub/group 类功能，不是底层 Server 缺陷。 | 可由 singleton registry 或 Hub 层实现；当前 Server 不提供业务分组 API。 |
| [#105](https://github.com/davidfowl/BedrockFramework/issues/105) 项目是否继续维护 | 仓库维护状态（不属具体项目） | 状态咨询，不是代码问题。 | 当前仓库已有 net8/net9 目标；需维护者回复项目路线，代码侧无需修改。 |
| [#104](https://github.com/davidfowl/BedrockFramework/issues/104) TLS RFC6066 最大分片长度 | Core | TLS 能力咨询/功能请求，尚无复现缺陷。 | 需先确认 .NET SslStream 和底层平台能否协商并暴露该扩展；当前 middleware 没有该选项，未实现。 |
| [#97](https://github.com/davidfowl/BedrockFramework/issues/97) 缺少 System.IO.Pipelines | Core / 仓库构建 | 针对 .NET 5 RC 的历史构建问题。 | 当前项目已有 ASP.NET Core framework reference 和 Pipelines 包，现行目标已覆盖；无需另修。 |
| [#95](https://github.com/davidfowl/BedrockFramework/issues/95) XMPP StartTLS | Core + Experimental（协议升级） | 协议升级能力缺口，确实需要连接从明文切到 TLS。 | 可解决，但要定义暂停读写、残留缓冲区交接、握手失败回滚；当前 TLS middleware 只支持初始握手，尚未实现。 |
| [#94](https://github.com/davidfowl/BedrockFramework/issues/94) NATS 客户端反馈 | 仓库外 / NATS 客户端 | 外部客户端作者请求代码评审，不是仓库缺陷。 | 需要针对外部实现给建议；无本地代码修复。 |
| [#93](https://github.com/davidfowl/BedrockFramework/issues/93) Bedrock 视频链接 | 不适用（内容分享） | 内容分享，不是 issue。 | 无需解决。 |
| [#92](https://github.com/davidfowl/BedrockFramework/issues/92) 大量断连异常导致服务端变慢 | Core | 可能是真实性能/日志问题；报告 500 客户端断开时异常过多。 | 当前 Server 已抑制 ConnectionReset/ConnectionAborted，但缺少原负载复现；列为部分覆盖、待复现，不宣称完全解决。 |
| [#91](https://github.com/davidfowl/BedrockFramework/issues/91) TCP 粘包/拆包 | Core（协议 framing 用法） | TCP 使用问题，不是 transport 缺陷。 | 应通过 IMessageReader 定义协议 framing；已有长度前缀样例，无需在 TCP 层拆包。 |
| [#89](https://github.com/davidfowl/BedrockFramework/issues/89) 客户端支持 netstandard2.0 | Core + Experimental（目标框架） | 旧 TFM 兼容性功能请求，不是缺陷。 | 可评估多目标，但当前框架依赖和支持矩阵是 net8/net9；暂不支持旧目标。 |
| [#88](https://github.com/davidfowl/BedrockFramework/issues/88) QUIC support | Experimental（传输提案） | 新 transport 功能请求。 | 可基于 .NET QUIC API 新建连接/stream adapter，但需目标平台和抽象设计；尚无实现。 |
| [#86](https://github.com/davidfowl/BedrockFramework/issues/86) SerialPort transport | Experimental（传输提案） | 新 transport 功能请求。 | 可单独封装串口，但串口读写/断连语义未必等同 TCP stream；需独立设计，尚无实现。 |
| [#85](https://github.com/davidfowl/BedrockFramework/issues/85) 统计自定义协议收发字节 | Core | 使用/观测能力咨询，不是已有功能故障。 | 可通过计数 Pipe 或连接 middleware 实现；目前没有通用计数 middleware，未添加。 |
| [#83](https://github.com/davidfowl/BedrockFramework/issues/83) UDP transport | Experimental（传输提案） | 新 transport 功能请求。 | 可做，但 datagram、多 peer、丢包语义不同于当前单连接 byte stream；应新建独立抽象，未实现。 |
| [#79](https://github.com/davidfowl/BedrockFramework/issues/79) 客户端 ThrowLatchedException | Core | 有 reproducer 链接的连接异常报告；维护者标注为 #19 重复项。 | 现行代码确认存在半关闭缺陷并已修复，提交 62c6fda：客户端 Output 完成时只关闭 Socket.Send，保持 receive loop 等待服务端 echo 和 FIN。新增本地 TCP echo 测试覆盖分段写、完成输出和读完整响应；没有复跑旧 gist 的 Kestrel 外壳。 |
| [#77](https://github.com/davidfowl/BedrockFramework/issues/77) TechEmpower HTTP benchmark entry | Benchmarks | benchmark 集成任务，不是库缺陷。 | HTTP 栈稳定后可加外部 benchmark 项目；目前未处理。 |
| [#69](https://github.com/davidfowl/BedrockFramework/issues/69) SequenceReader parser overload | Core | API/性能提案，不是功能缺陷。 | 可用兼容 overload/新接口实现；需维持现有 IMessageReader 实现兼容并证明性能收益，未实现。 |
| [#67](https://github.com/davidfowl/BedrockFramework/issues/67) Http1 reader examined/consumed 异常 | Experimental（HTTP/1） | 历史 parser 缺陷报告；维护者在 Issue 中记录了 Http1ResponseMessageReader 的 SequenceReader.EndPositionNotReached 异常。 | 当前相关解析路径已修复：request/response 起始行与跨 segment header name 使用 ReadOnlySequence；037a6cc 的逐字节分段测试覆盖 request/response。ProtocolReader 当前 consumed/examined 推进关系有效；原 gist 未重放。 |
| [#62](https://github.com/davidfowl/BedrockFramework/issues/62) WebSocketProtocol API 设计 | Experimental（协议） | 原始需求是实现并讨论 WebSocket message/stream API，不是单点 bug。 | PR #177 的原生 message/session API 已合入本地；此前 adapter 仍可用。上游 issue 未关闭。 |
| [#61](https://github.com/davidfowl/BedrockFramework/issues/61) ConnectAsync 未观察到任务异常 | Core | 历史客户端超时异常报告，栈来自 APM Socket.EndConnect。 | 现行实现已覆盖：Socket.ConnectAsync 由 StartAsync await 并传入调用方 token；失败时 dispose socket 后重新抛出，Client.ConnectAsync 再 await factory。原 EndConnect APM 栈不存在；原公网 timeout 未重放。相关现行行为已在提交 b45faf0（参考 PR #176）中。 |
| [#60](https://github.com/davidfowl/BedrockFramework/issues/60) 启用 Nullable Reference Types | Core + Experimental | 质量/可维护性提案；当前 csproj 未启用 NRT。 | 可解决，但需逐项目处理 nullable warnings 和 API 注解；尚未处理。 |
| [#58](https://github.com/davidfowl/BedrockFramework/issues/58) NoDelay 和连接超时配置 | Core | 客户端 Socket 配置能力缺口。 | 已增加 SocketConnectionOptions.NoDelay 和可选 ConnectTimeout，并添加 UseSockets 配置重载；null/Infinite 表示不启用超时，默认值保持兼容。见处理索引。 |
| [#49](https://github.com/davidfowl/BedrockFramework/issues/49) MVP 里程碑清单 | Core + Experimental（路线清单） | 项目路线清单，不是一个独立缺陷。 | 多个子项已在 Experimental 存在，完成度分别见 #41/#42/#38/#40；本条不单独修复。 |
| [#44](https://github.com/davidfowl/BedrockFramework/issues/44) OpenSSL TLS parser/实现 | Core（TLS） | 大型功能提案，不是当前 TLS 缺陷。 | 当前基于 SslStream；除非有明确平台能力缺口，不建议维护另一套 TLS 协议实现，未实现。 |
| [#42](https://github.com/davidfowl/BedrockFramework/issues/42) HTTP/2 完成度 | Experimental（HTTP/2） | 功能完成/互操作验证事项。 | Experimental 已有 HTTP/2 client/server/protocol；需与 Kestrel/HttpClient 做互操作验证后才能稳定化，尚未完成。 |
| [#41](https://github.com/davidfowl/BedrockFramework/issues/41) HTTP/1 parser/writer/body 支持 | Experimental（HTTP/1） | 功能完成度事项，不是单一 bug。 | Experimental 有主要 reader/writer/body reader；清单仍缺全面测试/部分 writer，需逐项补齐。 |
| [#40](https://github.com/davidfowl/BedrockFramework/issues/40) Connection pooling 完成度 | Experimental（连接池） | 功能完成度事项：扩展点和测试不足。 | Experimental 已有默认 pooling；可补自定义 pool 扩展及并发/失败测试，当前不应承诺稳定。 |
| [#38](https://github.com/davidfowl/BedrockFramework/issues/38) Named pipe transport 完成度 | Experimental（命名管道） | 功能完成度事项，不是已报告单点 bug。 | Experimental 已有 client/listener/context；缺专项测试和成熟度证明，需测试后考虑迁入核心。 |
| [#35](https://github.com/davidfowl/BedrockFramework/issues/35) code style/editorconfig | 仓库级配置 | 建议事项；仓库已有 .editorconfig。 | 可按维护者偏好增加 analyzer，但不是缺陷；现状已有共享格式设置，不继续扩展。 |
| [#20](https://github.com/davidfowl/BedrockFramework/issues/20) ProtocolReader 性能 | Core | 性能事项；正文已将缓存内同步解析标成完成，剩余建议是 IValueTaskSource。 | 第一项已实现；第二项可做但复杂且未经 benchmark 证明收益，不实施未经测量的优化。 |
| [#19](https://github.com/davidfowl/BedrockFramework/issues/19) 统一 client/server socket transport | Core | 历史架构优化提案，不是当前功能错误。 | 当前共用 socket sender/receiver 但 factory/listener 分离；是否统一需 benchmark，暂不重构。 |
## 18 个开放 Pull Request

以 2026-12-02 GitHub API 的 open PR 列表为基线；2026-12-03 复核时数量和编号集合未变化。#176 已关闭，作为历史参考保留在处理索引；#177 纳入本表。这里逐项给出是否可直接合并及需要的修改。

| PR | 项目归属 | 审查结论 / 合并建议 | 本地处理 |
| --- | --- | --- | --- |
| [#177](https://github.com/davidfowl/BedrockFramework/pull/177) WebSocket native protocol / compression / HTTP2 / Blazor | Core + Experimental | **可合并，已直接合入本地。**临时 worktree 在当前 main 上无冲突；restore/build 成功，完整测试在 net8.0 和 net9.0 各 429/429 通过。PR 描述中的 Autobahn 结果未独立复跑。 | 已合并到本地提交 0fca63f；上游 PR 未操作。 |
| [#166](https://github.com/davidfowl/BedrockFramework/pull/166) 有缓存数据时才解析 | Core | **需 rebase/选取单行后合并，不合并整个历史分支。**空缓存 guard 已移植，原分支带历史 merge commit。 | 已移植；aa89f0b。 |
| [#160](https://github.com/davidfowl/BedrockFramework/pull/160) Protocol 层改进 | Core | **不合并整段重写；个别改动需拆分。**约 250 行 ProtocolWriter 重写中，WriteManyAsync 的新 MessagesWritten 快路径固定只计 1；底层 pipe 完成判断依赖异常 Source 和精确英文 Message；并重组/替换原测试。释放后写入抛异常已独立移植。 | 部分移植；92d059e。未合并 PR。 |
| [#159](https://github.com/davidfowl/BedrockFramework/pull/159) 运行时增删 Server listener | Core | **不能直接合并。**除大范围 listener API 与 Stop/取消竞态外，StartRunningListenersAsync 和 RemoveSocketListener 在获取 semaphore 后、进入 try/finally 前检查 `_stopping`，异常会漏掉 Release；重复 endpoint 分支跳过新 listener 时也未 Unbind/Dispose。需修复锁释放、重复 endpoint 清理和每 listener shutdown 后再考虑。 | 未合并；已检查当前完整 diff。 |
| [#158](https://github.com/davidfowl/BedrockFramework/pull/158) 更新 Nerdbank.GitVersioning | 仓库构建 / 版本 | **无需合并。**PR 升到 3.5.119，而本地已是 3.6.146，目标问题已被更高版本覆盖。 | 无改动。 |
| [#154](https://github.com/davidfowl/BedrockFramework/pull/154) URI relative 检查 | Experimental（HTTP/1） | **修改后合并该修复即可。**PR 仅改 reader 一处；本地改为 RelativeOrAbsolute，比按首字符 / 判断覆盖面更完整。 | 已适配；4cf03f1。 |
| [#149](https://github.com/davidfowl/BedrockFramework/pull/149) comparison type | Experimental（HTTP/1） | **不建议合并。**Host 字符串比较指定 Ordinal 与 string.Equals 默认语义相同；PR 还夹带 editorconfig 和 solution 改动。 | 无改动。 |
| [#148](https://github.com/davidfowl/BedrockFramework/pull/148) Server restart timer fix | Core | **不能直接合并；已按现有 Server 重写其核心目标。**补丁针对旧 TimerAwaitable；本地实现重建 PeriodicTimer/shutdown signal、清空 listener，并串行化 Start/Stop；同一实例多轮生命周期测试通过。 | 已参考并适配到本地提交 df2eeb0；测试提交 866f289；未合并原 PR。 |
| [#143](https://github.com/davidfowl/BedrockFramework/pull/143) Variable Size Length Fielded Protocol | Experimental（协议） | **Experimental 协议可采用；已修改后移植。**加入最大 payload 配置、负数/超限拒绝、long 帧长计算、writer 长度一致性校验及分段/异常长度测试。未照搬示例和 benchmark 项目。 | Experimental 实现已移植到本地提交 af0e6ab；原 PR 未合并，关联 Issue #132。 |
| [#142](https://github.com/davidfowl/BedrockFramework/pull/142) LoggingStream 优化 | Core | **修改后再考虑合并，当前不采纳。**LoggingStream.Log 从 pool 获取两个 StringBuilder，但仅在正常末尾 Return，没有 finally；格式化/日志异常会漏还。LoggingStream 还从 internal 改为 public 并新增必须传入 ObjectPool 的构造参数，改变 API 可见性/用法；没有 benchmark 结论或新增测试证明该改动收益和行为。 | 未合并；已检查当前完整 diff。 |
| [#141](https://github.com/davidfowl/BedrockFramework/pull/141) 客户端示例菜单 UX | 样例（客户端） | **可移植；已适配。**选择样例后重新显示菜单并纠正文案；输出重定向时不清屏。 | 已适配并构建通过；b4f6cb1。未合并原 PR。 |
| [#140](https://github.com/davidfowl/BedrockFramework/pull/140) Protocol cancel/complete API | Core | **修改后再考虑合并。**CancelPendingRead 在 PipeReader 尚未返回 canceled ReadResult 前就设置包装器 `_isCanceled`，可能污染结果；CompleteAsync 未标记 wrapper/底层完成，重复调用会重复 Complete。Writer Complete 没有串行化到其写锁内、也未记录完成状态；PR 未附测试。需先确定 Dispose 是否拥有底层 Pipe、complete/cancel 并发和幂等语义。 | 未合并；已检查完整代码差异，等待语义设计和测试。 |
| [#136](https://github.com/davidfowl/BedrockFramework/pull/136) UDP client sample | 样例（UDP） | **不合并为现有 transport。**它添加独立 UDP 示例，不提供完整 datagram connection abstraction，不能解决 #83 的抽象需求。 | 未合并。 |
| [#130](https://github.com/davidfowl/BedrockFramework/pull/130) 自定义协议断开示例 | Core + 样例 | **样例可适配；已移植断开示例。**`c` 调用 Abort，EOF 正常结束，reader/writer await using 释放；未照搬 PR 增加的 CompleteAsync/Cancel API，其状态和重复调用语义仍需单独审查。 | 部分适配到本地提交 2711f77；原 PR 未合并，关联 #127。 |
| [#128](https://github.com/davidfowl/BedrockFramework/pull/128) 修正连接端点日志 | 样例（客户端） | **可直接合并其语义，需适配当前样例文件。**四处把客户端本地端点改为服务器 RemoteEndPoint。 | 已适配；d213741。 |
| [#126](https://github.com/davidfowl/BedrockFramework/pull/126) 释放示例 LoggerFactory | 样例（客户端） | **可直接合并其语义，需适配当前样例文件。**仅释放 sample 自建工厂，不 dispose 由 DI provider 所有的工厂。 | 已适配；4cc3b2e。 |
| [#102](https://github.com/davidfowl/BedrockFramework/pull/102) Memcached semaphore 清理 | Experimental（Memcached） | **可直接移植核心调整。**在命令执行入口统一获取锁，避免请求构造失败后锁未释放；没有合入其它格式化改动。 | 已移植；79ccc61。 |
| [#73](https://github.com/davidfowl/BedrockFramework/pull/73) WIP WebSocket protocol | Experimental（WebSocket） | **不合并。**PR 自述关闭握手、UTF-8 验证和完整测试未完成；被新 PR #177 的方案取代，后者仍需审查。 | 未合并。 |

结论：已在本地参考/移植 #102、#126、#128、#130、#141、#143、#148、#154、#160、#166；历史 PR #176 也只移植了部分修复；PR #177 已直接合并到本地分支。其余条目按上表修改、拆分、验证或暂不合并。

## PR 处理结论汇总

- 已单独移植并注明来源的 PR：#102、#126、#128、#130、#141、#143、#148、#154、#160、#166；已关闭的 #176 局部移植；#177 已直接合并到本地提交 0fca63f。上游未评论、关闭或推送改动。
- 需改动或拆分后再考虑：#140、#159；PR #130 新增的 protocol complete/cancel API 暂不采纳，需单独确定状态与并发语义。
- 无需合并或不应合并：#73、#136、#142、#149、#158；#148 的目标已本地适配，无需合并其旧实现。

## 审查覆盖范围与待补证

- Issue 清单：当前 46 个 open Issue 的标题和正文已从 GitHub API 获取并逐项分类；未逐一复核所有讨论串。仅有截图的 #167 和依赖旧 gist/运行环境的 #79 等，明确标为信息不足或未复现；#67 已检查原 issue 讨论但未重放 gist。
- PR 清单：当前 18 个 open PR 均已获取 head/base 元数据和变更范围；对重点候选检查了实际 diff。PR #177 已在本地合并并验证测试，但尚未逐行完成完整安全审查，Autobahn 也未重跑；不要把本地合入等同上游 PR 已合并或互操作认证完成。
- PR #177 在临时 worktree 合入当前 main 后实际构建成功，net8.0 与 net9.0 的测试各 429/429 通过；Autobahn 报告未独立重跑。
- Issue #58/#67/#79/#132/#147/#150 的改动后完整测试通过：net8.0 和 net9.0 均为 439/439。#67 新增逐字节分段的 HTTP/1 request/response 用例；#79 新增 TCP echo 半关闭用例；#132 的 framing 边界和 #147 的多轮 Server 生命周期用例均包含在此结果中；现有编译警告仍存在。
- PR #141 适配后的 ClientApplication 项目构建通过，net8.0/net9.0 均无错误；仓库既存 warning 仍存在。
- PR #130 自定义协议客户端样例适配后 ClientApplication 构建通过，net8.0/net9.0 均无错误。
- 原 main 基线测试各 219/219 通过。SDK 9.0.100 已可用；恢复包时使用临时 NuGet 配置绕过用户配置的 PackageSourceMapping，未改仓库 NuGet 配置。
- 未在上游关闭、评论或推送任何改动。PR #177 是合并到本地分支；其他 PR 仅作参考或局部移植。
## 构建与验证记录

PR #177 本地合并及 Issue #58/#67/#79/#132/#147/#150 本地改动后的完整测试已通过；net8.0、net9.0 均为 439/439。#67 的旧 gist 和 #79 的原始 Kestrel 外壳尚未重放；编译仍有既存 warning；Autobahn 互操作结果未复跑。
