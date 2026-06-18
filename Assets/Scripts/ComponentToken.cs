using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class ComponentToken : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int tier = 1; // 1 = base, 2 = upgraded, 3 = craft trigger
    public Tile.TileColor color;

    [Header("Visuals")]
    public Sprite redToken;
    public Sprite blueToken;
    public Sprite greenToken;
    public Sprite tier2Overlay;
    public Sprite tier3Overlay;

    private UnityEngine.UI.Image image;
    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private Vector3 originalPosition;
    private Transform originalParent;

    void Awake()
    {
        image = GetComponent<UnityEngine.UI.Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
    }

    public void Initialize(Tile.TileColor color, int tier = 1)
    {
        this.color = color;
        this.tier = tier;
        UpdateVisual();
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
    }

    private void UpdateVisual()
    {
        if (image == null) image = GetComponent<UnityEngine.UI.Image>();
        switch (color)
        {
            case Tile.TileColor.Red:
                image.sprite = redToken;
                break;
            case Tile.TileColor.Blue:
                image.sprite = blueToken;
                break;
            case Tile.TileColor.Green:
                image.sprite = greenToken;
                break;
        }
        // Optionally overlay tier visuals (not implemented here; designers can add)
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.anchoredPosition += eventData.delta / (transform.root as RectTransform).localScale.x;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        // If dropped onto a bench slot, the slot's drop handler should reparent this token.
        // If not, snap back to original position.
        if (transform.parent == originalParent || transform.parent == null)
        {
            rect.localPosition = originalPosition;
        }
    }

    // Utility to snap token into a slot transform
    public void SnapTo(Transform slot)
    {
        transform.SetParent(slot, false);
        rect.anchoredPosition = Vector2.zero;
    }
}
