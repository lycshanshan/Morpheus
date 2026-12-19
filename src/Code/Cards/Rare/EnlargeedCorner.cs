namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class EnlargeedCorner() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<DebilitatePower>(3), new PowerVar<WeakPower>(5), new PowerVar<VulnerablePower>(5)];

    protected override void OnUpgrade()
    {
        DynamicVars["DebilitatePower"].UpgradeValueBy(1);
        DynamicVars.Weak.UpgradeValueBy(1);
        DynamicVars.Vulnerable.UpgradeValueBy(1);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<DebilitatePower>(), HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var enemies = CombatState!.HittableEnemies.ToArray();
        await PowerCmd.Apply<DebilitatePower>(context, play.Target!, DynamicVars["DebilitatePower"].IntValue,
            Owner.Creature, this);
        await PowerCmd.Apply<VulnerablePower>(context, enemies, DynamicVars.Vulnerable.IntValue, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(context, enemies, DynamicVars.Weak.IntValue, Owner.Creature, this);
    }
}
