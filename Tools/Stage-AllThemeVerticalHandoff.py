"""Stage a candidate-only vertical handoff rule outside Assets while Play is active."""
from pathlib import Path
runtime=Path('Assets/Game/Module/WindwardFlow')
editor=runtime/'Editor/LevelAuthoring'
s=(runtime/'WindwardRoomDefinition.cs').read_text(encoding='utf-8-sig')
old='        [SerializeField] private bool _hasDefaultSpawn;'
new='''        [SerializeField, Tooltip("竖向接口等待完整玩家越过边界，避免攀升贴边时提前往返切镜。旧候选默认保持中心点规则。")]
        private bool _wholeBodyVerticalCrossing;
'''+old
assert old in s;s=s.replace(old,new,1)
old='        public bool HasDefaultSpawn => _hasDefaultSpawn;'
assert old in s;s=s.replace(old,'        public bool WholeBodyVerticalCrossing => _wholeBodyVerticalCrossing;\n'+old,1)
Path('Tools/Stage2-AllThemeRoomDefinition-Vertical.cs.txt').write_text(s,encoding='utf-8')
s=(runtime/'WindwardRoomPortal.cs').read_text(encoding='utf-8-sig')
old='        public bool constrainAperture;'
assert old in s;s=s.replace(old,old+'\n        public bool requireWholeBodyCrossing;',1)
old='''            if (crossed) content.owner.Cross(content, portKey, player);'''
new='''            if (requireWholeBodyCrossing)
            {
                var body = player.Context.Sensors.Shape.bounds;
                crossed = side switch { WindwardRoomSide.Right => body.min.x > anchor.x + .02f,
                    WindwardRoomSide.Left => body.max.x < anchor.x - .02f, WindwardRoomSide.Top => body.min.y > anchor.y + .02f,
                    _ => body.max.y < anchor.y - .02f };
            }
            if (crossed) content.owner.Cross(content, portKey, player);'''
assert old in s;s=s.replace(old,new,1)
Path('Tools/Stage2-AllThemeRoomPortal-Vertical.cs.txt').write_text(s,encoding='utf-8')
s=(editor/'WindwardRoomAuthoring.cs').read_text(encoding='utf-8-sig')
old='                    portal.constrainAperture=endpoint.IsOpening;'
new=old+'\n                    portal.requireWholeBodyCrossing=room.WholeBodyVerticalCrossing&&endpoint.side is (WindwardRoomSide.Top or WindwardRoomSide.Bottom);'
assert old in s;s=s.replace(old,new,1)
old='''                        if (port.IsOpening && portals.Length == 1)'''
new='''                        if(portals.Length==1&&portals[0].requireWholeBodyCrossing!=(room.WholeBodyVerticalCrossing&&port.side is (WindwardRoomSide.Top or WindwardRoomSide.Bottom)))
                            Error("实际竖向交接判定与小关声明不一致："+port.Key,room);
'''+old
assert old in s;s=s.replace(old,new,1)
Path('Tools/Stage2-AllThemeRoomAuthoring-Vertical.cs.txt').write_text(s,encoding='utf-8')
s=(editor/'WindwardRoomCreator.cs').read_text(encoding='utf-8-sig')
old='''                so.FindProperty("_legacyLevelId").stringValue=cameraTemplate.LegacyLevelId;'''
new=old+'\n                so.FindProperty("_wholeBodyVerticalCrossing").boolValue=true;'
assert old in s;s=s.replace(old,new,1)
Path('Tools/Stage2-AllThemeRoomCreator-Vertical.cs.txt').write_text(s,encoding='utf-8')
print('Staged definition/portal/sync/creator. No Assets or active Play request changed.')
