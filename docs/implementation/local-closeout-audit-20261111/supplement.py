"""Record exact closeout batches and current textual dependencies; no cleanup execution."""
import csv,gzip,hashlib,json,os,runpy
from collections import defaultdict
from pathlib import Path
from urllib.parse import unquote,urlsplit

root=Path.cwd();out=root/'docs/implementation/local-closeout-audit-20261111'
def dump(name,data):(out/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def csvout(name,rows,fields):
    with (out/name).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=fields);w.writeheader();w.writerows(rows)
with (out/'file-candidates.csv').open(encoding='utf-8-sig',newline='') as f:small=[x for x in csv.DictReader(f) if x['category']=='reproducible-python-bytecode']
rows=[]
for x in small:
    rows.append({'batch':'C1','path':x['path'],'type':'file','bytes':x['bytes'],'sha256':x['sha256'],
                 'reason':x['reason'],'dependency':x['source'],'rollback':'本批若获确认，先逐项保存原字节及SHA，再删原位；原位恢复字节或由对应Python源码重新导入生成',
                 'condition':'确认无当前写入，重新核对SHA及源码存在；用户确认后执行','status':'not executed'})
nextfile='docs/Tools/RoomTerrainLab/.next/types/routes.d.ts';p=root/nextfile
rows.append({'batch':'C2-optional','path':nextfile,'type':'file','bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),
             'reason':'文件声明由vinext生成，旧站.gitignore忽略.next；不是手写路由源码',
             'dependency':'docs/Tools/RoomTerrainLab/tsconfig.json include .next/types/**/*.ts；后续类型检查前需经原开发/构建生成，当前未安装依赖也未验证重建',
             'rollback':'确认执行时先备份原件，可按原SHA恢复；不修改tsconfig/package或安装依赖',
             'condition':'可选；确认接受旧站下次开发先恢复依赖并重新生成类型后再清理','status':'not executed'})
empty_roots=['Tools/__pycache__','docs/Tools/RoomTerrainLabMiaoda/dist']
empty_dirs=[]
for base in empty_roots:
    p=root/base
    assert p.is_dir() and not any(x.is_file() or x.is_symlink() for x in p.rglob('*'))
    empty_dirs.extend([x.relative_to(root).as_posix() for x in p.rglob('*') if x.is_dir()]+[base])
for name in sorted(empty_dirs,key=lambda n:(-n.count('/'),n)):
    p=root/name
    rows.append({'batch':'C1','path':name,'type':'empty directory','bytes':0,'sha256':'',
                 'reason':'无文件的目录壳；按最深子目录优先移除，父目录需待列出子目录删完后再次检查完全为空；非Unity资产，无.meta',
                 'dependency':'Python或网页构建后可再建；不是Assets中受保护的20个空目录',
                 'rollback':'按原绝对路径重新建立空目录','condition':'确认后删除前再次逐项检查为空，不递归删父目录','status':'not executed'})
for name,batch in [('docs/Tools/RoomTerrainLab/__pycache__','C1'),('docs/Tools/RoomTerrainLab/.next/types','C2-optional'),('docs/Tools/RoomTerrainLab/.next','C2-optional')]:
    rows.append({'batch':batch,'path':name,'type':'directory after listed children removed','bytes':0,'sha256':'',
                 'reason':'仅在同批所列文件/子目录移除后，目录已完全为空时清理，避免遗留新的空壳',
                 'dependency':'只允许移除本表列出的子项；发现额外文件立即保留目录',
                 'rollback':'重新创建原目录；若同批文件需回退，再恢复其原字节',
                 'condition':'用户确认该批；检查为空后用非递归目录删除，不递归删除其他内容','status':'not executed'})
csvout('proposed-cleanup-batches.csv',rows,list(rows[0]))

