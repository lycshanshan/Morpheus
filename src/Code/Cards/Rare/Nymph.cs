namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Nymph() : DreamCard(0, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(3), new CardsVar(5), new IntVar("Sleep", 1)];

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
        DynamicVars.Energy.UpgradeValueBy(2);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        await Gain<NymphPower>(context, DynamicVars["Sleep"].IntValue);
    }
}
