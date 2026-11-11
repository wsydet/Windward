"""Read-only path references; no log bodies, environment values or secret excerpts exported."""
import pathlib,os,json,gzip,re,hashlib,collections
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/build-web-cleanup-audit-20261110';names=sorted([p.name for p in (R/'Builds/Windows64').iterdir() if p.is_dir()],key=len,reverse=True)
master=re.compile(r'(?<![A-Za-z0-9_-])(?:'+'|'.join(re.escape(n) for n in names)+r')(?![A-Za-z0-9_-])',re.I);canonical={n.lower():n for n in names}
webs=['docs/Tools/RoomTerrainLab','docs/Tools/RoomTerrainLabMiaoda'];logs=[p.relative_to(R).as_posix() for w in webs for p in (R/w/'logs').glob('*') if p.is_file()];rows=[];webrefs=[];errors=[]
prune={'node_modules','dist','.git','.next','Library','PackageCache','__pycache__'}
generated={'map-inventory-20261110','art-cleanup-20261110','art-replacement-plan-20261110','art-relocation-and-route-20261110','level-cleanup-manifest-20261110','level-cleanup-execution-20261110','project-file-view-20261110','build-web-cleanup-audit-20261110'}
for start in ['docs','Tools','Assets/Game']:
 for root,dirs,files in os.walk(R/start):
  dirs[:]=[d for d in dirs if d not in prune and d not in generated]
  for name in files:
   p=pathlib.Path(root)/name;rel=p.relative_to(R).as_posix()
   if p.suffix.lower() not in {'.md','.html','.htm','.json','.jsonl','.csv','.txt','.cs','.py','.ps1','.cmd','.mjs','.js','.ts','.tsx','.sh'}:continue
   if name.startswith(('.env','.npmrc')) or name.endswith(('.log','-lock.json')) or '/logs/' in rel:continue
   kind='document' if p.suffix.lower() in {'.md','.html','.htm'} else 'evidence-record' if '/evidence/' in rel else 'code-or-tool'
   try:
    with p.open(encoding='utf-8-sig',errors='replace') as f:
     for i,line in enumerate(f,1):
      norm=line.replace('\\','/')
      for n in set(canonical[m.group(0).lower()] for m in master.finditer(norm)):rows.append({'targetBuild':n,'file':rel,'line':i,'sourceKind':kind,'pathExplicit':'Builds' in norm or 'Windward.exe' in norm,'contextExported':False})
      if any(z in line for z in ['node_modules','dist/','dist\\','logs/','logs\\','browser.log','migration-client.log','migration-server.log','server.log','trace.log']):
       hits=[p for p in logs if pathlib.PurePosixPath(p).name in line]
       specific=any(w in norm for w in webs) or any(w.split('/')[-1] in norm for w in webs)
       if rel.startswith(tuple(webs)) or specific or hits:webrefs.append({'file':rel,'line':i,'sourceKind':kind,'specificWebReference':specific,'logNameMatches':hits,'contextExported':False})
   except OSError as e:errors.append({'file':rel,'error':str(e)})
(O/'build-references.json.gz').write_bytes(gzip.compress(json.dumps(rows,ensure_ascii=False).encode(),mtime=0));(O/'web-path-references.json.gz').write_bytes(gzip.compress(json.dumps(webrefs,ensure_ascii=False).encode(),mtime=0));(O/'reference-scan-summary.json').write_text(json.dumps({'buildReferences':len(rows),'webPathReferences':len(webrefs),'errors':errors,'excludedGeneratedAuditDirectories':sorted(generated),'scope':'project code, Tools, docs including evidence; excludes generated inventories, dependency trees, dist, logs and env contents; historical .utmp snapshots not counted as active callers'},ensure_ascii=False,indent=2),encoding='utf-8')
print('reference rows',len(rows),'web',len(webrefs),'errors',len(errors),flush=True)
