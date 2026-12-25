namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Conductor() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("KaltonDamage", 4)];
    protected override void OnUpgrade() => DynamicVars["KaltonDamage"].UpgradeValueBy(1);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<ConductorPower>(context, DynamicVars["KaltonDamage"].IntValue);
    }
}
