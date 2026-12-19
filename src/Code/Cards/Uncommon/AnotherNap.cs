namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class AnotherNap() : DreamCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Chance", 50), new IntVar("Sleep", AnotherNapPower.SleepAmount)];
    protected override void OnUpgrade() => DynamicVars["Chance"].UpgradeValueBy(30);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<AnotherNapPower>(context, DynamicVars["Chance"].IntValue);
    }
}
