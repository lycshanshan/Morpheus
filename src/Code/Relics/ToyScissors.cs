using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class ToyScissors : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Bonus", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.UnitTip];
    public override RelicRarity Rarity => RelicRarity.Common;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        dealer == Owner.Creature && target?.Monster is Kalton ? DynamicVars["Bonus"].IntValue : 0;
}
