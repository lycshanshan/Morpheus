namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DisfigurementRecomb() : ChosenCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.SelectionTip, HoverTipFactory.FromPower<StackedPower>()];

    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        await Team.Split(unit, IsUpgraded);
    }
}
