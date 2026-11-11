import pathlib, re, json, hashlib, shutil
root=pathlib.Path(__file__).resolve().parents[1]
old=root.parent/'Mountain'
dest=root/'Assets/GameResource/Windward/Art/Mechanisms/Dandelion'
dest.mkdir(parents=True,exist_ok=True)
files=list((old/'Assets/Anim/MachineOne').glob('pugy*.anim'))+[old/'Assets/Anim/MachineOne/Dandelion.controller']
files += [old/'Assets/Art/Machine'/n for n in ['pugy-appear.png','pugy1-boom.png','pugy-idle.png']]
guidmap={}
for p in (root/'Assets').rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(errors='ignore'),re.M)
 if m: guidmap[m[1]]=pathlib.Path(str(p)[:-5])
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for source in files:
 meta=pathlib.Path(str(source)+'.meta'); guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M)[1]
 target=guidmap.get(guid,dest/source.name)
 if target.exists(): assert sha(target)==sha(source),str(target)
 else:
  assert not pathlib.Path(str(target)+'.meta').exists()
  shutil.copyfile(source,target); shutil.copyfile(meta,str(target)+'.meta')
 rows.append(dict(source=str(source.relative_to(old)),target=str(target.relative_to(root)),guid=guid,sha256=sha(source),metaSha256=sha(meta)))
(root/'docs/implementation/evidence/dandelion-art-sources.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(rows,ensure_ascii=False))
