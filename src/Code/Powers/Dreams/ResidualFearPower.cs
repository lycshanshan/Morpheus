namespace Morpheus;

[RegisterPower]
public sealed class ResidualFearPower : MorpheusPower
{
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        target is { IsEnemy: true } && Dream.Haunted(target) ? 1 + Amount / 100m : 1;
}
