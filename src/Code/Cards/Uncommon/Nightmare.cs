namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Nightmare() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Percent", 50)];
    protected override void OnUpgrade() => DynamicVars["Percent"].UpgradeValueBy(25);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<NightmarePower>(context, DynamicVars["Percent"].IntValue);
    }
}
