namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ShareDance() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<WaltzPower>(5)];
    protected override void OnUpgrade() => DynamicVars["WaltzPower"].UpgradeValueBy(3);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WaltzPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Gain<ShareDancePower>(context, DynamicVars["WaltzPower"].IntValue);
    }
}
