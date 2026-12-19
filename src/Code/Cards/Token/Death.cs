namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Death() : DreamCard(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<DoomPower>(60)];
    protected override void OnUpgrade() => DynamicVars["DoomPower"].UpgradeValueBy(25);

    public override string Title => IsUpgraded ? "Mortis" : "Death";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<DoomPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<DoomPower>(context, play.Target!, DynamicVars["DoomPower"].IntValue, Owner.Creature, this);
    }
}
