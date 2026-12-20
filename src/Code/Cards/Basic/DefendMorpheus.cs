namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
[RegisterCharacterStarterCard(typeof(MorpheusCharacter), 3, Order = 20)]
public sealed class DefendMorpheus() : BasicCard(1, CardType.Skill, TargetType.Self)
{
    public override bool GainsBlock => true;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
