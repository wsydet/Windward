"""Read camera definitions and compare framing without moving scene content."""
from pathlib import Path
import json,re,yaml,math
ROOT=Path(__file__).resolve().parents[3]
def blocks(path):
 a=re.split(r'^--- !u!(\d+) &(-?\d+).*\n',path.read_text(encoding='utf-8-sig'),flags=re.M)
 return {a[i+1]:(int(a[i]),next(iter(yaml.load(a[i+2],Loader=yaml.CSafeLoader).values()))) for i in range(1,len(a),3)}
def cameras(path,frame,delta=(0,0)):
 data=blocks(path);trs={k:d for k,(kind,d) in data.items() if kind==4};bygo={str(v['m_GameObject']['fileID']):k for k,v in trs.items()};cache={}
 def matrix(k):
  if k in cache:return cache[k]
  d=trs[k];p=d['m_LocalPosition'];s=d['m_LocalScale'];q=d['m_LocalRotation'];angle=2*math.atan2(q['z'],q['w']);a,b,c,e=math.cos(angle)*s['x'],math.sin(angle)*s['x'],-math.sin(angle)*s['y'],math.cos(angle)*s['y'];x,y=p['x'],p['y'];parent=str(d['m_Father']['fileID'])
  if parent in trs:
   A,B,C,D,X,Y=matrix(parent);a,b,c,e,x,y=A*a+C*b,B*a+D*b,A*c+C*e,B*c+D*e,A*x+C*y+X,B*x+D*y+Y
  cache[k]=(a,b,c,e,x,y);return cache[k]
 def point(go,x=0,y=0):
  a,b,c,d,tx,ty=matrix(bygo[str(go)]);wx,wy=a*x+c*y+tx,b*x+d*y+ty
  return [wx+delta[0]-frame[0],frame[1]+frame[3]-wy-delta[1]]
 result=[]
 follow=any(d.get('_follow',0)!=0 for _,d in data.values() if 'WindwardRoomCameraTrigger' in d.get('m_EditorClassIdentifier',''))
 for fid,(kind,d) in data.items():
  if 'CinemachineCamera' not in d.get('m_EditorClassIdentifier',''):continue
  go=d['m_GameObject']['fileID'];lens=d['Lens'];cx,cy=point(go);h=lens['OrthographicSize']*2;w=h*16/9;conf=[];composition=[];policy=None
  for oid,(ok,other) in data.items():
   if other.get('m_GameObject',{}).get('fileID')!=go:continue
   typename=other.get('m_EditorClassIdentifier','')
   if 'CinemachineConfiner2D' in typename:
    ref=other.get('BoundingShape2D',{}).get('fileID');shape=data.get(str(ref));paths=[]
    if shape:
     sd=shape[1];offset=sd.get('m_Offset',{'x':0,'y':0})
     for line in sd.get('m_Points',{}).get('m_Paths',[]):paths.append([point(sd['m_GameObject']['fileID'],p['x']+offset['x'],p['y']+offset['y']) for p in line])
    conf.append({'componentId':oid,'enabled':bool(other.get('m_Enabled',1)),'shapeId':str(ref),'paths':paths})
   if 'CinemachinePositionComposer' in typename:composition.append({'componentId':oid,'enabled':bool(other.get('m_Enabled',1)),'composition':other.get('Composition'),'targetOffset':other.get('TargetOffset'),'damping':other.get('Damping')})
   if 'WindwardRoomCameraPolicy' in typename:policy={'boundary':other.get('_boundary'),'size':other.get('_size'),'geometryVersion':other.get('_geometryVersion')}
  m=matrix(bygo[str(go)]);world=[m[4],m[5]]
  result.append({'componentId':fid,'sourceScene':str(path.relative_to(ROOT)).replace('\\','/'),'worldCenter':world,'alignedCenter':[world[0]+delta[0],world[1]+delta[1]],'rect':{'x':cx-w/2,'y':cy-h/2,'w':w,'h':h},'orthographicSize':lens['OrthographicSize'],'aspect':16/9,'dutch':lens.get('Dutch',0),'follow':follow,'confiner':conf,'composer':composition,'policy':policy,'kind':'follow-initial' if follow else 'fixed'})
 return result
