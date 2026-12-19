namespace Morpheus;

public abstract class TimedProtection : Protection
{
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    public override Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState state) =>
        side == CombatSide.Player && participants.Contains(Owner) ? PowerCmd.Remove(this) : Task.CompletedTask;
}
