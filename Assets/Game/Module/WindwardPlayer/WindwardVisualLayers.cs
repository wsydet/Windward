using UnityEngine;

namespace Game.WindwardPlayer
{
    /// <summary>World rendering roles; independent from GameObject physics layers and UI canvases.</summary>
    public static class WindwardVisualLayers
    {
        public const string Actors="WW_Actors", WorldObjects="WW_WorldObjects";
        public static void ActorEffect(Renderer renderer){renderer.sortingLayerName=Actors;renderer.sortingOrder=102;}
        public static void Wind(Renderer renderer){renderer.sortingLayerName=WorldObjects;renderer.sortingOrder=30;}
    }
}
