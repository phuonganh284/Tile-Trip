using UnityEngine;

public class TileView : MonoBehaviour
{
    public TileData Data;
    public BoardManager BoardManager;

    [SerializeField] private SpriteRenderer baseRenderer;
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private TileSpriteDatabase spriteDatabase;

    private void Awake()
    {
        if (baseRenderer == null)
            baseRenderer = GetComponent<SpriteRenderer>();

        if (iconRenderer == null)
            iconRenderer = transform.Find("Icon")?.GetComponent<SpriteRenderer>();
    }

    public void Initialize(TileData data)
    {
        Data = data;
        if (spriteDatabase == null)
        {
            Debug.LogError("SpriteDatabase not assigned!");
            return;
        }
        if (baseRenderer == null || iconRenderer == null)
        {
            Debug.LogError("Renderers not assigned in inspector!");
            return;
        }
        baseRenderer.sortingOrder = Data.Layer * 100;
        iconRenderer.sortingOrder = Data.Layer * 100 + 1;
        iconRenderer.sprite = spriteDatabase.GetSprite(data.Type);
    }

    private void OnMouseDown()
    {
        BoardManager.SelectTile(this);
    }

    public void SetBlocked(bool blocked)
    {
        Color c = blocked ? new Color(0.7f, 0.7f, 0.7f) : Color.white;
        baseRenderer.color = c;
        iconRenderer.color = c;
    }
}