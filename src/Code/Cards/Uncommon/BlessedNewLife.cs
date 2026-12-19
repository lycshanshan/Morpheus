namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class BlessedNewLife() : DreamCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(30, ValueProp.Move), new IntVar("Kaltons", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.Static(StaticHoverTip.Fatal)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(10);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        bool fatal = play.Target!.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (fatal && play.Target.IsDead) await Team.Summon(context, DynamicVars["Kaltons"].IntValue);
    }
}
