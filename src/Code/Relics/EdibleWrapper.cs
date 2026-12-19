using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class EdibleWrapper : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Kaltons", 1), new IntVar("Slots", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.UnitTip];
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task AfterPlayerTurnStartEarly(PlayerChoiceContext context, Player player)
    {
        if (player != Owner) return;
        Flash();
        await KaltonTeam.For(player).Summon(context, DynamicVars["Kaltons"].IntValue);
    }
}
