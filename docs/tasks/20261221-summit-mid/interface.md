WindpathSummit 原组件放外框左下角 scale=1，room="S4"/"S5"/"S6"，默认检查点=windpath.s4 等，roomId 走自动生成。全部 runway 必有 SpriteRenderer 方块同 S2 用于箭头，landing 金台 BoxCollider2D，gate 右出口实体挡板 GameObject (S6 可空)，returnPath 回程实体平台父物件 GameObject，回程或达标落金台开启。returnEntry Rect 本地 x>=34，S6 x>=75。全用 C4 RidgeLayout 坐标，脚底=台面，环和箭头运行自动绘制，02 负责气流纹、旗、地形、死亡区和回程。
S4 runway=起台，landing=金台，均无需中存。双环(18,13)(29,12)。死亡线 y7.5 避开回程与出入口。
S5 runway=中台含子 WindwardCheckpoint windpath.s5.mid，sideSpring 和 upSpring 各绑真实 WindwardMushroom，按 WindpathTrial.Layout.Spring room25 参数。死亡线勿碰斜菇。
S6 runway=蓝1，secondBank=蓝2，子 WindwardCheckpoint 分别 windpath.s6.mid 与 windpath.s6.second，均为带SpriteRenderer的BoxCollider2D。landing 金台，其他地形常实。上下环、气流完全沿用 RidgeLayout，S6不锁台。回程可从右起靠上行走，避免下沉风。入口通向高台。
S3 原场景无死亡槽，底部实体 y2。右侧 gate 请放 x38.5，勿挡金台左端正常落脚，既有代码落金台开门，右侧重入 returnEntry 需覆盖 x>=34 开门并实化中台与金台。S4 默认检查点必须 windpath.s4。
