namespace Morpheus;

[RegisterPower]
public sealed class StarlightPower : MorpheusPower
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        foreach (var enemy in CombatState.HittableEnemies.ToArray())
            await Dream.Alert(context, enemy, Amount);
    }
}
