namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Storyteller() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(3)];
    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(1);

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var unit in Team.Living)
            await CreatureCmd.Heal(unit.Creature, DynamicVars.Heal.IntValue, false);
    }
}
