"""Read-only legacy source audit and extraction of existing Unity observations.

The legacy calculation is a source-derived, obstacle-free estimate, NOT an old
Unity execution or a product acceptance test. Never writes into Mountain.
"""
import csv
import hashlib
import itertools
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OLD = ROOT.parent / 'Mountain'
OUT = ROOT / 'docs/implementation/evidence'
STEM = 's2-keyboard-manual-20261020-115001'


def read_rows(path):
    return list(csv.DictReader(path.read_text(encoding='utf-8-sig').splitlines()[1:], delimiter='\t'))


def main():
    rows = read_rows(OUT / (STEM + '.motion.tsv'))
    starts = [i for i, r in enumerate(rows) if r['state'] == 'windward-flag-air'
              and (i == 0 or rows[i-1]['state'] != r['state'])]
    observations = []
    cropped = []
    for index in starts:
        section = rows[index:index+71]
        start = section[0]
        recoil = next(r for r in section if abs(float(r['vx'])) >= 14.99)
        direction = -1 if float(recoil['vx']) > 0 else 1
        x0, y0, t0 = (float(start[k]) for k in ('x', 'y', 'time'))
        # Runtime collider read: size=(1,1.75), zero offset, scale=(1,1).
        # At this wave generation both position and vertical speed stayed fixed.
        near, bottom = x0 + direction * .6, y0 - .875
        first = next(r for r in section if direction * (float(r['x']) - near) + .5 > 0)
        top = float(first['y']) + .875
        prev = section[section.index(first)-1]
        edge_x = near - direction*.5
        alpha = (edge_x-float(prev['x']))/(float(first['x'])-float(prev['x']))
        edge_top = float(prev['y']) + alpha*(float(first['y'])-float(prev['y'])) + .875
        observations.append(dict(direction=direction, start=start,
            inferredFieldNearX=near, inferredFieldBottomY=bottom,
            maxRetreat=max(-direction*(float(r['x'])-x0) for r in section),
            firstHorizontalOverlap=first,
            elapsedAtOverlap=float(first['time'])-t0,
            playerTopAtOverlap=top, verticalGapAtOverlap=bottom-top,
            interpolatedGapAtHorizontalEntry=bottom-edge_top,
            weakWindSpeedObserved=any(abs(float(r['vx']) - direction*15) < .001
                                      and float(r['time']) > float(first['time']) for r in section),
            caveat='Field bounds reconstructed from generation code and frozen offset; no contact count was logged. Left wave includes a wall-top landing.'))
        cropped.extend(section)
    with (OUT / 's2-own-wind-reentry-motion-excerpt.tsv').open('w', encoding='utf-8', newline='') as f:
        writer = csv.DictWriter(f, fieldnames=rows[0].keys(), delimiter='\t')
        writer.writeheader()
        writer.writerows(cropped)

    player = (OLD / 'Assets/Prefab/Player.prefab').read_text(encoding='utf-8')
    def value(name):
        return float(re.search(r'^  '+re.escape(name)+r': ([\d.\-]+)$', player, re.M)[1])
    params = {k: value(k) for k in ('backSpeedX', 'backJumpSpeedY', 'posLimitSpeedX',
        'negaLimetSpeedX', 'posAirAccX', 'negaAirAccX', 'overAirNegaAccX',
        'airAccY', 'airSlowAccY', 'airSlowSpeedY', 'airDownMaxSpeedY', 'airOverAccY')}
    clip = (OLD / 'Assets/Anim/temp-anim/temp-air flag.anim').read_text(encoding='utf-8')
    events = {name: round(float(t)*60) for t, name in re.findall(r'- time: ([\d.]+)\n    functionName: (\w+)', clip)}
    # Start at field generation, after preparatory braking. Forward input held.
    # Sweep +/- one fixed step independently for rebound/release animation events
    # and held/released jump. Excludes geometry, external wind and new jumps.
    estimates = []
    for mid_shift, free_shift, held in itertools.product((-1, 0, 1), (-1, 0, 1), (False, True)):
        x = y = vy = 0.0
        vx = -params['backSpeedX']
        first = None
        minimum_x = 0.0
        for frame in range(events['FlagStart'], 100):
            if frame == events['FlagMid'] + mid_shift:
                vy = params['backJumpSpeedY']
            if frame >= events['TempFree'] + free_shift:
                slow = frame < events['FlagEnd'] or held
                if -params['airSlowSpeedY'] <= vy <= params['airSlowSpeedY'] and slow:
                    vy -= params['airSlowAccY']
                elif vy > params['airDownMaxSpeedY']:
                    vy -= params['airAccY']
                elif vy < params['airDownMaxSpeedY']:
                    vy += params['airOverAccY']
                if params['airDownMaxSpeedY']-params['airOverAccY'] <= vy <= params['airDownMaxSpeedY']+params['airAccY']:
                    vy = params['airDownMaxSpeedY']
                if 0 <= vx <= params['posLimitSpeedX']:
                    vx += params['posAirAccX']
                elif vx > params['posLimitSpeedX']:
                    vx -= value('overAirPosAccX')
                elif params['negaLimetSpeedX'] <= vx <= 0:
                    vx += params['negaAirAccX']
                else:
                    vx += params['overAirNegaAccX']
            x += vx/60
            y += vy/60
            minimum_x = min(minimum_x, x)
            # Original player faces right with x scale=-1: collider center +.09246576.
            # Use the union's widest extent (.9 trigger) and highest top (1.683868).
            # This generously bounds either original collider's possible overlap.
            if x + .09246576 + .45 > .6:
                first = dict(secondsAfterGeneration=(frame-events['FlagStart']+1)/60,
                    rootX=x, rootY=y, generousTop=y+1.683868,
                    overlapsVertically=y+1.683868 >= 0, maxRetreat=-minimum_x)
                break
        estimates.append(dict(midShift=mid_shift, releaseShift=free_shift, jumpHeld=held, firstHorizontalOverlap=first))

    paths = ['Assets/Script/PlayerControl.cs', 'Assets/Script/WindArea.cs',
             'Assets/Prefab/Player.prefab', 'Assets/Prefab/Wind.prefab',
             'Assets/Anim/temp-anim/temp-air flag.anim', 'Assets/Anim/temp-anim/temp-player.controller',
             'ProjectSettings/TimeManager.asset']
    result = dict(kind='existing Unity observation plus source-derived estimate; NOT old Unity runtime validation',
        manualSource=STEM, observations=observations, legacyPrefabParameters=params,
        legacyEventFramesAt60Hz=events, legacyEstimates=estimates,
        legacySourceHashes={p: hashlib.sha256((OLD/p).read_bytes()).hexdigest() for p in paths})
    target = OUT / 's2-own-wind-reentry-audit.json'
    target.write_text(json.dumps(result, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    print(json.dumps(dict(observations=observations,
        legacyEstimateCases=len(estimates), legacyEstimateOverlapCases=sum(x['firstHorizontalOverlap']['overlapsVertically'] for x in estimates),
        legacyReturnTimeRange=[min(x['firstHorizontalOverlap']['secondsAfterGeneration'] for x in estimates),max(x['firstHorizontalOverlap']['secondsAfterGeneration'] for x in estimates)],
        legacyTopRange=[min(x['firstHorizontalOverlap']['generousTop'] for x in estimates),max(x['firstHorizontalOverlap']['generousTop'] for x in estimates)]),ensure_ascii=False,indent=2))


if __name__ == '__main__':
    main()
