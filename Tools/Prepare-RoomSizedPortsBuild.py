"""Prepare isolated native check and exact dirty-workspace restoration for this revision."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
source=(root/'Tools/Run-ForestWestR2Player.py').read_text(encoding='utf-8')
source=source.replace('stage2-forest-west-20261030','stage2-room-sized-ports-20261030').replace('Stage2-ForestWest-R2-20261030','Stage2-RoomSizedPorts-R1-20261030').replace('forest-west','room-sized-ports')
target=root/'Tools/Run-RoomSizedPortsPlayer.py'
assert not target.exists();target.write_text(source,encoding='utf-8')
plan=root/'Tools/Stage2-RoomSizedPortsPlayerPlan.json'
assert not plan.exists();plan.write_bytes((root/'Tools/Stage2-ForestWestPlayerPlan.json').read_bytes())
source=(root/'Tools/Restore-ForestWestBuildSideEffects.py').read_text(encoding='utf-8')
source=source.replace("generated=backup/('build-generated' if revision=='R1' else 'build-r2-generated')","generated=root/'.utmp/stage2-room-sized-ports-20261030/build-generated'")
source=source.replace("revision not in ('R1','R2')","revision != 'R1'").replace('stage2-forest-west-20261030\'/receipt','stage2-room-sized-ports-20261030\'/receipt')
target=root/'Tools/Restore-RoomSizedPortsBuildSideEffects.py'
assert not target.exists();target.write_text(source,encoding='utf-8')
print('Prepared new build runner, plan, restoration guard; no Player launched.')
