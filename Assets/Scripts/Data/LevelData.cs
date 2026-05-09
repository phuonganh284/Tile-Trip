using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelData", menuName = "TileTrip/LevelData")]
public class LevelData : ScriptableObject
{
    public int RackCapacity = 7;
    public int TargetMatches = 4;

    public List<TileData> Tiles = new();
}