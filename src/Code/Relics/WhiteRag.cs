using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
[RegisterCharacterStarterRelic(typeof(MorpheusCharacter))]
[RegisterTouchOfOrobasRefinement(typeof(EdibleWrapper))]
public sealed class WhiteRag : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Kaltons", 1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [Kalton.UnitTip];
    public override Task BeforeCombatStart() =>
        KaltonTeam.For(Owner).Summon(new BlockingPlayerChoiceContext(), DynamicVars["Kaltons"].IntValue);

    public override RelicRarity Rarity => RelicRarity.Starter;
}
