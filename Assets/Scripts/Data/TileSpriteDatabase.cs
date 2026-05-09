using UnityEngine;

[System.Serializable]
public class TileSpriteEntry
{
    public TileType Type;
    public Sprite Sprite;
}

[CreateAssetMenu(fileName = "TileSpriteDatabase", menuName = "TileTrip/TileSpriteDatabase")]
public class TileSpriteDatabase : ScriptableObject
{
    public TileSpriteEntry[] Entries;

    public Sprite GetSprite(TileType type)
    {
        foreach (var entry in Entries)
        {
            if (entry.Type == type)
                return entry.Sprite;
        }

        return null;
    }
}