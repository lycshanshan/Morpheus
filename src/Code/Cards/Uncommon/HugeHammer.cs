namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class HugeHammer() : DreamCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12, ValueProp.Move), new PowerVar<SleepPower>(4), new PowerVar<BadDreamPower>(7)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<BadDreamPower>(),
         HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        var enemy = play.Target!;
        await Sleep(context, enemy, DynamicVars["SleepPower"].IntValue);
        await BadDream(context, enemy, DynamicVars["BadDreamPower"].IntValue);
    }
}
