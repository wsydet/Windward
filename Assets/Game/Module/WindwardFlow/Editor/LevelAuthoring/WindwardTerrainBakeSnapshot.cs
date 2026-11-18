using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Game.WindwardFlow.Editor
{
    /// <summary>Editor-owned build input. Authoring scenes and connection rules stay editable.</summary>
    public sealed class WindwardTerrainBakeSnapshot : ScriptableObject
    {
        public string sourceScene, dependencyHash;
        public Map[] maps = Array.Empty<Map>();
        [Serializable]
        public sealed class Map
        {
            public string path;
            public Vector3Int[] positions;
            public TileBase[] tiles;
            public Color[] colors;
            public Matrix4x4[] transforms;
        }
    }
}
