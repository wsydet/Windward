#if UNITY_EDITOR
using Game.Entity;
using Game.WindwardWind;
using UnityEngine;

[DefaultExecutionOrder(-1000)]
[RequireComponent(typeof(EntityTranslationSupport2D))]
internal sealed class WindpathTrialSkiff : MonoBehaviour, IWindwardCarrierWindPolicy
{
    BoxCollider2D deck;
    public EntityTranslationSupport2D Support { get; private set; }
    public float WindTarget { get; private set; }
    public bool CancelsPlayerWind => isActiveAndEnabled;

    readonly System.Collections.Generic.List<(BoxCollider2D guard, SpriteRenderer rail)> rails = new();
    System.Func<bool> wavingOnDeck;
    float protection;

    public void AddRail(BoxCollider2D guard, SpriteRenderer rail)
    {
        guard.enabled = rail.enabled = false;
        rails.Add((guard,rail));
    }

    public void Configure(BoxCollider2D hull, System.Func<bool> waving)
    {
        deck = hull;
        wavingOnDeck = waving;
        Support = GetComponent<EntityTranslationSupport2D>();
        Support.ConfigureMotion(true,1,.025f);
    }

    void FixedUpdate()
    {
        if (!Support.IsAvailable) return;
        // 乘客挥旗时展开护栏，覆盖反冲腾空阶段。风向、是否靠岸均不影响保护。
        protection = wavingOnDeck() ? .55f : Mathf.Max(0,protection-Time.fixedDeltaTime);
        foreach (var (guard,rail) in rails)
            if (guard.enabled != (protection > 0)) guard.enabled = rail.enabled = protection > 0;

        // 踏面上沿接收风场，左右对吹取推力差，不叠加同向风。
        var area = deck.bounds;
        float left = 0, right = 0;
        foreach (var hit in Physics2D.OverlapBoxAll(new Vector2(area.center.x,area.max.y),
                     new Vector2(area.size.x,.05f),0))
        {
            var field = hit.GetComponentInParent<WindwardWindField>();
            if (!field || !field.IsAlive || !field.isActiveAndEnabled) continue;
            float speed = field.Strong ? 7 : 6;
            if (field.Direction < 0) left = Mathf.Max(left,speed);
            else right = Mathf.Max(right,speed);
        }
        WindTarget = right-left;
        float acceleration = WindTarget == 0 ? 14 : 60;
        float speedX = Mathf.MoveTowards(Support.Velocity.x,WindTarget,acceleration*Time.fixedDeltaTime);
        Support.SetVelocity(Vector2.right*speedX);
    }
}
#endif
