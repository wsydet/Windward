每房沿用 WindpathSummit，transform 置外框左下角，room=S7/S8/S9/S10，runway 必须带 SpriteRenderer 的 BoxCollider2D。入口检查点 windpath.s7 至 windpath.s10。所有房都用 S6 profile，S8 加墙跳滑墙。按 WindpathTrial.Crest.cs 坐标布景，箭头由运行时生成。所有风纹、雪刺、峰旗、叶轮等外观由场景提供。
S7 runway 左台，landing 右台。自动检查点在(9,5)，左右均铺低口支撑，右侧回程可用 returnPath (GameObject 返程桥，默认隐藏)，returnEntry 设 x≥34。危险只判 x11–33，按C5。
S8 runway=井底右台，secondBank=中台，shoulder=井肩，landing=顶台，四者均为单向BoxCollider2D带SpriteRenderer，子检查点按序 windpath.s8.1 至 .4。leftFace 真实墙体，upSpring 同S5向上菇，roof (GameObject 包含收伞井顶刺和风纹)，jet (GameObject 喷流风纹)，wheel (SpriteRenderer 叶轮)，returnEntry 设 y≥40 且覆盖回程落点。返程 returnPath 从顶直接向左下滑到底口的安全通路，运行时回程激活并免跌落。运行时生成环、箭头并判风、刺和轮，雪菇随第三存点激活。顶口建议 gate 实墙在 y45–46 挡跳，第四存点开启。
S9 runway 即底口单向木台，使用真实主动下穿能力或项目已有入口机制。底台与保护边勿双叠，返程需离开中央 x18.5~23.5 后才可主动下穿。
S10 runway=左台，运行时按C5坐标自动结算，无需另挂终点。
S9运行时离开中央后允许在木台按下方向键开盖，临时关闭runway。仅单层木台，不要叠第二层，不要求下穿能力。S8 顶台恢复点不要落在returnEntry里面，建议returnEntry y>=43。S8 jet/wheel/roof 均仅外观，角色判定由代码执行。
