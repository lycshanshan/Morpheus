namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Rip() : DreamCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6, ValueProp.Move), new PowerVar<TearSoulPower>(1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<TearSoulPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (play.Target!.IsAlive)
            await PowerCmd.Apply<TearSoulPower>(context, play.Target, DynamicVars["TearSoulPower"].IntValue,
                Owner.Creature, this);
    }
}
