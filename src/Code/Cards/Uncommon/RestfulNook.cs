namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class RestfulNook() : DreamCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Rate", RestfulNookPower.Rate)];

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<RestfulNookPower>(context, 1);
        await Gain<SoulShaperPower>(context, 1);
    }
}
