namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class WakeUpCall() : DreamCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var target = play.Target!;
        int before = Dream.Startles(target);
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (target.IsAlive && Dream.Startles(target) > before) await Hit(context, play, DynamicVars.Damage.IntValue);
    }
}
