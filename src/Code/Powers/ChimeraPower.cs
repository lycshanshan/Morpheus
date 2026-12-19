namespace Morpheus;

[RegisterPower]
public sealed class ChimeraPower : MorpheusPower
{
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override string SmartDescriptionLocKey =>
        _upgraded ? Id.Entry + ".upgradedSmartDescription" : base.SmartDescriptionLocKey;
    private bool _upgraded;
    private int _remaining;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _upgraded = cardSource?.IsUpgraded == true;
        _remaining = 0b11111;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (Owner.Player != player) return;
        int index = player.RunState.Rng.CombatCardSelection.NextItem(
            Enumerable.Range(0, 5).Where(i => (_remaining & (1 << i)) != 0).ToArray());
        _remaining &= ~(1 << index);
        CardModel symbol = index switch
        {
            0 => ModelDb.Card<Fear>(),
            1 => ModelDb.Card<Love>(),
            2 => ModelDb.Card<Sadness>(),
            3 => ModelDb.Card<Oblivion>(),
            _ => ModelDb.Card<Death>()
        };
        var card = CombatState.CreateCard(symbol, player);
        if (_upgraded) CardCmd.Upgrade(card);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
        await PowerCmd.Decrement(this);
    }
}
