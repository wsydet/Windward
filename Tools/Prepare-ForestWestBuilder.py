"""Extend the immutable fourteen-room sample with the two actual west camera segments."""
import json,re
from ForestWestRecipeTransform import adapt
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
out=folder/'WindwardForestWestBuilder.cs'
if out.exists():raise RuntimeError('Preserve existing builder')
catalog=json.loads((root/'Migration/Mountain/room-reconstruction-catalog.json').read_text(encoding='utf-8-sig'))
live=json.loads((root/'docs/implementation/evidence/stage2-forest-west-20261030/ports-and-carrier-source.json').read_text(encoding='utf-8-sig'))
roots=set(live['roots'])
extras=[]
for block,hazards in [('forest/1128353692',[84680227,955509248,1706781410]),('forest/608916339',[154086438,485134522,1090900452,1817493789])]:
    room=next(r for r in catalog['rooms'] if r['id']==block)
    names=[v for v in room['objectIds'] if v in roots and not v.startswith(block+'/')]
    names += [f'forest/{i}/danger-9159914072777334422' for i in hazards]
    assert len(names)==len(set(names)) and all(n in roots for n in names)
    extras.append(names)
s=(folder/'WindwardForestJunctionBuilder.cs').read_text(encoding='utf-8-sig')
head=s[:s.index('        private static void Span(')]
head=head.replace('WindwardForestJunctionBuilder','WindwardForestWestBuilder').replace('ForestJunction20261029','ForestWest20261030').replace('stage2-forest-junction-20261029','stage2-forest-west-20261030').replace('ForestJunctionHost','ForestWestHost')
head=head.replace('WindwardForestHubBuilder','WindwardForestJunctionBuilder').replace('ForestHubHost','ForestJunctionHost')
head=head.replace('"PlatformlessJump" };','"PlatformlessJump", "TravelWithMantis", "FallingMantis" };')
a=head.index('        private static readonly string[] Blocks');b=head.index('        private static IEnumerable<T>',a)
new='''        private static readonly string[] Blocks = { "forest/1128353692/", "forest/608916339/" };
        private static readonly string[] NewIds = { "wwr-forest-dfbe1907e814fd54", "wwr-forest-27d45be2ec25626f" };
        private static readonly string[][] Extras = {
'''+',\n'.join('            new[]{'+','.join(json.dumps(x) for x in v)+'}' for v in extras)+'''\n        };
'''
head=head[:a]+new+head[b:]
head=head.replace('i < 12','i < 14').replace('i - 12','i - 14').replace('i == 12','i == 14')
head=head.replace('i == 14 ? 120.66f : 147.66f','i == 14 ? 134.66f : 166.66f')
head=head.replace('"墙间蒲公英 · Between Wall and Dandelion" : "无平台跳跃 · Platformless Jump"','"螳螂同行 · Travel with Mantis" : "下落螳螂 · Falling Mantis"')
head=head.replace('"原秘密墙、塌陷平台、四蒲公英、方向蘑菇、贴纸8、三危险区与检查点保持；独立通行/路线/恢复待验，未评级。" : "原两塌陷平台、两蒲公英、两方向蘑菇、四危险区与检查点保持；独立通行/路线/恢复待验，未评级。"','"原螳螂承载/风响应、上弹蘑菇、三危险区、检查点、贴纸1/11及秘密墙保持；独立通行、恢复和连续路线待验，未评级。" : "原下落螳螂、三蒲公英、方向蘑菇、四危险区、检查点、贴纸9及秘密墙保持；独立通行、恢复和连续路线待验，未评级。"')
head=head.replace('new Rect(243, 113.75f, 40, 24) : new Rect(243, 142.75f, 40, 23)','new Rect(163, 128.75f, 40, 24) : new Rect(163, 152.75f, 40, 23)')
head=head.replace('accepted twelve-room sample in a separate fourteen-room','accepted fourteen-room sample in a separate sixteen-room')
helpers=s[s.index('        private static void Span('):s.index('        private static object Sync(')]
tail=(root/'Tools/Stage2-ForestJunctionBuilderTail.cs.txt').read_text(encoding='utf-8-sig')
tail=tail.replace('ForestJunction_Graph','ForestWest_Graph').replace('ForestJunctionHost','ForestWestHost').replace('windward-forest-junction-','windward-forest-west-').replace('森林双分支','森林西侧载具')
tail=tail.replace('if(index==11)max.x=243;else min.x=243;','if(index==11)min.x=203;else max.x=203;')
a=tail.index('            Span(rooms[11]');b=tail.index('            var active=',a)
tail=tail[:a]+'''            Span(rooms[11],WindwardRoomSide.Left,127.75f,175.75f);
            Span(rooms[14],WindwardRoomSide.Right,132.75f,138.75f);Span(rooms[15],WindwardRoomSide.Right,164.75f,170.75f);
            Port(rooms[11],WindwardRoomSide.Left,new Vector2(208.5f,136.66f),new Vector2(1,6),2);
            Port(rooms[11],WindwardRoomSide.Left,new Vector2(206.9f,168.66f),new Vector2(1,6),0);
            Port(rooms[14],WindwardRoomSide.Right,new Vector2(201f,134.66f),new Vector2(1,6));
            Port(rooms[15],WindwardRoomSide.Right,new Vector2(202f,168.66f),new Vector2(1,6));
            Text(rooms[11],"_normalization",new SerializedObject(rooms[11]).FindProperty("_normalization").stringValue+"；本West副本新增左侧固定区段y[127.75,175.75]：Left/2(203,135.75)接Travel，Left/0(203,167.75)接Falling；出生(208.5,136.66)/(206.9,168.66)。检测左边203.75到203，原底口/右口/地图/检查点/跟随镜头保持；新往返及自身恢复待验。");
            Text(rooms[11],"_validationStatus","十四节点已通过范围保持；本West两个新左口、邻接和原Crossroad自身死亡恢复待验，未评级。");
            Text(rooms[14],"_normalization","原右口地面133.75，实际走廊对接x203；Right/1锚点(203,135.75)，固定区段y[132.75,138.75]，6高检测。原右地面出生(201,134.66)；恢复(201,135.25)到(201,134.66)，检查点触发区不动。镜头检测右边202.25到203。原内部地图/载具/危险区保持，其他出入口尚未登记，通行待验。");
            Text(rooms[15],"_normalization","原右口原地形/生成木支撑顶167.75；Right/1锚点(203,167.75)，固定区段y[164.75,170.75]，6高检测。出生(202,168.66)；恢复(193,167)到(193,166.66)，触发区不动。镜头检测右边202.25到203。原内部地图/载具/危险区保持，其他出入口尚未登记，通行待验。");
''' +tail[b:]
tail=tail.replace('for(int i=11;i<14;i++)','foreach(int i in new[]{11,14,15})')
tail=tail.replace('WindwardForestHubBuilder.Root+"/ForestHub_Graph.asset"','WindwardForestJunctionBuilder.Root+"/ForestJunction_Graph.asset"')
tail=tail.replace('fromPort="Right/2",toRoom=rooms[12].RoomId,toPort="Left/1"','fromPort="Left/2",toRoom=rooms[14].RoomId,toPort="Right/1"').replace('fromPort="Right/0",toRoom=rooms[13].RoomId,toPort="Left/1"','fromPort="Left/0",toRoom=rooms[15].RoomId,toPort="Right/1"')
out.write_text(adapt(head+helpers+tail),encoding='utf-8')
print(json.dumps(dict(builder=str(out.relative_to(root)),extras=extras),ensure_ascii=False))
