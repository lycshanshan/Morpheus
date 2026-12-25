namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Frolic() : DreamCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("KaltonDamage", 6)];
    protected override void OnUpgrade() => DynamicVars["KaltonDamage"].UpgradeValueBy(3);

    protected override bool IsPlayable => Team.Living.Length > 0;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var unit in Team.Living)
            await Team.Strike(context, unit, Team.RandomEnemy(), DynamicVars["KaltonDamage"].IntValue, play);
    }
}
