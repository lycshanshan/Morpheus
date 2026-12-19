namespace Morpheus;

[RegisterPower]
public sealed class CocoonPower : MorpheusPower
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player != player) return;
        await CreatureCmd.Heal(Owner, Amount);
        await PowerCmd.Remove(this);
    }
}
