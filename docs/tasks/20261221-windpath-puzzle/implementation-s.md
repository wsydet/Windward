# AC3 建房技能维护

项目源 windward-create-room 0.1.1 → 0.1.2，沿用 6B 已有兼容上限 0.14.10。保留旧关保护和运行授权，增加原生吸附预览、有效校验、提交与重开核对，禁止直写连接和伪造预览。明确 1×1 的 42×24 同槽整边原则、风径四支房映射、自然过门和固定镜头逐帧验收。

对照 6B 归档 evidence/impl-preview.json 和本包 EmberExtensionPanel.Save，skill.csx 反射调用框架内部 PreviewExtensionSkills，拒绝配置漂移、备份提示和目标以外的差异。沿用原启用项及 OperationGate 写入检查，调用 EmberExtensionProject.Save 后复查预览、配置和 guard。项目源 git diff --check 通过。未手改发现副本或记录，未操作 Unity。同步交由 assemble 在空闲编辑态执行，结果以 evidence/b-skill.json 为准，未取得 ok=true 前待验。
S01 首次同步见 evidence/b-skill.txt。八项模板均一致，项目发现副本及技能记录已缺失，正式预览为安装并新增单个 SKILL.md。脚本原仅允许更新，误拦后按副本存在性区分安装和更新，保留其他差异及备份检查。
