# 集中回写现场接续 · 已发布并核对

权威回执：[handoff.md](handoff.md)、[room-receipts.json](room-receipts.json)、[publication-status.json](publication-status.json)。所有Unity位移均已执行，**禁止重放front.cs.txt、adopt-world.cs.txt、move-only.cs.txt或整组端口回写**。山顶十关经过落盘核对及重开，没有再次位移。K方案A完成，完整框无重叠。

Unity：27房候选内容/刚性移动；10/11接口同步；森林主图19房21边、山顶10房9边；29份Config和87份制作回执。37653格保存重开、353原生玩法组件身份参数、33检查点世界恢复字段核对通过。MVID27443ad5-bb9d-4099-b2a1-b9d6bbf13126已加载，Console errors=0，FrameworkScene干净。

网页：docs/Tools/RoomTerrainLabMiaoda，sprint/default，当前提交61c190d20550ad28a43fcf5a90d45ef8e0105418。最终release 7705421769889467586=finished，线上https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3，快照unity-fbcc8fc1af7a91eedc8b。实际Sprite网格UV裁片包1858PNG（含旧标识保留）已上传，真实path=/1881205953988681.zip。18个JSON内容、33房、30条边、7个实际房间视图、2个镜头报告和33房实际导出检查通过；published-browser-check.json/截图/导出已保存。

**凭据诊断已纠正**：本机两套既有飞书授权均有效，且有妙搭读写权限。此前token_missing/client_secret缺失来自沙箱隔离Windows凭据管理器；通过正常Windows用户凭据访问并显式使用`--profile windward-miaoda`后上传、发布成功。没有重新登录、切换默认profile或重建应用。历史失败见authorization-failure.json（已标记resolved）。

未执行Play或统一运行路线验收；蘑菇、上下行/回落、隐藏墙两态触发、死亡恢复、跨房加载/镜头、旗帜界面交互及结局过渡仍待该阶段。当前无K或授权导致的候选暂缓。Unity主仓库不提交/推送，旧素材、冻结rooms.json、用户草稿/缓存及16734份原备份保留。

本轮网页实际验证另发现并修复：Sprite.rect整图集但网格仅用局部UV时的越界绘制（含原生机关部件）、主体图层身份、连接房镜头报告空引用，以及导出顶层frame残留冻结源坐标。最终export的33框及42597项内容已严格对照通过，见published-export-check.json。初次网络超时/连接关闭为测试历史，最终使用独立无界面Chrome标准TCP完成实际页面核对，未修改用户浏览器和草稿。
