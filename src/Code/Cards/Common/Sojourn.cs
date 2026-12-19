namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Sojourn() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move), new CardsVar(2)];

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
        await Gain<DrawCardsNextTurnPower>(context, DynamicVars.Cards.IntValue);
    }
}
