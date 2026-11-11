"""Create a separately keyed observer; never modify the accepted AllThemes observer or receipts."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
folder=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
for suffix in ['', 'Cases','Connections','Extras']:
    source='WindwardAllThemeAcceptance'+suffix
    target='WindwardConnectionClosureAcceptance'+suffix
    path=folder/(target+'.cs')
    if path.exists():raise RuntimeError('Preserve existing observer')
    code=(folder/(source+'.cs')).read_text(encoding='utf-8-sig')
    code=code.replace('WindwardAllThemeAcceptance','WindwardConnectionClosureAcceptance').replace('WindwardAllThemeBatchBuilder','WindwardConnectionClosureBuilder').replace('Windward.AllTheme.Acceptance','Windward.ConnectionClosure.Acceptance').replace('centralized-run-authorization.json','targeted-run-authorization.json')
    if suffix=='':
        code=code.replace('if(c.kind=="Connection"){mode=', 'if(c.kind=="Connection"||c.kind=="State"&&!string.IsNullOrEmpty(c.port)){mode=')
        code=code.replace('if(now-_waitingAt>55)','if(now-_waitingAt>75)')
    elif suffix=='Cases':
        code=code.replace('cases.AddRange(ExtraCases());','cases.AddRange(ExtraCases());\n            cases.AddRange(ClosureCases());')
        code=code.replace('InputKey[] special;if(SpecialConnection(c,player,chapter,out special))return special;','if(c.id=="Walk-Summit-00")return WalkSeam(c,player,life,chapter);\n            InputKey[] special;if(SpecialConnection(c,player,chapter,out special))return special;')
    elif suffix=='Connections':
        code=code.replace('keys=null;if(c.id=="Edge-Summit-07")','keys=null;if(c.id=="Edge-Forest-18")return ClosureVertical(c,player,chapter,out keys);if(c.id=="Edge-Summit-07")')
    path.write_text(code,encoding='utf-8')
print('Created4 closure-specific observer files; original observer unchanged')
