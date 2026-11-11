from pathlib import Path
p=Path('Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardAllThemeAcceptance.cs')
s=p.read_text(encoding='utf-8-sig')
old='SessionState.SetInt(Key+".InputBackground",(int)InputSystem.settings.backgroundBehavior);SessionState.SetBool(Key+".Pacing",true);'
new='SessionState.SetInt(Key+".InputBackground",(int)InputSystem.settings.backgroundBehavior);SessionState.SetInt(Key+".EditorInput",(int)InputSystem.settings.editorInputBehaviorInPlayMode);SessionState.SetBool(Key+".Pacing",true);'
assert s.count(old)==1
s=s.replace(old,new)
old='InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;'
new=old+'InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;'
assert s.count(old)==1
s=s.replace(old,new)
old='SessionState.EraseBool(Key+".Pacing");'
new='InputSystem.settings.editorInputBehaviorInPlayMode=(InputSettings.EditorInputBehaviorInPlayMode)SessionState.GetInt(Key+".EditorInput",(int)InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus);'+old
assert s.count(old)==1
s=s.replace(old,new)
old='background=InputSystem.settings.backgroundBehavior.ToString(),devices='
new='background=InputSystem.settings.backgroundBehavior.ToString(),editorInput=InputSystem.settings.editorInputBehaviorInPlayMode.ToString(),devices='
assert s.count(old)==1
p.write_text(s.replace(old,new),encoding='utf-8-sig')
print('R13 test-only editor input routing captured/restored; explicit MCP compile required.')
