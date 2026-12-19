namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Somniomancer() : DreamCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override void OnUpgrade() => AddKeyword(CardKeyword.Innate);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<SomniomancerPower>(context, 1);
    }
}