def enrich(data):
 targets=json.loads((ROOT/'docs/implementation/evidence/integer-grid-v6-20261102/migration-targets.json').read_text(encoding='utf-8'));lookup={r['id']:r for t in targets for r in t['rooms']};report=[]
 for r in data['rooms']:
  t=lookup[r['id']];o=t.get('original');r['originalCameras']=cameras(ROOT/o['baseline']/o['scene'],r['frame'],t['translation']) if o else [];r['currentCameras']=cameras(ROOT/r['scene'],r['frame']);r['cameraAudit']={'hasOriginal':bool(o),'issues':[],'status':'new-room' if not o else 'review'}
  if not o:report.append({'name':r['name'],**r['cameraAudit']});continue
  if len(r['originalCameras'])!=1 or len(r['currentCameras'])!=1:raise ValueError('Unexpected camera count: '+r['name'])
  old,new=r['originalCameras'][0],r['currentCameras'][0];rect=old['rect'];cx,cy=rect['x']+rect['w']/2,rect['y']+rect['h']/2;w,h=r['frame'][2:];desired={'x':cx-21,'y':cy-11.8125,'w':42,'h':23.625};static={'x':w/2-21,'y':0,'w':42,'h':23.625};nx,ny=new['rect']['x']+new['rect']['w']/2,new['rect']['y']+new['rect']['h']/2
  outside={'left':max(0,-desired['x']),'right':max(0,desired['x']+42-w),'top':max(0,-desired['y']),'bottom':max(0,desired['y']+23.625-h)}
  outside={k:round(v,5) for k,v in outside.items()};newAxes={'x':r['size'][0]>1,'y':r['size'][1]>1};issues=[]
  if any(v>.01 for v in outside.values()):issues.append('原镜头中心的42×23.625视界无法被当前房框完整容纳，需校准房框，不移动原地形补偿')
  if not old['follow'] and any(newAxes.values()):issues.append('原版固定镜头，新版因模块尺寸启用长轴跟随；需审查，不等同于原版表现')
  delta={'x':round(nx-cx,5),'y':round(cy-ny,5)}
  if not old['follow'] and r['size']==[1,1] and abs(delta['y'])>.5:issues.append('固定镜头相对原内容存在明显竖向偏移')
  # Candidate changes the frame only; it is never silently adopted as Unity truth.
  sx=min(max(0,desired['x']+42-w),desired['x']);sy=desired['y'] if r['size'][1]==1 else min(max(0,desired['y']+23.625-h),desired['y'])
  audit={'hasOriginal':True,'status':'needs-framing-review' if issues else 'geometry-compatible','issues':issues,'serializedCameraDeltaUnity':delta,'desiredViewport':desired,'outsideCurrentFrame':outside,'originalFollow':old['follow'],'newFollowAxes':newAxes,'candidateFrame':{'x':round(sx,5),'y':round(sy,5),'w':w,'h':h},'candidateStatus':'frame-only proposal; ports/paired graph, protection and original hazards must be revalidated before Unity application','contentMoved':False};r['cameraAudit']=audit
  report.append({'name':r['name'],'roomId':r['id'],'originalWorldCenter':old['worldCenter'],'alignedOriginalWorldCenter':old['alignedCenter'],'originalViewport':rect,'currentWorldCenter':new['worldCenter'],**audit})
 return {'scope':'32 original camera definitions + 1 new connector; no Play, no Unity edits','aspectAssumption':'16:9 as original project target; follow cameras show serialized initial view, not a claimed live runtime position','rooms':report,'originalRooms':sum(bool(r['originalCameras']) for r in data['rooms']),'needsReview':sum(r['cameraAudit']['status']=='needs-framing-review' for r in data['rooms'])}
if __name__=='__main__':
 path=Path(__file__).parent/'dist/rooms.json';data=json.loads(path.read_text(encoding='utf-8'));report=enrich(data);path.write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')),encoding='utf-8');out=ROOT/'docs/implementation/evidence/room-camera-reference-20261102';out.mkdir(parents=True,exist_ok=True);(out/'audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8');print(json.dumps({'originalRooms':report['originalRooms'],'needsReview':report['needsReview'],'newRooms':len(data['rooms'])-report['originalRooms']}))
