namespace Morpheus;

[RegisterPower]
public sealed class TheBfgPower : MorpheusPower
{
    private int _sleepTurn = -1;
    private int _nightmareTurn = -1;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (applier != Owner || amount <= 0 || !power.Owner.IsEnemy) return;
        int turn = Owner.Player!.PlayerCombatState!.TurnNumber;
        if (power is SleepPower && _sleepTurn != turn)
        {
            _sleepTurn = turn;
            await CardPileCmd.Draw(context, Amount, Owner.Player);
        }
        if (power is BadDreamPower && _nightmareTurn != turn)
        {
            _nightmareTurn = turn;
            await PlayerCmd.GainEnergy(Amount, Owner.Player);
        }
    }
}
