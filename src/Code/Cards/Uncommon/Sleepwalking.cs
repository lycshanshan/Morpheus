namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Sleepwalking() : DreamCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(11, ValueProp.Move), new PowerVar<SleepPower>(1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Team.RandomEnemy() is not { } enemy) return;
        await CreatureCmd.Damage(context, enemy, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        await Sleep(context, enemy, DynamicVars["SleepPower"].IntValue);
    }
}
