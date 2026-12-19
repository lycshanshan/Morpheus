using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class Mallet : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Threshold", 20), new IntVar("Kaltons", 1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.UnitTip];
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override async Task AfterDamageGiven(PlayerChoiceContext context, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        int damage = result.BlockedDamage + result.UnblockedDamage;
        if (dealer != Owner.Creature || damage < DynamicVars["Threshold"].IntValue) return;
        Flash();
        await KaltonTeam.For(Owner).Summon(context, DynamicVars["Kaltons"].IntValue);
    }
}
