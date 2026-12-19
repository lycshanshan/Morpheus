namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class BirthCeremony() : DreamCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<BirthCeremonyPower>(context, DynamicVars.Energy.IntValue);
    }
}
