namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DollRental() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Share", 50)];
    protected override void OnUpgrade() => DynamicVars["Share"].UpgradeValueBy(20);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<DollRentalPower>()];

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<DollRentalPower>(context, play.Target!, DynamicVars["Share"].IntValue,
            Owner.Creature, this);
    }
}
