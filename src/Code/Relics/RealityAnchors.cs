using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class RealityAnchors : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.UnitTip, HoverTipFactory.FromPower<StrengthPower>()];
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterCreatureAddedToCombat(Creature creature)
    {
        if (creature.PetOwner != Owner || creature.Monster is not Kalton) return;
        Flash();
        await PowerCmd.Apply<StrengthPower>(new BlockingPlayerChoiceContext(), creature, DynamicVars.Strength.IntValue,
            Owner.Creature, null);
    }
}
