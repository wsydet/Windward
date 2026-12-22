#if UNITY_EDITOR
using Game.Entity;
using UnityEngine;

internal sealed class WindpathLightness : EntityEffectDefinition
{
    [Tooltip("横轴为生效秒数，纵轴为原重力比例。")]
    public AnimationCurve gravity = new(
        new Keyframe(0, .1f), new Keyframe(.15f, .1f),
        new Keyframe(.35f, .4f), new Keyframe(.55f, 1));
}
#endif
