> **历史用途与当前入口校正 · 2026-11-11**
> 本页包含11月4日实际发布闭环，早期“待最终补充”不再是待发布命令。当前维护源仍为RoomTerrainLabMiaoda；旧本机常驻服务不恢复。网页依赖/旧dist/日志已另行归档，线上实时状态本轮未查询，历史账号/发布授权不扩展到本次。
> 当前操作见[规范与操作入口](current-workflows.md)，阶段结论/待办见[历史对账](stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# Windward 网页迁移至飞书妙搭（2026-11-03）

用户明确授权迁移到妙搭、保留现有功能和数据、公开免登录、Unity 唯一基准。后续澄清：新飞书账号只用于创建/拥有/发布网页，本机 Git 提交继续原账号。

## 身份与应用

独立 CLI profile 为 `windward-miaoda`，已核对新账号 user identity、verified=true、tokenStatus=valid，应用配置 `cli_aa6341990378dd1a`，与旧配置不同。新建妙搭 full_stack 应用 `app_17hb7jtcyk3`，名称 Windward 关卡地形工作台。旧配置保留。

源码独立仓库位于 `docs/Tools/RoomTerrainLabMiaoda`，工作分支 `sprint/default`。初始化工具会自动提交脚手架；用户澄清后，仓库本地 user.name/user.email 已与原 Windward 根工作目录的 Git 配置逐项一致，后续迁移提交作者为 wuyu。未修改全局 Git 作者或 GitHub 登录，Unity 主仓库没有提交或推送。妙搭 Git 传输凭据使用对应应用账号，这是应用仓库的访问授权，不替换本机其他仓库身份。

初次 `+init` 的内部命令/Git helper 曾沿用旧活动 profile。按用户明确换账号指令将 CLI 活动 profile 切到新配置、刷新应用 Git 凭据后，官方初始化完成；没有换路、拼接 token 或跳过凭据门槛。

迁移提交 `70a6b7dc4831be99b022ea1096b3575ae6a8c6d6`，完整 pre-commit 通过，已推送到妙搭应用仓库。首轮 release `7703974919562955707`，最终状态和访问网址另记 evidence/miaoda-migration-20261103/site-release.json。

## 保留内容与基准

原编辑器保留在 `client/src/pages/terrain-studio/legacy`，通过平台 React 首页挂载；传输、URL、日志、文件签名与数据库改用实际 SDK。保持原生平台/机关绑定、逐层编辑、内部黑块、独立荆棘、底行死亡区、贴纸、整房恢复/复制、上下居中4格、消失平台移动、单向章节出口等既有功能和 JSON 协议。说明输入增加即时保存触发。

`data/rooms.json` 与原冻结文件字节相同，未重跑旧导出器；terrain-rules/mechanisms 与原最新目录字节相同。`data/unity-baseline.json` 为原五关已采用副本，snapshotId=`unity-1246a005ad05c84adc7b`，A/B/C/D/FirstStep 的 unitySceneSha256Current 再次逐一匹配当前磁盘 Scene。未写 Unity C#/asmdef/Scene、未 Play。

1896张原始 PNG 按 ZIP_STORED 打包到妙搭文件存储，原字节不改。应用存储路径 `/1880851530943628.zip`，bucket `bucket_aadk5h642i2bg`，4269663字节，SHA256=`a559fddaebfe020f19ad476c628943565e1ffd8beb5ff4737b89b4978768de76`。前端先通过 FileService 签名，下载并核对 SHA 和数量后转成 blob URL。图片未提交到 Git，也未用 base64 内联。

原 Sites 公开站点、代码、R2 数据和本机缓存/备份未删。未知的旧云端草稿链接仍留在原站，不自动枚举或采用；本次迁入明确已保存的五关基准及全部网页功能/素材。浏览器 localStorage/IndexedDB 不读、不写、不清。

## 草稿与公开访问

草稿表 `terrain_drafts` 独立存储未采用 JSON；基准随源码发布，完全没有公开写入 API。应用只暴露草稿 create/read/update 与固定素材包描述，不提供列出所有草稿、删除或 Unity 写回接口。通过对话明确交付房间、核对指纹/已采用SHA、备份、写回保存重开后，再手动发布基准。

原R2 ETag合同迁成数据库 version整数与原子条件UPDATE；过期版本返回412。草稿是公开工作材料，不作为保密存储；不能因为持有网页或草稿链接而改Unity基准。访客无DELETE策略。平台CSRF保持开启，前端使用axiosForBackend注入正确应用前缀及令牌。用户明确要求匿名编辑，草稿写接口因此不加登录要求。

DDL通过官方CLI预览后执行，仅在新应用建空表/策略；schema.ts通过官方生成器生成，未手写或修改类型兜底。真实API发现后端连接角色为dataloom_user，而不是初始假定的authenticated/anon成员，策略已按公开草稿用途对齐实际角色。未在运行时执行DDL。实际SDK读取的请求体参数为BODY_SIZE_LIMIT，已设dev/online；未修改受保护main.ts或View模块。

## 验证与环境问题

TypeScript客户端/服务端检查、生产server/client构建和完整pre-commit检查通过。Windows npm/npx .cmd不能被原提交脚本直接spawn，修正两处启动器在Windows调用对应Node入口，保留原argv和全部钩子；未使用no-verify。Git Bash沙箱命名对象失败后，通过批准的非沙箱执行正常完成钩子。

真实开发库API：POST201、GET200、条件PUT200、旧版本PUT412、坏UUID400、Unity基准写路由404；证据api-check.json。独立IAB实际下载并校验素材包、载入五关基准与33关库、保存完整编辑器草稿成功。后续本机SDK日志轮转因Windows文件锁EBUSY导致预览进程退出，记录为本机验证限制，不冒充生产验证。所有本机预览为临时QA，不恢复旧常驻服务。

待最终补充：同轮release finished/commit校对、public+require-login=false回读、线上匿名首屏及草稿保存/刷新回读截图。若线上链路失败必须继续修复，不以发布发起或is_published=true交付。


## 发布闭环（2026-11-04）

同轮 release 已返回 finished，commit_id 与迁移提交完全一致。正式网址 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 。已设置并回读 scope=All、require_login=false。独立 IAB 无登录页直接载入，完整素材 SHA/数量校验通过；匿名保存完整草稿成功，刷新后实际恢复测试说明。另打开不带 draft 参数的首页/房间，基准正常，机关页显示3个消失平台。线上截图 online.png；完整原生结果及校验见 site-release.json。平台日志上报出现一次网络错误，编辑/保存/回读均成功，不报告为业务接口失败。测试草稿仅用于验证，不采用到Unity。

Start-Lab.cmd 已仅指向此公开网址，不启动本机服务；原Sites与全部备份保留。后续维护以 RoomTerrainLabMiaoda 为当前网页源仓库，不再将旧Sites第16版当最新入口。新飞书账号用于应用归属与平台发布，原Git作者wuyu保持，Unity主仓库无提交推送。
