using System.Collections.Generic;
using Game.Player;
using UnityEngine;

namespace Game.WindwardPlayer
{
    // Scene-owned product collision policy. Terrain masks and the shared player prefab stay intact.
    [DefaultExecutionOrder(-10000)]
    public sealed class WindwardPlayerOccupancyLayer : MonoBehaviour
    {
        private readonly Dictionary<GameObject,int> _original=new();
        private int _layer;
        private void OnEnable(){_layer=LayerMask.NameToLayer("WindwardPlayer"); if(_layer<0) enabled=false;}
        private void FixedUpdate()
        {
            foreach(var player in FindObjectsByType<PlayerController>())
            {
                if(player.gameObject.scene!=gameObject.scene) continue;
                foreach(var collider in player.GetComponentsInChildren<Collider2D>(true))
                {
                    var target=collider.gameObject;
                    if(!_original.ContainsKey(target))_original.Add(target,target.layer);
                    target.layer=_layer;
                }
            }
        }
        private void OnDisable(){foreach(var pair in _original)if(pair.Key!=null)pair.Key.layer=pair.Value; _original.Clear();}
    }
}
