namespace Morpheus;

public abstract class BasicCard(CardType type, TargetType target)
    : DreamCard(1, type, CardRarity.Basic, target);
