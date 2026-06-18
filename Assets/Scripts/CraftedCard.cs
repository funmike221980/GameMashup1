using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CraftedCard : MonoBehaviour
{
    public enum CardType { Damage, BoardModifier, Armor }

    public string cardId;
    public CardType type;
    public int damage;

    [Header("Visuals")]
    public Sprite damageSprite;
    public Sprite modifierSprite;
    public Sprite armorSprite;

    // Initialize card data
    public void Initialize(string id, CardType type, int damage = 0)
    {
        this.cardId = id;
        this.type = type;
        this.damage = damage;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        // Optional: set sprite based on type if using an Image component
    }

    // Resolve card effect. For board modifiers or armor, hook into GameStateManager or GridManager as needed.
    public void PlayCard(EnemyController target, GameStateManager gameState = null)
    {
        switch (type)
        {
            case CardType.Damage:
                if (target != null)
                {
                    target.TakeDamage(damage);
                }
                break;
            case CardType.BoardModifier:
                if (gameState != null)
                {
                    // Example: freeze board for a short time (gameState should implement)
                    gameState.StartCoroutine(ApplyBoardFreeze(gameState, 3f));
                }
                break;
            case CardType.Armor:
                if (gameState != null)
                {
                    // Example: grant player armor (not implemented here)
                    Debug.Log("Armor card played - apply player armor (not implemented).");
                }
                break;
        }

        // Play VFX/SFX here if desired
        Destroy(gameObject);
    }

    private IEnumerator ApplyBoardFreeze(GameStateManager gameState, float duration)
    {
        // Example placeholder: disable input on GridManager for duration
        if (gameState != null && gameState.gridManager != null)
        {
            gameState.gridManager.enabled = false;
            yield return new WaitForSeconds(duration);
            gameState.gridManager.enabled = true;
        }
    }
}


