# 上下中央4格接口v7与网页消失平台编辑

用户授权：上下仍每模块5槽、每槽占位8格，单口只开放中央4格，两侧各2格保留；左右仍每模块3槽、单口7格。新版本7继承v6的42×24整数模块、边界/镜头/身份规则，仅上下口首尾各缩2。宽口仍单一连续Opening，跨度首尾各缩2（同模块2槽宽12），不能拆成两个4格独立口。版本0—6保持历史解释；已写回关卡/接口不批量迁移，不恢复旧地形或改已有图。

网页新设置的接口显式geometryVersion=7，未编辑的旧口仍按v6宽度显示，防止导出旧稿时静默改变玩法。旧上/下口可直接重新设置以采用中央4格，真实写回时须成对同步邻口/触发/平台与安全恢复。边槽序号和中点不变，底部双向平台及下行缝在实际4格口内计算。原宽口连续语义保持。

同时用户要求BrokenRoad原生消失平台可编辑。原生CollapsingPlatform2D有3个对象，宽2/3/3格，实体+站立/恢复净空探头、collapseDelay约0.6667/recoveryDelay2、离开即塌陷/允许恢复保留。网页以稳定对象ID/StableId绑定，仅允许整体移动，独立机关图层，显示真实静态范围；不复制或删除，不调整尺寸/时间/探头引用，不模拟消失动画。导出保留绑定供未来逐房写回移动原对象及子图形/探头，不能当普通地形重铺。

沿用windward-create-room、Unity MCP及机关技能，guard空、正确实例空闲、FrameworkScene clean。本轮不改任何关卡Scene/采用布局、不Play，不进行完整章节联调。C#修改后主动MCP编译并确认域重载/新程序集加载后读Console；只做几何与网页直接相关检查。备份.utmp/ports-mechanisms-20261103/before。

完成验证：主动MCP compile=request已完成，反射Version=7，Runtime MVID 1bd653c3-312e-455f-a2c8-aa1986d2bd19，非编译/更新、无编译失败，Console错误/警告0。Unity20项上下槽中央4格/旧v6仍8格、连续两槽12格和左右7格检查通过，证据evidence/ports-mechanisms-20261103/unity-v7.json。网页4项新增用例及26项直接相关既有用例通过；独立IAB设置Top/0后列表净宽4格，消失平台从x13移到14再撤销回13，另两平台不动，browser error0；截图centered-four.png/collapsing-platforms.png。33个Scene SHA全部保持。未模拟消失平台运行，不声称章节或真实通行已验收。

后续写回必须先加载mechanisms.json并enrichMechanismEditing，再validate/materialize。resolvedMechanisms为3个原生对象的整组移动意图，按objectId或stableId定位原对象，移动根Transform以带动实体/两个探头和子图形，禁止把该矩形铺成新Tile或复制机关。上下新接口从portEdits.geometryVersion=7读取，左右新增编辑保留v6语义以兼容现有7格口；总导出geometryVersion=7与portGeometryRevision是能力声明，不授权改文件内所有旧房。版本不匹配的上下配对必须逐口迁移并检查真实宽度/方向/支撑；本轮不迁移任何场景。
