namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Suffocate() : DreamCard(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(13, ValueProp.Move), new PowerVar<WeakPower>(3)];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
        DynamicVars.Weak.UpgradeValueBy(2);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (play.Target!.IsAlive)
            await PowerCmd.Apply<WeakPower>(context, play.Target, DynamicVars.Weak.IntValue, Owner.Creature, this);
    }
}
