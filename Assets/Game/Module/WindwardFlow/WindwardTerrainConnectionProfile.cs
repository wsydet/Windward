using System;
using UnityEngine;

namespace Game.WindwardFlow
{
    [Flags] public enum WindwardTerrainOpenSides { None=0, Right=1, Top=2, Left=4, Bottom=8 }
    public enum WindwardTerrainInterior { Quiet, Textured }

    /// <summary>Authoring intent only. Native Tile rules bake the visual continuation; no phantom cells or physics.</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardTerrainConnectionProfile : MonoBehaviour
    {
        public const string Family="windward.solid-body.v2";
        public WindwardTerrainInterior interior=WindwardTerrainInterior.Quiet;
        public BoundsInt frame=new BoundsInt(-22,-20,0,42,24,1);
        [Tooltip("Only selected frame edges continue beyond the picture. Real air inside the frame stays exposed.")]
        public WindwardTerrainOpenSides continuation;
        public static readonly Vector3Int[] Offsets={Vector3Int.right,Vector3Int.up,Vector3Int.left,Vector3Int.down,new Vector3Int(1,1,0),new Vector3Int(-1,1,0),new Vector3Int(-1,-1,0),new Vector3Int(1,-1,0)};
        public int VirtualMask(Vector3Int cell)
        {
            if(frame.size.x<1||frame.size.y<1||cell.x<frame.xMin||cell.x>=frame.xMax||cell.y<frame.yMin||cell.y>=frame.yMax)return 0;
            int mask=0;
            for(int i=0;i<Offsets.Length;i++){
                var n=cell+Offsets[i];var sides=WindwardTerrainOpenSides.None;
                if(n.x<frame.xMin)sides|=WindwardTerrainOpenSides.Left;if(n.x>=frame.xMax)sides|=WindwardTerrainOpenSides.Right;
                if(n.y<frame.yMin)sides|=WindwardTerrainOpenSides.Bottom;if(n.y>=frame.yMax)sides|=WindwardTerrainOpenSides.Top;
                if(sides!=0&&(continuation&sides)==sides)mask|=1<<i;
            }
            return mask;
        }
    }
}
