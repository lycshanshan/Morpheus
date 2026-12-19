namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Sadness() : DreamCard(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WeakPower>(4)];
    protected override void OnUpgrade() => DynamicVars.Weak.UpgradeValueBy(3);

    public override string Title => IsUpgraded ? "Doloris" : "Sadness";

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<WeakPower>(context, play.Target!, DynamicVars.Weak.IntValue, Owner.Creature, this);
    }
}
