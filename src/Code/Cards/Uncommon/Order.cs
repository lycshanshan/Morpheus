namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Order() : ChosenCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];
    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1);
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        int count = unit.Count;
        await Team.Sacrifice(context, unit, play);
        await PlayerCmd.GainEnergy(count * DynamicVars.Energy.IntValue, Owner);
    }
}
