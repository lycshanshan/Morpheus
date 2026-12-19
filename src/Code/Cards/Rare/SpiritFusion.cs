namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class SpiritFusion() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<OverstackedPower>()];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal, CardKeyword.Exhaust];
    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Team.Fuse();
    }
}
