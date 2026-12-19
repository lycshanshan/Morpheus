namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class HugeHammer() : DreamCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(12, ValueProp.Move), new PowerVar<SleepPower>(2)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        await Sleep(context, play.Target!, DynamicVars["SleepPower"].IntValue);
    }
}
