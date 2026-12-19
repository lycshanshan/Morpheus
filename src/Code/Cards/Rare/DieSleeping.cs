namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DieSleeping() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Threshold", 6)];
    protected override void OnUpgrade() => DynamicVars["Threshold"].UpgradeValueBy(-1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target!.GetPowerAmount<SleepPower>() >= DynamicVars["Threshold"].IntValue)
            await CreatureCmd.Kill(play.Target, this, force: true);
    }
}
