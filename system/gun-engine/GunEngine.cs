using Godot;
using System;
using System.Collections.Generic;

public record SpellOrder(Spell spell, int Id);

public class GunEngine
{
    private List<SpellOrder> _deck = new();
    private List<SpellOrder> _hand = new();
    private List<SpellOrder> _discard = new();

    public CastContext ctx;
    private bool _hasProjectilesInCurrentCast = false;

    public GunEngine(List<Spell> spells, CastContext context)
    {
        ctx = context;
        
        int index = 0;
        foreach (Spell spell in spells) 
        {
            _deck.Add(new SpellOrder(spell, index));
            index++;
        }
    }

    private void OrderDeck() 
    {
        _deck.Sort((a, b) => a.Id.CompareTo(b.Id));
    }

    private void HandToDiscard()
    {
        foreach (SpellOrder spell in _hand)
        {
            _discard.Add(spell);
        }
        _hand.Clear();
    }

    private void DiscardToDeck()
    {
        foreach (SpellOrder spell in _discard) 
        {
            _deck.Add(spell);
        }
        _discard.Clear();
    }

    // Call this to initiate a wand click/shot
    public void Evaluate(int actionsPerRound)
    {
        _hasProjectilesInCurrentCast = false;
        
        // Reset or prepare context for a fresh shot
        // ctx.Clear(); 

        // Draw the initial allocated spells
        for (int i = 0; i < actionsPerRound; i++)
        {
            // Root draws usually do not allow wrapping directly unless triggered
            DrawAction(allowWrapping: false); 
        }

        // Cleanup hand after the casting block resolves
        HandToDiscard();

        // Check if wand needs to reload for the next click
        if (_deck.Count == 0)
        {
            DiscardToDeck();
            OrderDeck();
            GD.Print("Wand Reloading...");
        }
    }

    // Recursive draw method that spells can call
    public SpellOrder DrawAction(bool allowWrapping = false)
    {
        if (_deck.Count == 0)
        {
            if (allowWrapping && _discard.Count > 0)
            {
                GD.Print("Spell wrapping triggered!");
                DiscardToDeck();
                OrderDeck();
            }
            else
            {
                return null; // Deck is truly empty
            }
        }

        SpellOrder spellOrder = _deck[0];
        _deck.RemoveAt(0);
        _hand.Add(spellOrder);

        // Evaluate the spell, passing the engine instance so the spell 
        // can call DrawAction() recursively if it is a modifier or multicast.
        spellOrder.spell.Evaluate(this);

        return spellOrder;
    }

    public void SpawnProj(Node2D projectile)
    {
        _hasProjectilesInCurrentCast = true;

        if (projectile is IProjectile iproj) 
        {
            iproj.Setup(ctx);
        }

        foreach (Action<Node2D> modif in ctx.modifiers) 
        {
            modif?.Invoke(projectile);
        }
    }
}
