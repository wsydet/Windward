"""Read original Bounce platform/audio. Write only Windward migration evidence."""
from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[1]
resolver=root/'Tools/Resolve-WindwardCameraCheckpoints.py'
api={'__file__':str(resolver)}
exec(resolver.read_text(encoding='utf-8-sig').split("scenes={'prologue'")[0],api)
catalog=json.loads((root/'Migration/Mountain/mechanism-source-catalog.json').read_text(encoding='utf-8-sig'))
m=next(x for x in catalog['mechanisms'] if x['id']=='forest/880314573/collapsing-platform-3726028958213126783')
scene=api['Context']('Assets/Level/Level-Forest/Level-Forest.unity','forest')
tiles=[]
for item in catalog['supportComponents']:
    if item['id'] not in m['supportComponentIds']:continue
    c=scene
    for part in item['id'].split('/')[1:-1]:c=c.child(int(part))
    script=c.obj(int(item['source']['fileID']));go=c.ref(script[2]['m_GameObject'])
    audio=next(x for x in api['components'](go) if x[0].blocks[x[1]]['type']==82)
    pos,scale,active,proof=api['geometry'](api['transform'](go));a=audio[2]
    tiles.append(dict(x=pos[0],y=pos[1],offset=pos[0]-m['worldPosition']['x'],volume=a['m_Volume'],pitch=a['m_Pitch'],clip=a['m_audioClip']['guid'],playOnAwake=a['m_PlayOnAwake'],source=audio[3]))
tiles.sort(key=lambda t:t['x'])
assert [t['offset'] for t in tiles]==[-.5,.5]
out=dict(mechanism=m,tiles=tiles,sources=[dict(path=p,sha256=h) for p,h in sorted(api['HASHES'].items())])
for s in out['sources']:assert hashlib.sha256((api['SOURCE']/s['path']).read_bytes()).hexdigest()==s['sha256']
(root/'Migration/Mountain/s3-collapse-bounce-data.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(dict(id=m['id'],position=m['worldPosition'],parameters=m['parameters'],tiles=tiles),indent=2))
