# 上游 Issue / Pull Request 全量盘点

盘点日期：2026-12-02
上游仓库：[davidfowl/BedrockFramework](https://github.com/davidfowl/BedrockFramework)
本地仓库：`j1730/BedrockFramework`，分支 `main`
清单基数：上游页面显示 46 个 open issues、18 个 open pull requests。GitHub 列表/API 在本次环境中有部分页面无法读取；以下区分“正文/讨论已读”和“仅清单标题筛查”，不把标题筛查说成完整技术审查。条目状态可能在盘点后变化。

## 处理状态索引：已处理的 Issue 和 PR

| 参考 | 处理 | 说明 |
| --- | --- | --- |
| [Issue #173](https://github.com/davidfowl/BedrockFramework/issues/173) | 部分修复 | 示例长度前缀协议拒绝负长度及超过上限的长度；默认上限 1 MiB。提交 `0f37a9e`。 |
| [PR #176](https://github.com/davidfowl/BedrockFramework/pull/176) | 移植部分修复，未合并 PR | 为 `MemoryEndPoint` 补 ordinal 相等语义，并将取消令牌传给 Socket connect；未拆分 transports 包。提交 `b45faf0`。 |
| [PR #160](https://github.com/davidfowl/BedrockFramework/pull/160) | 部分修复，未合并 PR | 已释放的 `ProtocolWriter` 写入时抛出 `ObjectDisposedException`。提交 `92d059e`。 |
| [PR #154](https://github.com/davidfowl/BedrockFramework/pull/154) | 参考并适配，未合并原 PR | HTTP/1 reader 接受 relative/absolute request-target；采用 `UriKind.RelativeOrAbsolute`，未照搬首字符判断。提交 `4cf03f1`。 |
| [PR #166](https://github.com/davidfowl/BedrockFramework/pull/166) | 移植单行修复，未合并原 PR | ProtocolReader 仅在缓存非空时调用 message parser。提交 `aa89f0b`。 |
| [PR #102](https://github.com/davidfowl/BedrockFramework/pull/102) | 参考并移植锁修复，未合并原 PR | Memcached 命令在完成 key 编码/请求构造后获取 Semaphore，避免构造异常遗留锁。提交 `79ccc61`。 |

Issue #173 为部分处理；其余改动来自对应 PR 的参考或部分移植。以上代码改动均独立提交，提交信息注明对应来源。没有直接合并任何上游 PR，也没有在上游仓库关闭、评论或推送改动。其余已审查但未采纳的条目不代表已处理。

## 46 个开放 Issue

证据标记：**正文已读**表示本次读取了 GitHub 正文/可见讨论并检查相关代码；**标题筛查**表示只拿到列表/索引元数据，技术结论仍需重新读取原 issue 后确认。

| Issue | 标题 / 当前判断 | 证据 |
| --- | --- | --- |
| [#173](https://github.com/davidfowl/BedrockFramework/issues/173) | LengthPrefixedProtocol 非协议消息；已做有限防护。长度前缀无同步字节时不能通用自动重同步。 | 正文已读；已处理 |
| [#172](https://github.com/davidfowl/BedrockFramework/issues/172) | 独立 transports 包；关联 #176。需要包边界及 API 迁移决策。 | 正文已读；关联 PR 已查看 |
| [#170](https://github.com/davidfowl/BedrockFramework/issues/170) | HTTP/1 同连接并发请求导致 Pipe 并发读；单纯加锁无法解决响应体交错，需客户端请求队列/复用设计。 | 正文已读 |
| [#167](https://github.com/davidfowl/BedrockFramework/issues/167) | HubProtocol 缺少 invocationBinder 用法；需核对具体 SignalR 版本/API 及示例。 | 标题筛查 |
| [#162](https://github.com/davidfowl/BedrockFramework/issues/162) | DuplexPipeStream/Adapter 可访问性；当前实现为内部基础设施。是否公开涉及 API 承诺。 | 标题筛查；代码符号已核对 |
| [#161](https://github.com/davidfowl/BedrockFramework/issues/161) | MIDI realtime 消息可插入其他消息；解析器可能需协议级状态机/多消息输出契约。 | 正文已读 |
| [#156](https://github.com/davidfowl/BedrockFramework/issues/156) | SSL cipher suite 不匹配；描述倾向于应用端 TLS 配置兼容问题，需用户环境复现。 | 正文已读 |
| [#155](https://github.com/davidfowl/BedrockFramework/issues/155) | 测试时创建 user/role；看起来是身份/测试应用需求，需正文确认与本库关联。 | 标题筛查 |
| [#150](https://github.com/davidfowl/BedrockFramework/issues/150) | Disposable issues；需正文和复现细节。 | 标题筛查 |
| [#147](https://github.com/davidfowl/BedrockFramework/issues/147) | Server Start/Stop 重启异常；本地 Server 持有一次性 timer 且绑定列表会累积，重启生命周期值得专项复现。 | 标题筛查；代码结构已核对 |
| [#138](https://github.com/davidfowl/BedrockFramework/issues/138) | WebSocket payload >125 字节关闭；帧写入器已有扩展长度字段实现，但 issue 的 `ClientWebSocket` 复现尚未验证。 | 正文已读；未复现 |
| [#132](https://github.com/davidfowl/BedrockFramework/issues/132) | Variable-length length-prefixed protocol；仓库已有长度前缀样例，但需比对其编码格式是否满足该需求。 | 标题筛查 |
| [#127](https://github.com/davidfowl/BedrockFramework/issues/127) | 如何主动断开连接；可用 `ConnectionContext.Abort`/Dispose；优雅关闭需由协议定义。 | 正文已读 |
| [#113](https://github.com/davidfowl/BedrockFramework/issues/113) | Hardened stateless cookies；属于应用层安全/身份功能，和通用传输核心边界不清。 | 正文部分可读 |
| [#110](https://github.com/davidfowl/BedrockFramework/issues/110) | 重连逻辑应放哪层；倾向客户端/协议策略，不宜由通用 Socket transport 隐式重连。 | 正文已读 |
| [#109](https://github.com/davidfowl/BedrockFramework/issues/109) | 与其他连接通信；需正文确认是否询问示例中的连接注册/广播模式。 | 标题筛查 |
| [#105](https://github.com/davidfowl/BedrockFramework/issues/105) | 项目状态/未来方向咨询，不是可直接提交的缺陷修复。 | 正文已读 |
| [#104](https://github.com/davidfowl/BedrockFramework/issues/104) | TLS RFC6066 max_fragment_length 支持；当前基于 SslStream，需确认平台 API 能否暴露该协商扩展。 | 正文已读 |
| [#97](https://github.com/davidfowl/BedrockFramework/issues/97) | 缺少 System.IO.Pipelines 引用；当前项目已显式引用 Pipelines 包/ASP.NET Core framework reference，旧环境问题很可能已解决。 | 正文已读；项目文件已核对 |
| [#95](https://github.com/davidfowl/BedrockFramework/issues/95) | StartTLS；现有 TLS middleware 在连接建立时握手，不支持协议内升级；需设计安全升级 API。 | 正文已读 |
| [#94](https://github.com/davidfowl/BedrockFramework/issues/94) | NATS/公开 transport 组件；Socket transport 当前已公开，协议本身属于示例/上层实现。 | 正文已读 |
| [#93](https://github.com/davidfowl/BedrockFramework/issues/93) | 文章/链接分享，无待修复代码事项。 | 正文已读 |
| [#92](https://github.com/davidfowl/BedrockFramework/issues/92) | 大量客户端断开时异常及性能；服务端已有若干 socket reset/abort 抑制，但原始负载下未复现/测量。 | 正文已读；代码部分核对 |
| [#91](https://github.com/davidfowl/BedrockFramework/issues/91) | TCP 粘包/拆包；由消息协议 framing 处理，仓库提供 `IMessageReader` 和长度前缀样例。 | 正文已读 |
| [#89](https://github.com/davidfowl/BedrockFramework/issues/89) | 旧 issue；本次仅获得清单标题，需后续访问正文确认。 | 标题筛查 |
| [#88](https://github.com/davidfowl/BedrockFramework/issues/88) | QUIC support；当前未发现 QUIC transport，需评估目标框架及 QUIC API 生命周期。 | 标题筛查；代码搜索 |
| [#86](https://github.com/davidfowl/BedrockFramework/issues/86) | SerialPort transport；当前无串口 transport，需确认受众和抽象适配方式。 | 标题筛查；代码搜索 |
| [#85](https://github.com/davidfowl/BedrockFramework/issues/85) | custom protocol 收发字节统计；可从连接/日志 middleware 做观测，但没有确认对应 API 需求细节。 | 标题筛查 |
| [#83](https://github.com/davidfowl/BedrockFramework/issues/83) | UDP transport；维护者讨论指出现有 `ConnectionContext` 是 stream 语义，UDP 需要面向 datagram 的独立抽象。 | 正文/讨论已读 |
| [#79](https://github.com/davidfowl/BedrockFramework/issues/79) | BR Client `PipeCompletion.ThrowLatchedException`；需结合 #128/#126 及客户端异常语义继续核实。 | 标题筛查 |
| [#77](https://github.com/davidfowl/BedrockFramework/issues/77) | TechEmpower Bedrock HTTP entry；基准登记/维护事项，不是核心库缺陷。 | 标题筛查 |
| [#69](https://github.com/davidfowl/BedrockFramework/issues/69) | `IMessageReader<T>` 增加 `SequenceReader<byte>` overload；当前正式接口仅接收 `ReadOnlySequence<byte>`，可作为 API/性能提案评估。 | 标题筛查；接口已核对 |
| [#67](https://github.com/davidfowl/BedrockFramework/issues/67) | Http1 Reader 问题；当前 HTTP/1 reader 已存在，但无正文无法确认具体缺陷是否仍在。 | 标题筛查 |
| [#62](https://github.com/davidfowl/BedrockFramework/issues/62) | ConnectAsync 出现未观察到的任务异常；需查看原始异常栈并核对现行连接生命周期。 | 标题筛查 |
| [#61](https://github.com/davidfowl/BedrockFramework/issues/61) | 启用 Nullable Reference Types；当前项目 nullable 设置待核（不据标题认定未启用）。 | 标题筛查 |
| [#60](https://github.com/davidfowl/BedrockFramework/issues/60) | 客户端连接配置（NoDelay/超时）；当前连接取消令牌已转发，可由调用方取消控制超时；NoDelay 尚无明显配置选项。 | 正文已读；代码已核对 |
| [#58](https://github.com/davidfowl/BedrockFramework/issues/58) | 客户端连接配置；同 #60，需确认具体参数范围，避免重复实现。 | 正文已读 |
| [#49](https://github.com/davidfowl/BedrockFramework/issues/49) | OpenSSL TLS；当前 TLS 基于 .NET `SslStream`，独立 OpenSSL 后端属于平台/架构扩展。 | 标题筛查 |
| [#44](https://github.com/davidfowl/BedrockFramework/issues/44) | HTTP/2 方向；仓库有 Experimental HTTP/2 实现，状态和互操作性尚需逐项验证。 | 标题筛查；代码搜索 |
| [#42](https://github.com/davidfowl/BedrockFramework/issues/42) | HTTP/1.x IMessageReader/Writer；Experimental 目录已有 HTTP/1 reader/writer，可能已部分实现。 | 标题筛查；代码搜索 |
| [#41](https://github.com/davidfowl/BedrockFramework/issues/41) | Connection Pooling；Experimental 已有 pooling 实现，成熟度及缺失能力待核。 | 标题筛查；代码搜索 |
| [#40](https://github.com/davidfowl/BedrockFramework/issues/40) | Named pipe transport；当前 Experimental 已有 NamedPipe factory/listener。 | 标题筛查；代码搜索 |
| [#38](https://github.com/davidfowl/BedrockFramework/issues/38) | code style/editorconfig；仓库当前有 `.editorconfig`，需确认原 issue 的具体规则是否覆盖。 | 标题筛查；文件存在 |
| [#35](https://github.com/davidfowl/BedrockFramework/issues/35) | ProtocolReader 性能；已有 benchmark 项目，是否仍有可测退化需基准比较。 | 标题筛查 |
| [#20](https://github.com/davidfowl/BedrockFramework/issues/20) | ProtocolReader 性能（列表索引标题）；与 #35 主题接近，需原文确认是否重复/关联。 | 标题筛查 |
| [#19](https://github.com/davidfowl/BedrockFramework/issues/19) | 统一 server/client socket transport；当前共用 socket sender/receiver 基础设施，但 factory/listener 仍分开。 | 标题筛查；代码结构已核对 |

## 18 个开放 Pull Request

PR 的“已看”级别特指 diff/提交内容可读；只读到 PR 标题或提交页的，不视为完成代码审查。

| PR | 标题 / 本地判断 | 证据 |
| --- | --- | --- |
| [#176](https://github.com/davidfowl/BedrockFramework/pull/176) | 抽出 transports 独立包；整项未合并，仅移植两项独立修复。页面显示 2026-10-19 已关闭，索引状态可能滞后。 | PR 页面已读；本地部分移植 |
| [#166](https://github.com/davidfowl/BedrockFramework/pull/166) | 有缓冲数据时才调用 parser；已移植单行空 buffer guard，避免空输入触发解析器。提交 `aa89f0b`。 | diff 已读；修复已移植，未合并整个 PR |
| [#160](https://github.com/davidfowl/BedrockFramework/pull/160) | Protocol 层小改进；移植释放后写入应抛异常，其他优化/benchmark 未采纳。 | PR 页面已读；部分移植 |
| [#159](https://github.com/davidfowl/BedrockFramework/pull/159) | 运行中的 Server 动态增删 listener；当前 builder 只在 Build 前收集 bindings，Server 无运行时增删 API。 | 标题 + 本地代码筛查 |
| [#158](https://github.com/davidfowl/BedrockFramework/pull/158) | 更新 Nerdbank.GitVersioning 支持 arm64；构建依赖改动，未合并。 | 标题筛查 |
| [#154](https://github.com/davidfowl/BedrockFramework/pull/154) | 将 URI 按 relative 处理前先验证；已按 `UriKind.RelativeOrAbsolute` 修复 absolute-form 请求目标，未直接合并 PR。提交 `4cf03f1`。 | diff 已读；已适配修复 |
| [#149](https://github.com/davidfowl/BedrockFramework/pull/149) | 添加 comparison type；缺 diff，无法评估 API/兼容性。 | 标题筛查 |
| [#148](https://github.com/davidfowl/BedrockFramework/pull/148) | 旧实现中仅重建 `TimerAwaitable`；当前是 readonly `PeriodicTimer`，且 `_shutdownTcs`、listener 列表也不能重置。其补丁不能修复当前 Server 重启，需按当前生命周期另行设计。 | diff 已读；不适用当前基线 |
| [#143](https://github.com/davidfowl/BedrockFramework/pull/143) | Variable Size Length Fielded Protocol；需确认格式、边界检查和与 #132/#173 的关系。 | 标题筛查 |
| [#142](https://github.com/davidfowl/BedrockFramework/pull/142) | 对 LoggingStream 使用 StringBuilder pool 并公开类型；`Log` 未用 `try/finally` 归还对象，且公开 API/新增依赖不必要，暂不采纳。 | diff 已读；不合并 |
| [#141](https://github.com/davidfowl/BedrockFramework/pull/141) | 客户端 app UX；示例/UI 改动，需 diff 才能判断是否仍适用。 | 标题筛查 |
| [#140](https://github.com/davidfowl/BedrockFramework/pull/140) | Add cancel and complete；需区分 PipeReader cancellation 与连接生命周期的完成语义。 | 标题筛查 |
| [#136](https://github.com/davidfowl/BedrockFramework/pull/136) | UDP client；与 #83 的 stream/datagram 抽象不匹配风险相同，不应直接并入现有 `ConnectionContext` 语义。 | 标题筛查；关联 issue 讨论已读 |
| [#130](https://github.com/davidfowl/BedrockFramework/pull/130) | 自定义 protocol 更新；与 #127 断开连接用法相关，缺 diff 无法确认具体修改。 | 标题筛查 |
| [#128](https://github.com/davidfowl/BedrockFramework/pull/128) | 修复 connection messages；可能关联 #79 客户端完成/异常路径，需 diff 和测试。 | 标题筛查 |
| [#126](https://github.com/davidfowl/BedrockFramework/pull/126) | Dispose LoggerFactory；当前服务从 provider 获取 ILoggerFactory，所有权/释放责任需检查注册生命周期及 diff。 | 标题 + 本地代码筛查 |
| [#102](https://github.com/davidfowl/BedrockFramework/pull/102) | 将 Semaphore 获取放入命令执行路径，避免构建请求抛异常后锁永久占用；已移植锁生命周期修复，未合并其余清理。提交 `79ccc61`。 | diff 已读；修复已移植 |
| [#73](https://github.com/davidfowl/BedrockFramework/pull/73) | WIP WebSocket protocol 初始实现；当前 Experimental 已有 WebSocket protocol 与 frame 实现，需 diff 对照差异。 | 标题 + 本地代码筛查 |

## 已读取 PR diff 后的处理建议

| PR | 判断 | 依据 |
| --- | --- | --- |
| #102 | **可参考，已移植关键修复** | 锁获取从参数编码之前移到统一执行入口，确保编码/构造请求失败不遗留 semaphore。 |
| #154 | **可参考，已按更完整规则修复** | 原 PR 只用首字节 `/` 区分相对与绝对 URI；本地用 `RelativeOrAbsolute` 接受两种 request-target。 |
| #166 | **可参考，已移植单行修复** | parser 仅在缓存 buffer 非空时调用。 |
| #148 | **不直接合并** | 补丁针对旧 `TimerAwaitable`；当前实现为 `PeriodicTimer`，重启还受一次性 shutdown TCS 和 listener 生命周期影响。Issue #147 仍需针对现实现另行修复。 |
| #159 | **不直接合并** | 约 276 行改动、引入 endpoint 去重与运行时 listener API；新增和停止 listener 的锁/取消/关闭语义需重新设计，且代码基线落后。可参考其 API 需求及测试场景。 |
| #143 | **暂不合并** | 新 framing parser 对 peer 提供的 payload length 缺少非负、最大长度及溢出校验；只含基本读写测试，需先补协议约束和防御性解析。 |
| #142 | **不合并** | StringBuilder 归还未受 `finally` 保护，且把内部 LoggingStream 改成 public 并新增对象池依赖，性能收益也未由可比基准证明。 |
| #136 | **不合并** | UDP server/client 示例绕过 stream connection 抽象，不构成与现有 API 一致的 datagram transport；和 #83 的抽象边界问题相同。 |
| #126 | **不合并** | 示例级 Dispose 改动不足以证明框架可 Dispose 从 DI provider 获取的 logger factory；通常所有权属于容器。 |
| #149 | **不直接合并** | 对 Host 字符串指定 Ordinal 比较没有带来行为改变（string 默认相等已是 ordinal），并夹带编辑器配置及 solution 改动。 |
| #158 | **无需采纳该版本** | PR 只把 Nerdbank.GitVersioning 升至 3.5.119；本地已是 3.6.146。 |
| #160 | **部分移植** | 采用释放后写入抛异常行为；其余大规模 ProtocolWriter 重写与 benchmark/tests 未直接合并。 |
| #176 | **部分移植，不合并拆包** | 移植 endpoint equality 和 socket cancellation；完整拆分会移动大量文件、改变包/API 边界。 |
| #73 | **不合并** | 初始 WebSocket protocol 代码体量大且当前已有不同实现；必须做协议一致性、控制帧、关闭握手和互操作测试。 |
| #130、#128、#141 | **仅可参考示例** | 修改集中在客户端示例菜单、连接日志、取消/断开流程；与核心功能修复关系有限，部分示例生命周期写法需清理后才能采用。 |

其余 PR（#140 等）已拉取提交引用并看过变更范围；因改动依赖具体调用约定、缺少足够测试或与当前 API 不相符，当前不建议直接合并。#141/#130/#128 的建议仅针对示例，不代表逐项验证运行行为。

## 审查覆盖范围与待补证

- 清单覆盖：46/46 issues、18/18 PRs 均有编号和初步分类；其中部分历史 issue 及 PR diff 在本次环境不可读。
- 深度覆盖：18 个 PR 的提交引用现已拉取并对变更范围完成筛查；少数 PR 仍未逐文件逐行审阅。Issue 表中的“标题筛查”项仍需读取正文/讨论后，才能确认用户场景和关闭条件。
- 对可见的当前代码进行了静态对照；没有为每项运行复现或测试，不把静态判断表述成验证结论。
- 本次未在上游关闭、评论或合并任何条目。本地没有直接合并上游 PR；相关修复作为独立本地提交，并在提交信息注明参考 PR。

## 构建与验证记录

未运行测试。前一轮尝试 `dotnet build BedrockFramework.sln --no-restore` 时，仓库要求 SDK 9.0.100，而环境只有 SDK 11.0.100，构建未启动。当前审查新增的是文档，不据此声称代码验证通过。
