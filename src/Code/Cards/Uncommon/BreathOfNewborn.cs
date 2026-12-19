namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class BreathOfNewborn() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BlockPerKalton", 4)];
    protected override void OnUpgrade() => DynamicVars["BlockPerKalton"].UpgradeValueBy(2);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<BreathOfNewbornPower>(context, DynamicVars["BlockPerKalton"].IntValue);
    }
}
