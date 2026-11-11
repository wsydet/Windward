# 网页原版瓦片吸管（2026-11-04）

用户要求直接从左侧原版取样，在右侧以手动外观铺设，减少查找素材并保持原美术风格。

## 行为

- 工具栏新增“吸管”，快捷键 I；左侧取样后自动回到画笔，右侧直接铺设。右侧也可取样。
- 只在当前可编辑且显示的图层取样，重叠时取该范围中排序最高的瓦片。空白、隐藏层、碰撞、危险、拾取物和原生平台/机关不会被误当普通瓦片。
- 主体自动切到对应规则材质和“手动指定外观”，保留 terrainFill=manual、terrainTile 及材质信息；沿用主体单格替换和自动碰撞配对。
- 背景和装饰切到对应类型/排序图层；已登记组合装饰按完整物件放置，告示牌不会因吸取其中一片而拆开放置。
- 吸取本身不修改布局、不写浏览器存储、不创建云端草稿、不写 Unity。

## 验证及边界

- 12 项取样检查通过：编辑层、显隐、排序、坐标边界、手动材质、组合装饰及原生身份隔离。
- 既有 9 项手动外观检查通过，包括 JSON 往返、256 种邻域、复制移动和主体/碰撞单格配对。
- 本地实际点击：BrokenRoad 左侧主体黑块 → 森林地形 1 / forest2 194 / 手动指定外观 → 右侧铺设成功 → 撤销恢复，无云端保存。
- npm run precommit、提交钩子和 Vite production build 通过；构建保留既有 chunk 体积提示。
- 本轮仅修改妙搭网页源码，没有 Unity C#/asmdef/Scene/资产改动。Unity 唯一基准仍为 unity-1378c1d2307b2c5e421b；冻结 rooms.json、原浏览器缓存、备份和云端草稿未修改。

## 发布

独立网站仓库 docs/Tools/RoomTerrainLabMiaoda，提交 73f17cc4c79de0ea480a92ade00ee9a56ff03b77（作者沿用 wuyu），已推送 sprint/default。妙搭 app_17hb7jtcyk3，发布号 7704145495765716195；release-get 已确认 finished、commit_id 与本轮一致、error_logs 为空。

入口：https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 。保留公开免登录访问设置，未变更认证或权限。

线上新开独立验证页，BrokenRoad 加载完成后实际点击吸管及左侧主体，读到“手动外观 · forest2 · 194”和 terrain-fill=manual。未改线上布局或保存云端草稿。截图：[线上吸取结果](evidence/web-eyedropper-20261104/online.png)，[本地铺设撤销结果](evidence/web-eyedropper-20261104/local.png)。
