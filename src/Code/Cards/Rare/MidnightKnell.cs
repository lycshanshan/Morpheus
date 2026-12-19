namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class MidnightKnell() : DreamCard(13, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(50, ValueProp.Move), new EnergyVar(1)];

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(25);

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = card == this
            ? Math.Max(0, originalCost - Team.Count * DynamicVars.Energy.IntValue)
            : originalCost;
        return card == this;
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.IntValue).FromCard(this, play).TargetingAllOpponents(CombatState!).Execute(context);
    }
}
