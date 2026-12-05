using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Our_cards.Our_cardsCode;

public static class ModEnums
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Communal;

    [CustomEnum]
    public static StaticHoverTip Mechanic;
}
