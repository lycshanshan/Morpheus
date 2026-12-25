namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Possession() : ChosenCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(18, ValueProp.Move), new PowerVar<SlipperyPower>(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.SelectionTip, HoverTipFactory.FromPower<SlipperyPower>()];

    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        await Team.Sacrifice(context, unit, play, oneOnly: IsUpgraded);
        var enemy = play.Target!;
        if (enemy.IsDead) return;
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (enemy.IsDead) return;

        // 原版首次施加滑溜时会乘以人数再取整。向上舍入可避免三人局少一层。
        decimal amount = DynamicVars["SlipperyPower"].BaseValue;
        int players = CombatState!.Players.Count;
        if (players > 1 && (enemy.IsPrimaryEnemy || enemy.IsSecondaryEnemy) && !enemy.HasPower<SlipperyPower>())
            amount = decimal.Round(amount / players, 6, MidpointRounding.ToPositiveInfinity);
        await PowerCmd.Apply<SlipperyPower>(context, enemy, amount, Owner.Creature, this);
    }
}
