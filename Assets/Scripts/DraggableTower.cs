using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps; 
using TMPro;

public class DraggableTower : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject towerPrefab;
    public int towerPrice;
    public TextMeshProUGUI priceText;
    public Sprite towerIcon;
    public GameObject rangeIndicatorPrefab;

    public Tilemap highlightMap; 
    public Tile highlightTile;    
    public Color invalidColor = new Color(1f, 0f, 0f, 0.5f); 
    private Vector3Int lastHoveredCell;
    private bool isDragging = false;

    private GameObject previewObject;

    private void Start()
    {
        if (priceText != null)
        {
            priceText.text = towerPrice.ToString();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (GameManager.Instance.currentPhase != GameManager.GamePhase.DefenderTurn || GameManager.Instance.defenderGold < towerPrice)
        {
            return;
        }

        isDragging = true;

        previewObject = new GameObject("TowerPreview");
        SpriteRenderer sr = previewObject.AddComponent<SpriteRenderer>();
        sr.sprite = towerIcon;
        sr.color = new Color(1f, 1f, 1f, 0.6f);
        sr.sortingOrder = 10;

        GameObject rangeObj = Instantiate(rangeIndicatorPrefab, previewObject.transform);
        Tower towerScript = towerPrefab.GetComponent<Tower>();
        float range = towerScript != null ? towerScript.range : 3f;
        rangeObj.transform.localScale = new Vector3(range * 2f, range * 2f, 1f);

        UpdatePreviewPosition(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (previewObject != null)
        {
            UpdatePreviewPosition(eventData.position);
            UpdatePlacementHighlight(eventData.position); 
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;

        
        if (highlightMap != null)
        {
            highlightMap.ClearAllTiles();
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        mouseWorldPos.z = 0f;
        Vector3Int cellPosition = GameManager.Instance.backgroundTilemap.WorldToCell(mouseWorldPos);

        if (IsValidPlacement(cellPosition))
        {
            if (GameManager.Instance.SpendGold(towerPrice))
            {
                Vector3 spawnPosition = GameManager.Instance.backgroundTilemap.GetCellCenterWorld(cellPosition);
                Instantiate(towerPrefab, spawnPosition, Quaternion.identity);
                GameManager.Instance.towerCells.Add(cellPosition);
				GameManager.Instance.PlayTowerPlaceSound();
            }
        }

        Destroy(previewObject);
    }

    private void UpdatePreviewPosition(Vector2 screenPosition)
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPosition);
        mouseWorldPos.z = 0f;
        previewObject.transform.position = mouseWorldPos;
    }

    private void UpdatePlacementHighlight(Vector2 screenPosition)
    {
        if (highlightMap == null || highlightTile == null) return;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(screenPosition);
        mouseWorldPos.z = 0f;
        Vector3Int currentCell = GameManager.Instance.backgroundTilemap.WorldToCell(mouseWorldPos);

        if (currentCell != lastHoveredCell)
        {
            highlightMap.SetTile(lastHoveredCell, null);

            highlightMap.SetTile(currentCell, highlightTile);
            
            if (!IsValidPlacement(currentCell))
            {
                highlightMap.SetTileFlags(currentCell, TileFlags.None); 
                highlightMap.SetColor(currentCell, invalidColor);
            }
            else
            {
                highlightMap.SetTile(currentCell, null);
            }

            lastHoveredCell = currentCell;
        }
    }

    private bool IsValidPlacement(Vector3Int cellPosition)
    {
        bool hasBackground = GameManager.Instance.backgroundTilemap.HasTile(cellPosition);
        bool hasPath = GameManager.Instance.pathTilemap.HasTile(cellPosition);
        bool isOccupied = GameManager.Instance.IsCellOccupied(cellPosition);
        bool isTowerNearby = GameManager.Instance.IsTowerNearby(cellPosition);

        return hasBackground && !hasPath && !isOccupied && !isTowerNearby;
    }
}