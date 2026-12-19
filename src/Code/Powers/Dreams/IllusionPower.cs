namespace Morpheus;

[RegisterPower]
public sealed class IllusionPower : DreamDebuff
{
    public override Task AfterDamageReceived(PlayerChoiceContext context, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource) =>
        target == Owner && target.IsAlive && result.BlockedDamage + result.UnblockedDamage > 0
            ? PowerCmd.Apply<WaltzPower>(context, target, Amount, Applier, null) : Task.CompletedTask;

    public override Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants) =>
        side == CombatSide.Player ? PowerCmd.Remove(this) : Task.CompletedTask;
}
