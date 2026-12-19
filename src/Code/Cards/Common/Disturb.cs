namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Disturb() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BadDreamPower>(5)];
    protected override void OnUpgrade() => DynamicVars["BadDreamPower"].UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var sleeping = CombatState!.HittableEnemies.Where(e => e.HasPower<SleepPower>()).ToArray();
        if (sleeping.Length == 0) return;
        var target = Owner.RunState.Rng.CombatTargets.NextItem(sleeping)!;
        await BadDream(context, target, DynamicVars["BadDreamPower"].IntValue);
    }
}
