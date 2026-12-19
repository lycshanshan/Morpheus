using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class Quilt : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<WeakPower>(1), new PowerVar<VulnerablePower>(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>()];
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power is not SleepPower || amount <= 0 || applier != Owner.Creature || cardSource?.Owner != Owner) return;
        Flash();
        await PowerCmd.Apply<WeakPower>(context, power.Owner, DynamicVars.Weak.IntValue, applier, cardSource);
        await PowerCmd.Apply<VulnerablePower>(context, power.Owner, DynamicVars.Vulnerable.IntValue,
            applier, cardSource);
    }
}
