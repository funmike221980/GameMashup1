using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class Tile : MonoBehaviour
{
    public enum TileColor { Red, Blue, Green }

    public TileColor color;
    public Vector2Int gridPos;
    private SpriteRenderer sr;

    [Header("Sprites (assign in inspector)")]
    public Sprite redSprite;
    public Sprite blueSprite;
    public Sprite greenSprite;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetColor(TileColor c)
    {
        color = c;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        switch (color)
        {
            case TileColor.Red:
                sr.sprite = redSprite;
                break;
            case TileColor.Blue:
                sr.sprite = blueSprite;
                break;
            case TileColor.Green:
                sr.sprite = greenSprite;
                break;
        }
    }

    // Simple clear animation: scale + fade (caller should Destroy after coroutine completes)
    public IEnumerator PlayClearAnimation()
    {
        float duration = 0.12f;
        float t = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = startScale * 0.2f;
        Color startColor = sr.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            float f = t / duration;
            transform.localScale = Vector3.Lerp(startScale, targetScale, f);
            sr.color = Color.Lerp(startColor, new Color(startColor.r, startColor.g, startColor.b, 0f), f);
            yield return null;
        }
        yield return null;
    }
}


