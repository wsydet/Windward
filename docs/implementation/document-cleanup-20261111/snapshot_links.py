"""Provide original-base navigation for copied snapshots; never rewrite evidence files."""
import pathlib,json,csv,collections,re,urllib.parse,os
R=pathlib.Path.cwd().resolve();O=R/'docs/implementation/document-cleanup-20261111';s=json.loads((O/'state.json').read_text(encoding='utf-8'));B=R/s['backupRoot'];docs=json.loads((O/'document-inventory.json').read_text(encoding='utf-8'));baseline=json.loads((R/'.utmp/ember-doc-maintenance/document-cleanup-before-20261111.json').read_text(encoding='utf-8'));titles=collections.defaultdict(set)
def title(t):
 m=re.search(r'^#\s+(.+)$',t,re.M);return m[1].strip() if m else None
for x in docs:
 if '/evidence/' in x['path']:continue
 p=B/x['path'] if (B/x['path']).exists() else R/x['path'];h=title(p.read_text(encoding='utf-8-sig'))
 if h:titles[h].add(str(pathlib.Path(x['path']).parent))
rows=[]
for x in baseline['issues']:
 if not x['path'].startswith('docs/implementation/evidence/'):continue
 text=(R/x['path']).read_text(encoding='utf-8-sig');h=title(text);parents=titles.get(h,set());base=None;evidence=''
 if len(parents)==1:base=next(iter(parents));evidence='first H1 matches an owned source document with one parent directory'
 elif pathlib.Path(x['path']).name.startswith('progress') and x['target'].startswith(('evidence/','../design/','../../AGENTS.md')):base='docs/implementation';evidence='candidate original implementation base from copied progress naming and root-relative link pattern; manual review retained'
 target=x['target'];bare=urllib.parse.unquote(target.split('#',1)[0].split('?',1)[0]).replace('\\','/');candidate='';exists=False
 if base:
  p=pathlib.Path(os.path.abspath(R/base/bare))
  try:candidate=p.relative_to(R).as_posix();exists=p.exists()
  except ValueError:candidate='outside project; not remapped'
 rows.append({'snapshot':x['path'],'line':x['line'],'literalTarget':target,'candidateOriginalBase':base or '', 'baseEvidence':evidence,'candidateProjectTarget':candidate,'candidateExists':exists,'action':'navigate at candidate only after checking source date/scope; original snapshot bytes unchanged' if exists else 'unresolved; preserve original and inspect separately'})
with (O/'snapshot-reference-map.csv').open('w',encoding='utf-8-sig',newline='') as f:
 w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
summary={'protectedEvidenceLinkIssues':len(rows),'candidateTargetsFound':sum(x['candidateExists'] for x in rows),'headerMatchedCandidates':sum(x['candidateExists'] and x['baseEvidence'].startswith('first H1') for x in rows),'patternInferredCandidates':sum(x['candidateExists'] and x['baseEvidence'].startswith('candidate') for x in rows),'unresolvedCandidates':sum(not x['candidateExists'] for x in rows),'evidenceFilesModified':0,'meaning':'Navigation candidates, not a new acceptance conclusion or a claim that all original links were fixed'};(O/'snapshot-reference-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps(summary,ensure_ascii=False))
