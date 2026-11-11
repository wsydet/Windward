"""Summarize the four authorized original-scene samples without upgrading room acceptance."""
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'docs/implementation/evidence/stage2-camera-rooms-r3-20261028'


def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))


cases=read(OUT/'planned-camera-cases.json')['cases']
rows=[]
for case in cases:
    path=OUT/(case['id']+'.json')
    if not path.exists():
        rows.append(dict(id=case['id'],status='NOT_EXECUTED'))
        continue
    data=read(path)
    frames=data['frames']
    row=dict(id=case['id'],roomId=case['roomId'],legacyLevelId=case['levelId'],checkpointId=case['checkpointId'],frames=len(frames),failure=data['failure'],storageRoot=data['storageRoot'],uniquePlayers=sorted({f['player'] for f in frames}),playerCountValues=sorted({f['players'] for f in frames}),currentSourceIds=sorted({f['current'] for f in frames if f['current']}),cameraKeys=sorted({f['currentKey'] for f in frames if f['currentKey']}),expectedSourceObserved=bool(frames) and all(f['current']==case['expectedSourceCamera'] for f in frames),expectedKeyObserved=bool(frames) and all(f['currentKey']==case['expectedCameraKey'] for f in frames),followExpected=case['follow'],followBindingMatches=bool(frames) and all(f['followBound']==case['follow'] for f in frames),musicStartValues=sorted({f['musicStarts'] for f in frames}),checkpointValues=sorted({f['checkpoint'] for f in frames if f['checkpoint']}),observedDeath=any(f['dying'] or f['rebirth'] for f in frames),scope='Original unsplit chapter only; not independent room gameplay, adjacent traversal, full route, or combined scene acceptance.')
    if frames:
        row['playerMotion']={axis:max(f[axis] for f in frames)-min(f[axis] for f in frames) for axis in ['x','y']}
        row['cameraMotion']={axis:max(f[axis] for f in frames)-min(f[axis] for f in frames) for axis in ['viewX','viewY']}
        row['finalBlendFinished']=not frames[-1]['blending']
        normal=[]
        for frame in frames:
            if frame['dying'] or frame['rebirth']:break
            if not frame['blending']:normal.append(frame)
        row['cameraMotionBeforeDeathWithoutBlend']={axis:max(f[axis] for f in normal)-min(f[axis] for f in normal) for axis in ['viewX','viewY']} if normal else None
        row['switchCounterRange']=[min(f['switches'] for f in frames),max(f['switches'] for f in frames)]
        row['deathOrRebirthStillActiveAtEnd']=frames[-1]['dying'] or frames[-1]['rebirth']
        row['endAtRequestedCheckpointPosition']=abs(frames[-1]['x']-case['recoveryPosition']['x'])<.01 and abs(frames[-1]['y']-case['recoveryPosition']['y'])<.01
    passed=data['failure'] is None and row['expectedSourceObserved'] and row['expectedKeyObserved'] and row['followBindingMatches'] and row['playerCountValues']==[1] and len(row['uniquePlayers'])==1 and row['musicStartValues']==[1] and not row['observedDeath']
    row['cameraIdentityVerified']=data['failure'] is None and row['expectedSourceObserved'] and row['expectedKeyObserved'] and row['followBindingMatches'] and row['playerCountValues']==[1] and len(row['uniquePlayers'])==1 and row['musicStartValues']==[1]
    row['status']='SOURCE_CAMERA_SAMPLE_PASSED' if passed else 'SOURCE_CAMERA_IDENTITY_OBSERVED_WITH_DEATH' if row['cameraIdentityVerified'] and row['observedDeath'] else 'SOURCE_CAMERA_SAMPLE_NOT_PASSED'
    row['followPanningDemonstrated']=case['follow'] and bool(row.get('cameraMotionBeforeDeathWithoutBlend')) and max(row['cameraMotionBeforeDeathWithoutBlend'].values())>.01
    rows.append(row)
complete=len([r for r in rows if r['status']!='NOT_EXECUTED'])==len(cases)
result=dict(authorizedCaseCount=len(cases),executed=sum(r['status']!='NOT_EXECUTED' for r in rows),passed=sum(r['status']=='SOURCE_CAMERA_SAMPLE_PASSED' for r in rows),cameraIdentityVerified=sum(r.get('cameraIdentityVerified',False) for r in rows),allExecuted=complete,independentRoomSamplePassed=False,rows=rows)
(OUT/'camera-samples-summary.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps(result,ensure_ascii=False))
