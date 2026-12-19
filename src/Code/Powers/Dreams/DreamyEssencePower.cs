namespace Morpheus;

[RegisterPower]
public sealed class DreamyEssencePower : MorpheusPower
{
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner)) return;
        foreach (var enemy in CombatState.HittableEnemies.Where(c => c.HasPower<SleepPower>()).ToArray())
            if (Team.Roll(Amount)) await Dream.Stun(enemy);
    }
}
