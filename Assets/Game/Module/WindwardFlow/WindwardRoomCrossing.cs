using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Immutable evidence of a committed room boundary crossing; does not own or move the player.</summary>
    public readonly struct WindwardRoomCrossing
    {
        public readonly string FromRoom, ToRoom, Port;
        public readonly int Ordinal;
        public readonly Vector2 Position;
        public readonly Bounds Body;
        public readonly bool Grounded;
        public readonly double FixedTime;
        public WindwardRoomCrossing(string fromRoom,string toRoom,string port,int ordinal,Vector2 position,Bounds body,bool grounded,double fixedTime)
        {FromRoom=fromRoom;ToRoom=toRoom;Port=port;Ordinal=ordinal;Position=position;Body=body;Grounded=grounded;FixedTime=fixedTime;}
    }
}
