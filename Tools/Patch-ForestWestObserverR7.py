"""Correct the two retained collision/height failures with formal input, preserving all receipts."""
from pathlib import Path
p=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs'
s=p.read_text(encoding='utf-8')
if 'travel-refresh' in s:raise RuntimeError('R7 already applied')
s=s.replace('keys=AutoJump(player,1,.35f);if(p.x>172&&p.y>145.3f)', 'keys=Keys(InputKey.D);if(p.x>171.2f&&p.y>140.5f)')
s=s.replace('Phase("f-gap",now);keys=Keys(InputKey.A,InputKey.Space);','Phase("f-gap",now);keys=Keys(InputKey.A);')
s=s.replace('else if(_phase=="f-gap"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<185.5f&&p.y<168.5f&&p.y>164.3f)',
'''else if(_phase=="f-gap"){keys=Keys(InputKey.A);if(p.x<190.75f&&player.Context.JumpWindow.CanJump){Phase("f-gap-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(p.x<190.2f)throw new InvalidOperationException("Original edge jump opportunity unavailable; do not substitute air jump");}
            else if(_phase=="f-gap-jump"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(p.x<184.1f&&p.y>164.3f)''')
s=s.replace('else if(travel){if(p.x<188.5f&&t>.35){Phase("travel-mushroom",now);keys=Keys(InputKey.A,InputKey.Space);}}',
'''else if(travel){if(t>.2&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-refresh",now);keys=Keys(InputKey.A,InputKey.J);}}''')
s=s.replace('else if(_phase=="travel-mushroom"){',
'''else if(_phase=="travel-refresh"){keys=Keys(InputKey.A,InputKey.J);if(t>.3&&flag.GeneratedCount>_waveMark)Phase("travel-refresh-ride",now);}
            else if(_phase=="travel-refresh-ride"){keys=BrakeAim(player,carrier.transform.position.x);if(carrier.LaunchCount>0&&p.y>136){Phase("travel-rise-jump",now);keys=Keys(InputKey.A,InputKey.Space);}else if(t>7)throw new InvalidOperationException("Actual aboard wave did not bring original carrier onto original up mushroom");}
            else if(_phase=="travel-rise-jump"){keys=t<.22?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);if(t>.22&&p.y>140&&flag.CanWave){_waveMark=flag.GeneratedCount;Phase("travel-exit-wave",now);keys=Keys(InputKey.D,InputKey.J);}}
            else if(_phase=="travel-mushroom"){''')
s=s.replace('p.y>142.5f&&p.x<177.5f', 'p.y>139.5f&&p.x<180.5f')
s=s.replace('float target=travel?166.5f:171.5f;keys=Aim(player,target);', 'float target=travel?166.5f:171.5f;keys=travel&&p.x<170.0f&&p.y<144.7f?AutoJump(player,-1,.24f):Aim(player,target);')
# Mantis launch and direct player launch are both original source contacts; require actual event.
s=s.replace('(!travel||Has("forest/31322592/"))','(!travel||Has("forest/31322592/")||CarrierLaunches.Any(x=>x.StartsWith("forest/31322592/")))')
p.write_text(s,encoding='utf-8')
print('Prepared deferred existing edge jump, below-overhang local approach and actual aboard-wave probe')
