using UnityEngine;

namespace Game.WindwardPlayer
{
    public sealed class WindwardMovementPresentationProfile : ScriptableObject
    {
        public AudioClip jump, land;
        public AudioClip[] steps;
        public WindwardSpriteSequence jumpStill, jumpMoving, jumpWall, jumpWallVertical;
        public WindwardSpriteSequence landStill, landMoving, slide, turn;
        public WindwardSpriteSequence wind;

        public WindwardSpriteSequence GetSequence(WindwardEffectSequenceId id) => id switch
        {
            WindwardEffectSequenceId.JumpStill => jumpStill,
            WindwardEffectSequenceId.JumpMoving => jumpMoving,
            WindwardEffectSequenceId.JumpWall => jumpWall,
            WindwardEffectSequenceId.JumpWallVertical => jumpWallVertical,
            WindwardEffectSequenceId.LandStill => landStill,
            WindwardEffectSequenceId.LandMoving => landMoving,
            WindwardEffectSequenceId.Slide => slide,
            WindwardEffectSequenceId.Turn => turn,
            WindwardEffectSequenceId.Wind => wind,
            _ => null,
        };
    }
}
