# R1 独立验收通过
AC1 对比 before 全部16文件，仅 Forest.json 第21行 [14,12,3] 到 [23,14,3]，(23-5)/27=2/3。protect.csv 1003项 SHA256 一致。
AC2 Windward@b79fd5655be1b8df，Replay(13) 十六进制键掩码1右2左4跳8J加重复帧数。共同前缀 020 128 5165 040 020 121，以下依次追加。按50Hz、首帧为1的输入序号，跳295。证据 evidence/verify-*.txt 摘录。
- early 523 23 a4 592 23 a4 537 050。J 321，补378，J420。跳后0.52秒，补前1.14秒，补后0.84秒。
- natural / win 533 23 a4 584 23 a4 535 050。331/378/422，0.72、0.94、0.88秒。
- late 544 23 a4 571 23 a4 537 050。342/378/420，0.94、0.72、0.84秒。
均377无旗、378强风滑翔(19.68,12.56)补旗，二挥后到(36.60,6.01)。成功样本非极限。
- once 532 23 a4 5120 050 落低台。InputSystem R回蓝(0,9.01)，ContinueReplay miss 020 121 598 23 a4 517 23 a4 537 050，Retry 后无补给、209帧仅wave1，未开台。win 后 Enter 进14 (-19.50,6.01)。
AC3 复核 implementation 编译事件记录，纯 JSON 未重复编译。退出 Play 实读 TextAsset 新值，MVID 5959217c-9a99-459a-9e85-5f8cde628a69，非编译/更新/失败，Console 0错，已有菜单警告。Canopy 单次重开，启动后13 ready grounded (-39,15.02) 未存零重试，无回放设备，native=True paused=False GameView焦点，Console 0错。未测真人观感、全量，导入次数未知。
