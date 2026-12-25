namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class SpectralWhispers() : DreamCard(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("KaltonDamage", 9)];

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
    protected override bool IsPlayable => Team.Living.Length > 0;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Team.Living.Length == 0) return;
        foreach (var unit in Team.Living)
            await Team.Strike(context, unit, play.Target, DynamicVars["KaltonDamage"].IntValue, play);
    }
}
