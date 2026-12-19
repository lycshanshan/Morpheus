namespace Morpheus;

public abstract class MorpheusRelic : ModRelicTemplate
{
    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"{Entry.Root}/images/relics/{GetType().Name}.png",
        IconOutlinePath: $"{Entry.Root}/images/relics/{GetType().Name}_outline.png",
        BigIconPath: $"{Entry.Root}/images/relics/large/{GetType().Name}.png");
}
