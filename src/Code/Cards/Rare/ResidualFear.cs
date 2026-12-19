namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ResidualFear() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Percent", 25)];
    protected override void OnUpgrade() => DynamicVars["Percent"].UpgradeValueBy(25);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<ResidualFearPower>(context, DynamicVars["Percent"].IntValue);
    }
}
