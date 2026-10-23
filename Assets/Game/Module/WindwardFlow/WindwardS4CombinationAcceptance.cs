#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Entity;
using Game.Player;
using Game.SceneFlow;
using Game.WindwardPlayer;
using Game.WindwardWind;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        // Editor-only transient wiring of an existing S3 scene; never saves or modifies its asset.
        private static void WireCombinationWhitebox(Scene scene, LoadSceneMode mode)
        {
            if(scene.name!="WindwardFallingMantis")return;
            void Set(UnityEngine.Object target,string field,object value)
            {
                using var data=new UnityEditor.SerializedObject(target);var property=data.FindProperty(field);
                if(value is string text)property.stringValue=text;
                else if(value is int integer)property.intValue=integer;
                else if(value is float number)property.floatValue=number;
                else if(value is Vector2 vector)property.vector2Value=vector;
                else if(value is UnityEngine.Object[] array){property.arraySize=array.Length;for(int i=0;i<array.Length;i++)property.GetArrayElementAtIndex(i).objectReferenceValue=array[i];}
                else property.objectReferenceValue=(UnityEngine.Object)value;
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            GameObject Object(string name){var go=new GameObject(name);SceneManager.MoveGameObjectToScene(go,scene);return go;}
            var roots=scene.GetRootGameObjects();
            var player=roots.SelectMany(g=>g.GetComponentsInChildren<PlayerController>()).Single();
            var scope=GameSceneScope.Require(scene);
            var world=scope.gameObject.AddComponent<WorldResetScope2D>();
            var recovery=player.gameObject.AddComponent<PlayerCheckpointRecovery>();
            Set(recovery,"_world",world);Set(recovery,"_entryCheckpointId","s4-combination-entry");
            var tracker=player.gameObject.AddComponent<PlayerRegionTracker2D>();
            var life=player.gameObject.AddComponent<WindwardLife>();
            Set(life,"_carriers",roots.SelectMany(g=>g.GetComponentsInChildren<WindwardCarrierPresentation>()).Cast<UnityEngine.Object>().ToArray());
            var participant=scope.gameObject.AddComponent<WindwardSceneParticipant>();Set(participant,"_life",life);Set(participant,"_world",world);
            using(var data=new UnityEditor.SerializedObject(scope)){var list=data.FindProperty("_participants");int n=list.arraySize;list.arraySize++;list.GetArrayElementAtIndex(n).objectReferenceValue=participant;data.ApplyModifiedPropertiesWithoutUndo();}
            var area=Object("S4RuntimeCombinationChallenge").AddComponent<BoxCollider2D>();area.isTrigger=true;area.size=Vector2.one*2000;
            var region=area.gameObject.AddComponent<EntityRegion2D>();Set(region,"_regionId","s4-combination-challenge");Set(region,"_area",area);
            Set(area.gameObject.AddComponent<WindwardRegion>(),"_kind",(int)WindwardRegionKind.Challenge);Set(tracker,"_regions",new UnityEngine.Object[]{region});
            var checkpoint=Object("S4RuntimeCombinationBaseline").AddComponent<WindwardCheckpoint>();Set(checkpoint,"_checkpointId","s4-combination-original-origin");Set(checkpoint,"_recoveryPosition",new Vector2(193,167));
            var box=Object("S4RuntimeCombinationDeathTrap").AddComponent<BoxCollider2D>();box.transform.position=new Vector2(-600,0);box.isTrigger=true;box.size=Vector2.one*4;
            var trap=box.gameObject.AddComponent<EntityContactTrap>();Set(trap,"_shape",box);Set(trap,"_stableId","s4-combination-death");Set(trap,"_payload._damage",10000f);Set(trap,"_payload._stunSeconds",0f);
        }

        private async UniTask CombinationDeath()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/forestLevel.asset");
            // Enter at the diagnostic checkpoint from the first simulation frame, like the accepted S3 route.
            // Runtime configuration copies only; no saved candidate, scene, scheme or source asset changes.
            var config = Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<PlayerConfig>("Assets/Game/Levels/Windward/forestConfig.asset"));
            config.Configure(config.Graph, new Vector2(193, 167));
            var entryLevel = Instantiate(level);
            bool whitebox=UnityEditor.SessionState.GetBool("WindwardS4.CombinationWhitebox",false);
            using (var data = new UnityEditor.SerializedObject(entryLevel))
            {
                data.FindProperty("_playerConfig").objectReferenceValue = config;
                if(whitebox){data.FindProperty("_scenePath").stringValue="Assets/Game/Development/Windward/Carriers/WindwardFallingMantis.unity";data.FindProperty("_levelId").stringValue="s4-combination-whitebox";}
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            if(whitebox)
            {
                using var data=new UnityEditor.SerializedObject(config);data.FindProperty("_scene").stringValue="WindwardFallingMantis";data.ApplyModifiedPropertiesWithoutUndo();
                SceneManager.sceneLoaded+=WireCombinationWhitebox;
            }
            bool entered;
            try { entered = await flow.StartNewAsync(entryLevel); }
            finally { SceneManager.sceneLoaded-=WireCombinationWhitebox;Destroy(config); }
            Check(entered, whitebox?"combination enters existing S3 whitebox with transient S4 lifecycle wiring; not formal forest route":"combination enters existing formal forest at diagnostic checkpoint with isolated storage");
            var p = PlayerModule.Instance.Controller; var life = flow.Active;
            var all = p.gameObject.scene.GetRootGameObjects();
            var c = all.SelectMany(g => g.GetComponentsInChildren<WindwardCarrierMotion>()).Single(x => x.name.Contains("1851599756"));
            var presentation = c.GetComponent<WindwardCarrierPresentation>();
            var checkpoint = all.SelectMany(g => g.GetComponentsInChildren<WindwardCheckpoint>())
                .OrderBy(x => Vector2.Distance(x.RecoveryPosition, new Vector2(193, 167))).First();
            Check(Vector2.Distance(checkpoint.RecoveryPosition, new Vector2(193, 167)) < .02f, "original Falling checkpoint remains at 193,167");
            await Wait(() => p.Context.JumpWindow.HasGroundSupport, "initial Falling diagnostic entry landing");
            life.ActivateCheckpoint(checkpoint);
            Check(life.Recovery.Checkpoint.CheckpointId == checkpoint.CheckpointId,
                "diagnostic baseline via public API (not trigger acceptance): canActivate=" + life.CanActivateCheckpoint +
                "; phase=" + flow.Clock.Phase + "; running=" + p.IsRunning + "; health=" + p.Context.Health.Current);
            var session = p.GetComponent<WindwardFlagActor>().Session;
            var rows = new List<string> { "fixedTime\tx\ty\tvx\tvy\trider\twaves\tflowerHits\tphase\tcarrierX\tcarrierY" };
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var actions = Ember.Input.EmberInputManager.Instance.GetAction("Gameplay", "Direction").actionMap.asset;
            var devices = actions.devices.HasValue
                ? new UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>(actions.devices.Value.ToArray())
                : (UnityEngine.InputSystem.Utilities.ReadOnlyArray<InputDevice>?)null;
            var background = InputSystem.settings.backgroundBehavior;
            var editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            int targetRate = Application.targetFrameRate, vsync = QualitySettings.vSyncCount;
            int hits = 0; bool windMovedCarrier = false;
            var flowers = all.SelectMany(g => g.GetComponentsInChildren<WindwardDandelion>()).ToArray();
            void Flower(PlayerLaunchTarget2D target) { if (target.gameObject == p.gameObject) hits++; }
            foreach (var flower in flowers) flower.Launched += Flower;
            void Keys(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            async UniTask Tick()
            {
                await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate, this.GetCancellationTokenOnDestroy());
                windMovedCarrier |= (c.StrongBits != 0 || c.WeakBits != 0) && c.Support.Velocity.sqrMagnitude > .01f;
                rows.Add(FormattableString.Invariant($"{Time.fixedTime:F5}\t{p.transform.position.x:F5}\t{p.transform.position.y:F5}\t{p.Context.Motor.Velocity.x:F5}\t{p.Context.Motor.Velocity.y:F5}\t{p.Context.Support.Source == c.Support}\t{session.GeneratedCount}\t{hits}\t{flow.Clock.Phase}\t{c.transform.position.x:F5}\t{c.transform.position.y:F5}"));
                if (life.IsDying) throw new InvalidOperationException("Unexpected death before combination endpoint at " + p.transform.position);
            }
            try
            {
                actions.devices = new InputDevice[] { keyboard };
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Application.targetFrameRate = 120; QualitySettings.vSyncCount = 0;
                // Reuse the accepted Falling approach steering (.2 brake, 2.4 clearance), not a new movement solution.
                Keys(Key.A, Key.Space); for (int i = 0; i < 16; i++) await Tick();
                Keys(Key.A); await Tick(); Keys(Key.A, Key.J);
                double deadline = Time.realtimeSinceStartupAsDouble + 8;
                while (!session.InAction) { await Tick(); if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("combination first wave"); }
                Keys(Key.A); int hold = 0, gap = 0; deadline = Time.realtimeSinceStartupAsDouble + 12;
                while (p.Context.Support.Source != c.Support)
                {
                    float projected = p.transform.position.x + p.Context.Motor.Velocity.x * .2f;
                    float target = c.transform.position.x;
                    if (p.Context.Sensors.Shape.bounds.min.y < c.transform.position.y + .65f) target += 2.4f;
                    Key direction = projected > target + .15f ? Key.A : projected < target - .15f ? Key.D : Key.None;
                    if (gap > 0) gap--;
                    else if (hold > 0) { hold--; if (hold == 0) gap = 3; }
                    else if (!session.InAction && p.Context.JumpWindow.HasGroundSupport && p.Context.Sensors.Shape.bounds.min.y < c.transform.position.y + .7f && p.transform.position.x > c.transform.position.x + 2.1f) hold = 12;
                    if (hold > 0) { if (direction == Key.None) Keys(Key.Space); else Keys(direction, Key.Space); }
                    else if (direction == Key.None) Keys(); else Keys(direction);
                    await Tick();
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("combination boarding p=" + p.transform.position + " c=" + c.transform.position);
                }
                for (int i = 0; i < 8; i++)
                {
                    float dx = c.transform.position.x - p.transform.position.x - p.Context.Motor.Velocity.x * .2f;
                    if (dx > .15f) Keys(Key.D); else if (dx < -.15f) Keys(Key.A); else Keys();
                    await Tick();
                    if (p.Context.Support.Source != c.Support) throw new InvalidOperationException("combination unstable boarding");
                }
                Check(session.GeneratedCount > 0 && windMovedCarrier,
                    "actual keyboard wind moves original carrier and player boards continuously");
                hits = 0; // Only launches after this boarding count toward the requested ordered combination.
                Keys(Key.D, Key.Space); for (int i = 0; i < 16; i++) await Tick(); Keys(Key.D);
                Check(p.Context.Support.Source != c.Support, "actual keyboard jump departs carrier");
                hold = 0; gap = 3; deadline = Time.realtimeSinceStartupAsDouble + 18;
                while (!(hits > 0 && session.CanWave && p.Context.Motor.Velocity.y <= 0 && p.transform.position.y <= 157))
                {
                    if (gap > 0) { Keys(Key.D); gap--; }
                    else if (hold > 0) { Keys(Key.D, Key.Space); hold--; if (hold == 0) gap = 3; }
                    else if (!session.InAction && (p.Context.JumpWindow.HasGroundSupport || p.Context.Sensors.RightWall != null && p.Context.Motor.Velocity.y < 2))
                    { hold = 24; Keys(Key.D, Key.Space); }
                    else Keys(Key.D);
                    await Tick();
                    if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("combination flower then wave window p=" + p.transform.position + " hits=" + hits);
                }
                int waves = session.GeneratedCount;
                Keys(Key.D); await Tick(); Keys(Key.D, Key.J);
                deadline = Time.realtimeSinceStartupAsDouble + 3;
                while (!session.InAction) { await Tick(); if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("combination post-flower wave"); }
                Keys(Key.D);
                while (session.GeneratedCount == waves) { await Tick(); if (Time.realtimeSinceStartupAsDouble > deadline) throw new TimeoutException("combination post-flower field"); }
                Keys();
                Check(hits > 0 && session.SelfField != null, "continuous carrier departure then actual dandelion launch then keyboard flag field");
                var field = session.SelfField; var launch = p.GetComponent<PlayerLaunchTarget2D>();
                var receiver = p.GetComponent<WindwardWindReceiver>();
                int deaths = flow.Clock.Deaths, recoveries = life.CompletedRecoveries, returns = presentation.DeathReturnRequests;
                int originEvents = presentation.OriginEventCount, completedReturns = presentation.ReturnCount;
                bool returnEligible = !c.Returning && c.Support.IsAvailable;
                var trap = all.SelectMany(g => g.GetComponentsInChildren<EntityContactTrap>()).First();
                var trapPosition = trap.transform.position;
                trap.transform.position = p.Context.Motor.Position; Physics2D.SyncTransforms();
                try { await Wait(() => life.IsDying, "combination real contact death"); }
                finally { trap.transform.position = trapPosition; Physics2D.SyncTransforms(); }
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
                Check(flow.Clock.Deaths == deaths + 1 && session.SelfField == null && (field == null || !field.IsAlive) && receiver.ContactCount == 0,
                    "combination death counted once and clears field plus wind contacts");
                Check(presentation.DeathReturnRequests == returns + (returnEligible ? 1 : 0), "combination carrier obeys original conditional death return");
                if(returnEligible)
                {
                    await Wait(() => presentation.OriginEventCount > originEvents, "combination source animation reaches origin event");
                    Check(Vector2.Distance(c.Support.Body.position,presentation.Origin)<.1f,
                        "combination origin event places carrier at source origin: actual="+c.Support.Body.position+" origin="+presentation.Origin);
                    await Wait(() => presentation.ReturnCount > completedReturns && !c.Returning,
                        "combination source return completes and world motion may resume");
                }
                await Wait(() => life.CompletedRecoveries == recoveries + 1 && !life.IsDying && !life.Recovery.IsBlocked,
                    "combination completes real checkpoint recovery and rebirth");
                await Wait(() => p.Context.JumpWindow.HasGroundSupport && Mathf.Abs(p.Context.Motor.Body.linearVelocity.y) < .05f,
                    "combination recovered stable landing");
                Check(Mathf.Abs(p.Context.Motor.Position.x - checkpoint.RecoveryPosition.x) < .1f && p.IsRunning && p.Context.Health.Current > 0 &&
                    !launch.IsLaunching && p.Context.Support.Source != c.Support && !p.Context.Actions.IsActive && receiver.ContactCount == 0,
                    "combination original checkpoint control restored without launch, rider, action or wind residue");
                Check(flow.Clock.Deaths == deaths + 1 && presentation.DeathReturnRequests == returns + (returnEligible ? 1 : 0),
                    "combination recovery does not duplicate death or carrier return");
                var restored = p.GetComponent<WindwardFlagActor>().Session;
                Keys(Key.D, Key.J); await Wait(() => restored.GeneratedCount > 0, "post-recovery fresh keyboard flag input"); Keys();
                Check(restored.SelfField != null, "new input can generate field after combined death recovery");
                Check(await flow.SaveAndReturnAsync(), "combination save and exit");
                Check(_errors.Count == 0, "no combination runtime errors");
            }
            finally
            {
                Keys(); foreach (var flower in flowers) if (flower != null) flower.Launched -= Flower;
                actions.devices = devices; InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background; InputSystem.settings.editorInputBehaviorInPlayMode = editorInput;
                Application.targetFrameRate = targetRate; QualitySettings.vSyncCount = vsync;
                File.WriteAllLines(Path.ChangeExtension(_report, ".tsv"), rows);
                Destroy(entryLevel);
            }
        }
    }
}
#endif
