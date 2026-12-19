namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Fun() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<FunPower>(context, DynamicVars.Cards.IntValue);
    }
}
