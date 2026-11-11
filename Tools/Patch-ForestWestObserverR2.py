"""Apply only while idle, after the twelve-state run; retain its copied R1 drivers."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring'
p=r/'WindwardForestWestAcceptance.cs';s=p.read_text(encoding='utf-8')
if '"Wind-F"' in s:raise RuntimeError('R2 already applied')
s=s.replace('"Dandelion-FLeft","Dandelion-FLow","Dandelion-FHigh"','"Dandelion-FLeft","Dandelion-FLow","Dandelion-FHigh","Wind-F"')
p.write_text(s,encoding='utf-8')
p=r/'WindwardForestWestCases.cs';s=p.read_text(encoding='utf-8')
s=s.replace('{"Dandelion-FLeft",new(172.5f,156.66f)}','{"Wind-F",new(191.5f,155.66f)},{"Dandelion-FLeft",new(172.5f,156.66f)}')
s=s.replace('WindAffected=new(),CarrierLaunches=new();','WindAffected=new(),CarrierLaunches=new(),WindDisabled=new(),WindCleared=new();')
s=s.replace('private static bool _rode,','private static bool _deathResetObserved,_rode,')
s=s.replace('_rode=_duplicateRejected=_reloadDone=false;','_deathResetObserved=_rode=_duplicateRejected=_reloadDone=false;')
s=s.replace('WindAffected.Clear();CarrierLaunches.Clear();','WindAffected.Clear();CarrierLaunches.Clear();WindDisabled.Clear();WindCleared.Clear();')
s=s.replace('States.Contains(name)?"ability-wait":','name=="Wind-F"?"wind-face":States.Contains(name)?"ability-wait":')
s=s.replace('carrierLaunches=CarrierLaunches.ToArray(),','carrierLaunches=CarrierLaunches.ToArray(),windDisabled=WindDisabled.ToArray(),windCleared=WindCleared.ToArray(),deathResetObserved=_deathResetObserved,')
s=s.replace('pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1;','pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&_deathResetObserved;')
s=s.replace('keys=Keys(InputKey.A);if(life.IsDying)Phase("recover",now);','keys=Travel(name)?AutoJump(player,-1):Keys(InputKey.A);if(life.IsDying)Phase("recover",now);')
s=s.replace('if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){Phase("reload",now);Reload(flow.Level).Forget();}',
'''if(life.CompletedRecoveries>0&&!life.IsDying&&!life.IsRebirthing&&ground){var carrier=UnityEngine.Object.FindObjectsByType<WindwardCarrierMotion>().Single(c=>c.name.StartsWith(Travel(name)?"forest/1682250494/":"forest/1851599756/"));var view=carrier.GetComponent<WindwardCarrierPresentation>();_deathResetObserved=view.DeathReturnRequests>0&&view.ReturnCount>0&&view.OriginEventCount>0&&!carrier.Returning&&carrier.GetComponents<Collider2D>().All(c=>c.enabled);if(_deathResetObserved){Phase("reload",now);Reload(flow.Level).Forget();}else if(t>15)throw new InvalidOperationException("Original carrier death return was not observed");}''')
s=s.replace('else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase',
'''else if(_phase.StartsWith("wind-")){
                var flowers=UnityEngine.Object.FindObjectsByType<WindwardDandelion>();
                foreach(var d in flowers){if(d.InWind&&!d.LaunchEnabled)WindDisabled.Add(d.name);if(WindDisabled.Contains(d.name)&&!d.InWind&&!d.Occupied&&d.LaunchEnabled)WindCleared.Add(d.name);}
                if(_phase=="wind-face"){if(t<.08)keys=Keys(InputKey.A);else if(ground)Phase("wind-generate",now);}
                else if(_phase=="wind-generate"){keys=Keys(InputKey.J);if(flag.GeneratedCount>0)Phase("wind-wait",now);}
                else if(WindDisabled.Count==3&&WindCleared.Count==3){Finish(name,flag.GeneratedCount==1&&life.CompletedRecoveries==0,null);return(true,keys);}
                if(t>8)throw new InvalidOperationException("Selected three original flowers did not disable and recover from actual wind");
            }
            else if(name.StartsWith("Dandelion-")||name.StartsWith("Mushroom-"))return LaunchCase''')
p.write_text(s,encoding='utf-8')
print('Prepared R2: selected wind gating and actual carrier death-return assertions; no runtime product mutation')
