// InputHandler.cs
using UnityEngine;
using UnityEngine.EventSystems;

public class InputHandler : MonoBehaviour
{
    public GridManager gridManager;
    public Camera mainCamera;
    private Vector2Int? firstPos = null;

    void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 world = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int gridPos = WorldToGrid(world);
            if (InBounds(gridPos))
            {
                firstPos = gridPos;
            }
        }

        if (Input.GetMouseButtonUp(0) && firstPos.HasValue)
        {
            Vector2 world = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            Vector2Int secondPos = WorldToGrid(world);
            if (InBounds(secondPos) && secondPos != firstPos.Value)
            {
                // Only allow orthogonal swaps; ignore diagonal
                if (Mathf.Abs(secondPos.x - firstPos.Value.x) + Mathf.Abs(secondPos.y - firstPos.Value.y) == 1)
                {
                    gridManager.TrySwap(firstPos.Value, secondPos);
                }
            }
            firstPos = null;
        }
    }

    private Vector2Int WorldToGrid(Vector2 world)
    {
        // Convert world position to nearest grid indices using GridManager spacing and origin
        // This mirrors GridManager.GridToWorld: x = col * tileSpacing; y = -row * tileSpacing
        Vector2 local = world - (Vector2)gridManager.transform.position;

        int col = Mathf.RoundToInt(local.x / gridManager.tileSpacing);
        int row = Mathf.RoundToInt(-local.y / gridManager.tileSpacing);
        return new Vector2Int(row, col);
    }

    private bool InBounds(Vector2Int p)
    {
        return p.x >= 0 && p.x < gridManager.rows && p.y >= 0 && p.y < gridManager.cols;
    }
}

