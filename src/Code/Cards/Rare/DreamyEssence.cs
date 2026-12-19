namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DreamyEssence() : DreamCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Chance", 25)];
    protected override void OnUpgrade() => DynamicVars["Chance"].UpgradeValueBy(10);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.Static(StaticHoverTip.Stun)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<DreamyEssencePower>(context, DynamicVars["Chance"].IntValue);
    }
}
