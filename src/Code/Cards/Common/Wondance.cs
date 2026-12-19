namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Wondance() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(6, ValueProp.Move), new PowerVar<WaltzPower>(2)];
    protected override void OnUpgrade() => DynamicVars["WaltzPower"].UpgradeValueBy(1);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WaltzPower>()];

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
        await PowerCmd.Apply<WaltzPower>(context, play.Target!, DynamicVars["WaltzPower"].IntValue,
            Owner.Creature, this);
    }
}
