using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
public class RackManager : MonoBehaviour
{
    public BoardManager boardManager;

    [Header("Rack details")]
    public List<TileView> RackTiles = new();
    [SerializeField] private Transform rackRoot;
    [SerializeField] private int capacity = 7;
    [SerializeField] private bool isFull = false;
    [SerializeField] private float clearDelay = 0.25f;

    [Header("Win condition details")]
    [SerializeField] private int matchCount = 0;
    [SerializeField] private int targetMatches;


    public void Init(int target)
    {
        targetMatches = target;
    }

    public void AddTile(TileView tile)
    {
        if (isFull)
            return;

        int index = RackTiles.FindLastIndex(t => t.Data.Type == tile.Data.Type);
        if (index == -1)
            RackTiles.Add(tile);
        else
            RackTiles.Insert(index + 1, tile);

        UpdateRackVisuals();
        DOVirtual.DelayedCall(clearDelay, CheckMatches);
    }

    private void GameOver()
    {
        isFull = true;
        boardManager.GameOver();
    }

    public void Reset()
    {
        foreach (var tile in RackTiles)
        {
            if (tile != null && tile.gameObject != null)
                Destroy(tile.gameObject);
        }
        RackTiles.Clear();
        matchCount = 0;
        isFull = false;
    }

    private void CheckGameOver()
    {
        if (RackTiles.Count >= capacity)
            GameOver();
    }
    public bool IsLocked => isFull;

    private void CheckMatches()
    {
        if (isFull)
            return;
        if (RackTiles.Count < 3)
            return;
        int count = 1;

        for (int i = 1; i < RackTiles.Count; i++)
        {
            TileType currentType = RackTiles[i].Data.Type;
            TileType previousType = RackTiles[i - 1].Data.Type;
            if (currentType == previousType)
            {
                count++;
                if (count >= 3)
                {
                    ClearTiles(i - 2);
                    return;
                }
            }
            else
                count = 1;
        }

        CheckGameOver();
    }

    private void ClearTiles(int startIndex)
    {
        List<TileView> toRemove = new();
        for (int i = 0; i < 3; i++)
        {
            toRemove.Add(RackTiles[startIndex]);
            RackTiles.RemoveAt(startIndex);
        }

        matchCount++;
        AudioManager.Instance.PlayPop();
        foreach (var tile in toRemove)
        {
            tile.transform.DOKill();
            tile.transform
                .DOScale(0f, 0.2f)
                .OnComplete(() =>
                {
                    Destroy(tile.gameObject);
                });
        }

        UpdateRackVisuals();
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (matchCount >= targetMatches)
            Win();
    }

    private void Win()
    {
        boardManager.Win();
    }

    private void UpdateRackVisuals()
    {
        for (int i = 0; i < RackTiles.Count; i++)
        {
            Vector3 targetPosition = rackRoot.position + new Vector3(i * 1.5f * 0.5f, 0, 0);
            RackTiles[i].transform.DOMove(targetPosition, 0.25f); ;
        }
    }
}
