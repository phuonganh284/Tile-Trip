using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
public class TileData
{
    public int Id;
    public TileType Type;
    public bool IsRemoved;

    public Vector2 Position;
    public int Layer;
    public int BlockerCount;
    // public List<TileData> BlockedBy = new();
}
