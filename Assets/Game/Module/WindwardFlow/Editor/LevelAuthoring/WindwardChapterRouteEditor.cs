using System;
using System.Linq;
using Ember.LevelAuthoring.Editor;
using UnityEditor;
using UnityEngine;

namespace Game.WindwardFlow.Editor
{
    [CustomEditor(typeof(WindwardChapterRoute))]
    public sealed class WindwardChapterRouteEditor : UnityEditor.Editor
    {
        private string _message; private bool _error;
        public override void OnInspectorGUI()
        {
            var route=(WindwardChapterRoute)target;
            EditorGUILayout.HelpBox("章节转换走正式关卡事务；同主题小关仍按空间邻接切换。此处候选不自动采用为正式路线。",MessageType.Info);
            using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))DrawDefaultInspector();
            if(GUILayout.Button("检查章节路线"))
            {try{route.Validate();_message="路线引用/Next与终点资格通过；实际转换见定向运行回执。";_error=false;}catch(Exception e){_message=e.Message;_error=true;}}
            foreach(var link in route.links.Where(l=>l?.source?.RoomTrial?.graph!=null))
            {
                EditorGUILayout.Space();EditorGUILayout.LabelField(link.id,EditorStyles.boldLabel);
                EditorGUILayout.LabelField(link.source.name+" → "+(link.ending?"完成":link.destination?.name??"缺少目标"));
                using(new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling))
                {
                    if(GUILayout.Button("打开此主题小关图"))
                    {WindwardRoomGraphWindow.Open();EditorWindow.GetWindow<WindwardRoomGraphWindow>().SelectGraph(link.source.RoomTrial.graph);}
                    if(GUILayout.Button("从此章默认出生点正式试玩"))
                    {var descriptor=WindwardLevelAuthoringAdapter.Instance.Discover().Single(d=>d.configuration==link.source);EmberLevelTrialSession.Start(descriptor,EmberLevelStartMode.Entrance,Vector2.zero);}
                }
            }
            if(!string.IsNullOrEmpty(_message))EditorGUILayout.HelpBox(_message,_error?MessageType.Error:MessageType.Info);
        }
    }
}
