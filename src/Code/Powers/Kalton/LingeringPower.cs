namespace Morpheus;

[RegisterPower]
public sealed class LingeringPower : MorpheusPower
{
    public override Task AfterDeath(PlayerChoiceContext context, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength) =>
        !wasRemovalPrevented && creature.PetOwner == Owner.Player && creature.Monster is Kalton unit
            ? Team.Rebirth(context, unit, unit.Count) : Task.CompletedTask;
}
