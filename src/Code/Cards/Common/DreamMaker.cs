namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DreamMaker() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SleepPower>(1), new IntVar("Threshold", 2), new IntVar("ExtraSleep", 1)];
    protected override void OnUpgrade() => DynamicVars["ExtraSleep"].UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemy = play.Target!;
        await Sleep(context, enemy, DynamicVars["SleepPower"].IntValue);
        if (enemy.GetPowerAmount<SleepPower>() >= DynamicVars["Threshold"].IntValue)
            await Sleep(context, enemy, DynamicVars["ExtraSleep"].IntValue);
    }
}
