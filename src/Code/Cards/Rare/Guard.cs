namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Guard() : DreamCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BlockPerKalton", 6)];
    protected override void OnUpgrade() => DynamicVars["BlockPerKalton"].UpgradeValueBy(2);

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, Team.Count * DynamicVars["BlockPerKalton"].IntValue,
            ValueProp.Move, play);
    }
}
