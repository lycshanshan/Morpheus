namespace Morpheus;

[RegisterPower]
public sealed class ShareDancePower : MorpheusPower
{
    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || !props.HasFlag(ValueProp.Move) || !target.IsEnemy) return;
        int count = Amount;
        await PowerCmd.Remove(this);
        if (target.IsAlive) await PowerCmd.Apply<WaltzPower>(context, target, count, Owner, cardSource);
    }
}
