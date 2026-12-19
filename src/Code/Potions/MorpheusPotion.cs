using MegaCrit.Sts2.Core.Entities.Potions;

namespace Morpheus;

public abstract class MorpheusPotion : ModPotionTemplate
{
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override PotionAssetProfile AssetProfile => new(
        ImagePath: $"{Entry.Root}/images/potions/{GetType().Name}.png",
        OutlinePath: $"{Entry.Root}/images/potions/{GetType().Name}_outline.png");
}
