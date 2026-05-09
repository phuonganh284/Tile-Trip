using UnityEngine;
using UnityEngine.InputSystem;
public class LevelEditor : MonoBehaviour
{
    public LevelData levelData;
    public GameObject editorTilePrefab;

    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SaveLevel();
        }
    }

    public void SaveLevel()
    {
        levelData.Tiles.Clear();
        EditorTile[] sceneTiles = FindObjectsByType<EditorTile>();

        int id = 0;
        foreach (EditorTile tile in sceneTiles)
        {
            levelData.Tiles.Add(new TileData
            {
                Id = id++,
                Position = tile.transform.position,
                Layer = tile.Layer,
                Type = tile.Type
            });
        }
        Debug.Log("LEVEL SAVED!!!");
    }
}