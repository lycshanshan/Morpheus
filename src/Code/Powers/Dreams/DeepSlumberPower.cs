namespace Morpheus;

[RegisterPower]
public sealed class DeepSlumberPower : MorpheusPower
{
    internal const int SleepAmount = 1;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Sleep", SleepAmount)];

    public override Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource) =>
        dealer == Owner && target.IsEnemy && target.IsAlive && result.BlockedDamage + result.UnblockedDamage > 0 &&
        Team.Roll(Amount) ? Dream.Sleep(context, target, SleepAmount, Owner, null) : Task.CompletedTask;
}
