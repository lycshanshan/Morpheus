using MegaCrit.Sts2.Core.Entities.Potions;

namespace Morpheus;

[RegisterPotion(typeof(MorpheusPotionPool))]
public sealed class AlmondMilk : MorpheusPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SleepPower>(3)];

    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override TargetType TargetType => TargetType.AnyEnemy;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<SleepPower>()];

    protected override Task OnUse(PlayerChoiceContext context, Creature? target) =>
        Dream.Sleep(context, target!, DynamicVars["SleepPower"].IntValue, Owner.Creature, null);
}
