using STS2RitsuLib.Combat.CardTargeting;

namespace Morpheus;

internal static class KaltonTarget
{
    public static readonly TargetType AnyEnemyOrOwn = CustomTargetType.RegisterSingleTargetType(
        Entry.Id, "EnemyOrKalton", (unit, player) => unit.IsAlive &&
            (unit.Side != player.Creature.Side || (unit.Monster is Kalton && unit.PetOwner == player)));
}
