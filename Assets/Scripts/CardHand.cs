using System.Collections.Generic;
using UnityEngine;

public class CardHand : MonoBehaviour
{
    public int maxHandSize = 3;
    public Transform handPanel; // UI parent for card visuals
    private List<CraftedCard> hand = new List<CraftedCard>();

    // Add a crafted card instance to the hand. Returns true if added.
    public bool AddCard(CraftedCard card)
    {
        if (hand.Count >= maxHandSize)
        {
            return false;
        }

        hand.Add(card);
        // Parent card to handPanel for UI layout
        if (handPanel != null)
        {
            card.transform.SetParent(handPanel, false);
        }
        else
        {
            // If no UI, keep in scene root
        }
        // Optionally update UI layout here
        return true;
    }

    public void RemoveCard(CraftedCard card)
    {
        if (hand.Contains(card))
        {
            hand.Remove(card);
            if (card != null) Destroy(card.gameObject);
        }
    }

    // Called by UI when player taps a card. Provide target and gameState for card effects.
    public void OnCardTap(CraftedCard card, EnemyController target, GameStateManager gameState)
    {
        if (card == null) return;
        card.PlayCard(target, gameState);
        RemoveCard(card);
    }

    public List<CraftedCard> GetHandContents()
    {
        return hand;
    }
}
