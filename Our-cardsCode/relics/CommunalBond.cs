using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace Our_cards.Our_cardsCode.relics;

/// <summary>
/// Given to every player at the start of a run (see StartingRelicPatch).
/// At the start of each combat, gives every card in the owner's combat piles the Communal keyword.
/// </summary>
[Pool(typeof(EventRelicPool))]
public class CommunalBond() : CustomRelicModel(true)
{
    public override RelicRarity Rarity => RelicRarity.Event;

    // Granted automatically; never offered by events, shops, chests or ancients.
    protected override bool IsAllowedInternal(IRunState runState) => false;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ModEnums.Communal)];

    public override Task BeforeCombatStart()
    {
        var cards = Owner?.PlayerCombatState?.AllCards;
        if (cards == null)
            return Task.CompletedTask;

        foreach (var card in cards)
        {
            if (!card.Keywords.Contains(ModEnums.Communal))
                card.AddKeyword(ModEnums.Communal);
        }

        Flash();
        return Task.CompletedTask;
    }
}
