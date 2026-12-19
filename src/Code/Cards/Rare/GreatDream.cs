namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class GreatDream() : DreamCard(2, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SleepPower>(2)];
    protected override void OnUpgrade() => DynamicVars["SleepPower"].UpgradeValueBy(1);

    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var hero in CombatState!.PlayerCreatures)
            await Sleep(context, hero, DynamicVars["SleepPower"].IntValue);
    }
}
