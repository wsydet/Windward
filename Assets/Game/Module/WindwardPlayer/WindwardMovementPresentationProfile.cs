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
    }
}
