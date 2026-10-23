# S2 镜头参考调整与键盘人工验收

2026-10-18。用户反馈镜头参数不合适，授权参考 Mountain 做小幅修改；用户当前无 Xbox，先完成键盘测试，实机手柄仍为未验证。

来源只读：`Mountain/Assets/Prefab/Temp/CM vcam1.prefab`、`CM vcam Static.prefab` 及已解析三关 34 个 CameraCheck。34 个实例的有效 OrthographicSize 均为 11.25；原跟随预设 FollowOffset=(0,0,-10)，位置阻尼 XYZ=1。静态/跟随归属明细见 `evidence/s2-camera-original-reference.json`。原三关多数为区域固定镜头；本轮没有将其直接套为白盒固定镜头，也不创建安全区或提前签收 S4 相机业务。

通过 Unity EditorSceneManager/Undo 正式编辑并保存以下项目自有场景：
- `Assets/Game/Development/Windward/WindwardFlagWhitebox.unity`
- `Assets/Game/Development/Windward/WindwardFlagRoute.unity`

仅改变 OrthographicSize 6→11.25、FollowOffset.y 1→0；位置阻尼 (1,1,1)、跟随目标装配、CM3 冲量监听器不变。修改前场景备份在 `.utmp/s2-camera-before/`，白盒文本差异仅这两个字段。未修改 S1、模板、框架、PackageCache 或 Mountain。

已重新经正式入口进入 S2 白盒，Brain 实际活动镜头 WindwardCamera，输出 Camera 为 orthographic=true / orthographicSize=11.25。实际截图 `evidence/s2-camera-original-framing.png` 已查看：角色处于画面中央附近，上方平台及右侧缺口可见。此为静态取景与实际输出参数验证，不替代移动/跳跃时的人工观感，也不是构建验证。

本次无 C# 改动，不需要新增编译步骤。查询组件时首次 JsonUtility 对引擎类型序列化不支持，随后改用 EditorJsonUtility；属于只读诊断调用错误，没有改变场景。当前白盒沿用名为 Xbox Manual 的通用人工入口，它不要求手柄，物理键盘可直接使用；历史带 xbox 名称的被动日志不算 Xbox 实测。

键盘：A/D 或左右方向键移动；Space 或 K 跳跃；J 挥旗。请在 Game 前台先左右移动和跳跃确认取景，再左右地面/空中挥旗，检查画面、反冲与旗布声；地面 J 后约 0.15 秒按 Space 可尝试旗跳。长按 J 不应连发，落稳并等风消失再按可重新挥旗。不要把这次人手测试记录为合成输入结果。若掉出白盒，报告即可，不据此判定 S4 复活链。

S2 总门槛未签收；当前自动表现 46 项为镜头调整前报告，不声称本次重复运行。用户确认键盘观感/听感后继续核对 S2 剩余出口；Xbox 留待有设备时补验。

工具限制：最终 Console 检查出现 PlayerLoop recursive 错误，详细栈定位到 `LocalPackages/com.coplaydev.unity-mcp/Runtime/Helpers/ScreenshotUtility.cs:196` 的 CaptureCompositedAfterFrame，由本轮 MCP 截图命令触发。截图已返回且参数读取成功，但本轮不宣称 Console 无错误；不修改 MCP 包、不重复该截图操作。人工移动/跳跃观感仍待确认。
