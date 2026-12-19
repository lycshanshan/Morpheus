namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class PleasedStrike() : DreamCard(1, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move), new EnergyVar(2)];
    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1);

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Team.RandomEnemy() is not { } target) return;
        await CreatureCmd.Damage(context, target, DynamicVars.Damage.IntValue, ValueProp.Move, this, play);
        if (Team.Living.Length > 0) await Gain<EnergyNextTurnPower>(context, DynamicVars.Energy.IntValue);
    }
}
