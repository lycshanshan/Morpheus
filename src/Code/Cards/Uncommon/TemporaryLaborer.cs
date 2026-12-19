namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class TemporaryLaborer() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("KaltonDamage", 5)];
    protected override void OnUpgrade() => DynamicVars["KaltonDamage"].UpgradeValueBy(3);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<TemporaryLaborerPower>(context, DynamicVars["KaltonDamage"].IntValue);
    }
}
