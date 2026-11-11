from pathlib import Path
root=Path(__file__).resolve().parents[1]
a=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestAcceptance.cs'
b=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
def replace(s,old,new):
    if s.count(old)!=1:raise RuntimeError('Unexpected source: '+old[:80])
    return s.replace(old,new)
s=a.read_text(encoding='utf-8-sig')
s=replace(s,'new[]{"Crossroad_LeftSlot0","Crossroad_LeftSlot2","TravelWithMantis_Right","FallingMantis_Right"}','new[]{"Crossroad_LeftSlot0","Crossroad_LeftSlot2","TravelWithMantis_Right","FallingMantis_Right","Crossroad_LeftSlot4","TravelWithMantis_RightSlot0"}')
s=replace(s,'States.Concat(new[]{"C-T","C-F"','States.Concat(new[]{"Upper-C-T","Upper-T-C","C-T","C-F"')
s=replace(s,'(candidateRoot==WindwardSizedPortsCandidate.Root&&evidenceRoot==WindwardSizedPortsCandidate.Evidence)))','(candidateRoot==WindwardSizedPortsCandidate.Root&&evidenceRoot==WindwardSizedPortsCandidate.Evidence)||\n                (candidateRoot==WindwardTravelUpperBuilder.Root&&evidenceRoot==WindwardTravelUpperBuilder.Evidence)))')
s=replace(s,'new PlayTick());}','new PlayTick());if(UpperCandidate)EnsureStartupPacing();}')
s=replace(s,'_phaseGameAt=Time.timeAsDouble;_settledAt','_phaseGameAt=Time.timeAsDouble;_fixedAt=Time.fixedTimeAsDouble;_settledAt')
method='''        private static void EnsureStartupPacing()
        {
            if(!EditorApplication.isPlaying||string.IsNullOrEmpty(SessionState.GetString(Key,"")))return;
            if(!SessionState.GetBool(Key+".PacingCaptured",false))
            {
                var record=new{Application.runInBackground,Application.targetFrameRate,scope="Temporary observer startup pacing; no product lifecycle/input changes"};
                SessionState.SetInt(Key+".PreviousFps",Application.targetFrameRate);SessionState.SetBool(Key+".PreviousBackground",Application.runInBackground);SessionState.SetBool(Key+".PacingCaptured",true);
                _frameOrigin=Time.frameCount;_realOrigin=Time.realtimeSinceStartupAsDouble;
                if(Selected!=null)File.WriteAllText(Output+Selected[int.Parse(SessionState.GetString(Key))]+"-startup-pacing.json",Newtonsoft.Json.JsonConvert.SerializeObject(record));
            }
            Application.runInBackground=true;Application.targetFrameRate=60;
        }
'''
# Use explicit fallback on every SessionState read for the currently installed Editor API.
method=method.replace('SessionState.GetString(Key))','SessionState.GetString(Key,"0"))')
s=replace(s,'        private static void Observe()\n',method+'        private static void Observe()\n')
s=replace(s,'if (!EditorApplication.isPlaying) return;\n                    if (_waitingAt','if (!EditorApplication.isPlaying) return;\n                    if(UpperCandidate)EnsureStartupPacing();\n                    if (_waitingAt')
a.write_text(s,encoding='utf-8')
s=b.read_text(encoding='utf-8-sig')
s=replace(s,'=>name=="T-MainSingle"||name=="Mushroom-T"?', '=>UpperCandidate&&name=="T-MainSingle"?"travel-main-prefix":name.StartsWith("Upper-")?"upper-edge-out":name=="T-MainSingle"||name=="Mushroom-T"?')
s=replace(s,'string label=States.Contains(name)?name:name.StartsWith("C-T")?', 'string label=States.Contains(name)?name:name=="Upper-C-T"?"Crossroad_LeftSlot4_Adjacent_Ready":name=="Upper-T-C"?"TravelWithMantis_RightSlot0_Adjacent_Ready":name.StartsWith("C-T")?')
s=replace(s,'            if(_phase=="main-warmup")','            if(UpperCandidate&&_phase.StartsWith("travel-main-"))return TravelMain(name,now,p,ground,life,player);\n            if(_phase.StartsWith("upper-edge-"))return UpperEdge(name,now,p,ground,life,player);\n            if(_phase=="main-warmup")')
s=replace(s,'if(_phase=="ability-wait"){if(ground&&t>.3)', 'if(_phase=="ability-wait"){if(name.StartsWith("Crossroad_LeftSlot4")&&t<.06)keys=Keys(InputKey.A);if(ground&&t>.3)')
s=replace(s,'if(name=="C-T-MainAdjacent")Phase("t-low-approach",now);','if(name=="C-T-MainAdjacent")Phase(UpperCandidate?"travel-main-prefix":"t-low-approach",now);')
pos=s.rfind('\n    }\n}')
if pos<0:raise RuntimeError('Class boundary missing')
s=s[:pos]+'\n'+(root/'Tools/Stage2-TravelUpperRoute.cs.txt').read_text(encoding='utf-8')+s[pos:]
b.write_text(s,encoding='utf-8')
print('Extended the existing explicitly-selected observer; legacy route behavior stays behind its original candidate gate.')
