namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class TurnOver() : DreamCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new EnergyVar(2)];
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        if (Dream.SleptThisTurn(Owner)) await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }
}
