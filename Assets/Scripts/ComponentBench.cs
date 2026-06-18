using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComponentBench : MonoBehaviour
{
    [Header("Bench Settings")]
    public int slotCount = 4;
    public Transform[] slotTransforms; // assign exactly slotCount transforms in inspector

    [Header("Prefabs and refs")]
    public GameObject componentTokenPrefab; // used if bench needs to spawn tokens (optional)
    public GameObject craftedCardPrefab; // prefab for crafted card (must have CraftedCard component)
    public CardHand cardHand; // reference to CardHand to add crafted cards

    private ComponentToken[] slots;

    void Awake()
    {
        slots = new ComponentToken[slotCount];
    }

    // Called by GridManager when a ComponentToken is instantiated and passed in
    public bool AddComponent(ComponentToken token)
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = token;
                token.SnapTo(slotTransforms[i]);
                token.transform.localScale = Vector3.one;
                CheckForAutoMerge(i);
                return true;
            }
        }
        // Bench full
        return false;
    }

    // Try merging two slots by index. Returns true if merge occurred.
    public bool TryMerge(int slotA, int slotB)
    {
        if (!ValidSlot(slotA) || !ValidSlot(slotB)) return false;
        var a = slots[slotA];
        var b = slots[slotB];
        if (a == null || b == null) return false;
        if (a.color == b.color && a.tier == b.tier)
        {
            // Create merged token
            ComponentToken merged = CreateMergedToken(a, b);
            // Clear source slots
            Destroy(a.gameObject);
            Destroy(b.gameObject);
            slots[slotA] = null;
            slots[slotB] = null;

            if (merged != null)
            {
                // Place merged token into first empty slot
                AddComponent(merged);
            }
            return true;
        }
        return false;
    }

    private bool ValidSlot(int idx)
    {
        return idx >= 0 && idx < slotCount;
    }

    // Create a merged token instance. If tier reaches craft threshold, craft a card instead.
    public ComponentToken CreateMergedToken(ComponentToken a, ComponentToken b)
    {
        int newTier = Mathf.Max(a.tier, b.tier) + 1;
        if (newTier >= 3)
        {
            // Craft a card instead of returning a token
            CraftCard(a.color, newTier);
            return null;
        }

        if (componentTokenPrefab == null)
        {
            Debug.LogWarning("componentTokenPrefab not assigned in ComponentBench.");
            return null;
        }

        GameObject go = Instantiate(componentTokenPrefab, transform);
        ComponentToken token = go.GetComponent<ComponentToken>();
        token.Initialize(a.color, newTier);
        return token;
    }

    // Map color/tier to a crafted card and add to hand
    private void CraftCard(Tile.TileColor color, int tier)
    {
        if (craftedCardPrefab == null || cardHand == null)
        {
            Debug.LogWarning("craftedCardPrefab or cardHand not assigned in ComponentBench.");
            return;
        }

        GameObject go = Instantiate(craftedCardPrefab);
        CraftedCard card = go.GetComponent<CraftedCard>();
        // Simple mapping: Red -> Damage, Blue -> BoardModifier, Green -> Armor
        if (color == Tile.TileColor.Red)
        {
            card.Initialize("FireStrike", CraftedCard.CardType.Damage, 30 + (tier - 3) * 10);
        }
        else if (color == Tile.TileColor.Blue)
        {
            card.Initialize("FreezeBoard", CraftedCard.CardType.BoardModifier, 0);
        }
        else // Green
        {
            card.Initialize("Shield", CraftedCard.CardType.Armor, 0);
        }

        bool added = cardHand.AddCard(card);
        if (!added)
        {
            // If hand full, decide policy: drop card (destroy) or queue. Here we destroy and log.
            Debug.Log("Card hand full. Discarding crafted card.");
            Destroy(go);
        }
    }

    // Optional: auto-merge adjacent same tokens when a new token is added
    private void CheckForAutoMerge(int slotIndex)
    {
        // Simple policy: check every pair for mergeable tokens and merge first found
        for (int i = 0; i < slotCount; i++)
        {
            for (int j = i + 1; j < slotCount; j++)
            {
                if (slots[i] != null && slots[j] != null)
                {
                    if (slots[i].color == slots[j].color && slots[i].tier == slots[j].tier)
                    {
                        TryMerge(i, j);
                        return;
                    }
                }
            }
        }
    }

    public ComponentToken[] GetBenchContents()
    {
        return slots;
    }
}
