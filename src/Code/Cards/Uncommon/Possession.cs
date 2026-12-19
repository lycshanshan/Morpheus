namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Possession() : ChosenCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18, ValueProp.Move), new PowerVar<IntangiblePower>(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.SelectionTip, HoverTipFactory.FromPower<IntangiblePower>()];

    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        await Team.Sacrifice(context, unit, play, oneOnly: IsUpgraded);
        if (play.Target!.IsDead) return;
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (play.Target.IsAlive)
            await PowerCmd.Apply<IntangiblePower>(context, play.Target, DynamicVars["IntangiblePower"].IntValue,
                Owner.Creature, this);
    }
}
