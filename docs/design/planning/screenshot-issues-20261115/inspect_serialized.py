"""Read-only serialized source audit. Never opens or modifies Unity assets."""
from pathlib import Path
import re, json, sys
import yaml

ROOT = Path(__file__).resolve().parents[4]

def load(path):
    text = Path(path).read_text(encoding='utf-8-sig')
    docs = {}
    for m in re.finditer(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n(.*?)(?=^--- !u!|\Z)', text, re.M | re.S):
        obj = yaml.load(m[3], Loader=yaml.CSafeLoader)
        if obj:
            typ, data = next(iter(obj.items()))
            docs[int(m[2])] = (typ, data, text.count('\n',0,m.start())+1)
    return docs

def inspect(path):
    docs = load(path)
    gos = {k:v[1] for k,v in docs.items() if v[0]=='GameObject'}
    trans = {v[1]['m_GameObject']['fileID']:v[1] for v in docs.values() if v[0]=='Transform' and 'm_LocalPosition' in v[1]}
    tids = {k:v[1]['m_GameObject']['fileID'] for k,v in docs.items() if v[0]=='Transform' and 'm_GameObject' in v[1]}
    def pose(g):
        t=trans.get(g,{})
        p=t.get('m_LocalPosition',{'x':0,'y':0,'z':0}); s=t.get('m_LocalScale',{'x':1,'y':1,'z':1})
        f=t.get('m_Father',{}).get('fileID',0)
        if f in tids:
            pp,ss=pose(tids[f]);return ([pp[i]+p[a]*ss[i] for i,a in enumerate('xyz')],[ss[i]*s[a] for i,a in enumerate('xyz')])
        return [p[a] for a in 'xyz'],[s[a] for a in 'xyz']
    def hierarchy(g):
        n=gos.get(g,{}).get('m_Name',str(g));f=trans.get(g,{}).get('m_Father',{}).get('fileID',0)
        return (hierarchy(tids[f])+'/' if f in tids else '')+n
    result=[]
    for fid,(typ,d,line) in docs.items():
        go=d.get('m_GameObject',{}).get('fileID',0)
        if go not in gos:continue
        name=hierarchy(go)
        if typ not in ['BoxCollider2D','PolygonCollider2D','PlatformEffector2D','Tilemap','MonoBehaviour','SpriteRenderer']:continue
        if typ=='MonoBehaviour' and not any(x in str(d) for x in ['_checkpointId','roomId','_allowWallActions']):continue
        if typ=='SpriteRenderer' and not re.search('Protection|platform|Platform|Background|background|thorn|Thorn',name):continue
        row={'id':fid,'line':line,'type':typ,'name':name,'active':gos[go].get('m_IsActive'),'pose':pose(go)}
        keys=['m_Enabled','m_Size','m_Offset','m_UsedByEffector','m_IsTrigger','m_SurfaceArc','m_UseOneWay','m_Sprite','m_DrawMode','m_Color','m_SortingLayerID','m_SortingOrder','_checkpointId','_recoveryPosition','roomId','kind','coveredByRoomId','nativeCoverRooms','sharedWallRooms']
        row.update({k:d[k] for k in keys if k in d})
        if typ=='Tilemap':
            cells=[r['first'] for r in d.get('m_Tiles',[])]
            row.update(cells=len(cells),bounds=([min(c[a] for c in cells) for a in 'xy']+[max(c[a] for c in cells) for a in 'xy']) if cells else None)
        result.append(row)
    return result

if __name__=='__main__':
    for f in sys.argv[1:]:
        print(json.dumps({'path':f,'rows':inspect(f)},ensure_ascii=False))
