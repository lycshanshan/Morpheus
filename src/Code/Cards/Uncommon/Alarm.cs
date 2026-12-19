namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Alarm() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(3, ValueProp.Move), new IntVar("Awareness", 7)];

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        DynamicVars.Block.UpgradeValueBy(2);
        DynamicVars["Awareness"].UpgradeValueBy(3);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
        await Dream.Alert(context, play.Target!, DynamicVars["Awareness"].IntValue);
    }
}
