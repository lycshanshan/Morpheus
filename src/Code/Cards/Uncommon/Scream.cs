namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Scream() : DreamCard(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5, ValueProp.Move)];
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int x = ResolveEnergyXValue();
        if (x == 0) return;
        await Hit(context, play, DynamicVars.Damage.IntValue, x);
        await PowerCmd.Apply<PiercingWailPower>(context, CombatState!.HittableEnemies.ToArray(), x, Owner.Creature, this);
    }
}
