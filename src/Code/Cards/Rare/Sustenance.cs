namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Sustenance() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Rate", 75)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Owner.Creature.GetPower<SustenancePower>() is { } protection)
        {
            if (IsUpgraded) protection.Upgrade(DynamicVars["Rate"].IntValue);
            return;
        }
        await Gain<SustenancePower>(context, 1);
    }
}
