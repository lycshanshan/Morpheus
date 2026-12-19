namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class DownToDust() : ChosenCard(1, CardType.Attack, CardRarity.Common, TargetType.Self)
{
    protected override async Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit)
    {
        await Team.Sacrifice(context, unit, play, Team.RandomEnemy(),
            IsUpgraded ? unit.Creature.MaxHp : unit.Creature.CurrentHp);
    }
}
