namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ColdSensation() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BlockPerStack", 8)];
    protected override void OnUpgrade() => DynamicVars["BlockPerStack"].UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StackedPower>()];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, Team.Living.Count(k => k.Count > 1) * DynamicVars["BlockPerStack"].IntValue,
            ValueProp.Move, play);
    }
}
