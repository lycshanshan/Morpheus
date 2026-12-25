namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ShiftBlame() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SleepPower>(2), new PowerVar<BadDreamPower>(3)];
    protected override void OnUpgrade() => DynamicVars["BadDreamPower"].UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<BadDreamPower>(),
         HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (!play.Target!.Monster!.IntendsToAttack) return;
        await Sleep(context, play.Target, DynamicVars["SleepPower"].IntValue);
        await BadDream(context, play.Target, DynamicVars["BadDreamPower"].IntValue);
    }
}
