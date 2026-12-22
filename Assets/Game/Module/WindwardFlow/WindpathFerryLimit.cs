using Game.Entity;
using Game.Player;
using Game.WindwardPlayer;
using UnityEngine;

namespace Game.WindwardFlow
{
    [DefaultExecutionOrder(-950)]
    public sealed class WindpathFerryLimit : MonoBehaviour
    {
        public float distance;
        public BoxCollider2D ridingWind;
        public GameObject dock;
        public GameObject nextFerry;
        public WindwardCheckpoint dockCheckpoint;
        public SpriteRenderer lamp;
        WindwardRoomContent room;
        bool launched, riding;
        float previousX, carried;
        EntityTranslationSupport2D support;
        WindwardCarrierMotion carrier;
        WindpathSkiff skiff;
        Vector2 origin;
        float empty;

        void Start()
        {
            support = GetComponent<EntityTranslationSupport2D>();
            carrier = GetComponent<WindwardCarrierMotion>();
            skiff = GetComponent<WindpathSkiff>();
            origin = support.Body.position;
            if (ridingWind) ridingWind.enabled = false;
            if (dock) dock.SetActive(false);
            if (nextFerry) nextFerry.SetActive(false);
            room = GetComponentInParent<WindwardRoomContent>();
        }

        void OnDisable()
        {
            if (ridingWind) ridingWind.enabled = false;
        }

        void FixedUpdate()
        {
            var player = PlayerModule.IsValid ? PlayerModule.Instance.Controller : null;
            bool occupied = support.IsAvailable && player && player.Context?.Support.Source == support;
            if (ridingWind) ridingWind.enabled = occupied;
            if (!support.IsAvailable) return;
            var field = player ? player.GetComponent<WindwardFlagActor>()?.Session?.SelfField : null;
            float x = support.Body.position.x - origin.x;
            float vx = support.Velocity.x;
            if (x >= (skiff ? skiff.distance : distance) && vx > 0 || x <= 0 && vx < 0)
                support.SetVelocity(new Vector2(0, support.Velocity.y));
            float wind = skiff ? skiff.WindTarget : carrier.WindTarget;
            if (dock) CheckDock(x, wind, occupied);
            empty = occupied || wind != 0 || field && field.IsAlive ? 0 : empty + Time.fixedDeltaTime;
            if (empty <= .65f || (Mathf.Abs(x) <= .01f && Mathf.Abs(support.Body.position.y - origin.y) <= .01f)) return;
            support.Teleport(origin);
            support.SetVelocity(Vector2.zero);
            launched = riding = false;
            previousX = carried = 0;
            empty = 0;
        }

        void CheckDock(float x, float wind, bool occupied)
        {
            bool first = nextFerry != null;
            bool aboard = occupied && riding;
            if (wind > 0 && x <= .5f && (first ? !occupied : occupied || riding))
                launched = true;
            if (aboard && launched) carried += x - previousX;
            previousX = x;
            riding = occupied;
            bool saved = first && dockCheckpoint && room && room.owner &&
                room.owner.ActiveCheckpoint == dockCheckpoint.CheckpointId;
            if (saved && !nextFerry.activeSelf) nextFerry.SetActive(true);
            if (dock.activeSelf) return;
            if (!saved && !(launched && x >= (skiff ? skiff.distance : distance) &&
                (first ? !occupied : aboard && carried >= 2.5f))) return;
            dock.SetActive(true);
            if (lamp) lamp.color = Color.white;
        }
    }
}
