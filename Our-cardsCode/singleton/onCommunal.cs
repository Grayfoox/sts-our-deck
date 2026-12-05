using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace Our_cards.Our_cardsCode.singleton;

/// <summary>
/// Communal: after a card with this keyword is played, it goes to a random living ally's
/// discard pile instead of its owner's (same targeting logic as the base game's TheBall).
/// </summary>
public class CommunalOnPlaySingleton() : CustomSingletonModel(HookType.Combat)
{
    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card, bool isAutoPlay, ResourceInfo resources, CardLocation location)
    {
        if (!card.Keywords.Contains(ModEnums.Communal))
            return location;

        // Only redirect cards that would normally be discarded; exhausted cards,
        // powers and dupes keep their usual destination.
        if (location.pileType != PileType.Discard)
            return location;

        var combatState = card.CombatState;
        if (combatState == null)
            return location;

        List<Creature> allies = combatState.GetTeammatesOf(card.Owner.Creature)
            .Where(c => c != null && c.IsAlive && c.IsPlayer && c.Player != card.Owner)
            .ToList();

        // No valid ally (solo run, everyone else dead): fall back to the owner's discard pile.
        if (allies.Count == 0)
            return location;

        // Use the synced combat RNG so all clients pick the same ally in multiplayer.
        location.player = card.Owner.RunState.Rng.CombatTargets.NextItem(allies)!.Player!; // IsPlayer checked above
        return location;
    }
}
