from pathlib import Path
root=Path(__file__).resolve().parents[1]
p=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeCases.cs'
s=p.read_text(encoding='utf-8-sig')
s=s.replace('{"Mushroom-K110",new(108,84.66f)}','{"Mushroom-K110",new(103.5f,83.66f)}').replace('{"Mushroom-K116",new(114.5f,87.66f)}','{"Mushroom-K116",new(109.5f,93.66f)}').replace('{"Mushroom-F156",new(155,76.66f)}','{"Mushroom-F156",new(164,85.66f)}').replace('{"Mushroom-F161",new(160,85.66f)}','{"Mushroom-F161",new(164,85.66f)}').replace('{"Carrier-F",new(140.5f,90.66f)}','{"Carrier-F",new(143.6f,92.21f)}')
s=s.replace('if(name=="Mushroom-F143")keys=', 'if(name=="Mushroom-K110")keys=t<.3?Keys(InputKey.D,InputKey.Space):t<.5?Keys(InputKey.A,InputKey.J,InputKey.Space):Keys(InputKey.D);\n                else if(name=="Mushroom-K116")keys=Aim(player,116);\n                else if(name=="Mushroom-F156")keys=Aim(player,156);\n                else if(name=="Mushroom-F143")keys=')
s=s.replace('else if(name=="Mushroom-F161")keys=t<.2?Keys(InputKey.A,InputKey.Space):Keys(InputKey.A);','else if(name=="Mushroom-F161")keys=p.x>160.1f?Keys(InputKey.A):Aim(player,160.1f);')
s=s.replace('if(mantis!=null&&ground&&player.Context.Support.Source==mantis.Support)Phase("carrier-wave",now);','if(mantis!=null&&ground&&player.Context.Support.Source==mantis.Support){keys=Keys();Phase("carrier-wave",now);}')
p.write_text(s,encoding='utf-8')
p=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeCases.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('if(name=="Death-K0"&&t<.38)keys=Keys(InputKey.D,InputKey.Space);','if(name=="Death-K0"&&t<.38)keys=Keys(InputKey.D,InputKey.Space);\n                if(name=="Death-F0"){keys=p.y<85?Aim(player,139.3f):t<.5?Keys(InputKey.D,InputKey.Space):Keys(InputKey.D);}')
s=s.replace('pass&=DeathContacts.Count>0&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[index];','pass&=DeathContacts.Count>0&&_recoveries==1&&_deathImpulses==1&&life.Recovery.Checkpoint?.CheckpointId==Checkpoints[index];')
s=s.replace('==1;\n                    Finish(name,pass', '==1&&flow.ReadProgressSnapshot().Progress.bag.Count(x=>x.instanceId=="pickup:forest-sticker-6")==1;\n                    Finish(name,pass')
p.write_text(s,encoding='utf-8')
p=root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeAcceptance.cs';s=p.read_text(encoding='utf-8-sig')
s=s.replace('checkpoint = life.Recovery.Checkpoint?.CheckpointId,','checkpoint = life.Recovery.Checkpoint?.CheckpointId,pickups=flow.ReadProgressSnapshot().Progress.collectedPickupIds,bag=flow.ReadProgressSnapshot().Progress.bag.Select(x=>x.instanceId).ToArray(),')
p.write_text(s,encoding='utf-8')
print('Applied local-start corrections; request MCP compilation next.')
