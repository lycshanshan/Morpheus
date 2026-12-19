namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Fear() : DreamCard(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(4)];
    protected override void OnUpgrade() => DynamicVars.Vulnerable.UpgradeValueBy(3);

    public override string Title => IsUpgraded ? "Timoris" : "Fear";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<VulnerablePower>(context, play.Target!, DynamicVars.Vulnerable.IntValue,
            Owner.Creature, this);
    }
}
