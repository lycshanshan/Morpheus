namespace Morpheus;

[RegisterPower]
public sealed class WaltzPower : DreamDebuff
{
    private const int PerStack = 5;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Bonus", 0)];

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
            DynamicVars["Bonus"].BaseValue = Amount * PerStack;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        Owner == target && (dealer?.Player?.Character is MorpheusCharacter || dealer?.Monster is Kalton)
            ? 1 + Amount * PerStack * (cardSource is BonfireParty ? 2 : 1) / 100m : 1;
}
