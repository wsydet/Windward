"""Resolve seven original audio components and nested overrides, Mountain read-only."""
from pathlib import Path
import json, hashlib
root=Path(__file__).resolve().parents[1]
resolver=root/'Tools/Resolve-WindwardCameraCheckpoints.py'
api={'__file__':str(resolver)}
exec(resolver.read_text(encoding='utf-8-sig').split("scenes={'prologue'")[0],api)
catalog=json.loads((root/'Migration/Mountain/mechanism-source-catalog.json').read_text(encoding='utf-8-sig'))
mechanism=next(m for m in catalog['mechanisms'] if m['id']=='forest/177000620/collapsing-platform-2576857570966069325')
scene=api['Context']('Assets/Level/Level-Forest/Level-Forest.unity','forest')
items=[]
for support in catalog['supportComponents']:
    if support['id'] not in mechanism['supportComponentIds']:continue
    context=scene
    for part in support['id'].split('/')[1:-1]:context=context.child(int(part))
    script=context.obj(int(support['source']['fileID']))
    go=context.ref(script[2]['m_GameObject'])
    audio=next((c for c in api['components'](go) if c[0].blocks[c[1]]['type']==82),None)
    pos,scale,active,proof=api['geometry'](api['transform'](go))
    if audio is None:
        items.append(dict(id=support['id'],x=pos[0],y=pos[1],offset=int(pos[0]-142.5),volume=0,pitch=1,clip=None,playOnAwake=0,source=go[3],active=active,audioAbsent=True))
        continue
    data=audio[2]
    items.append(dict(id=support['id'],x=pos[0],y=pos[1],offset=int(pos[0]-142.5),volume=data['m_Volume'],pitch=data['m_Pitch'],clip=data['m_audioClip']['guid'],playOnAwake=data['m_PlayOnAwake'],source=audio[3],active=active,configuration=data))
items.sort(key=lambda i:i['x'])
assert [x['offset'] for x in items]==list(range(-3,4))
sources=[dict(path=p,sha256=h) for p,h in sorted(api['HASHES'].items())]
for source in sources:assert hashlib.sha256((api['SOURCE']/source['path']).read_bytes()).hexdigest()==source['sha256']
out=dict(scope='Seven effective original AudioSource components with nested instance overrides; static provenance, not listening acceptance.',tiles=items,sources=sources)
(root/'Migration/Mountain/s3-collapse-flying-audio.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps([{k:i[k] for k in ('offset','x','volume','pitch','clip','playOnAwake')} for i in items],indent=2))
