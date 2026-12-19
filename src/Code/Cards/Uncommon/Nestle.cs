namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Nestle() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BlockPerStack", 2)];
    protected override void OnUpgrade() => DynamicVars["BlockPerStack"].UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int layers = CombatState!.Creatures.Where(c => c.IsAlive).Sum(c => c.GetPowerAmount<SleepPower>());
        await Block(play, layers * DynamicVars["BlockPerStack"].IntValue);
    }
}
