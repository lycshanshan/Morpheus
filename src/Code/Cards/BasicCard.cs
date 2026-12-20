namespace Morpheus;

public abstract class BasicCard(int cost, CardType type, TargetType target)
    : DreamCard(cost, type, CardRarity.Basic, target);
