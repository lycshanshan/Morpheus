using MegaCrit.Sts2.Core.Rooms;

namespace Morpheus;

[RegisterPower]
public sealed class SoulShaperPower : MorpheusPower
{
    public override Task AfterCombatVictory(CombatRoom room) =>
        Owner.IsAlive ? CreatureCmd.Heal(Owner, Team.Count * Amount) : Task.CompletedTask;
}
