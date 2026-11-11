from pathlib import Path
import json
from camera_audit import blocks,ROOT
def enrich_editing(data):
 targets=json.loads((ROOT/'docs/implementation/evidence/integer-grid-v6-20261102/migration-targets.json').read_text(encoding='utf-8'));lookup={r['id']:r for t in targets for r in t['rooms']}
 for room in data['rooms']:
  for version in ['original','current']:
   scene=room[version];decor=set()
   for layer in scene['layers']:
    if layer['role']=='reference' and layer['visible'] and not layer['oneWay'] and 'secret-wall' not in layer['name']:
     layer['role']='decoration';decor.add(layer['id'])
   for i in scene['items']:
    if i['layer'] in decor:i['role']='decoration'
  bs=blocks(ROOT/room['scene']);markers={str(d.get('m_GameObject',{}).get('fileID')):d for k,d in bs.values() if d.get('roomId') and 'kind' in d}
  for i in room['current']['items']:
   if i.get('object') in markers:i['protectionKind']=markers[i['object']]['kind']
  t=lookup[room['id']]
  for p in room['ports']:
   target=next(x for x in t['ports'] if x['key']==p['key']);p['slot']=target['slot'];old=next((x for x in (t.get('original') or {}).get('ports',[]) if x['key']==target.get('previousKey')),None);p['style']='both' if old is None or old['entrance'] and old['exit'] else 'entrance' if old['entrance'] else 'exit'
 return data
if __name__=='__main__':
 p=Path(__file__).parent/'dist/rooms.json';data=json.loads(p.read_text(encoding='utf-8'));enrich_editing(data);p.write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8');print('Editing roles, safety ownership and port slots enriched')
