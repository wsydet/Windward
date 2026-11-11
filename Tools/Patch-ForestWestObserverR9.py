"""Reuse the established real-input flag-jump window; never changes physics or eligibility."""
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
s=p.read_text(encoding='utf-8')
if 't-low-flight' in s:raise RuntimeError('R9 already applied')
s=s.replace('keys=t<.08?Keys(InputKey.D,InputKey.Space)', 'keys=t<.16?Keys(InputKey.D,InputKey.Space)')
s=s.replace('p.x<190.15f&&player.Context.JumpWindow.CanJump','p.x<190.75f&&player.Context.JumpWindow.CanJump').replace('else if(p.x<189.4f)throw','else if(p.x<190.2f)throw')
s=s.replace('if(p.x<180.2f&&p.y>163.8f)', 'if(p.x<181.4f&&p.y>163.8f)')
# The original checkpoint floor is wider and safer than its left edge; original source wind origin matters.
s=s.replace('BrakeAim(player,191.5f)','BrakeAim(player,193)').replace('Mathf.Abs(p.x-191.5f)','Mathf.Abs(p.x-193)')
s=s.replace('private static bool _carrierDisplaced,','private static Action _flagInputBefore;private static bool _flagJumpQueued;private static int _flagJumpMark;\n        private static bool _carrierDisplaced,')
s=s.replace('_carrierDisplaced=_deathResetObserved=', '_flagJumpQueued=false;_flagJumpMark=0;_carrierDisplaced=_deathResetObserved=')
s=s.replace('private static void ReleaseMechanisms(){','private static void ReleaseMechanisms(){if(_flagInputBefore!=null){UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;_flagInputBefore=null;}')
s=s.replace('name=="Carrier-F"||name=="F-MainSingle"?"f-entry":','name=="T-MainSingle"?"t-low-approach":name=="Carrier-F"||name=="F-MainSingle"?"f-entry":')
s=s.replace('if(name=="C-T-MainAdjacent")Phase("travel-approach",now);','if(name=="C-T-MainAdjacent")Phase("t-low-approach",now);')
index=s.index('        private static bool Has(')
helper='''        private static void QueueOriginalFlagJump(WindwardFlagSession flag)
        {
            if(_flagInputBefore!=null)UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;
            _flagJumpQueued=false;_flagJumpMark=flag.FlagJumpCount;int generation=_caseGeneration;
            _flagInputBefore=()=>{
                if(generation!=_caseGeneration||_flagJumpQueued||_keyboard==null||!_keyboard.added||!flag.InAction||
                    UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic||
                    flag.ActionElapsed<flag.Tuning.GenerateTime-Time.fixedDeltaTime*.5f)return;
                _flagJumpQueued=true;
                LaunchEvents.Add(new{kind="existing-flag-jump-input",elapsed=EditorApplication.timeSinceStartup-_at,flag.ActionElapsed,flag.Tuning.GenerateTime,flag.Tuning.ReboundTime});
                UnityEngine.InputSystem.InputSystem.QueueStateEvent(_keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(InputKey.A,InputKey.J,InputKey.Space));
            };
            UnityEngine.InputSystem.InputSystem.onBeforeUpdate+=_flagInputBefore;
        }
'''
s=s[:index]+helper+s[index:]
index=s.index('            if(_phase=="f-entry")')
branch='''            if(_phase=="t-low-approach"){keys=BrakeAim(player,200.6f);if(ground&&Mathf.Abs(p.x-200.6f)<.15f&&Mathf.Abs(player.Context.Motor.Velocity.x)<.5f)Phase("t-low-face",now);}
            else if(_phase=="t-low-face"){keys=Keys(InputKey.A);if(t>.06){_waveMark=flag.GeneratedCount;QueueOriginalFlagJump(flag);Phase("t-low-wave",now);keys=Keys(InputKey.A,InputKey.J);}}
            else if(_phase=="t-low-wave"){keys=_flagJumpQueued?Keys(InputKey.A,InputKey.J,InputKey.Space):Keys(InputKey.A,InputKey.J);if(flag.FlagJumpCount>_flagJumpMark){UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=_flagInputBefore;_flagInputBefore=null;Phase("t-low-flight",now);}else if(t>1)throw new InvalidOperationException("Existing grounded flag-jump input window was not accepted");}
            else if(_phase=="t-low-flight"){keys=t<.23?Keys(InputKey.A,InputKey.Space):ground?AutoJump(player,-1,.24f):Aim(player,carrier.transform.position.x);if(carrier.HasRider)Phase("t-low-ride",now);}
            else if(_phase=="t-low-ride"){keys=Keys();if(carrier.LaunchCount>0&&p.y>136&&ground&&player.Context.JumpWindow.CanJump){Phase("t-low-depart",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>8)throw new InvalidOperationException("Original carrier did not reach original up mushroom from low source wind");}
            else if(_phase=="t-low-depart"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(t>.22&&p.y>139&&p.x<180&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else '''
s=s[:index]+branch+s[index:].replace('            if(_phase=="f-entry")','if(_phase=="f-entry")',1)
p.write_text(s,encoding='utf-8')
print('Prepared original ground flag-jump input, low wind origin, safe checkpoint and proven coyote threshold')