with (out/'document-archive-candidates.csv').open(encoding='utf-8-sig',newline='') as f:archive=list(csv.DictReader(f))
targets={x['source'] for x in archive};refs=[]
links=runpy.run_path(str(root/'.agents/skills/ember-doc-maintenance/scripts/audit_docs.py'))['local_links']
for p in list((root/'docs/design').rglob('*.md'))+list((root/'docs/implementation').rglob('*.md'))+[root/'docs/README.md',root/'AGENTS.md',root/'CLAUDE.md']:
    if out in p.parents:continue
    for line,target in links(p.read_text(encoding='utf-8-sig')):
        if target.startswith(('#','//')) or urlsplit(target).scheme:continue
        local=unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/')
        if not local:continue
        dest=root/local.lstrip('/') if local.startswith('/') else p.parent/local
        dest=os.path.relpath(os.path.abspath(dest),root).replace('\\','/')
        if dest in targets:refs.append({'source':p.relative_to(root).as_posix(),'line':line,'target':target,'destination':dest,'kind':'markdown-file-link'})
for p in list((root/'Tools').rglob('*'))+list((root/'Assets/Game/Module').rglob('*.cs')):
    if not p.is_file() or p.suffix not in ('.py','.ps1','.cmd','.cs','.txt','.json'):continue
    text=p.read_text(encoding='utf-8-sig',errors='replace')
    for dest in targets:
        token=Path(dest).name
        # README basenames would match unrelated files: use directory token/full path.
        if token=='README.md':token=Path(dest).parent.name
        if token not in text:continue
        for i,line in enumerate(text.splitlines(),1):
            if token in line:refs.append({'source':p.relative_to(root).as_posix(),'line':i,'target':line.strip()[:700],'destination':dest,'kind':'literal-tool/source-mention; semantic-review-required'})
dump('archive-current-references.json',refs)
for x in archive:
    x['currentMarkdownIncoming']=sum(r['destination']==x['source'] and r['kind']=='markdown-file-link' for r in refs)
    x['currentToolLiteralMentions']=sum(r['destination']==x['source'] and r['kind']!='markdown-file-link' for r in refs)
csvout('document-archive-candidates.csv',archive,list(archive[0]))

# Exceptions: suffixes and matching lengths must never be used as a delete decision.
guid='4e84d27be75d66c41bb3b4bb3ed10ee6';backup_refs=[]
for base in ['Assets','ProjectSettings','Tools','docs/implementation','Library/PackageCache/com.ember@5fe4a59b381e']:
    for p in (root/base).rglob('*'):
        if not p.is_file() or p.suffix.lower() not in ('.md','.py','.ps1','.cs','.txt','.asset','.meta','.prefab','.unity','.json'):continue
        if out in p.parents:continue
        # The original byte baseline handles exact long-path files; this is a text clue search.
        try:
            if p.stat().st_size>2_000_000:continue
            text=p.read_text(encoding='utf-8-sig',errors='replace')
        except OSError:continue
        if 'GamePages.cs.bak' in text or guid in text:
            backup_refs.append({'path':p.relative_to(root).as_posix(),'literalName':'GamePages.cs.bak' in text,'literalGuid':guid in text})
dump('asset-backup-review.json',{'path':'Assets/Game/UI/GamePages.cs.bak','meta':'Assets/Game/UI/GamePages.cs.bak.meta','guid':guid,
                               'currentEquivalent':'Assets/Game/UI/GamePages.cs','identicalToCurrent':(root/'Assets/Game/UI/GamePages.cs.bak').read_bytes()==(root/'Assets/Game/UI/GamePages.cs').read_bytes(),
                               'facts':'旧备份引用旧UI路径及Popup类型；当前文件使用新Resources路径及FullScreenPopup；不能按同名认为相同副本',
                               'textClues':backup_refs,'decision':'retain pending template-recovery usage and Unity object dependency check; not in deletion batches',
                               'limitations':'bounded text search, skips files >2MB, is not AssetDatabase/dynamic dependency proof'})
print(json.dumps({'cleanupRows':len(rows),'cleanupFileBytes':sum(int(x['bytes']) for x in rows),'documentArchiveCandidates':len(archive),'currentReferenceRows':len(refs),'assetBackupTextClues':len(backup_refs)},ensure_ascii=True))
