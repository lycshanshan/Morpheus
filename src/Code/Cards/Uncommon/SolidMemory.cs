namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class SolidMemory() : DreamCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new DamageVar(8, ValueProp.Move),
            new DamageVar("BonusDamage", 5, ValueProp.Move),
            new CalculationBaseVar(0),
            new CalculationExtraVar(1),
            new CalculatedHitCountVar("CalculatedHits").WithMultiplier(
                static (card, _) => ((SolidMemory)card).EarlierPlays(false))
        ];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["BonusDamage"].UpgradeValueBy(1);
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int count = (int)((CalculatedVar)DynamicVars["CalculatedHits"]).Calculate(play.Target);
        await Hit(context, play, DynamicVars.Damage.IntValue);
        if (count > 0 && play.Target!.IsAlive) await Hit(context, play, DynamicVars["BonusDamage"].IntValue, count);
    }
}
