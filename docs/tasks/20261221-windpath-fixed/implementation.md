# AC1 实施自检 20261221-windpath-fixed

Windward main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2。仅从原工作区 WindwardRoomCameraPolicy.cs 删除缓存开口、SeamOffset 与管线末尾偏移，保留 Constrain、正式换房和 EaseInOut 0.5 秒。基线见 evidence/bBefore.cs，当前与 HEAD 无文本差异。没有改关卡、存档逻辑或其他业务代码。

Windward@b79fd5655be1b8df，MCP scripts compile=request，域重载后重连一次，MVID 1c081905 → d3442e73，SeamOffset 消失，编辑态空闲且 Console error 0。FreshF1 隔离试玩，重连一次，Ready 后聚焦 Game，evidence/bRun.csx 虚拟键盘从出生跑跳到 FA 再空返。evidence/bRun-200333113.csv 为物理步，.csv.frames 为主相机渲染。帧 512–1005 共494帧始终 (231,12.1875)，正交半高 11.8125。1006 首次切房并起动，1038 抵达 (263,36.1875)，1103 切回并起动，1136 回到原位。未过口亦可出现中心越屏，首段11帧。切换后角色中心上行5帧约80ms、下行6帧约92ms在屏外，含碰撞体短时完全越屏，不能保证始终可见。未发现长时离屏，保留原混合，不改触发或过渡时长。仅本次实走，不含其他路线与独验。

退出 Play 后恢复源码 UTF8 BOM，未变更行为，再次主动请求编译，见 evidence/bUnity.json。实际引擎导入次数未知。
最终重连一次，MVID bbcda66b-a560-4dbc-99cb-e1a8af121d9d，SeamOffset 不存在，编辑态 idle，Console error 0。交独验。
