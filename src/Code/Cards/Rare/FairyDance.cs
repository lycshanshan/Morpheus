namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class FairyDance() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Kaltons", 1), new IntVar("Chance", 50), new IntVar("Bonus", 1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StackedPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<FairyDancePower>(context, DynamicVars["Kaltons"].IntValue);
    }
}
