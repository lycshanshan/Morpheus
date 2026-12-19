namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Love() : DreamCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(6)];
    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(4);

    public override string Title => IsUpgraded ? "Amoris" : "Love";

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.IntValue);
    }
}
