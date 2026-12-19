namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Illusionize() : DreamCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(14, ValueProp.Move), new PowerVar<WaltzPower>(3)];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
        DynamicVars["WaltzPower"].UpgradeValueBy(1);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<IllusionPower>(), HoverTipFactory.FromPower<WaltzPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (play.Target!.IsAlive)
            await PowerCmd.Apply<IllusionPower>(context, play.Target, DynamicVars["WaltzPower"].IntValue,
                Owner.Creature, this);
    }
}
