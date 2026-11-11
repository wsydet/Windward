# 出入口与保护边预览恢复（2026-11-05）

用户反馈网页出入口边框预览消失。检查发现guides开关和safetyGuideRects/portGroups数据均存在，但主画布没有调用普通接口和安全边轮廓绘制，只保留章节出口文字。

新增legacy/port-guides.mjs并在右侧主画布guides开关开启时绘制：保护带虚线轮廓、真实入口/出口/双向口矩形和标签。依据已有portRect与portGroups计算，不拆连续槽组，不显示closed槽，不依赖whiteFrame=true。所有绘制在地形之后进行，不生成地形或碰撞，不改草稿及端口数据。

定向核对覆盖关闭白盒墙仍可预览、连续两槽一个框、v7顶部4格净口、closed不画、输入对象不变及新增地形0。浏览器本机开/关截图通过，error0。前端typecheck、precommit和Vite生产构建通过。Unity六关当前SHA和unity-ba7ce0cce3a92d10c858快照保持；未访问Unity MCP或改场景，无C#/asmdef修改。

独立网页提交a1fe6c5已推送origin sprint/default，发布7704442899849825472已完成（finished），commit匹配且error_logs为空。独立线上页面核对BrokenRoad：保护边 / 接口开关开启可见保护边轮廓及Top/0、Left/2双向口，关闭后隐藏；浏览器error0，未保存云端草稿。线上证据为online-on.png和online-off.png。原网站、权限、旧云端草稿和缓存保持，不提交推送Unity主仓库。
