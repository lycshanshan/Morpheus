namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Mistake() : ChosenCard(0, CardType.Attack, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar(7, ValueProp.Move),
            new IntVar("Kaltons", 1),
            new IntVar("Chance", 50),
            new IntVar("Bonus", 1)
        ];

    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        await CreatureCmd.Damage(context, unit.Creature, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        if (unit.Creature.IsDead)
            await Team.Summon(context, DynamicVars["Kaltons"].IntValue +
                (IsUpgraded && Team.Roll(DynamicVars["Chance"].IntValue) ? DynamicVars["Bonus"].IntValue : 0));
    }
}
