using MegaCrit.Sts2.Core.Entities.Potions;

namespace Morpheus;

[RegisterPotion(typeof(MorpheusPotionPool))]
public sealed class FruitPunch : MorpheusPotion
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WaltzPower>(7)];

    public override PotionRarity Rarity => PotionRarity.Common;
    public override TargetType TargetType => TargetType.AnyEnemy;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<WaltzPower>()];

    protected override Task OnUse(PlayerChoiceContext context, Creature? target) =>
        PowerCmd.Apply<WaltzPower>(context, target!, DynamicVars["WaltzPower"].IntValue, Owner.Creature, null);
}
