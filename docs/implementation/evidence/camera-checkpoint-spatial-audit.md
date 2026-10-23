# CameraCheck 与检查点静态范围审计

表格显示至小数点后 6 位，JSON 保留原计算精度。范围为 XY；包含边界接触。启用表示层级激活且碰撞组件开启，不证明实际运行触发。相机范围不代表安全区。

| 来源 ID | 类型 | 层级激活 | 世界位置 XY | 触发 min | 触发 max | 配置 |
| --- | --- | --- | --- | --- | --- | --- |
| prologue/15945071/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 22, -2 | 20, -7 | 24, 3 | BirthArea; 落点取 Transform |
| prologue/15945071/6271823671405316777/camera-6001296953506686644 | camera | True | 40, 1 | 20.75, -9 | 59.25, 11 | follow=0, other=0 |
| prologue/690271518/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | -17, -5.5 | -19, -10.5 | -15, -0.5 | BirthArea; 落点取 Transform |
| prologue/690271518/6271823671405316777/camera-6001296953506686644 | camera | True | 0, 0 | -19.25, -10 | 19.25, 10 | follow=0, other=0 |
| prologue/1194812985/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 66, 1.75 | 64, -3.25 | 68, 6.75 | BirthArea; 落点取 Transform |
| prologue/1194812985/6271823671405316777/camera-6001296953506686644 | camera | True | 80, 6 | 60.75, -4 | 99.25, 16 | follow=0, other=0 |
| prologue/1791416312/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 104.5, 10.75 | 102.5, 5.75 | 106.5, 15.75 | BirthArea; 落点取 Transform |
| prologue/1791416312/6271823671405316777/camera-6001296953506686644 | camera | True | 120, 13 | 100.75, 3 | 139.25, 23 | follow=0, other=0 |
| forest/75565365/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 29.5, 24.75 | 27.5, 19.75 | 31.5, 29.75 | BirthArea; 落点取 Transform |
| forest/75565365/6271823671405316777/camera-6001296953506686644 | camera | True | 40, 32 | 20.75, 22 | 59.25, 42 | follow=0, other=0 |
| forest/149414978/checkpoint-9025530827235013759 | checkpoint | True | 128, 84.75 | 126.604836, 83.762474 | 129.062927, 92.026627 | BirthArea; 落点取 Transform |
| forest/172335416/checkpoint-9025530827235013759 | checkpoint | True | 55.250002, 22.5 | 53.164293, 20.476673 | 61.549757, 24.523329 | BirthArea; 落点取 Transform |
| forest/237546509/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 133, 88.75 | 131, 83.75 | 135, 93.75 | BirthArea; 落点取 Transform |
| forest/237546509/6271823671405316777/camera-6001296953506686644 | camera | True | 151, 83 | 131.75, 73 | 170.25, 93 | follow=0, other=0 |
| forest/315962002/checkpoint-9025530827235013759 | checkpoint | True | 95, 34.25 | 92.37458, 29.992687 | 97, 37.647366 | BirthArea; 落点取 Transform |
| forest/427226069/checkpoint-9025530827235013759 | checkpoint | True | 26, 13.5 | 22.947527, 10.5 | 28.009556, 18.473387 | BirthArea; 落点取 Transform |
| forest/518576824/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 22.5, 2.75 | 20.5, -2.25 | 24.5, 7.75 | BirthArea; 落点取 Transform |
| forest/518576824/6271823671405316777/camera-6001296953506686644 | camera | True | 40, 9 | 20.75, -1 | 59.25, 19 | follow=0, other=0 |
| forest/521500712/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 154.64, 98.5 | 152.64, 93.5 | 156.64, 103.5 | BirthArea; 落点取 Transform |
| forest/521500712/6271823671405316777/camera-6001296953506686644 | camera | True | 171, 106 | 151.75, 96 | 190.25, 116 | follow=0, other=0 |
| forest/572031565/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 207, 100.75 | 205, 95.75 | 209, 105.75 | BirthArea; 落点取 Transform |
| forest/572031565/6271823671405316777/camera-6001296953506686644 | camera | True | 223, 106 | 203.75, 96 | 242.25, 116 | follow=0, other=0 |
| forest/608916339/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 193, 167 | 191, 162 | 195, 172 | BirthArea; 落点取 Transform |
| forest/608916339/6271823671405316777/camera-6001296953506686644 | camera | True | 183, 164 | 163.75, 154 | 202.25, 174 | follow=0, other=0 |
| forest/624774542/checkpoint-9025530827235013759 | checkpoint | True | 164, 85.5 | 162, 80.5 | 165.954208, 90.5 | BirthArea; 落点取 Transform |
| forest/754588450/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 97.5, 81.75 | 95.5, 76.75 | 99.5, 86.75 | BirthArea; 落点取 Transform |
| forest/754588450/6271823671405316777/camera-6001296953506686644 | camera | True | 111, 89 | 91.75, 79 | 130.25, 99 | follow=0, other=0 |
| forest/828152402/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 94.75, 59.75 | 92.75, 54.75 | 96.75, 64.75 | BirthArea; 落点取 Transform |
| forest/828152402/6271823671405316777/camera-6001296953506686644 | camera | True | 111, 66 | 91.75, 56 | 130.25, 76 | follow=0, other=0 |
| forest/994004380/checkpoint-9025530827235013759 | checkpoint | True | 281.25, 177.75 | 279.073761, 176.75 | 284.25, 182.75 | BirthArea; 落点取 Transform |
| forest/1057989052/checkpoint-9025530827235013759 | checkpoint | True | 16.25, 3.25 | 13.25, 0.25 | 19.25, 5.25 | BirthArea; 落点取 Transform |
| forest/1128353692/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 201, 135.25 | 199, 130.25 | 203, 140.25 | BirthArea; 落点取 Transform |
| forest/1128353692/6271823671405316777/camera-6001296953506686644 | camera | True | 183, 141 | 163.75, 131 | 202.25, 151 | follow=0, other=0 |
| forest/1399359012/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 246.75, 120.75 | 244.75, 115.75 | 248.75, 125.75 | BirthArea; 落点取 Transform |
| forest/1399359012/6271823671405316777/camera-6001296953506686644 | camera | True | 263, 126 | 243.75, 116 | 282.25, 136 | follow=0, other=0 |
| forest/1443000665/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 285.75, 178 | 283.75, 173 | 287.75, 183 | BirthArea; 落点取 Transform |
| forest/1443000665/6271823671405316777/camera-6001296953506686644 | camera | True | 303, 184 | 283.75, 174 | 322.25, 194 | follow=0, other=0 |
| forest/1486690034/checkpoint-9025530827235013759 | checkpoint | True | 56.250002, 29.25 | 54.164293, 27.226673 | 59.073324, 37.646797 | BirthArea; 落点取 Transform |
| forest/1490415776/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 249.5, 178.5 | 247.5, 173.5 | 251.5, 183.5 | BirthArea; 落点取 Transform |
| forest/1490415776/6271823671405316777/camera-6001296953506686644 | camera | True | 263, 179 | 243.75, 169 | 282.25, 189 | follow=0, other=0 |
| forest/1547666139/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 172.99, 88.46 | 170.99, 83.46 | 174.99, 93.46 | BirthArea; 落点取 Transform |
| forest/1547666139/6271823671405316777/camera-6001296953506686644 | camera | True | 191, 83 | 171.75, 73 | 210.25, 93 | follow=0, other=0 |
| forest/1658144489/camera-5967125732469039379 | camera | True | 223, 147.625 | 203.75, 119.00025 | 242.25, 176.24975 | follow=1, other=1 |
| forest/1658144489/4419733976497592004/camera-6001296953506686644 | camera | False | 223, 129 | 203.75, 119 | 242.25, 139 | follow=0, other=0 |
| forest/1658144489/4419733978027437411/checkpoint-9025530827235013759 | checkpoint | True | 226, 120.75 | 224, 115.75 | 228, 125.75 | BirthArea; 落点取 Transform |
| forest/1778836078/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 245.5, 148 | 243.5, 143 | 247.5, 153 | BirthArea; 落点取 Transform |
| forest/1778836078/6271823671405316777/camera-6001296953506686644 | camera | True | 263, 154 | 243.75, 144 | 282.25, 164 | follow=0, other=0 |
| forest/1820702166/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 59.96, 61.93 | 57.96, 56.93 | 61.96, 66.93 | BirthArea; 落点取 Transform |
| forest/1820702166/6271823671405316777/camera-6001296953506686644 | camera | True | 71, 55 | 51.75, 45 | 90.25, 65 | follow=0, other=0 |
| forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | -16.5, -5 | -18.5, -10 | -14.5, 0 | BirthArea; 落点取 Transform |
| forest/6271823672192556911/6271823671405316777/camera-6001296953506686644 | camera | True | 0, 0 | -19.25, -10 | 19.25, 10 | follow=0, other=0 |
| forest/7665112017050687200/camera-5967125732469039379 | camera | True | 80, 25.625 | 60.75, 11.25 | 99.25, 40 | follow=1, other=1 |
| forest/7665112017050687200/4419733976497592004/camera-6001296953506686644 | camera | False | 62.349998, 27.215 | 43.099998, 17.215 | 81.599998, 37.215 | follow=0, other=0 |
| forest/7665112017050687200/4419733978027437411/checkpoint-9025530827235013759 | checkpoint | True | 69.75, 15 | 67.75, 10 | 71.75, 20 | BirthArea; 落点取 Transform |
| summit/116232857/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 182, 43.25 | 180, 38.25 | 184, 48.25 | BirthArea; 落点取 Transform |
| summit/116232857/6271823671405316777/camera-6001296953506686644 | camera | True | 200, 46 | 180.75, 36 | 219.25, 56 | follow=0, other=0 |
| summit/519855983/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 142, 31 | 140, 26 | 144, 36 | BirthArea; 落点取 Transform |
| summit/519855983/6271823671405316777/camera-6001296953506686644 | camera | True | 160, 37 | 140.75, 27 | 179.25, 47 | follow=0, other=0 |
| summit/572574749/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 62, 6.5 | 60, 1.5 | 64, 11.5 | BirthArea; 落点取 Transform |
| summit/572574749/6271823671405316777/camera-6001296953506686644 | camera | True | 80, 12 | 60.75, 2 | 99.25, 22 | follow=0, other=0 |
| summit/811923621/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 226, 47 | 224, 42 | 228, 52 | BirthArea; 落点取 Transform |
| summit/811923621/6271823671405316777/camera-6001296953506686644 | camera | True | 240, 52 | 220.75, 42 | 259.25, 62 | follow=0, other=0 |
| summit/845093209/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 22, 3.75 | 20, -1.25 | 24, 8.75 | BirthArea; 落点取 Transform |
| summit/845093209/6271823671405316777/camera-6001296953506686644 | camera | True | 40, 6 | 20.75, -4 | 59.25, 16 | follow=0, other=0 |
| summit/1296493808/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 330, 85.75 | 328, 80.75 | 332, 90.75 | BirthArea; 落点取 Transform |
| summit/1296493808/6271823671405316777/camera-6001296953506686644 | camera | True | 348, 92 | 328.75, 82 | 367.25, 102 | follow=0, other=0 |
| summit/1352656841/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 106, 18 | 104, 13 | 108, 23 | BirthArea; 落点取 Transform |
| summit/1352656841/6271823671405316777/camera-6001296953506686644 | camera | True | 120, 25 | 100.75, 15 | 139.25, 35 | follow=0, other=0 |
| summit/1570297514/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 297.75, 74 | 295.75, 69 | 299.75, 79 | BirthArea; 落点取 Transform |
| summit/1570297514/6271823671405316777/camera-6001296953506686644 | camera | True | 308, 82 | 288.75, 72 | 327.25, 92 | follow=0, other=0 |
| summit/1873305656/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | -15, -5 | -17, -10 | -13, 0 | BirthArea; 落点取 Transform |
| summit/1873305656/6271823671405316777/camera-6001296953506686644 | camera | True | 0, 0 | -19.25, -10 | 19.25, 10 | follow=0, other=0 |
| summit/2115303512/6271823670815076622/checkpoint-9025530827235013759 | checkpoint | True | 262, 53.75 | 260, 48.75 | 264, 58.75 | BirthArea; 落点取 Transform |
| summit/2115303512/6271823671405316777/camera-6001296953506686644 | camera | True | 280, 59 | 260.75, 49 | 299.25, 69 | follow=0, other=0 |

## 11 点空间关系

| 拾取点 | 包含中心的启用相机 | 重叠的启用检查点 | 仅静态重叠的禁用对象 |
| --- | --- | --- | --- |
| prologue-sticker-13 | prologue/1791416312/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-12 | forest/1658144489/camera-5967125732469039379 | 无 | 无 |
| forest-sticker-5 | forest/7665112017050687200/camera-5967125732469039379 | forest/315962002/checkpoint-9025530827235013759 | 无 |
| forest-sticker-11 | forest/1128353692/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-7 | forest/521500712/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-8 | forest/1399359012/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-6 | forest/754588450/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-4 | forest/518576824/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-9 | forest/608916339/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-10 | forest/75565365/6271823671405316777/camera-6001296953506686644 | 无 | 无 |
| forest-sticker-1 | forest/1128353692/6271823671405316777/camera-6001296953506686644 | 无 | 无 |

静态核对：74 个区域记录，40 个 BirthArea 标签对象覆盖，11 个拾取根坐标独立解析一致，47 份来源 SHA256 前后一致。
未验证 Unity 编译/运行、实际相机优先级竞争、检查点触发顺序、可达性或存档；S2 未通过。
