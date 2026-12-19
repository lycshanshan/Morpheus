namespace Morpheus;

[RegisterPower]
public sealed class NymphPower : MorpheusPower
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        await Dream.Sleep(context, Owner, Amount, Owner, null);
        await PowerCmd.Remove(this);
    }
}
