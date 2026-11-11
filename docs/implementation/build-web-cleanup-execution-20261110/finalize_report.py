"""Write the completed cleanup receipt after deletion and protected-source gates pass."""
import pathlib,json,hashlib,os,datetime,gzip,subprocess,collections
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-execution-20261110';state=json.loads((O/'state.json').read_text(encoding='utf-8-sig'));B=R/state['backupRoot']
def load(n):return json.loads((O/n).read_text(encoding='utf-8-sig'))
def write(n,x):(O/n).write_text(json.dumps(x,ensure_ascii=False,indent=2),encoding='utf-8')
journal=load('deletion-journal.json');checks=load('build-restore-results.json');files=load('file-verification.json');archive=load('archive-stage-results.json');assert len(journal)==48 and all(x['status']=='deleted-verified-copy' for x in journal);assert len(checks)==37 and not files['remainingApprovedOriginalFiles']
size=count=0
for root,dirs,names in os.walk(B):
 for n in names:size+=os.stat(os.path.join(root,n)).st_size;count+=1
summary={'finishedUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'deletedFiles':sum(x['files'] for x in journal),'deletedOriginalBytes':sum(x['bytes'] for x in journal),'deletedDirectoryRoots':40,'deletedLogFiles':8,'buildPackagesArchivedAndActuallyRestored':len(checks),'uniqueBuildObjects':archive['buildObjects'],'buildObjectBytes':archive['buildObjectBytes'],'backupRoot':state['backupRoot'],'backupLogicalBytesAtFinish':size,'backupFilesAtFinish':count,'logicalBytesReductionMinusBackup':sum(x['bytes'] for x in journal)-size,'diskFreeSpaceDeltaMeasured':False,'protectedFilesUnchanged':files['protectedFilesUnchanged'],'buildsDirectoryAbsent':not(R/'Builds').exists(),'unityPlayOrCompilationRequested':False,'runtimeLaunched':False,'npmInstallBuildOrPublishRun':False}
assert summary['deletedFiles']==184329
write('summary.json',summary)
p=O/'README.md';t=p.read_text(encoding='utf-8');t=t.replace('当前为执行中，最终结果以 state.json 和 deletion-journal.json 为准。','已完成批准的四批清理，删除与保护核验均通过。')
result=f'''## 实际完成结果

|批次|清理的工作目录副本|文件数|原逻辑体积|保留方式|
|---|---|---:|---:|---|
|D1|两套网页根 node_modules|166,933|1.44 GiB|完整 ZIP + 逐文件 SHA/时间清单；已全部读回|
|D2|RoomTerrainLab/dist|1,982|21.05 MiB|完整 ZIP + 原输出指纹；源码/冻结数据保留|
|D3|Miaoda/logs 的8个确切文件|8|63.39 MiB|8份原字节独立保全；不删除 .git/logs|
|D4|Builds/Windows64 下37个历史构建|15,406|9.27 GiB|1,311个 SHA 对象（1.63 GiB）+37份完整包清单；37包实际复制还原均通过|

合计删除 **184,329 个原位置文件，{summary['deletedOriginalBytes']/1024**3:.2f} GiB**。40个批准目录根和8个日志文件逐项完成；空 Builds/Windows64 与 Builds 父目录已移除。Miaoda 空 dist、旧站不存在的 logs 未纳入重复清理。

本批保真备份在统计时约 **{size/1024**3:.2f} GiB**（含审核清单、压缩包、日志、构建对象及文档原件），因此按逻辑字节计算净缩减约 **{summary['logicalBytesReductionMinusBackup']/1024**3:.2f} GiB**。这不是测得的磁盘可用空间增量，不包含执行文档/系统分配开销和其他并行进程变化。

最终核对 {files['protectedFilesUnchanged']:,} 个保护文件 SHA 未变化，覆盖网页源码/配置/锁/环境/嵌套 Git，以及当前33份 Room/Scene、三章 Level/Graph、正式路线/菜单与 .meta、Unity包锁和Build Settings。当前32房＋FallingMantisApproach、老项目参考和来源继续保留；未改玩法或正式路线。

证据入口：[删除逐项日志](deletion-journal.json)、[删除前最终门槛](final-delete-preflight.json)、[删除后文件/源保护验证](file-verification.json)、[37包实际还原](build-restore-results.json)、[汇总](summary.json)。本轮3份既有文档已备份原件并更新入口；历史文档指向原 exe 的链接改为原包档案清单及还原说明。

'''
t=t.replace('## 档案与恢复',result+'## 档案与恢复');p.write_text(t,encoding='utf-8')
records=load('document-edits.json')
for x in records:
 p=R/x['path'];t=p.read_text(encoding='utf-8')
 if '正在按完整备份及逐包实际还原门槛执行。' in t:t=t.replace('正在按完整备份及逐包实际还原门槛执行。','已完成保真备份、37包逐一实际还原及批准副本清理（184,329文件）。')
 p.write_text(t,encoding='utf-8');x['afterSHA256']=hashlib.sha256(p.read_bytes()).hexdigest()
write('document-edits.json',records)
out=subprocess.run(['git','status','--short','--untracked-files=all'],capture_output=True,check=True).stdout;(O/'git-status-after.txt.gz').write_bytes(gzip.compress(out))
state.update(status='deletion and protected-source checks complete; final document audit pending',deletedFiles=summary['deletedFiles'],restoredBuildPackages=37);write('state.json',state);print(json.dumps(summary,ensure_ascii=False,indent=2))
