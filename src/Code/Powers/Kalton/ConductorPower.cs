namespace Morpheus;

[RegisterPower]
public sealed class ConductorPower : MorpheusPower
{
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner)) return;
        foreach (var unit in Team.Living)
            if (unit.Creature.IsAlive)
                await Team.Strike(context, unit, Team.RandomEnemy(), Amount, null);
    }
}
