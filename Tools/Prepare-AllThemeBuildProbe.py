"""Stage a scoped extension; import only after the active Play batch is fully cleaned."""
from pathlib import Path
source=Path('Assets/Game/Module/WindwardFlow/WindwardAuthoringBuildProbe.cs').read_text(encoding='utf-8-sig')
old='        [SerializeField] private WindwardLevel _level;'
new=old+'\n        [SerializeField] private WindwardLevel[] _testLevels = Array.Empty<WindwardLevel>();'
assert old in source;source=source.replace(old,new,1)
old='''            string root=args[index+1]; string failure=null;
            try
            {'''
new='''            string root=args[index+1]; string failure=null;
            try
            {
                int selection=Array.IndexOf(args,"-windward-authoring-level");
                if(selection>=0)
                {
                    if(selection+1>=args.Length)throw new InvalidOperationException("缺少构建测试关卡身份。");
                    string requested=args[selection+1];
                    var choices=(_testLevels??Array.Empty<WindwardLevel>()).Where(level=>level!=null&&level.LevelId==requested).ToArray();
                    if(choices.Length!=1)throw new InvalidOperationException("构建测试关卡不在本引导的明确白名单内。");
                    _level=choices[0];
                }'''
assert old in source;source=source.replace(old,new,1)
source=source.replace('using System.IO;','using System.IO;\nusing System.Linq;',1)
Path('Tools/Stage2-AllThemeBuildProbe.cs.txt').write_text(source,encoding='utf-8')
print('Staged explicit native level whitelist; old probes without selection remain unchanged.')
