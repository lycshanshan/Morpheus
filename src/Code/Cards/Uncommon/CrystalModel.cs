namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class CrystalModel() : DreamCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SleepPower>(1)];
    protected override void OnUpgrade() => DynamicVars["SleepPower"].UpgradeValueBy(1);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemy = play.Target!;
        await Sleep(context, enemy, DynamicVars["SleepPower"].IntValue);
        await CreatureCmd.LoseBlock(context, enemy, enemy.Block, Owner.Creature);
    }
}
