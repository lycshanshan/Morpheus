using MegaCrit.Sts2.Core.Entities.Potions;

namespace Morpheus;

[RegisterPotion(typeof(MorpheusPotionPool))]
public sealed class DumplingSoup : MorpheusPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Kaltons", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [Kalton.UnitTip];
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override TargetType TargetType => TargetType.Self;

    protected override Task OnUse(PlayerChoiceContext context, Creature? target) =>
        KaltonTeam.For(Owner).Summon(context, DynamicVars["Kaltons"].IntValue);
}
