namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class CrystalModel() : DreamCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Exhaust)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemy = play.Target!;
        await CreatureCmd.LoseBlock(context, enemy, enemy.Block, Owner.Creature);
        var hand = PileType.Hand.GetPile(Owner);
        foreach (var card in hand.Cards.Where(c => c.Type is CardType.Curse or CardType.Status).ToArray())
            await CardCmd.Exhaust(context, card);
    }
}
