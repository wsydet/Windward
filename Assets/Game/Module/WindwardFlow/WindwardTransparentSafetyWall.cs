using System;
using UnityEngine;

namespace Game.WindwardFlow
{
    /// <summary>Adopted design cells. Colliders are authored from these cells, never inferred from visibility.</summary>
    [DisallowMultipleComponent]
    public sealed class WindwardTransparentSafetyWall : MonoBehaviour
    {
        public const string TerrainType = "transparent-safety-wall";
        public const int TypeVersion = 1;
        [SerializeField] private string _roomId, _sourceFingerprint;
        [SerializeField] private Rect _frame;
        [SerializeField] private Vector2Int[] _cells = Array.Empty<Vector2Int>();
        [SerializeField] private GameObject[] _supersededPieces = Array.Empty<GameObject>();
        public string RoomId => _roomId;
        public string SourceFingerprint => _sourceFingerprint;
        public Rect Frame => _frame;
        public Vector2Int[] Cells => (Vector2Int[])_cells.Clone();
        public GameObject[] SupersededPieces => (GameObject[])_supersededPieces.Clone();
        public void Configure(string roomId, string fingerprint, Rect frame, Vector2Int[] cells, GameObject[] superseded)
        {
            if (string.IsNullOrWhiteSpace(roomId) || string.IsNullOrWhiteSpace(fingerprint))
                throw new ArgumentException("Safety wall needs room and design source identity.");
            _roomId = roomId; _sourceFingerprint = fingerprint; _frame = frame;
            _cells = (Vector2Int[])cells.Clone(); _supersededPieces = (GameObject[])superseded.Clone();
        }
        internal void ApplyPlacement(Vector2 delta) => _frame.position += delta;
        public Rect CellRect(Vector2Int cell) => new(_frame.xMin + cell.x, _frame.yMax - cell.y - 1, 1, 1);
    }
}
