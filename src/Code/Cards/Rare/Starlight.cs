namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Starlight() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Awareness", 3)];
    protected override void OnUpgrade() => DynamicVars["Awareness"].UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<StarlightPower>(context, DynamicVars["Awareness"].IntValue);
    }
}
