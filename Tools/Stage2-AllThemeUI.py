"""Apply the scoped UI adjustment after batch asset creation has completed."""
from pathlib import Path
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs')
s=p.read_text(encoding='utf-8-sig')
old='            toolbar.Add(new ToolbarButton(()=>WindwardRoomCreationWindow.Open(_graph)){text="新建小关"});'
new=old+'''
            var chapters=new ToolbarMenu{text="主题"};
            foreach(string chapter in new[]{"Prologue","Forest","Summit"})
            {
                string selected=chapter;
                chapters.menu.AppendAction(chapter=="Prologue"?"序章":chapter=="Forest"?"森林":"山顶",_=>
                {
                    string path=WindwardAllThemeBatchBuilder.Root+"/"+selected+"/"+selected+"_Graph.asset";
                    var graph=AssetDatabase.LoadAssetAtPath<WindwardRoomGraph>(path);
                    if(graph==null){Report("此主题的批量候选尚未生成。",true);return;}
                    SelectGraph(graph);Report((selected=="Prologue"?"序章":selected=="Forest"?"森林":"山顶")+" · "+graph.nodes.Length+"个小关候选；连接验收状态见逐项回执。");
                });
            }
            toolbar.Add(chapters);'''
assert old in s;s=s.replace(old,new,1)
old='''                if(_startKind==1&&string.IsNullOrEmpty(_trial.RoomTrial.startPort)){validStart=false;EditorGUILayout.HelpBox("此预设使用小关默认点，请选择默认出生点。",MessageType.Info);}'''
new='''                string arrivalPort=null;
                if(_startKind==1)
                {
                    var entries=room.ActiveEndpoints.Where(p=>p.entrance).ToArray();
                    if(entries.Length==0){validStart=false;EditorGUILayout.HelpBox("本小关尚无已启用的入口。",MessageType.Info);}
                    else
                    {
                        string preferred=entries.Any(p=>p.Key==_selectedPort)?_selectedPort:entries.Any(p=>p.Key==_trial.RoomTrial.startPort)?_trial.RoomTrial.startPort:entries[0].Key;
                        int chosen=EditorGUILayout.Popup("到达入口",Array.FindIndex(entries,p=>p.Key==preferred),entries.Select(p=>p.Key).ToArray());
                        arrivalPort=_selectedPort=entries[chosen].Key;
                    }
                }'''
assert old in s;s=s.replace(old,new,1)
s=s.replace('Start(_trial,_startKind==2?_checkpointId:null,_startKind==0);','Start(_trial,_startKind==2?_checkpointId:null,_startKind==0,arrivalPort);',1)
s=s.replace('public static void Start(WindwardLevel level,string checkpointId=null,bool useRoomDefault=false)','public static void Start(WindwardLevel level,string checkpointId=null,bool useRoomDefault=false,string arrivalPort=null)',1)
s=s.replace('useRoomDefault?room.DefaultSpawn:preset.StartSpawn,checkpointId);','useRoomDefault?room.DefaultSpawn:!string.IsNullOrEmpty(arrivalPort)?room.Port(arrivalPort).spawn:preset.StartSpawn,checkpointId);',1)
p.write_text(s,encoding='utf-8')
print('Updated chapter navigation and entrance selection independent of the six per-room arrival-state presets.')
