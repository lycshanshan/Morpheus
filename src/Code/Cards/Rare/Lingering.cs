namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Lingering() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Chance", 20)];
    protected override void OnUpgrade() => DynamicVars["Chance"].UpgradeValueBy(10);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<LingeringPower>(context, DynamicVars["Chance"].IntValue);
    }
}
