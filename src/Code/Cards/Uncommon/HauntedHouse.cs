namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class HauntedHouse() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Slots", 1)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<HauntedHousePower>(context, DynamicVars["Slots"].IntValue);
    }
}
