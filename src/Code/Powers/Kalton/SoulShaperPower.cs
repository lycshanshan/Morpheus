using MegaCrit.Sts2.Core.Rooms;

namespace Morpheus;

[RegisterPower]
public sealed class SoulShaperPower : MorpheusPower
{
    // 胜利结算时，原版会在 AfterCombatEnd 和 AfterCombatVictory 之间清空能力和宠物。
    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.IsDead) return Task.CompletedTask;
        int heal = Team.Count * Amount;
        return heal > 0 ? CreatureCmd.Heal(Owner, heal) : Task.CompletedTask;
    }
}
