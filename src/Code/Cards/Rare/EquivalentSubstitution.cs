namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class EquivalentSubstitution() : DreamCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<MegaCrit.Sts2.Core.Models.Cards.Soul>(IsUpgraded)];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<EquivalentSubstitutionPower>(context, DynamicVars.Cards.IntValue);
    }
}
