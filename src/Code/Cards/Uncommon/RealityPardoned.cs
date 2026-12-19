namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class RealityPardoned() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<AwarenessPower>(), HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<RealityPardonedPower>(context, 1);
    }
}
