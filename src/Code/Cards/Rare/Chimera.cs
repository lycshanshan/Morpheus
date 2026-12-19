namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Chimera() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromCard<Fear>(IsUpgraded), HoverTipFactory.FromCard<Love>(IsUpgraded),
         HoverTipFactory.FromCard<Sadness>(IsUpgraded), HoverTipFactory.FromCard<Oblivion>(IsUpgraded),
         HoverTipFactory.FromCard<Death>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<ChimeraPower>(context, 5);
    }
}
