namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class HeartStealer() : DreamCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(8, ValueProp.Move | ValueProp.Unblockable), new IntVar("Awareness", 8)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.Damage(context, play.Target!, DynamicVars.Damage.IntValue, ValueProp.Move | ValueProp.Unblockable, this, play);
        await Dream.Alert(context, play.Target!, DynamicVars["Awareness"].IntValue);
    }
}
