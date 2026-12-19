namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class BonfireParty() : DreamCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("BaseDamage", 8), new ExtraDamageVar(3)];

    protected override void OnUpgrade()
    {
        DynamicVars["BaseDamage"].UpgradeValueBy(2);
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WaltzPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int damage = DynamicVars["BaseDamage"].IntValue + DynamicVars.ExtraDamage.IntValue * EarlierPlays(true);
        await Hit(context, play, damage);
    }
}
