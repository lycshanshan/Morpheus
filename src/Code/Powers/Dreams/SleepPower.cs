namespace Morpheus;

[RegisterPower]
public sealed class SleepPower : DreamDebuff
{
    private const int NormalRate = 34;
    private int Rate => Dream.Total<RestfulNookPower>(Owner) > 0 ? RestfulNookPower.Rate : NormalRate;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Rate", NormalRate)];

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this || power is RestfulNookPower)
            DynamicVars["Rate"].BaseValue = Rate;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicativeLate(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (amount <= 0 || cardSource is SpectralWhispers or Prank { IgnoreSleep: true } ||
            dealer?.HasPower<SomniomancerPower>() == true)
            return 1;
        // 双端同睡时只由攻击方结算一次，正伤害下限在两个倍率相乘后应用。
        bool outgoing = dealer == Owner;
        if (!outgoing && (target != Owner || dealer?.HasPower<SleepPower>() == true)) return 1;
        bool incoming = target?.HasPower<SleepPower>() == true && !target.HasPower<BadDreamPower>();
        if (!outgoing && !incoming) return 1;
        decimal rate = Rate / 100m;
        decimal factor = outgoing && incoming ? rate * rate : rate;
        return amount * factor < 1 ? decimal.Ceiling(1000000m / amount) / 1000000m : factor;
    }

    public override Task AfterRemoved(Creature oldOwner) => Dream.Wake(oldOwner);

    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || Owner.IsDead || Owner.GetPower<SleepPower>() != this) return;
        int heal = Owner.GetPowerAmount<InLucidDreamPower>();
        if (heal > 0) await CreatureCmd.Heal(Owner, heal);

        await PowerCmd.Decrement(this);
        if (Owner.GetPower<BadDreamPower>() is { } nightmare)
        {
            int loss = Amount / 2;
            if (loss > 0 && Dream.Total<RealityPardonedPower>(Owner) == 0)
                await PowerCmd.ModifyAmount(context, this, -loss, null, null);
            await PowerCmd.Remove(nightmare);
        }
        if (Owner.HasPower<SleepPower>() && Owner.GetPower<LucidAnguishPower>() is { } pain)
            await Dream.Nightmare(context, Owner, Owner.MaxHp * pain.Amount / 100, pain.Applier!, null);
    }
}
