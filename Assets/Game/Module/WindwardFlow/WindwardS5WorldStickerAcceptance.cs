#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Player;
using Game.WindwardStickers;
using UnityEngine;

namespace Game.WindwardFlow
{
    public sealed partial class WindwardS4AcceptanceRunner
    {
        private async UniTask WorldStickerAcceptance()
        {
            var flow = WindwardFlowModule.Instance;
            var level = UnityEditor.AssetDatabase.LoadAssetAtPath<WindwardLevel>("Assets/Game/Levels/Windward/prologueLevel.asset");
            Check(await flow.StartNewAsync(level), "formal prologue for affected world presentation");
            var player = PlayerModule.Instance.Controller;
            var pickup = Find<WindwardStickerPickup>(player.gameObject.scene);
            var visual = pickup.GetComponent<SpriteRenderer>();
            var motion = pickup.GetComponent<WindwardStickerWorldPresentation>();
            await Wait(() => pickup.Ready, "world pickup readiness");
            Check(motion.Configured, "all original idle/effect keyframes and audio resolve");
            var origin = pickup.transform.position; var box = pickup.GetComponent<BoxCollider2D>();
            var bounds = box.bounds; var seen = new HashSet<Sprite>();
            float start = Time.time;
            while (Time.time - start < 1.3f)
            { seen.Add(visual.sprite); await UniTask.NextFrame(this.GetCancellationTokenOnDestroy()); }
            Check(seen.Count > 4 && pickup.transform.position == origin && box.bounds == bounds,
                "idle changes sprite across full loop without moving trigger; sampled=" + seen.Count);
            Place(player, origin);
            await Wait(() => pickup.Collected, "real trigger contact commits pickup");
            Check(!box.enabled && !visual.enabled && motion.EffectStarts == 1 && motion.SoundStarts == 1 && motion.EffectAlive,
                "accepted contact hides collectible and starts exactly one effect and sound");
            var first = motion.EffectSprite;
            Check(!pickup.TryCollect(flow.Active), "repeated contact cannot replay presentation");
            await Wait(() => motion.EffectElapsed >= .2f, "shine frame advancement");
            Check(motion.EffectAlive && motion.EffectSprite != first, "original shine sequence advances");
            await Wait(() => !motion.EffectAlive, "source DestroyThis one-second deadline");
            Check(motion.EffectElapsed >= 1 && motion.EffectElapsed < 1.25f, "effect and owned audio disposed at original lifetime");
            await Wait(() => !pickup.Saving, "save completes");
            Check(await pickup.SaveCommittedAsync() && motion.EffectStarts == 1 && motion.SoundStarts == 1,
                "save retry never replays collection presentation");
            Check(await flow.SaveAndReturnAsync() && await flow.ContinueAsync(level), "restore affected pickup presentation");
            pickup = Find<WindwardStickerPickup>(PlayerModule.Instance.Controller.gameObject.scene);
            await Wait(() => pickup.Ready, "restored pickup readiness");
            motion = pickup.GetComponent<WindwardStickerWorldPresentation>();
            Check(pickup.Collected && !pickup.GetComponent<SpriteRenderer>().enabled && !motion.EffectAlive && motion.EffectStarts == 0 && motion.SoundStarts == 0,
                "saved pickup restores hidden without flash or sound");
            Check(_errors.Count == 0, "no affected presentation runtime errors");
        }
        public void ManualSticker(bool contact)
        {
            if (ManualBusy) return;
            var player = PlayerModule.Instance.Controller;
            var pickups = player.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<WindwardStickerPickup>()).Where(p => !p.Collected).ToArray();
            if (pickups.Length == 0) { ManualEvent("No uncollected pickup in this level; use forest to observe another."); return; }
            var pickup = pickups[0];
            Place(player, (Vector2)pickup.transform.position + (contact ? Vector2.zero : new Vector2(-3, 0)));
            ManualEvent("S5 diagnostic navigation: " + pickup.PickupId + (contact ? "; contact requested" : "; approach; physical route not asserted"));
        }
        public void ManualStickerSafe()
        {
            if (ManualBusy || WindwardFlowModule.Instance.Level.LevelId != "prologue") return;
            Place(PlayerModule.Instance.Controller, new Vector2(-18.25f, -6.3f));
            ManualEvent("S5 prologue approved safe platform; click Game then E to edit; verdict pending user");
        }
    }
}
#endif
