# 20261221-s2-guide 01 实施自检 第1轮
main 8df7aa24 Ember 0.35.2，沿用 handoff.md。仅改原未跟踪 Assets/Game/Module/WindwardFlow/WindpathSummit.cs，原件 before.cs.txt。AC1 复用 (12,6) 坐标，横冲窗口内变黄，错过 x13.4 后回左到 x7。AC2 使用描边直跳与斜向蹬墙箭头、接触条、蓝金平台、出口双箭头，提示依赖平台展开、Mid、门与高度。保留原碰撞和输入，未改场景。
Windward@b79fd5655be1b8df 6000.5.4f1 MCP refresh_unity scope scripts compile request，refresh_triggered false，导入次数未知。重载期间首次反射空结果，状态恢复 last_domain_reload_after_unix_ms 1797864921811，idle，反射 UpdateWallRoute 已载入，MVID 601e59a6-97f4-4991-8f00-dcd3c23b4c69，play/compile/update false，Console error 0，有菜单归属警告。FrameworkScene 编辑态。未做行为签收，AC1–3 实走与截图交 02，AC4 留 03。

## G01 第1轮返修
WindpathSummit.cs S2 进入和离开时通知 EUIGamePlayPage.cs 用户区，进入时仅清除默认操作文案，离开只恢复空文本，保存、死亡等通知保留。页面重新显示时按当前状态初始化，隐藏、关闭、释放均解绑。未改 UI 资源、受管块、其他关卡逻辑。原文件已在本次返修前备份为 page-before.txt 和 summit-before-g01.txt。
MCP scope scripts compile request，重载 1797865332558，MVID 50e756aa-89b2-472b-9f46-9129df9ceeb2，RefreshMovementHint 已载入，Console error 0。随后还原 UI 文件原 BOM 和 CRLF 并再次请求同范围编译。
最终重载 1797865384518，MVID 488c9a93-ca88-450b-a6e5-2686e9b065b0，RefreshMovementHint 已载入。FrameworkScene 编辑态 idle，未编译或更新，Console error 0。G01 行为交 02 定向复验。
