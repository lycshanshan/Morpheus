namespace Morpheus;

[RegisterPower]
public sealed class AwarenessPower : MorpheusPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Threshold", 0)];

    // 警觉是噩梦附带的计数器，允许以零点进度留在能力栏。
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        SetAmount(0, silent: true);
        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(PlayerChoiceContext context, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || result.Receiver != Owner || Owner.IsDead) return Task.CompletedTask;
        int damage = result.BlockedDamage + result.UnblockedDamage;
        return Dream.Alert(context, Owner, cardSource is WakeUpCall ? 2 * damage : damage);
    }
}
