namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Knock() : DreamCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new PowerVar<SleepPower>(2)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        await Sleep(context, play.Target!, DynamicVars["SleepPower"].IntValue);
    }
}
