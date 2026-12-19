namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DreamCastle() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StackedPower>()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        for (int i = 0; i < Team.Capacity * 2 && Team.HasSpace; i++)
            await Team.Summon(context, 1);
    }
}
