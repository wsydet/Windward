"""Trace-driven formal-input corrections and complete reciprocal load-set assertions."""
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
s=p.read_text(encoding='utf-8')
if 'edge-return-stable' in s:raise RuntimeError('R5 already applied')
s=s.replace('{"Carrier-F",new(171.5f,165.66f)}','{"Carrier-F",new(195.5f,168.66f)}').replace('{"Mushroom-T",new(198.5f,137.66f)}','{"Mushroom-T",new(185.25f,133.66f)}')
s=s.replace('name=="Wind-F"?"wind-face":','name=="Carrier-F"?"f-wind-face":name=="Wind-F"?"wind-face":')
s=s.replace('if(chapter.CurrentRoom==C&&ground&&p.x>204.3f){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=1&&life.CompletedRecoveries==0,null);return(true,keys);}', 'if(chapter.CurrentRoom==C&&ground&&p.x>204.3f){Phase("edge-return-stable",now);keys=Keys();}')
needle='            return(false,keys);\n        }\n        private static (bool finished,InputKey[] keys) LaunchCase'
s=s.replace(needle,'''            else if(_phase=="edge-return-stable"){bool settled=Settle(player,204.5f,out keys);var expected=WindwardFlowModule.Instance.Level.RoomTrial.graph.Neighbors(C).Append(C).ToHashSet();if(settled&&t>.8&&expected.SetEquals(chapter.LoadedRoomIds)){Finish(name,chapter.Crossings>=2&&chapter.UnloadCount>=4&&chapter.LoadCount>=10&&life.CompletedRecoveries==0,null);return(true,keys);}else if(t>8)throw new InvalidOperationException("Returned neighbor set did not completely reload");}
            return(false,keys);
        }
        private static (bool finished,InputKey[] keys) LaunchCase''')
a=s.index('            if(name=="Mushroom-T"){');b=s.index('}else if(name=="Mushroom-F")',a)
s=s[:a]+'            if(name=="Mushroom-T"){keys=Keys(InputKey.A);'+s[b:]
s=s.replace('if(_phase=="travel-approach"){', '''if(_phase=="f-wind-face"){if(ground&&t>.2){_carrierOriginalX=carrier.transform.position.x;_waveMark=flag.GeneratedCount;Phase("f-wind-generate",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="f-wind-generate"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-wind-land",now);}
            else if(_phase=="f-wind-land"){keys=BrakeAim(player,199.5f);if(ground&&flag.CanWave&&t>.25)Phase("falling-approach",now);}
            else if(_phase=="travel-approach"){''')
s=s.replace('if(p.x<196.2f&&ground)', 'if(p.x<196.2f)')
s=s.replace('if(Settle(player,195.5f,out keys))Phase("carrier-approach",now);','keys=BrakeAim(player,195.5f);if(ground&&Mathf.Abs(p.x-195.5f)<.25f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f&&t>.2)Phase("carrier-approach",now);')
s=s.replace('if(carrier.LaunchCount>0&&p.y>143){Phase("route-left",now);keys=Keys(InputKey.A);}', 'if(p.x<188.5f&&t>.35){Phase("travel-mushroom",now);keys=Keys(InputKey.A,InputKey.Space);}')
s=s.replace('else if(_phase=="falling-depart")', '''else if(_phase=="travel-mushroom"){keys=t<.16?Keys(InputKey.A,InputKey.Space):BrakeAim(player,184);if(Has("forest/31322592/")){Phase("travel-launch-exit",now);keys=Keys(InputKey.A);}}
            else if(_phase=="travel-launch-exit"){keys=Keys(InputKey.A);if(p.y>142.5f&&p.x<177.5f&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="travel-exit-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("route-left",now);else if(t>1)throw new InvalidOperationException("Formal Travel exit air wave was not accepted");}
            else if(_phase=="falling-depart")''')
s=s.replace('(!travel||CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/")))','(!travel||Has("forest/31322592/"))')
s=s.replace('name=="Carrier-F"?"f-wind-face":','name=="Carrier-F"||name=="F-MainSingle"?"f-entry":')
s=s.replace('if(_phase=="f-wind-face"){','if(_phase=="f-entry"){keys=p.x>194.5f?AutoJump(player,-1,.22f):BrakeAim(player,193);if(ground&&p.y<167&&Mathf.Abs(p.x-193)<.3f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("f-wind-face",now);}\n            else if(_phase=="f-wind-face"){')
s=s.replace('keys=BrakeAim(player,199.5f);if(ground&&flag.CanWave&&t>.25)Phase("falling-approach",now);','keys=BrakeAim(player,193);if(ground&&flag.CanWave&&t>.25){Phase("f-gap",now);keys=Keys(InputKey.A,InputKey.Space);}')
s=s.replace('else if(_phase=="travel-approach"){','''else if(_phase=="f-gap"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<185.5f&&p.y<168.5f&&p.y>164.3f){_waveMark=flag.GeneratedCount;Phase("f-gap-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="f-gap-wave"){keys=Keys(InputKey.D,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("f-flight",now);else if(t>1)throw new InvalidOperationException("Formal Falling gap air wave not accepted");}
            else if(_phase=="f-flight"){keys=BrakeAim(player,173.2f);if(carrier.HasRider)Phase("f-ridden",now);else if(ground&&p.y>165.4f&&p.y<166.1f&&p.x>172.8f&&p.x<173.5f)Phase("f-carrier-wait",now);}
            else if(_phase=="f-carrier-wait"){keys=BrakeAim(player,173.2f);if(carrier.transform.position.y<167&&carrier.Support.Velocity.sqrMagnitude<.03f&&ground&&t>.2)Phase("f-board",now);}
            else if(_phase=="f-board"){keys=t<.24?Keys(InputKey.A,InputKey.Space):BrakeAim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("f-ridden",now);}
            else if(_phase=="f-ridden"){if(t>.25){if(name=="Carrier-F"){Finish(name,_rode&&WindAffected.Contains(carrier.name)&&Mathf.Abs(carrier.transform.position.x-_carrierOriginalX)>.3f&&life.CompletedRecoveries==0,null);return(true,keys);}Phase("f-leave",now);keys=Keys(InputKey.D,InputKey.Space);}}
            else if(_phase=="f-leave"){keys=t<.22?Keys(InputKey.D,InputKey.Space):BrakeAim(player,173.2f);if(t>.3&&ground&&player.Context.Support.Source!=carrier.Support&&p.x>172.8f&&Mathf.Abs(p.y-165.66f)<.15f){Finish(name,_rode&&life.CompletedRecoveries==0,null);return(true,keys);}}
            else if(_phase=="travel-approach"){''')
p.write_text(s,encoding='utf-8')
print('Prepared complete return-neighbor checks, original support local starts and continuous carrier-to-mushroom input')
