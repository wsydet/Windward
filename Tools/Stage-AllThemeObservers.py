"""Prepare the next compiled batch outside Assets while the current Play suite runs."""
from pathlib import Path
base=Path('Assets/Game/Module/WindwardFlow')
source=(base/'WindwardRoomChapterParticipant.cs').read_text(encoding='utf-8-sig')
old='        public int Crossings { get; private set; }'
source=source.replace(old,old+'''
        /// <summary>Emitted once at the committed physical boundary crossing, before asynchronous retention refresh.</summary>
        public event Action<WindwardRoomCrossing> Crossed;
''',1)
old='''            CurrentRoom = target; Crossings++;
            UpdateCheckpointOwner(_life.Recovery.Checkpoint?.CheckpointId); RequestRefresh();'''
new='''            string from = CurrentRoom;
            CurrentRoom = target; Crossings++;
            var crossing = new WindwardRoomCrossing(from, target, port, Crossings,
                player.Context.Motor.Position, player.Context.Sensors.Shape.bounds,
                player.Context.JumpWindow.HasGroundSupport, Time.fixedTimeAsDouble);
            if (Crossed != null)
                foreach (Action<WindwardRoomCrossing> observer in Crossed.GetInvocationList())
                    try { observer(crossing); }
                    catch (Exception error) { EmberDebug.LogError("Game.WindwardFlow", error.ToString()); }
            UpdateCheckpointOwner(_life.Recovery.Checkpoint?.CheckpointId); RequestRefresh();'''
assert old in source; source=source.replace(old,new,1)
Path('Tools/Stage2-AllThemeChapter.cs.txt').write_text(source,encoding='utf-8')
source=(base/'Editor/LevelAuthoring/WindwardAllThemeAcceptance.cs').read_text(encoding='utf-8-sig')
source=source.replace('checkpoint,trap,state=', 'checkpoint,trap,actor,state=',1).replace('public bool adjacent;','public bool adjacent,upper;',1)
source=source.replace('DeathContacts.Clear();\n            SessionState.EraseBool','DeathContacts.Clear();ResetExtras();\n            SessionState.EraseBool',1)
source=source.replace('_health.Changed+=_healthChanged;','_health.Changed+=_healthChanged;ObserveExtras();',1)
source=source.replace('''            if(_health!=null&&_healthChanged!=null)''','''            ReleaseExtras();
            if(_health!=null&&_healthChanged!=null)''',1)
source=source.replace('new[]{"WindwardAllThemeAcceptance","WindwardAllThemeAcceptanceCases"}','new[]{"WindwardAllThemeAcceptance","WindwardAllThemeAcceptanceCases","WindwardAllThemeAcceptanceExtras","WindwardAllThemeAcceptanceConnections"}',1)
old='''            if(owner!=null){result.Add(owner.room.RoomId);if(c.adjacent)result.UnionWith(graph.Neighbors(owner.room.RoomId));}'''
new='''            string recoveryRoom=owner!=null?owner.room.RoomId:checkpoint==graph.Room(c.room).LegacyLevelId+"/entry"?c.room:null;
            if(recoveryRoom!=null){result.Add(recoveryRoom);if(c.adjacent)result.UnionWith(graph.Neighbors(recoveryRoom));}'''
assert old in source;source=source.replace(old,new,1)
Path('Tools/Stage2-AllThemeAcceptance.cs.txt').write_text(source,encoding='utf-8')
source=(base/'Editor/LevelAuthoring/WindwardAllThemeAcceptanceCases.cs').read_text(encoding='utf-8-sig')
source=source.replace('            return cases.ToArray();','''            cases.AddRange(ExtraCases());
            return cases.ToArray();''',1)
source=source.replace('            throw new InvalidOperationException("Selected case handler','''            if(c.kind=="Wide")return Wide(c,player,life,chapter);
            if(c.kind=="Cloud")return Cloud(c,player,life,chapter);
            throw new InvalidOperationException("Selected case handler''',1)
old='''            var graph=WindwardFlowModule.Instance.Level.RoomTrial.graph;bool returning='''
new='''            InputKey[] special;if(SpecialConnection(c,player,chapter,out special))return special;
            var graph=WindwardFlowModule.Instance.Level.RoomTrial.graph;bool returning='''
assert old in source;source=source.replace(old,new,1)
old='''                return player.Context.ContactWall==direction?Jump(player,direction):Keys(direction>0?InputKey.D:InputKey.A);'''
new='''                // VeryClose's original floor hazard starts beyond the first support gap; take off from the retained checkpoint ledge.
                if(c.room=="wwr-summit-acaa5d947858add3"&&(Time.timeAsDouble<_jumpUntil||player.Context.JumpWindow.HasGroundSupport&&p.x>298.5f))return Jump(player,1,.28f);
                return player.Context.ContactWall==direction?Jump(player,direction):Keys(direction>0?InputKey.D:InputKey.A);'''
assert old in source;source=source.replace(old,new,1)
Path('Tools/Stage2-AllThemeAcceptanceCases.cs.txt').write_text(source,encoding='utf-8')
print('Staged crossing event and observer hooks only; active Assets are unchanged.')
