namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class SweetDreamNeverEnds() : DreamCard(3, CardType.Attack, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Multiplier", 2)];

    protected override bool IsPlayable => Team.Living.Length > 0;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var unit in Team.Living)
            await Team.Sacrifice(context, unit, play, Team.RandomEnemy(),
                (IsUpgraded ? unit.Creature.MaxHp : unit.Creature.CurrentHp) * DynamicVars["Multiplier"].IntValue);
    }
}
