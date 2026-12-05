using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Our_cards.Our_cardsCode.relics;

namespace Our_cards.Our_cardsCode.patches;

/// <summary>
/// Adds <see cref="CommunalBond"/> to every player's starting relics.
/// PopulateStartingRelics only runs when a player is created for a new run, so saved runs
/// keep the relic through normal serialization and never receive a second copy.
/// </summary>
[HarmonyPatch(typeof(Player), nameof(Player.PopulateStartingRelics))]
public static class StartingRelicPatch
{
    [HarmonyPostfix]
    public static void Postfix(Player __instance)
    {
        if (__instance.GetRelic<CommunalBond>() != null)
            return;

        var relic = ModelDb.Relic<CommunalBond>().ToMutable();
        relic.FloorAddedToDeck = 1; // same value the game uses for character starting relics
        __instance.AddRelicInternal(relic, -1, true); // -1 = append; silent, like the base starting relics
    }
}
