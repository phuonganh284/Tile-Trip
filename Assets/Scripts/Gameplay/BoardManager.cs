using UnityEngine;
using System.Collections.Generic;
using TMPro;
public enum GameState
{
    Playing,
    Win,
    Lose
}

public class BoardManager : MonoBehaviour
{
    private Board board = new();


    [Header("Board state details")]
    private GameState state = GameState.Playing;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject congratsPanel;
    [SerializeField] private List<LevelData> levels;
    [SerializeField] private TMP_Text levelText;
    private int currentLevelIndex;


    [Header("Tile details")]
    private List<TileView> tileViews = new();
    [SerializeField] private LevelData levelData;
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private float overlapThreshold = 1.0f;


    [Header("Rack details")]
    [SerializeField] private RackManager rackManager;


    public void GoHome()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("HomeScene");
    }

    private void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        congratsPanel.SetActive(false);
        currentLevelIndex = GameData.SelectedLevel;
        LoadLevel(currentLevelIndex);
    }

    public void Win()
    {
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        int nextLevel = currentLevelIndex + 2;
        if (nextLevel > unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", nextLevel);
            PlayerPrefs.Save();
        }

        if (state != GameState.Playing)
            return;
        state = GameState.Win;

        bool isLastLevel = currentLevelIndex >= levels.Count - 1;
        if (isLastLevel)
            congratsPanel.SetActive(true);
        else
            winPanel.SetActive(true);
    }

    public void GameOver()
    {
        if (state != GameState.Playing) return;
        state = GameState.Lose;
        losePanel.SetActive(true);
    }

    public void NextLevel()
    {
        currentLevelIndex++;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        LoadLevel(currentLevelIndex);
    }

    public void RetryLevel()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        LoadLevel(currentLevelIndex);
    }

    private void LoadLevel(int index)
    {
        rackManager.Reset();
        board = new Board();
        foreach (var tile in tileViews)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }
        tileViews.Clear();
        levelData = levels[index];
        levelText.text = "Level " + (index + 1);
        rackManager.Init(levelData.TargetMatches);
        state = GameState.Playing;
        GenerateBoard();
    }

    public LevelData GetLevelData()
    {
        return levelData;
    }

    private void GenerateBoard()
    {
        List<TileData> tiles = levelData.Tiles;

        foreach (TileData tile in tiles)
        {
            CreateTile(
                tile.Id,
                tile.Type,
                tile.Position,
                tile.Layer
            );
        }
        RefreshTileStates();
    }

    private void CreateTile(int id, TileType type, Vector2 position, int layer)
    {
        TileData tileData = new TileData
        {
            Id = id,
            Type = type,
            Position = position,
            Layer = layer
        };
        board.Tiles.Add(tileData);
        SpawnTile(tileData);
    }

    public bool IsTileExposed(TileData tile)
    {
        foreach (TileData other in board.Tiles)
        {
            if (other == tile || other.IsRemoved)
                continue;
            if (other.Layer <= tile.Layer)
                continue;
            bool overlapsX = Mathf.Abs(other.Position.x - tile.Position.x) < overlapThreshold;
            bool overlapsY = Mathf.Abs(other.Position.y - tile.Position.y) < overlapThreshold;
            if (overlapsX && overlapsY)
                return false;
        }
        return true;
    }

    private void SpawnTile(TileData data)
    {
        Vector3 spawnPosition = new Vector3(
            data.Position.x,
            data.Position.y,
            -data.Layer
        );

        GameObject tileObject = Instantiate(tilePrefab, spawnPosition, Quaternion.identity);
        TileView tileView = tileObject.GetComponent<TileView>();
        tileView.BoardManager = this;
        tileView.Initialize(data);
        tileViews.Add(tileView);
    }

    private void RefreshTileStates()
    {
        foreach (TileView tileView in tileViews)
        {
            if (tileView.Data.IsRemoved)
                continue;
            bool exposed = IsTileExposed(tileView.Data);
            tileView.SetBlocked(!exposed);
        }
    }

    public void SelectTile(TileView tile)
    {
        if (state != GameState.Playing)
            return;
        if (!IsTileExposed(tile.Data))
            return;
        if (tile.Data.IsRemoved)
            return;

        tile.Data.IsRemoved = true;
        tile.GetComponent<Collider2D>().enabled = false;
        AudioManager.Instance.PlayTap();
        rackManager.AddTile(tile);
        RefreshTileStates();
    }

}

